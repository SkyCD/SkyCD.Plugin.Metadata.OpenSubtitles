using System;

namespace SkyCD.Plugin.Metadata.OpenSubtitles.Exceptions;

public sealed class UnavailableOpenSubtitlesVideoException() : Exception("The video source is unavailable or too small.");
