using SkyCD.SDK.Services;
using SkyCD.Plugin.Metadata.OpenSubtitles.Exceptions;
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

        Assert.Contains("1. Open the link below", english["window.options.setup.instructions"]);
        Assert.Contains("3. Paste the key into", english["window.options.setup.instructions"]);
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

    internal static EmbeddedTranslationCatalog RegisteredCatalog()
    {
        var registry = new RecordingRegistry();
        _ = new OpenSubtitlesMetadataPlugin(translations: registry);
        return Assert.IsType<EmbeddedTranslationCatalog>(registry.Registered);
    }

    [Theory]
    [InlineData("en")]
    [InlineData("lt")]
    public void RegistersMetadataErrorTranslations(string culture)
    {
        Assert.Single(typeof(OpenSubtitlesMetadataPlugin).GetConstructors());
        var yaml = Assert.IsType<string>(RegisteredCatalog().GetCatalog(culture));
        var entries = Parse(yaml);
        Assert.True(entries.ContainsKey(ExceptionTranslationKey.FromType(typeof(MissingOpenSubtitlesApiKeyException))));
        Assert.True(entries.ContainsKey(ExceptionTranslationKey.FromType(typeof(UnavailableOpenSubtitlesVideoException))));
    }

    private sealed class RecordingRegistry : ITranslationService
    {
        public EmbeddedTranslationCatalog? Registered { get; private set; }

        public void RegisterCatalog(EmbeddedTranslationCatalog catalog) => Registered = catalog;

        public System.Collections.Generic.IReadOnlyList<SkyCD.SDK.Capabilities.AutoTranslation.ConfiguredAutomaticTranslator>
            ConfiguredAutomaticTranslators => [];

        public System.Threading.Tasks.Task<string> DoAutomaticTranslatationAsync(string serviceId, string text,
            string? langFrom, string langTo, System.Threading.CancellationToken cancellationToken = default)
            => throw new System.NotSupportedException();
    }

    private static Dictionary<string, string?> Parse(string yaml)
    {
        var parsed = new DeserializerBuilder().WithDuplicateKeyChecking().Build()
            .Deserialize<Dictionary<string, object?>>(yaml);
        var flat = new Dictionary<string, string?>(StringComparer.Ordinal);
        Flatten(parsed, null, flat);
        return flat;
    }

    private static void Flatten(IDictionary<string, object?> node, string? prefix, Dictionary<string, string?> flat)
    {
        foreach (var pair in node)
        {
            var key = prefix is null ? pair.Key : prefix + "." + pair.Key;
            if (pair.Value is IDictionary<object, object> children)
            {
                var nested = new Dictionary<string, object?>(StringComparer.Ordinal);
                foreach (var child in children)
                {
                    nested.Add((string)child.Key, child.Value);
                }

                Flatten(nested, key, flat);
            }
            else
            {
                flat[key] = pair.Value?.ToString();
            }
        }
    }
}
