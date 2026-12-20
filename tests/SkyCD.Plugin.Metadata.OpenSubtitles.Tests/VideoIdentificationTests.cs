using System.Linq;
using System.Reflection;
using SkyCD.Plugin.Host.Media;
using SkyCD.Plugin.Metadata.OpenSubtitles;
using SkyCD.Plugin.Runtime.Factories;
using SkyCD.SDK.Capabilities.Configuration;
using Xunit;

namespace SkyCD.Plugin.Metadata.OpenSubtitles.Tests;

public sealed class VideoIdentificationTests
{
    [Fact]
    public void PluginDiscovery_ExposesConfigurationAndIdentityPriority()
    {
        var plugin = new DiscoveredPluginFactory().BuildFromAssembly(typeof(OpenSubtitlesMetadataPlugin).Assembly);
        Assert.NotNull(plugin);
        Assert.Equal("skycd.metadata-opensubtitles", plugin.Id);
        var source = Assert.IsType<OpenSubtitlesMetadataPlugin>(
            Assert.Single(plugin.Capabilities, capability => capability is IPluginConfigurationCapability));
        Assert.Single(source.ConfigurationPages);
        var provider = new MediaProvider(plugin.Id, plugin.Version.ToString(), source);
        Assert.Equal(950, provider.PriorityOverride);
        Assert.Null(RequiredSource(typeof(OpenSubtitlesMetadataPlugin).Assembly));
    }

    private static string? RequiredSource(Assembly assembly) =>
        assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == "SkyCD.OnlineMetadata.Requires")?.Value;
}
