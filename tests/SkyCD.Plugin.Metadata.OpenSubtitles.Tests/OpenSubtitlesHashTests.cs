using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Metadata.OpenSubtitles.Sources;
using SkyCD.SDK.Capabilities.Media;
using Xunit;

namespace SkyCD.Plugin.Metadata.OpenSubtitles.Tests;

public sealed class OpenSubtitlesHashTests
{
    [Fact]
    public async Task Compute_ReturnsNull_WhenSourceIsSmallerThanTwoBlocks()
    {
        var source = new MemorySource(new byte[128 * 1024 - 1]);

        Assert.Null(await OpenSubtitlesHash.ComputeAsync(source, CancellationToken.None));
    }

    [Fact]
    public async Task Compute_SumsLengthAndBothOuterBlocks()
    {
        var source = new MemorySource(new byte[200_000]);

        // Zero-filled blocks add nothing, so the hash is the file length.
        Assert.Equal("0000000000030d40", await OpenSubtitlesHash.ComputeAsync(source, CancellationToken.None));
    }

    [Fact]
    public async Task Compute_IgnoresBytesBetweenTheOuterBlocks()
    {
        var original = new byte[200_000];
        var modified = (byte[])original.Clone();
        modified[100_000] = 0xFF;

        Assert.Equal(await OpenSubtitlesHash.ComputeAsync(new MemorySource(original),
                CancellationToken.None),
            await OpenSubtitlesHash.ComputeAsync(new MemorySource(modified), CancellationToken.None));
    }

    [Fact]
    public async Task Compute_ReturnsNull_WhenTheSourceCannotBeRead()
    {
        var source = new FailingSource();

        Assert.Null(await OpenSubtitlesHash.ComputeAsync(source, CancellationToken.None));
    }

    private sealed class MemorySource(byte[] content) : IMediaSource
    {
        public long Length => content.Length;
        public long RemainingReadBytes => long.MaxValue;

        public ValueTask<ReadOnlyMemory<byte>> ReadAsync(long offset, int count,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var length = (int)Math.Min(count, content.Length - offset);
            return ValueTask.FromResult<ReadOnlyMemory<byte>>(content.AsMemory((int)offset, length));
        }
    }

    private sealed class FailingSource : IMediaSource
    {
        public long Length => 128 * 1024;
        public long RemainingReadBytes => 128 * 1024;

        public ValueTask<ReadOnlyMemory<byte>> ReadAsync(long offset, int count,
            CancellationToken cancellationToken) => throw new FileNotFoundException();
    }
}
