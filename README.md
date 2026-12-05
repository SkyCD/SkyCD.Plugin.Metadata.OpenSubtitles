# OpenSubtitles Video Lookup for SkyCD

Identifies cataloged videos by their OpenSubtitles release hash. The plugin computes the
OpenSubtitles hash from the source and looks it up on opensubtitles.com, then supplies the matching
IMDb identity (episode and series IDs, title) to the IMDb, AniDB, Anime News Network and Wikipedia
metadata plugins. Only the release hash leaves this computer, and only to opensubtitles.com.

An OpenSubtitles API key is required. Create one on the OpenSubtitles **API Consumers** page and paste
it into the plugin page in SkyCD Options.

## Install and use

In SkyCD 3, open **Options → Plugins → Browse**, search for **OpenSubtitles Video Lookup**, and install
the plugin. Restart SkyCD, open the plugin page, paste your API key, select **Test** to verify it, then
select **Save**. Run a description pass; the lookup feeds the downstream metadata plugins.

## Priority

The plugin runs at metadata priority `950`. The first-party MIME type detector runs at `1000`, and the
band `951`–`999` is reserved for additional MIME detection and correction plugins. SkyCD orders
providers by descending priority, so those detectors refine a file's MIME type before this plugin
runs, without any hard dependency between them. The plugin requires no other plugin to be present.

## Build and test

The plugin uses the host-supplied `SkyCD.UI` assembly, so a SkyCD checkout must be available at
`.host/SkyCD` or through the `SkyCDHostRoot` MSBuild property. Install the .NET 10 SDK and configure
the SkyCD GitHub Packages source with a credential that has `read:packages` access.

```sh
git clone https://github.com/SkyCD/SkyCD.git .host/SkyCD
dotnet restore src/SkyCD.Plugin.Metadata.OpenSubtitles/SkyCD.Plugin.Metadata.OpenSubtitles.csproj --locked-mode
dotnet test tests/SkyCD.Plugin.Metadata.OpenSubtitles.Tests/SkyCD.Plugin.Metadata.OpenSubtitles.Tests.csproj --configuration Release
dotnet pack src/SkyCD.Plugin.Metadata.OpenSubtitles/SkyCD.Plugin.Metadata.OpenSubtitles.csproj -c Release --no-restore
```

## Host integration tests

The **SkyCD host integration** workflow runs on pull requests and can also be started from the Actions
tab. To run locally, check out SkyCD beside this repository at the revision pinned in
`.github/workflows/host-integration.yml` and run:

```sh
pwsh -File ../SkyCD/tools/scripts/ci/test-standalone-plugin.ps1 -PluginProject src/SkyCD.Plugin.Metadata.OpenSubtitles/SkyCD.Plugin.Metadata.OpenSubtitles.csproj
```

## Releases

After a version bump merges, tag the commit with the package version prefixed by `v`. GitHub Actions
builds the package, publishes it to GitHub Packages, and attaches it to the GitHub Release. The Pages
workflow regenerates the marketplace manifest and the NuGet registration feed from published releases.

[Marketplace manifest](https://skycd.github.io/SkyCD.Plugin.Metadata.OpenSubtitles/plugins.json) · [NuGet service index](https://skycd.github.io/SkyCD.Plugin.Metadata.OpenSubtitles/index.json)

## License

[BSD Zero Clause (0BSD)](LICENSE).
