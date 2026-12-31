# SpotifyRepeatLock

<p>
  <a href="README.md">
    <img src="assets/flag-cn.svg" width="22" alt="China flag">
    简体中文
  </a>
  &nbsp;|&nbsp;
  <a href="README.en.md">
    <img src="assets/flag-us.svg" width="22" alt="United States flag">
    <b>English</b>
  </a>
</p>

A modern Windows desktop utility for locking Spotify's repeat-one and repeat-all states. It integrates the repeat-lock extension, Spicetify deployment, and trilingual configuration into one application with one-click install and uninstall.

> Repository: <https://github.com/CHTTSWIT/SpotifyRepeatLock>

## Preview

| Overview | Feature settings |
| :---: | :---: |
| ![Overview in English](assets/screenshot-en.png?v=7) | ![Feature settings in English](assets/screenshot-features-en.png?v=7) |
| **Profiles** | **About** |
| ![Profiles page in English](assets/screenshot-config-en.png?v=7) | ![About page in English](assets/screenshot-about-en.png?v=7) |

Online showcase: [SpotifyRepeatLock · Feature Showcase](https://chttswit.github.io/SpotifyRepeatLock/showcase.html?lang=en&v=9)

## Main Changes and New Features

### Appearance and Interface

- Theme supports Dark, Light, and Follow System.
- Accent color is configured independently with a color wheel, classic palette, HSV / RGB / HEX input, and saved colors.
- All interface elements use sharp right-angle borders and crisp edge lines.
- Added interface content scaling at 50% / 75% / 85% / 95% / 100%. Only interface content is scaled while the window size remains unchanged.
- Added animation settings: master switch, animation speed, page transition effect, and startup animation toggle.
- Upgraded the app icon with options to follow the accent color, classic Spotify green, or a custom color.
- Accent color, app icon, interface scaling, and animations use a master switch with a collapsible secondary menu.
- Refactored rendering and animations and optimized window resize, page transition, and hover performance.
- Redesigned the interface around a warm graphite scale with a single accent color: the primary button is now a light solid, the accent color marks only the selection bar, switches and status lamps; the sidebar is a compact navigation rail with an unboxed footer, and the overview is a status readout list with indicator lamps; removed gradient surfaces, ambient glows and button gloss, switched all interface elements to sharp right-angle borders, simplified motion to short transitions, and shortened the splash screen to about 2 seconds.
- Removed custom theme colors and the live preview section to simplify the interface and settings.
- Switched to a native opaque window and removed window shadow and glow effects, enabled single-file compression, and trimmed unused satellite resources for a smaller package and smoother rendering and animations.
- Added project GitHub links in the sidebar and About page.

### Repeat Locking and Menus

- Repeat-one lock and repeat-list lock are mutually exclusive: only one can be enabled at a time.
- While a lock is enabled, the selected repeat mode is kept no matter what happens, including rapid track switching, playlist changes, playback context changes or UI resets.
- Both the Spotify native context menu and the bottom playback bar repeat-button submenu can switch or turn off the lock.
- Added custom menu labels and built-in Spotify leading icons with live preview.
- Added multiple profiles with save, switch, delete, JSON import and export, and one-click reset of default labels and icons. The Profiles page also provides an Apply now button to write the selected profile straight to Spotify.

### Installation and Languages

- One-click install: deploys Spicetify, writes the extension script, registers and injects it into Spotify, and restarts the client.
- One-click uninstall: restores the Spotify client and removes the Spicetify runtime and repeat-lock extension.
- Automatically adapts to Spotify version updates by refreshing the backup and re-injecting the extension on reinstall.
- Supports all-drive detection of desktop Spotify and opens the official desktop installer download when Spotify is not found.
- Supports Simplified Chinese, Traditional Chinese, and English with synchronized UI and in-Spotify menu language.
- Added runtime status detection, live operation logs, and GitHub Release update checks.

### Editions and Privacy

- Provides Lite and Offline Full editions.
- No telemetry, no accounts, and no user data upload. Settings are stored locally at `%APPDATA%\SpotifyRepeatLock\settings.json`.

## Download and Edition Comparison

Download `v2.4.1` from [Releases](https://github.com/CHTTSWIT/SpotifyRepeatLock/releases):

| Edition | File | Spicetify source | Network needed during install |
| --- | --- | --- | --- |
| Lite | `SpotifyRepeatLock-v2.4.1-Lite.7z` | Downloads from the official Spicetify GitHub repository when missing locally | Not needed if Spicetify is already installed; otherwise needed to download Spicetify |
| Offline Full | `SpotifyRepeatLock-v2.4.1-Offline-Full.7z` | Embeds the official Spicetify 2.46.7 Windows x64 archive | Not needed at all |

Both editions are self-contained single-file applications for `win-x64` and do not require a separate .NET runtime. Archives use maximum 7-Zip LZMA2 compression. Extract and run `SpotifyRepeatLock.exe`.

## Usage

1. Extract the downloaded archive and run `SpotifyRepeatLock.exe`.
2. Choose the interface language on first launch: `SZH` Simplified Chinese, `TZH` Traditional Chinese, or `EN` English.
3. Check the status on Overview and click "One-click install":
   - Closes Spotify automatically.
   - Detects Spicetify and downloads or extracts the offline package when missing.
   - Creates or refreshes the original file backup on first install or after a Spotify update.
   - Writes the extension script for current settings and registers it with Spicetify.
   - Injects into Spotify and restarts the client.
4. Configure language, menus, leading icons, custom labels, themes, scaling, and animations in Features, then click "Apply now".
5. Save, switch, delete, import, or export multiple profiles on the Profiles page, then click "Apply now" to write changes to Spotify.
6. Click "One-click uninstall" to remove the extension and restore the Spotify client.

### Using It in Spotify

- Native context menu: right-click any track, playlist, album, or list and open the "Playback mode lock" submenu.
- Bottom playback bar menu: right-click the repeat button in the playback bar and open the "Playback mode lock" submenu.
- A check mark indicates whether the corresponding lock is enabled. Each change shows a native Spotify notification.

> Uninstall restores the client through Spicetify `restore` and removes `%LOCALAPPDATA%\spicetify` and `%APPDATA%\spicetify`. Other installed Spicetify customizations will also be removed.

## Requirements

- Windows 10 / 11 x64.
- Spotify for Windows desktop, installed and signed in once.
- Lite requires GitHub access when Spicetify is missing. Offline Full requires no network for install or uninstall.
- The original `install-spicetify.bat`, `install.bat`, `uninstall.bat`, and `uninstall-spicetify.bat` scripts remain compatible.

## Build from Source

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (Windows x64) and [7-Zip](https://www.7-zip.org/) (`7z` command). Run from the repository root:

```powershell
.\build-release.ps1 -DotNet dotnet
```

The script checks or downloads `build\spicetify-2.46.7-windows-x64.zip`, publishes self-contained single-file builds for Lite and Offline Full, and creates the release archives in `dist\`.

Offline Spicetify source: <https://github.com/spicetify/cli/releases/tag/v2.46.7>. SHA-256: `C5A723D31EAE529BA13F6922A7A027124238C7F3DA7EDD182A73EAB03C447E9E`.

## Privacy and Security

- The extension runs locally with no network requests, data collection, uploads, or access to account credentials.
- The application contains no telemetry or automatic update requests.
- Lite accesses `api.github.com` and `github.com` only when Spicetify is missing locally to download the official release. Offline Full requires no network for install or uninstall.
- Update checks access `api.github.com` only when triggered manually.
- When Spotify is not found, the official desktop installer link `https://download.scdn.co/SpotifySetup.exe` is opened.
- All settings are stored locally at `%APPDATA%\SpotifyRepeatLock\settings.json`.

## Third-party Components and Risk Notice

- **Spicetify**: a community open-source third-party Spotify customization tool and not an official Spotify product. Official repository: <https://github.com/spicetify/cli>. Official releases: <https://github.com/spicetify/cli/releases>. Modifying the Spotify client with third-party tools may violate Spotify's Terms of Service and may introduce account or client stability risks. Use at your own discretion and risk. Spicetify CLI 2.46.7 bundled with Offline Full is licensed under LGPL-2.1; see `third_party/Spicetify-LICENSE.txt`.
- **Spotify** is a trademark of Spotify AB. This project is not affiliated with Spotify AB.
- Verified on Windows 10, Spotify 1.3.14.3042, and Spicetify 2.46.7.

## License

MIT. See [LICENSE](LICENSE).