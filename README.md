[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Metadata.OpenSubtitles?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Metadata.OpenSubtitles?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.OpenSubtitles/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Metadata.OpenSubtitles/plugin-tests.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.OpenSubtitles/actions/workflows/plugin-tests.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Metadata.OpenSubtitles/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.OpenSubtitles/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# OpenSubtitles Video Lookup

A video file usually carries nothing but a name like `show.s01e03.1080p.x264.mkv`, and names are
guesswork. This plugin reads a short fingerprint from the first and last 64 KB of the video, which is
the same "release hash" the OpenSubtitles subtitle community uses to recognize one exact cut of a movie
or episode, then asks [OpenSubtitles](https://www.opensubtitles.com), a community-run subtitle site,
which film or episode that fingerprint belongs to. A match gives the catalog entry the IMDb number,
which is how the film database [IMDb](https://www.imdb.com) identifies that exact movie, episode or
series, along with the official title, so the other metadata plugins can bring in genre, year, cast,
artwork and a written description. Only the fingerprint and your API key leave your computer, and only
inside a request to opensubtitles.com; no video data is uploaded.

![The plugin page in SkyCD Options: the API key field with its Test button, the setup instructions and the link to request a key](.github/images/SkyCD.Plugin.Metadata.OpenSubtitles-options.png)

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "OpenSubtitles Video Lookup" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download `SkyCD.Plugin.Metadata.OpenSubtitles.0.1.7.nupkg` (or the latest version) from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.Metadata.OpenSubtitles/releases).
2. A `.nupkg` is a ZIP archive: extract it and copy the plugin files (the `lib/net10.0` contents) into
   a new folder under your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

Published releases also feed the marketplace through the
[manifest](https://skycd.github.io/SkyCD.Plugin.Metadata.OpenSubtitles/plugins.json) and the
[NuGet service index](https://skycd.github.io/SkyCD.Plugin.Metadata.OpenSubtitles/index.json).

## Usage

1. Request a key: OpenSubtitles hands out API keys (a password that lets an app call its service) on
   its **API Consumers** page. Sign in or create a free account there, register SkyCD as an app, and
   copy the key. The plugin's Options page has a link that takes you straight there.
2. Open SkyCD Options and choose **OpenSubtitles** in the list on the left, paste the key into
   **OpenSubtitles API key**, choose **Test** to confirm the site accepts it, then choose **Save**.
3. Scan a folder of video files, or add videos to a catalog you already keep. SkyCD collects details
   for every file while it scans, and this plugin is asked in that pass. Files that SkyCD does not
   recognize as video are ignored.
4. For each video, the plugin computes the fingerprint on your machine and asks opensubtitles.com for
   a match. A recognized episode comes back with its `ImdbId` and `SeriesImdbId` values plus the
   series `Title`; a recognized movie comes back with its `ImdbId` and `Title`.
5. Those are ordinary catalog properties, so you can show them as columns and search on them, and the
   IMDb, AniDB, Anime News Network and Wikipedia metadata plugins read them to fetch the rest of the
   details for the same file.
6. Files OpenSubtitles does not recognize are left exactly as they were.

### When nothing happens

- **No key saved:** SkyCD reports "Add an OpenSubtitles API key before searching for subtitles." for
  the video. Add the key as in step 2.
- **File too small or unreadable:** videos under 128 KB, and files whose source has moved or become
  unreadable, are reported as "The video source is unavailable or too small for an OpenSubtitles
  search." Nothing is sent for them.
- **Offline or unreachable:** the lookup finds nothing and the entry stays as it was. Nothing is
  queued or cached locally, so scan again once the connection is back.

## Configuration

The plugin adds one page, **OpenSubtitles**, to the SkyCD Options window, shown above.

- **OpenSubtitles API key**: a masked field holding the key from step 1. SkyCD keeps it in its own
  application-data folder (`SkyCD/opensubtitles.key`), never inside your catalog files, so moving or
  sharing a catalog does not carry the key along. Clearing the field and saving removes it.
- **Test**: sends one short search request to OpenSubtitles and tells you the outcome in a dialog:
  accepted, rejected (check the key and your account), a usage or rate limit reached, no network
  connection, a timeout, or a failed request. The hint under the field reminds you that the test can
  use part of your quota.
- **Get an OpenSubtitles API key**: opens the OpenSubtitles API Consumers page, which also carries the
  three setup steps.

The plugin runs after SkyCD's file-type detection, so it is only asked about files already recognized
as video, and it needs no other plugin to be installed.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Metadata.OpenSubtitles/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK; check out [SkyCD](https://github.com/SkyCD/SkyCD) at `main`
  under `.host/SkyCD` (or point the MSBuild property `SkyCDHostRoot` at that checkout); restore
  requires access to the SkyCD GitHub Packages feed.
- Build and test (this repository has no solution file):
  `dotnet build src/SkyCD.Plugin.Metadata.OpenSubtitles -c Release` and
  `dotnet test tests/SkyCD.Plugin.Metadata.OpenSubtitles.Tests -c Release --no-build`.
- Releases: after a version bump merges, tag the commit with the package version prefixed by `v`.
  GitHub Actions builds the package, publishes it to GitHub Packages, attaches it to the GitHub
  Release, and regenerates the marketplace manifest and the NuGet registration feed from the published
  releases.

## License

[BSD Zero Clause (0BSD)](LICENSE).