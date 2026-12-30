# [![](https://sidekick-poe.github.io/assets/images/orb_exalted.png)](#) Sidekick

[![](https://img.shields.io/github/v/release/Sidekick-Poe/Sidekick?style=flat-square)](https://github.com/Sidekick-Poe/Sidekick/releases/latest) [![Download Statistics](https://img.shields.io/github/downloads/Sidekick-Poe/Sidekick/latest/total?style=flat-square&color=15803d)](https://tooomm.github.io/github-release-stats/?username=Sidekick-Poe&repository=Sidekick) [![Download Statistics](https://img.shields.io/github/downloads/Sidekick-Poe/Sidekick/total?style=flat-square&color=22c55e)](https://tooomm.github.io/github-release-stats/?username=Sidekick-Poe&repository=Sidekick) [![](https://img.shields.io/discord/664252463188279300?color=%23738AD6&label=Discord&style=flat-square)](https://discord.gg/R9HyCpV)

A Path of Exile and Path of Exile 2 companion tool. Price check items, check for dangerous map modifiers, and more!

[![Website](https://img.shields.io/badge/Website-6b6ebe?style=for-the-badge)](https://sidekick-poe.github.io/) [![Website](https://img.shields.io/badge/Download-00BCD4?style=for-the-badge)](https://github.com/Sidekick-Poe/Sidekick/releases/latest)

[!["Buy Me A Coffee"](https://www.buymeacoffee.com/assets/img/custom_images/orange_img.png)](https://www.buymeacoffee.com/sidekickpoe)

## Running Sidekick AppImage on Linux

The x86-64 AppImage bundles Sidekick's self-contained .NET runtime, `xsel`, and WebKitGTK with its subprocesses and runtime resources.

### Download and run

```sh
curl --fail --location --remote-name https://github.com/Sidekick-Poe/Sidekick/releases/latest/download/Sidekick-linux-x64.AppImage
chmod +x Sidekick-linux-x64.AppImage
./Sidekick-linux-x64.AppImage
```

If launching reports that the AppImage cannot mount because FUSE is unavailable, try extraction mode:

```sh
APPIMAGE_EXTRACT_AND_RUN=1 ./Sidekick-linux-x64.AppImage
```

Game focus and hotkey behavior still depends on the active desktop session's X11/XWayland integration.

### KDE Plasma on Wayland

The first time you price check, KDE asks whether Sidekick can control input devices ("Remote Control"). Sidekick needs this to copy the item from the game, so click **Allow** (check "Always allow" to not be asked again). If you clicked **Deny** or closed the prompt, restart Sidekick to be asked again.

If you start the game with `PROTON_ENABLE_WAYLAND=1` (normally needed for HDR), Ctrl + wheel over the inventory may not change stash tabs. KDE doesn't pass the mouse wheel to Sidekick in that mode, so Sidekick has to read it from the mouse itself (in `/dev/input`), which most distributions don't allow by default. If it doesn't work for you, start the game without `PROTON_ENABLE_WAYLAND=1`, or use Ctrl + wheel over the stash, where the game changes the tabs itself.

## Running Sidekick on macOS

Download the `.pkg` file for your Mac from the [latest release](https://github.com/Sidekick-Poe/Sidekick/releases/latest): `Sidekick-macos-arm64-Setup.pkg` for Apple Silicon or `Sidekick-macos-x64-Setup.pkg` for Intel.

1. Open the file. macOS blocks it, because Sidekick isn't signed with an Apple developer account.
2. Go to **System Settings > Privacy & Security**, scroll down and click **Open Anyway**. Then follow the installer.
3. When Sidekick starts, macOS asks whether it can control your Mac. Sidekick needs this for the hotkeys and to copy the item from the game. The setting is under **System Settings > Privacy & Security**, in **Accessibility** or, on newer versions, **System & App Protection Override**. If the hotkeys don't work after you allow it, quit Sidekick from the menu bar and open it again.

Sidekick runs in the menu bar and has no Dock icon.

Sidekick updates itself. If the hotkeys stop working after an update, macOS takes the new version for another app: remove Sidekick from the same permission list with the **−** button, allow it again and restart Sidekick. Turning the switch off and on isn't enough.

#### Building the macOS app yourself
Install the .NET 10 SDK and the Node.js version listed in `.node-version`, then run:

```sh
./scripts/build-macos-app.sh
open publish/Sidekick.app
```

Automatic updates don't work in this build. By default, macOS asks for the permission again after every build. To keep it, sign the app with a certificate from your keychain: `CODESIGN_IDENTITY="Apple Development: ..." ./scripts/build-macos-app.sh`.

#### Signing the macOS releases
The release workflow signs the macOS app with a self-signed certificate, so that users keep the macOS permission after an update. To set it up, a maintainer runs `./scripts/create-macos-certificate.sh <folder>` once and adds the certificate to the repository secrets with the commands it prints. Keep a backup: with another certificate, everyone has to allow Sidekick again. Without the secrets, the release still works, but users have to allow Sidekick again after every update.

## Development
We accept most PR and ideas. If you want a feature included, create an issue and we will discuss it. We are also available on [Discord](https://discord.gg/R9HyCpV).
#### Running the code:
1. Install the **.NET 10 SDK**
2. Clone the repository
3. On Windows, install **Node** and **NPM** (the build uses them to generate the stylesheets and scripts)
4. On Linux, the first UI build installs the pinned Node.js/npm under user-writable storage if a matching runtime is not already available. This also works when Rider is launched from the desktop. On other platforms, install the Node.js version listed in `.node-version`.
5. Open **Sidekick.slnx** with your IDE of choice. Recommended IDEs are: **Visual Studio 2026**, **Rider** or **Visual Studio Code**
6. Run one of the two startup projects:
   - **Sidekick.Avalonia**: the desktop application.
   - **Sidekick.Web**: the same interface as a web application, opened in your browser.

   In **Visual Studio Code**, pick **Sidekick (desktop)** or **Sidekick (web)** in the Run and Debug panel and press F5. With the **dotnet CLI**, use `dotnet run --project src/Sidekick.Avalonia` or `dotnet run --project src/Sidekick.Web`. Rider's Debug configuration launches the regular host-built desktop app; use the AppImage build for packaging/runtime validation.

#### Build and run the Linux AppImage locally
After cloning the repository, run the matching setup script once from its root:

- SteamOS: `./scripts/setup-steamos.sh`
- Debian/Ubuntu, Fedora/RHEL, or Arch Linux: `./scripts/setup-linux.sh`

Each script prints its setup steps. SteamOS prepares Homebrew and Colima in persistent user-writable storage; the general Linux script installs rootless Podman through the distro package manager if needed. Both install .NET 10 and the pinned Node.js runtime under your user account when missing. The run script installs the Velopack CLI as a user-level .NET tool if it is unavailable. A package-manager step may request your administrator password.

Then run `./scripts/run-appimage.sh`, or select **Build and Run AppImage** in Rider. The script publishes the self-contained Linux app, builds the Ubuntu 22.04 dependency bundle, uses `vpk pack` to create a local-channel Velopack AppImage, and launches it. The release workflow packages the same AppDir into the existing `linux-x64` Velopack channel, preserving automatic updates. Rider's regular **Debug** configuration continues to launch the host-built app.

Closing the desktop window only hides it in the system tray. Exit Sidekick from the tray icon before building again, otherwise the build fails because its files are in use.

#### Implementation Notes
The interface is a Blazor web application. The desktop application (Avalonia) hosts it in a native WebView (WebView2 on Windows, WebKitGTK on Linux, WKWebView on macOS). Development can also be done using the Web project.

When updating [PoE 2 league data](data/poe2/leagues.json), keep `id` unchanged for settings and third-party APIs. Set `taiwanTradeId` to the matching league's exact `id` from the [Taiwan PoE 2 trade API](https://pathofexile.tw/api/trade2/data/leagues).

#### Running webapp in docker
1. Clone the repository
2. Build an image using:
```powershell copy
docker build --tag sidekickpoe:latest --file Dockerfile .
```
3. Run it with:
```powershell copy
docker run -p 5000:5000 -v ./sidekick-data:/app/sidekick sidekickpoe:latest
```
4. Access through http://localhost:5000

#### Running webapp with docker compose (requires [Docker Compose](https://docs.docker.com/compose/install/))
1. Clone the repository
2. Build and run the project with `docker compose up`
3. Access through: http://localhost:5000

Sidekick has no login, so anyone who can reach the published port can use it, including your settings. To keep it on your own machine only, publish the port as `127.0.0.1:5000:5000`. To use another port, change the first number, for example `8080:5000` for http://localhost:8080.

## Notice
This product isn't affiliated with or endorsed by Grinding Gear Games in any way.

## Thanks
#### Community
[Contributors](https://github.com/Sidekick-Poe/Sidekick/graphs/contributors), [Path of Exile Trade](https://www.pathofexile.com/trade), [poe2scout.com](https://poe2scout.com/), [poe.ninja](https://poe.ninja/), [poeprices.info](https://www.poeprices.info/), [poewiki.net](https://www.poewiki.net/), [poedb.tw](https://poedb.tw/us/), [Awakened PoE Trade](https://github.com/SnosMe/awakened-poe-trade), [POE-TradeMacro (Original Idea)](https://github.com/PoE-TradeMacro/POE-TradeMacro)

#### Technology
[FuzzySharp](https://github.com/JakeBayer/FuzzySharp), [NotificationIcon.NET](https://github.com/Bip901/NotificationIcon.NET), [SharpHook](https://github.com/TolikPylypchuk/SharpHook), [TextCopy](https://github.com/CopyText/TextCopy), [Blazicons](https://github.com/kyleherzog/Blazicons), [Lucide](https://lucide.dev/), [Font Awesome](https://fontawesome.com/)
