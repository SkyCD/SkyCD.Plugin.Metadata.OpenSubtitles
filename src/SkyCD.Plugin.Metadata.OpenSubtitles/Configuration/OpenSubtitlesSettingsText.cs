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

    public const string ApiKey = "window.general.api_key";
    public const string Instructions = "window.general.instructions";
    public const string ApiConsumers = "window.general.api_consumers";
    public const string SaveFailed = "message.general.save_failed";

    public const string TestProvider = "window.general.test_provider";
    public const string TestUsage = "window.general.test_usage";
    public const string TestRunning = "window.general.test_running";
    public const string TestResultTitle = "window.general.test_result_title";
    public const string TestSucceeded = "window.general.test_succeeded";
    public const string TestMissingKey = "window.general.test_missing_key";
    public const string TestRejected = "window.general.test_rejected";
    public const string TestQuota = "window.general.test_quota";
    public const string TestNetwork = "window.general.test_network";
    public const string TestTimeout = "window.general.test_timeout";
    public const string TestFailed = "message.general.test_failed";
}
