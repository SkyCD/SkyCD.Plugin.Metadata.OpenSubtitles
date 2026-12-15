using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Metadata.OpenSubtitles.Exceptions;
using SkyCD.Plugin.Metadata.OpenSubtitles.Sources;
using SkyCD.SDK.Capabilities.Media;
using Xunit;

namespace SkyCD.Plugin.Metadata.OpenSubtitles.Tests;

public sealed class OpenSubtitlesMetadataTests
{
    [Theory]
    [InlineData(null, "key", false)]
    [InlineData("application/octet-stream", "key", false)]
    [InlineData("audio/mp4", "key", false)]
    [InlineData("video/mp4", null, false)]
    [InlineData("video/mp4", "key", true)]
    public async Task Gather_OnlyLooksUpEligibleConfiguredFiles(string? contentType, string? key,
        bool shouldLookup)
    {
        using var source = new MemoryStream(new byte[128 * 1024], writable: false);
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var lookups = 0;
        var plugin = new OpenSubtitlesMetadataPlugin(() => key, (hash, _, _) =>
        {
            Assert.Equal("0000000000020000", hash);
            lookups++;
            return Task.FromResult<OpenSubtitlesVideoLookup.VideoMatch?>(new(133093, null, "The Matrix", 1999));
        });
        using var input = new MetadataGatheringInput(path, source) { MimeType = contentType };
        var properties = new Dictionary<string, object>();
        var target = MetadataTarget.FilePath(path);
        if (key is null)
        {
            await Assert.ThrowsAsync<MissingOpenSubtitlesApiKeyException>(() =>
                plugin.GatherAsync(target, properties, input, CancellationToken.None));
        }
        else
        {
            var result = await plugin.GatherAsync(target, properties, input, CancellationToken.None);
            Assert.Equal(!shouldLookup, result.Skipped);
        }

        Assert.Equal(shouldLookup ? 1 : 0, lookups);
        if (shouldLookup) Assert.Equal("133093", properties["ImdbId"]);
        else Assert.Empty(properties);
    }

    [Fact]
    public async Task Gather_DoesNotLookUpAMissingFile()
    {
        var plugin = new OpenSubtitlesMetadataPlugin(() => "key",
            (_, _, _) => throw new InvalidOperationException("A missing file must not reach the network."));
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        using var input = new MetadataGatheringInput(path);
        var result = await plugin.GatherAsync(MetadataTarget.FilePath(path),
            new Dictionary<string, object>(), input, CancellationToken.None);

        Assert.True(result.Skipped);
    }
}
