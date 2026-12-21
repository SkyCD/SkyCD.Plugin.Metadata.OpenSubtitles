using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Metadata.OpenSubtitles.Views;
using SkyCD.SDK.UI.Configuration;
using SkyCD.SDK.Localization;
using SkyCD.SDK.UI;
using SkyCD.UI.Dialogs;

namespace SkyCD.Plugin.Metadata.OpenSubtitles.Configuration;

internal sealed class OpenSubtitlesOptionsPage(OpenSubtitlesSettings settings, ITranslationService? translations,
    IUserInterfaceService? userInterface, Func<Func<string, string, QuestionButtons, Task>?> getDialog) : IPluginConfigurationPage
{
    public string Title => "OpenSubtitles";
    public Task OpenAsync(CancellationToken cancellationToken = default) =>
        userInterface?.AvailableConfigurationPages.TryGetValue("plugin:skycd.metadata-opensubtitles/opensubtitles", out var page) == true
            ? page.OpenAsync(cancellationToken) : Task.CompletedTask;

    public Task<IPluginConfigurationPageInstance> CreatePageAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IPluginConfigurationPageInstance>(new Instance(settings, translations, getDialog()));
    }

    private sealed class Instance(OpenSubtitlesSettings settings, ITranslationService? translations,
        Func<string, string, QuestionButtons, Task>? showDialog) : IPluginConfigurationPageInstance
    {
        private string saved = settings.ReadKey() ?? string.Empty;
        private OpenSubtitlesSettingsView? view;
        public object Content => view ??= new OpenSubtitlesSettingsView(settings, translations: translations) { ShowResultDialogAsync = showDialog };
        public bool IsChanged => view is not null && saved != view.CurrentKey;
        public Task<bool> ValidateAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(true);
        }

        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (view is null || !IsChanged) return Task.CompletedTask;
            try
            {
                settings.WriteKey(view.CurrentKey);
                saved = view.CurrentKey;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                view.ShowSaveError();
                throw;
            }
            return Task.CompletedTask;
        }
    }
}
