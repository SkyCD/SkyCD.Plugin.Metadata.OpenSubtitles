using System;

namespace SkyCD.Plugin.Metadata.OpenSubtitles.Exceptions;

public sealed class MissingOpenSubtitlesApiKeyException() : Exception("OpenSubtitles API key is missing.");
