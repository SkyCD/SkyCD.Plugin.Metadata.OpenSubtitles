namespace SkyCD.Plugin.Metadata.OpenSubtitles.Exceptions;

public sealed class OpenSubtitlesLocalizationException(string detail)
    : System.InvalidOperationException($"OpenSubtitles localization error: {detail}.");
