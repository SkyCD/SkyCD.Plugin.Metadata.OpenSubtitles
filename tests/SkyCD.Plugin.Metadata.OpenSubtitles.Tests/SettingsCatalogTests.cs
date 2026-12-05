using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SkyCD.Plugin.Metadata.OpenSubtitles.Configuration;
using Xunit;
using YamlDotNet.Serialization;

namespace SkyCD.Plugin.Metadata.OpenSubtitles.Tests;

public sealed class SettingsCatalogTests
{
    [Fact]
    public void SupportedCulturesAreEnglishAndLithuanian()
    {
        Assert.Equivalent(new[] { "en", "lt" }, new OpenSubtitlesMetadataPlugin().GetSupportedCultures());
    }

    [Fact]
    public void CatalogServesOnlyTheRequestedLanguage()
    {
        var plugin = new OpenSubtitlesMetadataPlugin();

        Assert.Contains("OpenSubtitles API key", plugin.GetCatalog("en"));
        Assert.DoesNotContain("API raktas", plugin.GetCatalog("en"));
        Assert.Contains("API raktas", plugin.GetCatalog("lt"));
    }

    [Fact]
    public void UnknownCultureReturnsNullSoTheHostFallsBackToEnglish()
    {
        Assert.Null(new OpenSubtitlesMetadataPlugin().GetCatalog("fr"));
    }

    [Fact]
    public void BlankCultureIsRejected()
    {
        Assert.Throws<ArgumentException>(() => new OpenSubtitlesMetadataPlugin().GetCatalog(" "));
    }

    [Fact]
    public void CatalogsMatchTheEmbeddedDocuments()
    {
        var plugin = new OpenSubtitlesMetadataPlugin();
        var catalogs = plugin.GetTranslations();

        Assert.Equivalent(new[] { "en", "lt" }, catalogs.Keys);
        Assert.Equal(plugin.GetCatalog("en"), catalogs["en"]);
        Assert.Equal(plugin.GetCatalog("lt"), catalogs["lt"]);
    }

    [Fact]
    public void CatalogsParseToIdenticalFlatKeySets()
    {
        var plugin = new OpenSubtitlesMetadataPlugin();
        var english = Parse(plugin.GetCatalog("en")!);
        var lithuanian = Parse(plugin.GetCatalog("lt")!);

        Assert.Equivalent(english.Keys, lithuanian.Keys);
        Assert.All(english.Values, value => Assert.NotNull(value));
    }

    [Fact]
    public void MultiLineInstructionsKeepTheirLines()
    {
        var english = Parse(new OpenSubtitlesMetadataPlugin().GetCatalog("en")!);

        Assert.Contains("1. Open the link below", english["ui.Instructions"]);
        Assert.Contains("3. Paste the key into", english["ui.Instructions"]);
    }

    [Fact]
    public void EnglishCatalogCoversEverySettingsKey()
    {
        var english = Parse(new OpenSubtitlesMetadataPlugin().GetCatalog("en")!);
        const string scope = "plugins.skycd.metadata-opensubtitles.";
        var fields = typeof(OpenSubtitlesSettingsText).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral)
            .Select(field => (string)field.GetRawConstantValue()!);

        Assert.NotEmpty(fields);
        foreach (var key in fields)
        {
            Assert.StartsWith(scope, key);
            Assert.True(english.ContainsKey(key[scope.Length..]), $"Missing key: {key}");
        }
    }

    private static Dictionary<string, string?> Parse(string yaml) =>
        new DeserializerBuilder().WithDuplicateKeyChecking().Build()
            .Deserialize<Dictionary<string, string?>>(yaml);
}
