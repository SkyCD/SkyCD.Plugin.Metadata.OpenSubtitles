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
    public const string Instructions = "window.options.instructions";
    public const string ApiConsumers = "window.options.api_consumers";
    public const string SaveFailed = "message.options.save_failed";

    public const string TestProvider = "window.options.test_provider";
    public const string TestUsage = "window.options.test_usage";
    public const string TestRunning = "window.options.test_running";
    public const string TestResultTitle = "window.options.test_result_title";
    public const string TestSucceeded = "window.options.test_succeeded";
    public const string TestMissingKey = "window.options.test_missing_key";
    public const string TestRejected = "window.options.test_rejected";
    public const string TestQuota = "window.options.test_quota";
    public const string TestNetwork = "window.options.test_network";
    public const string TestTimeout = "window.options.test_timeout";
    public const string TestFailed = "message.options.test_failed";
}
