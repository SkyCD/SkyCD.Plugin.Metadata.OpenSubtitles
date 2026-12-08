using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Metadata.OpenSubtitles.Configuration;
using SkyCD.Plugin.Metadata.OpenSubtitles.Sources;
using SkyCD.Plugin.Metadata.OpenSubtitles.Views;
using SkyCD.SDK.Capabilities.Configuration;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.SDK.Capabilities.Ui;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.Metadata.OpenSubtitles;

public sealed class OpenSubtitlesMetadataPlugin : IMetadataGatherer, IPluginConfigurationCapability,
    ILocalizationPluginCapability, ITranslationRegistryConsumer
{
    private const string Id = "opensubtitles";
    private readonly OpenSubtitlesSettings settings = new();
    private readonly Func<string?> readKey;
    private readonly Func<string?, string?, CancellationToken, Task<OpenSubtitlesVideoLookup.VideoMatch?>> lookup;
    private readonly IHostDialogService? dialogApi;
    private readonly ITranslationProvider? translations;

    public OpenSubtitlesMetadataPlugin(ITranslationProvider? translations = null, IHostDialogService? dialogApi = null)
    {
        this.translations = translations;
        this.dialogApi = dialogApi;
        readKey = settings.ReadKey;
        lookup = OpenSubtitlesVideoLookup.FindAsync;
    }

    internal OpenSubtitlesMetadataPlugin(Func<string?> readKey,
        Func<string?, string?, CancellationToken, Task<OpenSubtitlesVideoLookup.VideoMatch?>> lookup)
    {
        this.readKey = readKey;
        this.lookup = lookup;
    }

    public string SourceId => Id;
    public string DisplayName => "OpenSubtitles";
    public IReadOnlyList<string> KnownHosts => ["opensubtitles.com"];
    public IReadOnlyList<PluginConfigurationDescriptor> Configurations => [new(Id, DisplayName)];

    private static readonly EmbeddedTranslationCatalog Catalogs =
        new(typeof(OpenSubtitlesMetadataPlugin).Assembly, "SkyCD.Plugin.Metadata.OpenSubtitles.Translations.");

    /// <inheritdoc />
    public void InitializeTranslationRegistry(ITranslationRegistry registry) =>
        registry.RegisterCatalog(Catalogs);

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> GetTranslations() => Catalogs.GetTranslations();

    public Task<PluginConfigurationPage> CreatePageAsync(PluginConfigurationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        if (!string.Equals(request.ConfigurationId, Id, StringComparison.Ordinal))
        {
            throw new ArgumentException("Unknown OpenSubtitles configuration page.", nameof(request));
        }

        OpenSubtitlesSettingsView? view = null;
        return Task.FromResult(new PluginConfigurationPage(
            () => view = new OpenSubtitlesSettingsView(settings, dialogApi, translations: translations),
            token =>
            {
                token.ThrowIfCancellationRequested();
                view?.PrepareSettings();
                return Task.FromResult(new PluginConfigurationResult
                {
                    Success = true,
                    Settings = request.CurrentSettings
                });
            }));
    }

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target, IDictionary<string, string> properties,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        cancellationToken.ThrowIfCancellationRequested();
        if (target.Kind != MetadataTargetKind.FilePath || !Path.IsPathFullyQualified(target.Value) ||
            !properties.TryGetValue("ContentType", out var contentType) ||
            !contentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase))
        {
            return MetadataGatheringResult.Failure(Id, null, "A video source is required.");
        }

        var key = readKey();
        if (string.IsNullOrWhiteSpace(key))
        {
            return MetadataGatheringResult.Failure(Id, null, "OpenSubtitles API key is missing.");
        }

        long? expectedLength = properties.TryGetValue("Length", out var size) &&
                               long.TryParse(size, NumberStyles.None, CultureInfo.InvariantCulture, out var length)
            ? length : null;
        var hash = await OpenSubtitlesHash.ComputeFileAsync(target.Value, expectedLength, cancellationToken)
            .ConfigureAwait(false);
        if (hash is null)
        {
            return MetadataGatheringResult.Failure(Id, null, "The video source is unavailable or too small.");
        }

        var match = await lookup(hash, key, cancellationToken)
            .ConfigureAwait(false);
        if (match is null)
        {
            return MetadataGatheringResult.Failure(Id, null, "No unambiguous OpenSubtitles release match.");
        }

        var identity = new Dictionary<string, string>
        {
            ["ImdbId"] = match.ImdbId.ToString(CultureInfo.InvariantCulture),
            ["Title"] = match.Title
        };
        if (match.SeriesImdbId is { } seriesId)
        {
            identity["SeriesImdbId"] = seriesId.ToString(CultureInfo.InvariantCulture);
        }
        return MetadataGatheringResult.Success(Id, null, identity);
    }
}
