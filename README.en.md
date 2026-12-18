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

## Preview

| Overview | Feature settings |
| :---: | :---: |
| ![Overview in English](assets/screenshot-en.png?v=3) | ![Feature settings in English](assets/screenshot-features-en.png?v=3) |
| **Profiles** | **About** |
| ![Profiles page in English](assets/screenshot-config-en.png?v=3) | ![About page in English](assets/screenshot-about-en.png?v=3) |

**Full feature showcase:** [Open the complete feature showcase](https://chttswit.github.io/SpotifyRepeatLock/showcase.html?lang=en&v=6) — includes an interactive live demo: adjust standard and custom themes, accent color, app icon color, window and card corners, interface content scaling, animations, menu labels and native built-in Spotify icons, and profiles directly in the browser with instant preview (loop-locking is locked and display-only in the web demo). Also includes 17 complete in-app screenshots and features covering first-run setup, feature settings and menu customization, profiles, About, themes, app icon, corners and UI scale, accent colors, animations, and startup animation, in Chinese and English.

## Features

- **Modern desktop app**: polished WPF interface with layered cards, accent glows, sidebar navigation, status cards, and a live operation log; the bottom-left corner shows only the version number; project GitHub links are available in both the sidebar and the About page
- **Appearance & animations**: light, dark, and follow-system standard themes plus a custom theme color that recolors the entire interface; standard themes and the custom theme color are mutually exclusive, so enabling one turns off the other. The custom theme color is separate from the accent color on the Colors page, and each has its own color wheel or custom palette (spectrum, brightness bar, HSV/RGB inputs) with up to 24 saved colors. Theme, accent color, app icon, corner roundness, interface scale, and animations all use a master switch plus a collapsible secondary menu: turning the master switch off hides the customization controls and restores the default effect. Antialiased smooth outer-window rounded corners (4–28 px, rendered by matching rounded title bar, sidebar, and ambient glow surfaces) with a secondary card-rounding option (card rounding is blocked when window rounding is off, is disabled by default, and when off all cards and inset panels are square), plus 50% / 75% / 85% / 95% / 100% content-scale presets that scale only the app content while the window itself keeps its size (turning the scale master switch off restores 100%), with blur-free shadows and no idle repaint animations for smoother rendering. The app icon uses the official Simple Icons Spotify path, precisely matching the proportions and tilt of the official desktop client mark, with a small repeat-one badge at the top-right, drawn as crisp vector art with no white edges, stray colors, or halos; the splash screen shows only the clean, centered native Spotify mark without the badge or outer frame, and the icon can follow the theme color, accent color, classic Spotify green, or a custom color across the title bar, sidebar, About page, and taskbar. The About entry stays collapsed until clicked, then opens the original About app page with About app / Theme / Colors / Animations categories; an animation master switch with speed and page transitions in its secondary menu, plus an optional ~4-second text-free, voice-free startup animation enabled by default on first launch (click or press any key to skip, toggle in Animations)
- **Three languages**: choose `SZH` Simplified Chinese, `TZH` Traditional Chinese, or `EN` English on first launch; switch anytime from Features and both the app UI and in-Spotify menus update together
- **Repeat mode lock**:
  - Repeat-one lock (enabled by default): restores repeat-one after track changes or UI resets
  - Repeat-all lock (optional): keeps playlist repeat after changing playlists or playback context
- **Spotify native context menu**: right-click any track, playlist, album, or list and open the "Playback mode lock" submenu; the two locks can be toggled independently; can be enabled or disabled separately from Features
- **Bottom playback bar submenu**: right-click the repeat button in the playback bar; items have no "Lock" wording while keeping the expand arrow and check mark to match Spotify's native menu style; can be enabled or disabled separately from Features, with an optional leading icon toggle
- **Extension menu customization**: with leading icons enabled, the Features page shows "Customize playback bar submenu" directly below the playback bar card and "Customize Spotify native context menu" directly below the native context menu card; text can be any value, leading icons are limited to built-in Spotify icons, a live preview updates on the right, and each panel is collapsed by default and can be expanded or collapsed at will
- **Multiple profiles and one-click reset**: the Profiles page in the sidebar saves multiple custom menu parameter sets by name, switches between them, or deletes them, and supports importing and exporting JSON configuration files; Reset restores the default text and icons without removing saved profiles
- **Automatic Spotify update adaptation**: when Spotify updates and overwrites injected files, reinstalling automatically refreshes the stale backup and re-injects the extension without manual cleanup
- **One-click install**: automatically deploys Spicetify, writes the extension, registers and injects it into Spotify, and restarts Spotify
- **One-click uninstall**: restores the Spotify client, removes Spicetify and the extension, and restarts Spotify
- **All-drive Spotify search**: when Spotify is not in the default location, scans every drive for a desktop `Spotify.exe` and uses it; if still not found, opens Spotify's official desktop `.exe` installer download (`https://download.scdn.co/SpotifySetup.exe`) instead of the Microsoft Store
- **Status and logs**: detects Spotify, Spicetify, extension status, and current settings, and streams step-by-step logs during install and uninstall
- **Check for updates**: click Check for updates on the About app page to query the latest GitHub Release; if a newer version exists, the latest release page opens automatically, otherwise the current version is reported as up to date; Beta builds also inspect prereleases and compare semantic versions
- **Two release editions**:
  - **Lite**: single executable; when Spicetify is missing locally, follows the original script logic to download the latest official release from Spicetify's GitHub repository
  - **Offline Full**: embeds the complete official Spicetify 2.46.7 Windows x64 package, so install, uninstall, backup, and restore require no network at all
- **Privacy friendly**: no telemetry, no accounts, no data upload; settings are stored locally at `%APPDATA%\SpotifyRepeatLock\settings.json`

## Download and Edition Comparison

Get `v2.3.0` from [Releases](https://github.com/CHTTSWIT/SpotifyRepeatLock/releases):

| Edition | File | Spicetify source | Network needed during install |
| --- | --- | --- | --- |
| Lite | `SpotifyRepeatLock-v2.3.0-Lite.7z` | Downloads from the official Spicetify GitHub repository only when missing locally | Not needed if Spicetify is already installed; otherwise needed to download Spicetify |
| Offline Full | `SpotifyRepeatLock-v2.3.0-Offline-Full.7z` | Embeds the official Spicetify 2.46.7 Windows x64 archive | **Not needed at all** |

Both editions are self-contained single-file apps (win-x64) and do not require a separate .NET runtime. Archives use 7-Zip maximum compression (LZMA2) and can be extracted with 7-Zip or the built-in extractor on Windows 11; run `SpotifyRepeatLock.exe` after extracting.

## Usage

1. Extract the downloaded archive and run `SpotifyRepeatLock.exe`
2. On first launch, choose the interface language: `SZH` Simplified Chinese, `TZH` Traditional Chinese, or `EN` English
3. Check the status on Overview and click **One-click install**:
   - Closes Spotify automatically
   - Detects Spicetify; if missing, downloads it (Lite) or extracts the embedded offline package (Offline Full)
   - Creates a backup of the original Spotify files on first install, or refreshes it after a Spotify version update
   - Writes the extension script configured with your current settings and registers it with Spicetify
   - Applies the injection and restarts Spotify
4. To change the language, the bottom bar submenu, its leading icons, custom menu text and icons, or the Spotify native context menu, update them in Features and click **Apply now** (or **Apply settings** on Overview); save multiple custom parameter sets on the Profiles page in the sidebar
5. To remove everything, click **One-click uninstall**: restores the Spotify client, removes the Spicetify runtime and configuration plus this extension, and restarts Spotify
6. On the About app page, click **Check for updates** to query the latest GitHub Release; when a newer version is available, the latest release page opens automatically

### Using It in Spotify

- **Native context menu**: right-click any track, playlist, album, or list → "Playback mode lock" → choose Repeat one or Repeat list (the native context menu can be enabled or disabled in Features)
- **Bottom playback bar menu**: right-click the repeat button in the playback bar → "Playback mode lock" → choose Repeat one or Repeat list; left-clicking the repeat button still cycles Spotify's native repeat modes; leading icons can be toggled in Features, and when enabled you can also customize the menu text and leading icons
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

Spotify updates may overwrite injected files. Reopen the app and click **One-click install** on Overview: starting with v2.1.2, it detects the Spotify version change, refreshes the stale backup, and re-injects the extension automatically.

**There is no submenu when right-clicking the repeat button in the playback bar**

Make sure the bottom playback bar submenu is enabled in Features, click **Apply now**, and reopen Spotify. Leading icons can be toggled separately with the Playback bar menu leading icons switch in the same card.

**Where are the custom menu options**

On the Features page, turning on **Playback bar menu leading icons** makes **Customize playback bar submenu** appear below the playback bar card; **Customize Spotify native context menu** is always shown below the native context menu card. Both panels are collapsed by default; click **Expand** to edit text, pick a built-in Spotify icon, and see the live preview. Click **Apply now** to write changes into Spotify.

**How do saved profiles relate to Reset**

The Profiles page in the sidebar saves, switches, or deletes custom parameter sets. Clicking **Reset** only restores the currently active text and icons to their defaults and does not delete saved profiles. **Export** writes the current configuration and saved profiles to a JSON file; **Import** restores profiles from a JSON file, overwriting profiles with the same name and appending new ones. Both file dialogs open the system Downloads folder by default.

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

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (Windows x64) and [7-Zip](https://www.7-zip.org/) (`7z` command). From the repository root:

```powershell
.\build-release.ps1 -DotNet dotnet
```

The script will:

1. Check the local cache `build\spicetify-2.46.7-windows-x64.zip`; if missing, download it from the official Spicetify GitHub release and verify its SHA-256
2. Publish self-contained single-file builds with `BundleSpicetify=false` (Lite) and `BundleSpicetify=true` (Offline Full)
3. Produce `dist\SpotifyRepeatLock-v2.3.0-Lite.7z` and `dist\SpotifyRepeatLock-v2.3.0-Offline-Full.7z` using 7-Zip maximum compression (LZMA2)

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
│     │  ├─ MenuCatalog.cs       # menu customization slots, built-in Spotify icons, profile encoding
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
- Verified on Windows 10, Spotify 1.3.14.3042, and Spicetify 2.46.7; other versions have not been individually tested. Spicetify 2.46.7's release notes list compatibility up to Spotify 1.3.9, while this version was verified on 1.3.14.3042 through the refreshed backup flow. If a later Spotify update overwrites the injected files again, click **One-click install** in the app or watch for an official Spicetify update.

## License

MIT. See [LICENSE](LICENSE).