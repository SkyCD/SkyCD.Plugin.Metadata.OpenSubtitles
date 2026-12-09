using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Host.Media;
using SkyCD.Plugin.Metadata.OpenSubtitles.Sources;
using SkyCD.SDK.Capabilities.Media;
using Xunit;

namespace SkyCD.Plugin.Metadata.OpenSubtitles.Tests;

public sealed class OpenSubtitlesMetadataTests
{
    [Theory]
    [InlineData(null, "key", true, false)]
    [InlineData("application/octet-stream", "key", true, false)]
    [InlineData("audio/mp4", "key", true, false)]
    [InlineData("video/mp4", null, true, false)]
    [InlineData("video/mp4", "key", false, false)]
    [InlineData("video/mp4", "key", true, true)]
    public async Task Gather_OnlyLooksUpEligibleConfiguredEnabledFiles(string? contentType, string? key,
        bool enabled, bool shouldLookup)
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
        var manager = new OnlineMetadataExtensionManager(enabled ? [new("test", "1", plugin)] : []);
        var request = new OnlineMetadataRequest(null, null, "en")
        {
            FilePath = path,
            File = new OnlineMetadataFile(contentType, source),
            Properties = contentType is null
                ? new Dictionary<string, string>()
                : new Dictionary<string, string> { ["ContentType"] = contentType }
        };

        var result = await manager.FetchAsync(["opensubtitles"], request, TimeSpan.FromSeconds(5),
            CancellationToken.None);

        Assert.Equal(shouldLookup ? 1 : 0, lookups);
        if (shouldLookup) Assert.Equal("133093", result.Facts["ImdbId"]);
        else Assert.Empty(result.Facts);
    }

    [Fact]
    public async Task Gather_DoesNotLookUpAMissingFile()
    {
        var plugin = new OpenSubtitlesMetadataPlugin(() => "key",
            (_, _, _) => throw new InvalidOperationException("A missing file must not reach the network."));
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        using var input = new MetadataGatheringInput(path);
        var result = await plugin.GatherAsync(MetadataTarget.FilePath(path),
            new Dictionary<string, object> { ["ContentType"] = "video/mp4" }, input, CancellationToken.None);

        Assert.False(result.Succeeded);
    }
}
