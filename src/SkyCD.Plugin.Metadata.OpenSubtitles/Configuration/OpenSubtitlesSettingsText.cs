using SkyCD.SDK.Localization;
using SkyCD.UI.Localization;

namespace SkyCD.Plugin.Metadata.OpenSubtitles.Configuration;

internal static class OpenSubtitlesSettingsText
{
    /// <summary>Translation namespace for this plugin, derived like the host registry derives it.</summary>
    internal static readonly string Namespace = TranslationNamespace.FromAssemblyName(
        typeof(OpenSubtitlesSettingsText).Assembly.GetName().Name, PluginId);

    /// <summary>Short-key lookups in <see cref="Namespace"/>.</summary>
    internal static readonly ILocalizationScope Text = LocalizationService.Current.ForNamespace(Namespace);

    // Plugin id from AssemblyInfo.cs; used only when the assembly falls outside the SkyCD.Plugin.* convention.
    private const string PluginId = "skycd.metadata-opensubtitles";

    public const string ApiKey = "window.options.api_key";
    public const string Instructions = "window.options.setup.instructions";
    public const string ApiConsumers = "window.options.setup.link";
    public const string SaveFailed = "message.options.save_failed";

    public const string TestProvider = "window.options.test.button";
    public const string TestUsage = "window.options.test.hint";
    public const string TestRunning = "window.options.test.action";
    public const string TestResultTitle = "dialog.test.title";
    public const string TestSucceeded = "message.test.succeeded";
    public const string TestMissingKey = "message.test.missing_key";
    public const string TestRejected = "message.test.rejected";
    public const string TestQuota = "message.test.quota";
    public const string TestNetwork = "message.test.network";
    public const string TestTimeout = "message.test.timeout";
    public const string TestFailed = "message.test.failed";
}
