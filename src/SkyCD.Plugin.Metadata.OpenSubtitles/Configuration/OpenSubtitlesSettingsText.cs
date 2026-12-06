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

    public const string ApiKey = "ui.ApiKey";
    public const string Instructions = "ui.Instructions";
    public const string ApiConsumers = "ui.ApiConsumers";
    public const string SaveFailed = "ui.SaveFailed";

    public const string TestProvider = "ui.TestProvider";
    public const string TestUsage = "ui.TestUsage";
    public const string TestRunning = "ui.TestRunning";
    public const string TestResultTitle = "ui.TestResultTitle";
    public const string TestSucceeded = "ui.TestSucceeded";
    public const string TestMissingKey = "ui.TestMissingKey";
    public const string TestRejected = "ui.TestRejected";
    public const string TestQuota = "ui.TestQuota";
    public const string TestNetwork = "ui.TestNetwork";
    public const string TestTimeout = "ui.TestTimeout";
    public const string TestFailed = "ui.TestFailed";
}
