using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SkyCD.Plugin.Metadata.OpenSubtitles.Configuration;
using SkyCD.SDK.Localization;
using Xunit;
using YamlDotNet.Serialization;

namespace SkyCD.Plugin.Metadata.OpenSubtitles.Tests;

public sealed class SettingsCatalogTests
{
    [Fact]
    public void SupportedCulturesAreEnglishAndLithuanian()
    {
        Assert.Equivalent(new[] { "en", "lt" }, RegisteredCatalog().GetSupportedCultures());
    }

    [Fact]
    public void CatalogServesOnlyTheRequestedLanguage()
    {
        var catalogs = RegisteredCatalog();

        Assert.Contains("OpenSubtitles API key", catalogs.GetCatalog("en"));
        Assert.DoesNotContain("API raktas", catalogs.GetCatalog("en"));
        Assert.Contains("API raktas", catalogs.GetCatalog("lt"));
    }

    [Fact]
    public void UnknownCultureReturnsNullSoTheHostFallsBackToEnglish()
    {
        Assert.Null(RegisteredCatalog().GetCatalog("fr"));
    }

    [Fact]
    public void BlankCultureIsRejected()
    {
        Assert.Throws<ArgumentException>(() => RegisteredCatalog().GetCatalog(" "));
    }

    [Fact]
    public void CatalogsMatchTheEmbeddedDocuments()
    {
        var catalogs = RegisteredCatalog();
        var translations = new OpenSubtitlesMetadataPlugin().GetTranslations();

        Assert.Equivalent(new[] { "en", "lt" }, translations.Keys);
        Assert.Equal(catalogs.GetCatalog("en"), translations["en"]);
        Assert.Equal(catalogs.GetCatalog("lt"), translations["lt"]);
    }

    [Fact]
    public void CatalogsParseToIdenticalFlatKeySets()
    {
        var catalogs = RegisteredCatalog();
        var english = Parse(catalogs.GetCatalog("en")!);
        var lithuanian = Parse(catalogs.GetCatalog("lt")!);

        Assert.Equivalent(english.Keys, lithuanian.Keys);
        Assert.All(english.Values, value => Assert.NotNull(value));
    }

    [Fact]
    public void MultiLineInstructionsKeepTheirLines()
    {
        var english = Parse(RegisteredCatalog().GetCatalog("en")!);

        Assert.Contains("1. Open the link below", english["window.general.instructions"]);
        Assert.Contains("3. Paste the key into", english["window.general.instructions"]);
    }

    [Fact]
    public void EnglishCatalogCoversEverySettingsKey()
    {
        var english = Parse(RegisteredCatalog().GetCatalog("en")!);
        Assert.Equal("plugins.metadata.opensubtitles", OpenSubtitlesSettingsText.Namespace);
        var fields = typeof(OpenSubtitlesSettingsText).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral)
            .Select(field => (string)field.GetRawConstantValue()!);

        Assert.NotEmpty(fields);
        foreach (var key in fields)
        {
            Assert.DoesNotContain(OpenSubtitlesSettingsText.Namespace, key);
            Assert.True(english.ContainsKey(key), $"Missing key: {key}");
        }
    }

    private static EmbeddedTranslationCatalog RegisteredCatalog()
    {
        var plugin = new OpenSubtitlesMetadataPlugin();
        var registry = new RecordingRegistry();
        plugin.InitializeTranslationRegistry(registry);
        return Assert.IsType<EmbeddedTranslationCatalog>(registry.Registered);
    }

    private sealed class RecordingRegistry : ITranslationRegistry
    {
        public EmbeddedTranslationCatalog? Registered { get; private set; }

        public void RegisterCatalog(EmbeddedTranslationCatalog catalog) => Registered = catalog;
    }

    private static Dictionary<string, string?> Parse(string yaml) =>
        new DeserializerBuilder().WithDuplicateKeyChecking().Build()
            .Deserialize<Dictionary<string, string?>>(yaml);
}
