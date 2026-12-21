using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Metadata.OpenSubtitles.Sources;
using SkyCD.SDK.Scanning.Metadata.Gathering;
using Xunit;

namespace SkyCD.Plugin.Metadata.OpenSubtitles.Tests;

public sealed class OpenSubtitlesHashTests
{
    [Fact]
    public async Task Compute_ReturnsNull_WhenSourceIsSmallerThanTwoBlocks()
    {
        var source = new MemoryStream(new byte[128 * 1024 - 1]);

        Assert.Null(await ComputeAsync(source, CancellationToken.None));
    }

    [Fact]
    public async Task Compute_SumsLengthAndBothOuterBlocks()
    {
        var source = new MemoryStream(new byte[200_000]);

        // Zero-filled blocks add nothing, so the hash is the file length.
        Assert.Equal("0000000000030d40", await ComputeAsync(source, CancellationToken.None));
    }

    [Fact]
    public async Task Compute_IgnoresBytesBetweenTheOuterBlocks()
    {
        var original = new byte[200_000];
        var modified = (byte[])original.Clone();
        modified[100_000] = 0xFF;

        Assert.Equal(await ComputeAsync(new MemoryStream(original),
                CancellationToken.None),
            await ComputeAsync(new MemoryStream(modified), CancellationToken.None));
    }

    [Fact]
    public async Task Compute_ReturnsNull_WhenTheSourceCannotBeRead()
    {
        var source = new FailingSource();

        Assert.Null(await ComputeAsync(source, CancellationToken.None));
    }

    private static async Task<string?> ComputeAsync(Stream source, CancellationToken token)
    {
        using (source)
        using (var input = new MetadataGatheringInput(source))
            return await OpenSubtitlesHash.ComputeAsync(input, expectedLength: null, token);
    }

    private sealed class FailingSource() : MemoryStream(new byte[128 * 1024], writable: false)
    {
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
            throw new FileNotFoundException();
    }
}
