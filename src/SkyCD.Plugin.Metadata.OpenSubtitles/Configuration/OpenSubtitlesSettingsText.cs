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

    public const string ApiKey = "window.general.apiKey";
    public const string Instructions = "window.general.instructions";
    public const string ApiConsumers = "window.general.apiConsumers";
    public const string SaveFailed = "message.general.saveFailed";

    public const string TestProvider = "window.general.testProvider";
    public const string TestUsage = "window.general.testUsage";
    public const string TestRunning = "window.general.testRunning";
    public const string TestResultTitle = "window.general.testResultTitle";
    public const string TestSucceeded = "window.general.testSucceeded";
    public const string TestMissingKey = "window.general.testMissingKey";
    public const string TestRejected = "window.general.testRejected";
    public const string TestQuota = "window.general.testQuota";
    public const string TestNetwork = "window.general.testNetwork";
    public const string TestTimeout = "window.general.testTimeout";
    public const string TestFailed = "message.general.testFailed";
}
