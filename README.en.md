# SpotifyRepeatLock

<p>
  <a href="README.md">
    简体中文
  </a>
  &nbsp;|&nbsp;
  <a href="README.en.md">
    <b>English</b>
  </a>
</p>

A modern Windows desktop utility for locking Spotify's repeat-one and repeat-all states. It integrates the repeat-lock extension, Spicetify deployment, and trilingual configuration, and supports one-click install and one-click uninstall.

## Preview

| Overview | Feature settings |
| :---: | :---: |
| ![Overview in English](assets/screenshot-en.png?v=7) | ![Feature settings in English](assets/screenshot-features-en.png?v=7) |
| **Profiles** | **About** |
| ![Profiles page in English](assets/screenshot-config-en.png?v=7) | ![About page in English](assets/screenshot-about-en.png?v=7) |

Interactive demo: [SpotifyRepeatLock · Interactive Demo](https://chttswit.github.io/SpotifyRepeatLock/showcase.html?lang=en&v=10)

## Main Changes and New Features

### Appearance and Interface

- Theme supports Dark, Light, and Follow System.
- Accent color is configured independently, with a color wheel, classic palette, HSV / RGB / HEX input, and saved common colors.
- All interface elements use sharp right-angle borders and crisp edge lines.
- Interface content scaling: 50% / 75% / 85% / 95% / 100%; only interface content is scaled while the window size stays unchanged.
- Animation settings: master switch, animation speed, page transition effect, and startup animation toggle.
- App icon: supports following the accent color, classic Spotify green, or a custom color.

### Repeat Locking and Menus

- Repeat-one lock and repeat-list lock are mutually exclusive: only one can be enabled at a time.
- While a lock is enabled, the selected repeat mode is kept no matter what happens, including track changes, rapid track switching, playlist changes, playback context changes or UI resets.
- Both the Spotify native context menu and the bottom playback bar repeat-button submenu can switch or turn off the lock.
- Supports custom labels for both menu types and built-in Spotify leading icons, with live preview.
- Multiple profiles: save, switch, delete, import and export JSON profiles, and one-click reset of default labels and icons. The Profiles page provides an Apply now button to write the selected profile straight to Spotify.

### Installation and Languages

- One-click install: automatically deploys Spicetify, writes the extension script, registers the extension, injects it into Spotify, and restarts the client.
- One-click uninstall: restores the Spotify client and removes the Spicetify environment and the repeat-lock extension.
- Automatically adapts to Spotify version updates by refreshing the backup and re-injecting the extension on reinstall.
- Supports all-drive detection of desktop Spotify, and opens the official desktop installer download link when not found.
- Supports Simplified Chinese, Traditional Chinese, and English, with synchronized UI and in-Spotify menu language.

### Editions and Privacy

- Provides Lite and Offline Full editions.
- No telemetry, no accounts, no user data upload. Settings are stored only locally at `%APPDATA%\SpotifyRepeatLock\settings.json`; on startup the app creates `SpotifyRepeatLock.exe.config` in the same directory.

## Download and Edition Comparison

| Edition | File | Spicetify source | Network needed during install |
| --- | --- | --- | --- |
| Lite | `SpotifyRepeatLock-v2.4.3-Lite.7z` | Downloads from the official Spicetify GitHub repository when missing locally | Not needed if Spicetify is already installed; otherwise needed to download Spicetify |
| Offline Full | `SpotifyRepeatLock-v2.4.3-Offline-Full.7z` | Embeds the official Spicetify 2.47.0 Windows x64 archive | Not needed at all |

Both editions are single-file applications (`win-x64`) built on .NET Framework 4.8, which is preinstalled on Windows 10 1903+ and Windows 11, so no separate runtime installation is required.

## Usage

1. Extract the downloaded archive and run `SpotifyRepeatLock.exe`.
2. Choose the interface language on first launch: `SZH` Simplified Chinese, `TZH` Traditional Chinese, or `EN` English.
3. Check the running status on Overview and click "One-click install":
   - Closes Spotify automatically.
   - Detects Spicetify; if missing, downloads and installs it by edition or extracts the embedded offline archive.
   - Creates or refreshes the original file backup on first install or after a Spotify version update.
   - Writes the extension script for the current settings and registers it with Spicetify.
   - Injects into Spotify and restarts the client.
4. Adjust language, menus, leading icons, custom labels, theme, scaling, and animations in Features, then click "Apply now".
5. Save, switch, delete, import, or export multiple profiles on the Profiles page; after changing settings, click "Apply now" directly to write them to Spotify.
6. To remove everything, click "One-click uninstall" to restore the Spotify client and remove Spicetify and this extension.

### Using It in Spotify

- Native context menu: right-click any track, playlist, album, or list and open the "Playback mode lock" submenu.
- Bottom playback bar menu: right-click the repeat button in the playback bar and open the "Playback mode lock" submenu.
- A check mark indicates whether the corresponding lock is enabled; each change shows a native Spotify notification.

> Uninstall restores the client through Spicetify `restore` and removes `%LOCALAPPDATA%\spicetify` and `%APPDATA%\spicetify`. Other installed Spicetify customizations will also be removed.

## Requirements

- Windows 10 (1903+) / 11 x64 with the built-in .NET Framework 4.8.
- Spotify for Windows desktop, installed and signed in once.
- Lite requires GitHub access when Spicetify is missing. Offline Full requires no network for install or uninstall.
- The original `install-spicetify.bat`, `install.bat`, `uninstall.bat`, and `uninstall-spicetify.bat` scripts remain compatible.

## Build from Source

Requires the [.NET SDK](https://dotnet.microsoft.com/download) (Windows x64; verified with .NET 8 SDK) and [7-Zip](https://www.7-zip.org/) (`7z` command). Run from the repository root:

```powershell
.\build-release.ps1 -DotNet dotnet
```

The script checks or downloads `build\spicetify-2.47.0-windows-x64.zip`, publishes .NET Framework 4.8 single-file builds for Lite and Offline Full, and creates the release archives in `dist\`.

Offline Spicetify source: <https://github.com/spicetify/cli/releases/tag/v2.47.0>. SHA-256: `061FE0FE3A40EC60D75B2236BC410D7129460A8FEE41247826609CF9B97C8830`.

## Privacy and Security

- The extension runs locally with no network requests, data collection, uploads, or access to account credentials.
- The application contains no telemetry or automatic update requests.
- Lite accesses `api.github.com` and `github.com` only when Spicetify is missing locally to download the official release. Offline Full requires no network for install or uninstall.
- Update checks access `api.github.com` only when triggered manually.
- When Spotify is not found, the official desktop installer link `https://download.scdn.co/SpotifySetup.exe` is opened.
- All settings are stored locally at `%APPDATA%\SpotifyRepeatLock\settings.json`.

## Third-party Components and Risk Notice

- **Spicetify**: a community open-source third-party Spotify customization tool and not an official Spotify product. Official repository: <https://github.com/spicetify/cli>. Official releases: <https://github.com/spicetify/cli/releases>. Modifying the Spotify client with third-party tools may violate Spotify's Terms of Service and may introduce account or client stability risks. Use at your own discretion and risk. Spicetify CLI 2.47.0 bundled with Offline Full is licensed under LGPL-2.1; see `third_party/Spicetify-LICENSE.txt`.
- **Spotify** is a trademark of Spotify AB. This project is not affiliated with Spotify AB.
- Target environment: Windows 10, Spotify 1.3.14.3042, and Spicetify 2.47.0.

## License

MIT. See [LICENSE](LICENSE).
