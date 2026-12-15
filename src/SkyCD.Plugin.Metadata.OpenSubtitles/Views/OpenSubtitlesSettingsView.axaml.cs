using SkyCD.SDK.Services;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Threading;
using SkyCD.Plugin.Metadata.OpenSubtitles.Configuration;
using SkyCD.SDK.Capabilities.Ui;
using SkyCD.SDK.Localization;
using SkyCD.UI.Configuration;
using SkyCD.UI.Localization;
using SkyCD.UI.Dialogs;

namespace SkyCD.Plugin.Metadata.OpenSubtitles.Views;

internal sealed partial class OpenSubtitlesSettingsView : StackPanel, IDeferredPluginSettings
{
    private readonly OpenSubtitlesSettings settings;
    private readonly ITranslationService? text;

    private string GetText(string key) => text?.Get(key) ?? OpenSubtitlesSettingsText.Text.Get(key);

    internal Func<string, string, QuestionButtons, Task>? ShowResultDialogAsync { get; init; }
    private readonly Func<string?, CancellationToken, Task<string>> testKey;
    private readonly Arc spinner;
    private readonly RotateTransform spinnerAngle;
    private readonly DispatcherTimer spinnerTimer;
    private IDisposable? testContentBinding;
    private IDisposable? testNameBinding;
    private IDisposable? statusBinding;
    private CancellationTokenSource? activeTest;
    private string? preparedKey;
    private bool pageClosed;

    public OpenSubtitlesSettingsView(OpenSubtitlesSettings settings,
        Func<string?, CancellationToken, Task<string>>? testKey = null, ITranslationService? translations = null)
    {
        this.settings = settings;
        text = translations;
        this.testKey = testKey ?? OpenSubtitlesKeyTest.RunAsync;
        InitializeComponent();
        ApiKey.Text = settings.ReadKey();
        BindTestContent(OpenSubtitlesSettingsText.TestProvider);
        BindTestName(OpenSubtitlesSettingsText.TestProvider);
        spinner = (Arc)Resources["TestSpinner"]!;
        spinnerAngle = (RotateTransform)spinner.RenderTransform!;
        spinnerTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(40) };
        spinnerTimer.Tick += (_, _) => spinnerAngle.Angle = (spinnerAngle.Angle + 30) % 360;

        DetachedFromVisualTree += (_, _) =>
        {
            pageClosed = true;
            spinnerTimer.Stop();
            activeTest?.Cancel();
        };
    }

    internal void PrepareSettings() => preparedKey = ApiKey.Text?.Trim() ?? string.Empty;

    public string? CommitPreparedSettings()
    {
        if (preparedKey is null) return null;

        try
        {
            settings.WriteKey(preparedKey);
            preparedKey = null;
            return null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return GetText(OpenSubtitlesSettingsText.SaveFailed);
        }
    }

    private async void TestClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (activeTest is not null) return;

        using var lifetime = new CancellationTokenSource();
        activeTest = lifetime;
        SetTesting(true);
        ShowStatus(null);
        string? resultKey = null;
        try
        {
            resultKey = await testKey(ApiKey.Text?.Trim(), lifetime.Token);
        }
        catch (OperationCanceledException) when (lifetime.IsCancellationRequested)
        {
        }
        finally
        {
            activeTest = null;
            SetTesting(false);
        }

        if (resultKey is not null && !lifetime.IsCancellationRequested && !pageClosed)
            await ShowResultAsync(resultKey);
    }

    private void BindTestContent(string key)
    {
        testContentBinding?.Dispose();
        testContentBinding = OpenSubtitlesTestButton.Bind(ContentControl.ContentProperty, TranslateExtension.CreateBinding(OpenSubtitlesSettingsText.Namespace, key));
    }

    private void BindTestName(string key)
    {
        testNameBinding?.Dispose();
        testNameBinding = OpenSubtitlesTestButton.Bind(AutomationProperties.NameProperty, TranslateExtension.CreateBinding(OpenSubtitlesSettingsText.Namespace, key));
    }

    private void ShowStatus(string? textKey)
    {
        statusBinding?.Dispose();
        Status.IsVisible = textKey is not null;
        statusBinding = textKey is null ? null :
            Status.Bind(TextBlock.TextProperty, TranslateExtension.CreateBinding(OpenSubtitlesSettingsText.Namespace, textKey));
    }

    private void SetTesting(bool testing)
    {
        OpenSubtitlesTestButton.IsEnabled = ApiKey.IsEnabled = !testing;
        spinnerTimer.Stop();
        if (testing)
        {
            testContentBinding?.Dispose();
            testContentBinding = null;
            OpenSubtitlesTestButton.Content = spinner;
            BindTestName(OpenSubtitlesSettingsText.TestRunning);
            spinnerTimer.Start();
            return;
        }

        OpenSubtitlesTestButton.Content = null;
        BindTestContent(OpenSubtitlesSettingsText.TestProvider);
        BindTestName(OpenSubtitlesSettingsText.TestProvider);
    }

    private async Task ShowResultAsync(string resultKey)
    {
        ShowStatus(null);
        if (ShowResultDialogAsync is null && TopLevel.GetTopLevel(this) is not Window { IsVisible: true })
        {
            ShowStatus(resultKey);
            return;
        }

        try
        {
            var title = GetText(OpenSubtitlesSettingsText.TestResultTitle);
            var message = GetText(resultKey);
            if (ShowResultDialogAsync is { } showResult)
            {
                await showResult(title, message, QuestionButtons.Ok);
            }
            else
            {
                await QuestionDialog.AskAsync(title, message, QuestionButtons.Ok, icon: QuestionIcon.Information);
            }
        }
        catch (Exception)
        {
            // A host that cannot show the dialog still gets the inline message.
            ShowStatus(resultKey);
        }
    }
}
