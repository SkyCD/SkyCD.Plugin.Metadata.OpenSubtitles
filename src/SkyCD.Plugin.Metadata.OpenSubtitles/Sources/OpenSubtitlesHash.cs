using System;
using System.Buffers.Binary;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.OpenSubtitles.Sources;

internal static class OpenSubtitlesHash
{
    private const int BlockSize = 64 * 1024;

    internal static async Task<string?> ComputeFileAsync(string path, long? expectedLength,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            using var handle = File.OpenHandle(path, FileMode.Open, FileAccess.Read, FileShare.Read,
                FileOptions.Asynchronous | FileOptions.RandomAccess);
            var length = RandomAccess.GetLength(handle);
            if (expectedLength is { } expected && length != expected) return null;
            var hash = await ComputeAsync(new FileSource(handle, length), cancellationToken).ConfigureAwait(false);
            return RandomAccess.GetLength(handle) == length ? hash : null;
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
    }

    private sealed class FileSource(SafeFileHandle handle, long length) : IMediaSource
    {
        public long Length => length;

        public async ValueTask<ReadOnlyMemory<byte>> ReadAsync(long offset, int count,
            CancellationToken cancellationToken)
        {
            var bytes = new byte[count];
            var read = 0;
            while (read < count)
            {
                var countRead = await RandomAccess.ReadAsync(handle, bytes.AsMemory(read), offset + read,
                    cancellationToken).ConfigureAwait(false);
                if (countRead == 0) break;
                read += countRead;
            }

            return bytes.AsMemory(0, read);
        }
    }

    internal static async Task<string?> ComputeAsync(IMediaSource source, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var length = source.Length;
        if (length < 2 * BlockSize || source.RemainingReadBytes < 2 * BlockSize) return null;

        try
        {
            var first = await source.ReadAsync(0, BlockSize, cancellationToken).ConfigureAwait(false);
            if (first.Length != BlockSize) return null;
            var hash = AddBlock((ulong)length, first.Span);
            var last = await source.ReadAsync(length - BlockSize, BlockSize, cancellationToken).ConfigureAwait(false);
            if (last.Length != BlockSize) return null;

            return AddBlock(hash, last.Span).ToString("x16", CultureInfo.InvariantCulture);
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
    }

    private static ulong AddBlock(ulong sum, ReadOnlySpan<byte> block)
    {
        for (var offset = 0; offset < block.Length; offset += sizeof(ulong))
            sum = unchecked(sum + BinaryPrimitives.ReadUInt64LittleEndian(block[offset..]));

        return sum;
    }
}
