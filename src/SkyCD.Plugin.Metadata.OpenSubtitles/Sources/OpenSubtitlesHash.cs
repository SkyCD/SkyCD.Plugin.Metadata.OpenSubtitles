using System;
using System.Buffers.Binary;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Scanning.Metadata.Gathering;
using SkyCD.SDK.Scanning.Metadata.Gathering.Exceptions;

namespace SkyCD.Plugin.Metadata.OpenSubtitles.Sources;

internal static class OpenSubtitlesHash
{
    private const int BlockSize = 64 * 1024;

    internal static async Task<string?> ComputeAsync(MetadataGatheringInput input, long? expectedLength,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            var source = input.Stream;
            if (!source.CanSeek)
                return null;

            var length = source.Length;
            if (length < 2 * BlockSize || (expectedLength is { } expected && length != expected))
                return null;

            var bytes = new byte[BlockSize];
            using (var first = input.OpenFileStream(0, BlockSize))
                await first.ReadExactlyAsync(bytes, cancellationToken).ConfigureAwait(false);
            var hash = AddBlock((ulong)length, bytes);

            using (var last = input.OpenFileStream(length - BlockSize, BlockSize))
                await last.ReadExactlyAsync(bytes, cancellationToken).ConfigureAwait(false);

            return source.Length == length ? AddBlock(hash, bytes).ToString("x16", CultureInfo.InvariantCulture) : null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
            or MetadataInputStreamUnavailableException)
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
