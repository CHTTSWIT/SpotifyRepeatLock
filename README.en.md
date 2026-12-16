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

A modern Windows desktop app that keeps Spotify's repeat-one and repeat-all modes exactly how you chose them after switching tracks or playlists. It bundles the repeat-lock extension, Spicetify deployment, and trilingual configuration into one place with one-click install and uninstall.

> Repository: <https://github.com/CHTTSWIT/SpotifyRepeatLock>  
> Downloads and changelog: <https://github.com/CHTTSWIT/SpotifyRepeatLock/releases>

## Preview

![Overview in English](assets/screenshot-en.png)

![Feature settings in Simplified Chinese](assets/screenshot-features-zh.png)

## Features

- **Modern desktop app**: dark WPF interface with rounded cards, sidebar navigation, status cards, and a live operation log; project GitHub links are available in both the sidebar and the About page
- **Three languages**: choose `SZH` Simplified Chinese, `TZH` Traditional Chinese, or `EN` English on first launch; switch anytime from Features and both the app UI and in-Spotify menus update together
- **Repeat mode lock**:
  - Repeat-one lock (enabled by default): restores repeat-one after track changes or UI resets
  - Repeat-all lock (optional): keeps playlist repeat after changing playlists or playback context
- **Spotify native context menu**: right-click any track, playlist, album, or list and open the "Repeat mode lock" submenu; the two locks can be toggled independently; can be enabled or disabled separately from Features
- **Bottom playback bar submenu**: right-click the repeat button in the playback bar; items have no leading icons and no "Lock" wording, while keeping the expand arrow and check mark to match Spotify's native menu style; can be enabled or disabled separately from Features
- **One-click install**: automatically deploys Spicetify, writes the extension, registers and injects it into Spotify, and restarts Spotify
- **One-click uninstall**: restores the Spotify client, removes Spicetify and the extension, and restarts Spotify
- **All-drive Spotify search**: when Spotify is not in the default location, scans every drive for a desktop `Spotify.exe` and uses it; if still not found, opens Spotify's official desktop `.exe` installer download (`https://download.scdn.co/SpotifySetup.exe`) instead of the Microsoft Store
- **Status and logs**: detects Spotify, Spicetify, extension status, and current settings, and streams step-by-step logs during install and uninstall
- **Check for updates**: click Check for updates on the About page to query the latest GitHub Release; if a newer version exists, the latest release page opens automatically, otherwise the current version is reported as up to date
- **Two release editions**:
  - **Lite**: single executable; when Spicetify is missing locally, follows the original script logic to download the latest official release from Spicetify's GitHub repository
  - **Offline Full**: embeds the complete official Spicetify 2.46.7 Windows x64 package, so install, uninstall, backup, and restore require no network at all
- **Privacy friendly**: no telemetry, no accounts, no data upload; settings are stored locally at `%APPDATA%\SpotifyRepeatLock\settings.json`

## Download and Edition Comparison

Get `v2.1.0` from [Releases](https://github.com/CHTTSWIT/SpotifyRepeatLock/releases):

| Edition | File | Spicetify source | Network needed during install |
| --- | --- | --- | --- |
| Lite | `SpotifyRepeatLock-v2.1.0-Lite.zip` | Downloads from the official Spicetify GitHub repository only when missing locally | Not needed if Spicetify is already installed; otherwise needed to download Spicetify |
| Offline Full | `SpotifyRepeatLock-v2.1.0-Offline-Full.zip` | Embeds the official Spicetify 2.46.7 Windows x64 archive | **Not needed at all** |

Both editions are self-contained single-file apps (win-x64) and do not require a separate .NET runtime. Extract the archive and run `SpotifyRepeatLock.exe`.

## Usage

1. Extract the downloaded archive and run `SpotifyRepeatLock.exe`
2. On first launch, choose the interface language: `SZH` Simplified Chinese, `TZH` Traditional Chinese, or `EN` English
3. Check the status on Overview and click **One-click install**:
   - Closes Spotify automatically
   - Detects Spicetify; if missing, downloads it (Lite) or extracts the embedded offline package (Offline Full)
   - Creates a backup of the original Spotify files on first install
   - Writes the extension script configured with your current settings and registers it with Spicetify
   - Applies the injection and restarts Spotify
4. To change the language, the bottom bar submenu, or the Spotify native context menu, update them in Features and click **Apply now** (or **Apply settings** on Overview)
5. To remove everything, click **One-click uninstall**: restores the Spotify client, removes the Spicetify runtime and configuration plus this extension, and restarts Spotify
6. On the About page, click **Check for updates** to query the latest GitHub Release; when a newer version is available, the latest release page opens automatically

### Using It in Spotify

- **Native context menu**: right-click any track, playlist, album, or list → "Repeat mode lock" → enable or disable repeat-one or repeat lock (the native context menu can be enabled or disabled in Features)
- **Bottom playback bar menu**: right-click the repeat button in the playback bar → "Repeat mode" → choose Repeat one or Repeat; left-clicking the repeat button still cycles Spotify's native repeat modes
- A check mark indicates whether the corresponding lock is enabled; every change shows a native Spotify notification

> Uninstall uses Spicetify `restore` to restore the Spotify client, then removes `%LOCALAPPDATA%\spicetify` and `%APPDATA%\spicetify`. If you had other Spicetify customizations installed, they will be removed as well, matching the behavior of the original `uninstall-spicetify.bat`.

## Requirements

- Windows 10 / 11 x64
- Spotify for Windows desktop (installed and signed in once)
- Lite needs GitHub access when Spicetify is missing; Offline Full needs no network for install or uninstall
- The four original batch scripts (`install-spicetify.bat`, `install.bat`, `uninstall.bat`, `uninstall-spicetify.bat`) remain available for compatibility

## FAQ

**Spotify was not detected**

The app automatically scans every drive for Spotify for Windows. If it is still not found, the official Spotify desktop `.exe` installer download opens (not the Microsoft Store version). Install it, sign in once, and click **Refresh status**.

**Install failed. What should I do?**

The operation log on Overview shows each step and any error. Common causes are Spotify not fully exited, a non-writable directory, or no network when Lite tries to download Spicetify. Offline Full never downloads anything, so try it first when offline.

**The extension stopped working after a Spotify update**

Spotify updates may overwrite injected files. Reopen the app and click **Apply settings** (or **One-click install**) on Overview to re-inject.

**There is no submenu when right-clicking the repeat button in the playback bar**

Make sure the bottom playback bar submenu is enabled in Features, click **Apply now**, and reopen Spotify.

**There is no submenu in the Spotify native right-click menu**

Make sure **Spotify native context menu** is enabled in Features, click **Apply now**, and reopen Spotify.

**What if checking for updates fails?**

Check for updates needs access to the GitHub API. Check your connection or proxy settings and retry; Offline Full installation and uninstallation still do not require any network.

**Spotify menus still use the old language after switching**

Switching language saves the setting and updates the app UI. Click **Apply now** (or **Apply settings**) to write it into Spotify.

**Does Offline Full really work without a network connection?**

Offline Full embeds the official Spicetify 2.46.7 archive inside the executable. Its install and uninstall paths only touch local files, processes, and backups, with no GitHub API calls or download logic. GitHub links in the app only open a browser when you click them.

**Why does antivirus flag a single-file executable?**

The app is a self-contained .NET 8 single-file executable that extracts a few native components to the system temp directory at runtime, which is normal for .NET single-file packaging. The project is fully open source, so you can audit the code and build script yourself.

## Build from Source

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (Windows x64). From the repository root:

```powershell
.\build-release.ps1 -DotNet dotnet
```

The script will:

1. Check the local cache `build\spicetify-2.46.7-windows-x64.zip`; if missing, download it from the official Spicetify GitHub release and verify its SHA-256
2. Publish self-contained single-file builds with `BundleSpicetify=false` (Lite) and `BundleSpicetify=true` (Offline Full)
3. Produce `dist\SpotifyRepeatLock-v2.1.0-Lite.zip` and `dist\SpotifyRepeatLock-v2.1.0-Offline-Full.zip`

The offline Spicetify package comes from the official repository release page: <https://github.com/spicetify/cli/releases/tag/v2.46.7>. Its SHA-256 is `C5A723D31EAE529BA13F6922A7A027124238C7F3DA7EDD182A73EAB03C447E9E`.

## Project Structure

```
SpotifyRepeatLock/
├─ src/
│  └─ SpotifyRepeatLock.App/
│     ├─ App.xaml / App.xaml.cs
│     ├─ MainWindow.xaml / MainWindow.xaml.cs
│     ├─ Assets/                 # app icon
│     ├─ Services/
│     │  ├─ InstallerService.cs  # install/uninstall, Spicetify bootstrap, injection, restore
│     │  ├─ Localization.cs      # SZH / TZH / EN strings
│     │  ├─ Models.cs            # settings, paths, status models
│     │  ├─ SpotifyLocator.cs    # all-drive Spotify lookup and official desktop installer URL
│     │  └─ UpdateService.cs     # latest GitHub Release check and version comparison
│     └─ SpotifyRepeatLock.App.csproj
├─ extension/
│  └─ repeat-lock.js             # Spicetify extension source
├─ assets/                       # preview screenshots, language switch icons, app icon
├─ third_party/
│  └─ Spicetify-LICENSE.txt      # copy of the Spicetify LGPL-2.1 license
├─ build-release.ps1             # build script for both editions
├─ install-spicetify.bat         # legacy scripts kept for compatibility
├─ install.bat
├─ uninstall.bat
├─ uninstall-spicetify.bat
├─ LICENSE
├─ THIRD-PARTY-NOTICES.md
├─ README.md
└─ README.en.md
```

## Privacy and Security

- The extension runs entirely locally: no network requests, no data collection, no uploads, and no access to account credentials
- The app uploads no data and contains no telemetry or automatic update requests
- Lite contacts `api.github.com` and `github.com` only when Spicetify is missing locally, to download the official Spicetify release; Offline Full needs no network for install or uninstall
- Check for updates contacts `api.github.com` only when you click it to read the latest Release metadata
- When Spotify is not found on this computer, the official desktop `.exe` installer download link (`https://download.scdn.co/SpotifySetup.exe`) is opened once
- GitHub links in the sidebar and About page only open your default browser when you click them
- All settings are saved locally at `%APPDATA%\SpotifyRepeatLock\settings.json`

## Third-party Components and Risk Notice

- **Spicetify**: a community open-source third-party Spotify customization tool, not an official Spotify product. Official repository: <https://github.com/spicetify/cli>. Official release page: <https://github.com/spicetify/cli/releases>. Both are official channels of the third-party project on GitHub, not official Spotify sites. Modifying the Spotify client with third-party tools may violate Spotify's Terms of Service and may introduce account or client stability risks. Use at your own discretion and risk. The Spicetify CLI 2.46.7 bundled in Offline Full is licensed under LGPL-2.1; see `third_party/Spicetify-LICENSE.txt`.
- **Spotify** is a trademark of Spotify AB. This project is not affiliated with Spotify AB.
- Verified on Windows 10, Spotify 1.3.13, and Spicetify 2.46.7; other versions have not been individually tested.

## Changelog

### v2.1.0 (2026-12-17)

- Changed the Spotify native context menu from always-on to a dedicated toggle on the Features page; the choice is written into the injected extension
- Added a Check for updates button on the About page that queries the latest GitHub Release, opens the latest release page when a newer version exists, and otherwise reports the current version as up to date
- When Spotify is not detected, the app now scans all drives for the desktop client, supports non-default install locations, and configures Spicetify's Spotify path automatically
- If Spotify is still not found, the app opens Spotify's official desktop `.exe` installer download link instead of the Microsoft Store version
- Status cards now report the native context menu state plus the all-drive search and official download guidance in SZH, TZH, and EN
- Updated both Lite and Offline Full editions to v2.1.0

### v2.0.0 (2026-12-17)

- Added a modern WPF desktop app that consolidates all previous repeat-lock features and install/uninstall workflows
- Added a first-run language picker with `SZH` Simplified Chinese, `TZH` Traditional Chinese, and `EN` English
- Added instant trilingual UI switching that stays in sync with the in-Spotify extension menus
- Added a Feature settings page for extension language, the bottom playback bar submenu toggle, and descriptions of both lock behaviors
- Added an Overview status panel showing Spotify, Spicetify, extension, and current settings status
- Simplified install and uninstall: one click installs both the extension and Spicetify, and one click restores Spotify and removes Spicetify and the extension
- Added live progress and logs, with ANSI color escape sequences stripped from Spicetify output
- Added project GitHub and Releases links in both the sidebar and the About page
- Released Lite and Offline Full editions: Lite downloads Spicetify on demand from the official repository, while Offline Full embeds the complete Spicetify 2.46.7 archive and needs no network for install or uninstall
- Split the README into independent `README.md` and `README.en.md` files with flag-icon switch buttons at the top, and separated changelogs by language

### v1.1.1 (2026-12-17)

- Removed leading icons from bottom playback bar submenu items
- Removed the word "Lock" from bottom playback bar menu labels: the top-level menu is now "Repeat mode" with submenu items "Repeat one" and "Repeat"
- Kept the right-side expand arrow and check mark; native context menu labels remain unchanged
- Added Chinese and English switch buttons to the README and separated changelogs by language

### v1.1.0 (2026-12-17)

- Added a right-click two-level lock menu on the repeat button in the bottom playback bar, matching Spotify native menu sizing, colors, border radius, check marks, and hover styles
- Added an independent switch for the bottom bar two-level menu, asked during `install.bat`
- Added `SZH` Simplified Chinese, `TZH` Traditional Chinese, and `EN` English language selection to the installer with a second confirmation step showing all three languages
- Added three-language support to extension menus, lock options, and notifications using Spotify official localization terminology
- Unified the Simplified Chinese option label to the Spotify official repeat terminology
- Improved installer compatibility with redirected standard input to avoid repeated invalid-input prompts caused by `chcp` consuming input in some environments

### v1.0.0

- Initial release: fixes repeat-one being canceled after changing tracks or playlists
- Added the Spotify native context menu "Repeat mode lock" with two independent lock options
- Added four standalone install and uninstall batch scripts

## License

MIT. See [LICENSE](LICENSE).