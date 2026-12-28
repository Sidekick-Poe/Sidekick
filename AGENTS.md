# Sidekick Agent Guidelines

This file documents the architectural decisions and coding conventions for the Sidekick project. Follow these guidelines when making changes.

## Project Structure

The solution is organized into three layers:

- **`Sidekick.Common`** — Shared abstractions and interfaces only. No implementations. Contains interfaces (`IProcessProvider`, `IClipboardProvider`, etc.), base types, extension methods on `IServiceCollection`, and cross-cutting concerns (cache). Interfaces of services that differ per platform (`IBrowserProvider`, `IFolderProvider`, etc.) live in its `Platform/` folder.
- **`Sidekick.Common.*`** — Infrastructure implementations. Platform-specific code (Windows/Linux/macOS), settings, dialogs, database, and UI abstractions live here. Each project extends `Sidekick.Common` with concrete implementations.
- **`Sidekick.Game.*`** — Domain logic. Item parsing, trade filters, price checking, and game-specific providers.
- **`Sidekick.Apis.*`** — External API clients. Each API (PoeWiki, PoeNinja, PoePriceInfo, etc.) has its own project to keep dependencies isolated.
- **`Sidekick.Modules.*`** — Feature modules. Each module (Items, Chat, Logs, Wealth, etc.) is self-contained with its own `StartupExtensions.cs`, localization resources, and keybind handlers.
- **`Sidekick.Avalonia`** — Desktop shell. Hosts the Blazor UI via Avalonia WebView. Contains `Program.cs` and Linux-specific dependency checks.
- **`Sidekick.Web`** — Web shell. Blazor WebAssembly host project.

### Naming Convention

All projects follow the `Sidekick.<Layer>.<Feature>` naming pattern. Test projects mirror their source project: `Sidekick.<Layer>.<Feature>.Tests`.

## Platform Layer Rules

The platform layer (`Sidekick.Common.Platform`) provides OS-specific implementations for clipboard, input, process detection, and game log reading.

### Platform Isolation

- **Windows-only code** lives in `Sidekick.Common.Platform/Windows/`. This includes P/Invoke wrappers (`DllImport/`) and Windows-specific implementations (`Processes/WindowsProcessProvider.cs`, `WindowsHotkeyBlocker.cs`, `WindowsOverlayProvider.cs`, `WindowsInterprocessService.cs`).
- **Linux-only code** lives in `Sidekick.Common.Platform/Linux/`. This includes `LinuxProcessProvider`, `LinuxInterprocessService`, `LinuxHotkeyBlocker`, `KdeHotkeyService`, `KdeWheelService`, `LinuxOverlayProvider`, `LinuxDependencyChecker`, and the `X11/` and `Wayland/` (`WaylandSession`, `WaylandClipboard`, `KdeShortcuts`, `QtKeys`) subfolders.
- **macOS-only code** lives in `Sidekick.Common.Platform/MacOS/`. This includes `MacOSProcessProvider`, `MacOSOverlayProvider`, `MacOSInterprocessService`, `MacOSHotkeyBlocker`, `MacOSBrowserProvider` and `MacOSFolderProvider`. AppKit is called through the Objective-C runtime, and those P/Invokes stay in the `AppKit/` subfolder.
- **X11 wrapper isolation** — All X11 interactions are encapsulated in `Linux/X11/`: `X11Connection.cs` (display connection, window tracking, held modifiers, keyboard layout), `Xlib.cs` (P/Invoke wrappers for libX11), and `Libc.cs` (P/Invoke wrappers for libc functions like poll, pipe, setenv). The X11 layer is pure — it knows nothing about Sidekick's hotkey format or the game. Sidekick-specific services (`LinuxHotkeyBlocker`, `KdeHotkeyService`, `KdeWheelService`, `LinuxOverlayProvider`, `LinuxProcessProvider`) depend on `X11Connection`, not on raw X11 calls. Hotkey modifier names to X11 modifier mask mapping lives inside `LinuxHotkeyBlocker`, not in the X11 layer.
- **Cross-platform code** lives at the root of the platform layer or in feature-specific folders (`Clipboard/`, `Input/`, `GameLogs/`).
- **Never scatter platform-specific code** across the shared abstractions project (`Sidekick.Common`). If a type is Linux-only, Windows-only or macOS-only, it belongs in `Sidekick.Common.Platform`.

### Platform-Specific Service Pattern

When a service behaves differently on each platform, define an interface and provide platform-specific implementations:
- **`IHotkeyBlocker`** — On Windows and macOS, `WindowsHotkeyBlocker` and `MacOSHotkeyBlocker` are no-ops (the global hook blocks hotkeys). On Linux, `LinuxHotkeyBlocker` leaves the modifiers the user still holds out of simulated keys. It needs no startup, so it isn't an `IInitializableService`. The hook can only watch keys on Linux, so on KDE Wayland the Linux-only `KdeHotkeyService` keeps the hotkeys from the game as KDE global shortcuts; on other desktops they also reach the game. On KDE, in Proton's Wayland mode, the default XRecord hook doesn't see the wheel, so the Linux-only `KdeWheelService` reads it from `/dev/input` when the user has access.
- **`IOverlayProvider`** — Keeps the overlay above the game. On Windows, `WindowsOverlayProvider` is a no-op (the overlay's Topmost does it). On Linux, `LinuxOverlayProvider` uses `X11Connection` to mark the overlay as one of the game's dialogs, or as a KDE on-screen display when the game is a native Wayland window. On macOS, `MacOSOverlayProvider` lets the overlay join the game's fullscreen space, and gives the focus back to the game after a focused overlay closes. It needs no startup, so it isn't an `IInitializableService`.
- The orchestrator registers the correct implementation based on the platform.
- When one platform needs a different implementation of an existing service, move the current implementation into the other platform's folder (e.g. `Windows/`), add the new one in its own folder, keep the interface in `Sidekick.Common/Platform/`, and register by platform in the orchestrator. Moving existing code is fine.
- Don't inherit from another platform's implementation, don't add `protected virtual` hooks to override it, and don't use `services.Replace`. Each implementation stands alone and implements the interface.

### Platform Orchestration

All platform detection, initialization, and service selection is centralized in `PlatformOrchestrator`:

- **`PlatformOrchestrator.Initialize()`** — Call this once at the start of `Program.Main`, before building the app. It performs all platform-specific startup (e.g., setting environment variables for native libraries on Linux, initializing the Wayland session, selecting SharpHook's Linux backend, which has to happen before any SharpHook call, and keeping GLib's SIGCHLD handler installed (`GLibChildWatch`), which has to happen before any process is started). It's a no-op on non-Linux platforms.
- **`PlatformOrchestrator.AddSidekickCommonPlatform()`** — Registers all platform-specific services in DI. There is no separate `StartupExtensions.cs` in the platform layer.
- Use `PlatformOrchestrator.IsWindows`, `PlatformOrchestrator.IsLinux` or `PlatformOrchestrator.IsMacOS` for platform checks.
- Avoid inline `OperatingSystem.IsLinux()` checks in registration code — delegate to the orchestrator.

### Platform Attribute Marking

Mark platform-specific types with `[SupportedOSPlatform]` so the build catches unguarded calls:
- `[SupportedOSPlatform(PlatformNames.Windows)]` for Windows-only code.
- `[SupportedOSPlatform(PlatformNames.Linux)]` for Linux-only code.
- `[SupportedOSPlatform(PlatformNames.MacOS)]` for macOS-only code.
- `PlatformNames` constants live in `Sidekick.Common/Platform/PlatformNames.cs` and are shared by both projects.

### X11 vs Wayland Boundary

The clipboard layer abstracts X11 and Wayland behind `ISystemClipboard`:
- `TextCopyClipboard` is the default (Windows, macOS, and Linux via xsel), unless `WaylandClipboard` applies.
- `WaylandClipboard` is Linux-only (`Linux/Wayland/`), used only on KDE Wayland when wl-clipboard is installed.
- `ClipboardProvider` orchestrates clipboard operations without knowing about X11 or Wayland details.

## Coding Style

### Syntax Preferences

- **Primary constructors** over traditional constructor injection. Prefer:
  ```csharp
  public class Service(ILogger<Service> logger, IDependency dep) { }
  ```
  over explicit constructor declarations.
- **Expression-bodied members** for simple properties and methods:
  ```csharp
  public bool IsWindows => OperatingSystem.IsWindows();
  ```
- **File-scoped namespaces** — no namespace braces.
- **Implicit usings enabled** — no explicit `using System;` unless needed for clarity.
- **Nullable reference types enabled** — always use `?` for nullable types.

### Documentation

- **XML documentation on all public members.** Every public class, interface, method, and property must have `/// <summary>` comments.
- **Comments explain the "why", not the "what".** Describe the reasoning behind a decision, not what the code literally does. For example:
  ```csharp
  /// <summary>
  /// How long to wait for wl-paste or wl-copy before giving up, so a stuck command can't block a price check.
  /// Both answer within a few milliseconds.
  /// </summary>
  ```
- **Avoid redundant comments.** If the code is self-explanatory, the comment should add context, not restate the code.

### Async Naming Conventions

- **Async methods end with `Async` suffix.** All async methods follow the .NET naming convention: `GetBoolAsync`, `GetStringAsync`, `SetAsync`, etc.
- **Sync fallbacks for hook code.** When code runs in keyboard/mouse hooks and cannot await, provide a synchronous alternative (e.g., `GetBool` alongside `GetBoolAsync`). The sync version reads from in-memory cache, falling back to the database only if the value was never loaded.

### Method and Class Design

- **One class per file.** Each class, interface, or record gets its own file. This makes navigation and refactoring straightforward.
- **Exception: parsing properties and property filters.** These are so intertwined that splitting them would create too many files to manage. They may share a file.
- **Static classes for stateless utilities.** E.g., `PathHelper`, `WaylandSession`, `PlatformOrchestrator`.
- **Extension methods for DI registration.** All `StartupExtensions` and `ServiceCollectionExtensions` use extension methods on `IServiceCollection`.
- **Interface-based abstractions.** Every service has a corresponding interface in `Sidekick.Common` (e.g., `IProcessProvider`, `IClipboardProvider`).

## Dependency Injection Patterns

### Service Registration

- Use `TryAddTransient`, `TryAddScoped`, or `TryAddSingleton` to avoid duplicate registrations.
- For services that need async initialization, use `AddSidekickInitializableService<TService, TImplementation>()` — this registers the service and adds it to the initialization pipeline.
- For input handlers (keybinds), use `AddSidekickInputHandler<T>()` — this registers the handler only for applications that support keybinds (Avalonia).
- For module registration, use `AddSidekickModule(assembly)` to track loaded modules.

### Initializable Services

Services that implement `IInitializableService` are initialized during startup in a defined order. Key examples:
- **`IProcessProvider`** — Must initialize before `IInputProvider`, which reads the focus state on each key.
- **`IInputProvider`** — Sets up global keyboard/mouse hooks via SharpHook.
- **`KeybindHandler`** — Abstract base class for keybind handlers; implements `IInputHandler` (which extends `IInitializableService`) and reads keybinds from settings.

### Keybind Handler Pattern

Keybind handlers extend `KeybindHandler` from `Sidekick.Common.Settings/Input/`:
- They read keybinds from settings via `ISettingsService`.
- They implement `IsValid(keybind)` to check if the handler should run, and `Execute(keybind)` to perform the action.
- They auto-update when settings change via `OnSettingsChanged` event.
- Register them using `AddSidekickInputHandler<T>()` so they're only loaded on Avalonia.

### Application Type Awareness

The application type (`SidekickApplicationType`) determines which features are available:
- `Avalonia` — Full desktop app with keybinds and authentication.
- `Web` — Blazor WebAssembly without keybinds or authentication.
- `Test` — Test environment with minimal services.

Use `SidekickApplicationType.SupportsKeybinds()` and `SupportsAuthentication()` to guard feature-specific code.

## Testing Conventions

### Framework

- **xUnit** for unit tests, **Moq** for mocking dependencies.
- Test projects mirror source project names: `Sidekick.Game.Parser.Tests`.

### Test Structure

- **Theory with InlineData** for parameterized tests:
  ```csharp
  [Theory]
  [InlineData(GameType.Poe1, ItemClass.Tincture)]
  [InlineData(GameType.Poe2, ItemClass.Spear)]
  public async Task RuleMatchesItemOfSelectedClass(GameType game, ItemClass itemClass) { }
  ```
- **Private helper classes** inside test files for test-specific implementations (e.g., `private class TestFilter : TradeFilter;`).
- **Mock dependencies** using Moq's `.Object` property for interface implementations.
- Test files are organized in folders mirroring the source structure (e.g., `Filters/AutoSelect/`).

### Test Fixtures

- Use fixture classes (e.g., `ParserFixture`) to share setup across test classes.
- Keep test data in dedicated collection files (e.g., `Poe2Collections.cs`, `Poe2EnglishFixtures.cs`).
- In parser tests, use `ParserFixture.AssertHasStat` to assert a parsed stat's category, normalized text, and values rather than checking `Item.Stats` directly.

## Localization

- All user-facing strings use `.resx` resource files with typed accessors generated by `Sidekick.Localization.Generators`.
- Each module has a `Localization` folder with its resource class (e.g., `TradeResources.cs`).
- The generator enforces translation coverage for configured cultures (French, Korean).
- `UiResources` is shared across projects; other resource classes are internal to their project.
- A localization analyzer checks enum keys, computed keys, and missing translations.

## Settings Service

- `ISettingsService` in `Sidekick.Common.Settings` provides typed accessors: `GetBoolAsync`, `GetStringAsync`, `GetIntAsync`, `GetDoubleAsync`, `GetDateTimeAsync`, `GetEnumAsync`, `GetObjectAsync`, and `SetAsync`.
- Settings keys are centralized in `SettingKeys.cs` — don't hardcode key strings.
- `OnSettingsChanged` event notifies listeners when settings are modified.
- `KeybindHandler` and `ScrollWheelHandler` are in `Sidekick.Common.Settings/Input/` and provide the base classes for input-related handlers.

## Package Management

- **Centralized package versions** via `Directory.Packages.props`. Never pin versions in individual `.csproj` files.
- **Treat warnings as errors** is enabled globally via `Directory.Build.props`. New warnings must be fixed, not suppressed.
- Security warnings (`NU1901`–`NU1904`) are excluded from error treatment to avoid breaking builds on newly published advisories.

## Build and Verification

- The solution targets **.NET 10.0**.
- Run `dotnet build Sidekick.slnx` to verify the full solution builds.
- Run `dotnet test` on individual test projects to verify tests pass.

## Avalonia Desktop Shell

- `Sidekick.Avalonia` hosts the Blazor UI via Avalonia WebView. `Program.cs` calls `PlatformOrchestrator.Initialize()` at the start of `Main` to perform all platform-specific setup (e.g., setting `WEBKIT_DISABLE_DMABUF_RENDERER` on Linux and initializing the Wayland session).
- `PlatformOrchestrator.Initialize()` is the single entry point for platform startup. Call it before building the app. It's a no-op on non-Linux platforms.
- Linux dependency checking lives in `Linux/LinuxDependencyChecker.cs` in `Sidekick.Common.Platform` — it checks for `xsel` and WebKitGTK, and generates install commands for Arch, Debian/Ubuntu, and Fedora. The `LinuxDependenciesWindow` in Avalonia displays the missing dependencies with copy buttons for the install commands.
- Native methods for platform-specific operations are split by library: Windows P/Invokes live in `Windows/DllImport/` (`User32.cs`, `EventLoop.cs`, `Dwmapi.cs`), while Linux native P/Invokes are in `Linux/X11/` (`Xlib.cs` for libX11 and `Libc.cs` for libc functions like poll, pipe, read, write, close, setenv) and `Linux/WebKit/` (GLib and WebKitGTK). `PathHelper` at the root of the platform layer provides cross-platform PATH searching using `Path.PathSeparator`.

## Release Workflow Recovery

The release workflow (`.github/workflows/release.yml`) normally uses Release Drafter to prepare a draft. If its `Release - Notes` step fails while fetching a commit comparison (for example, `Comparison.diff: not_available`), use version-matched manual notes instead of repeatedly retrying the same comparison:

1. Read the intended version from the workflow's `Version` step. Create `.github/release-notes/v<version>.txt` on the branch that will be used to dispatch the release (for example, `.github/release-notes/v2026.12.5.txt`). The filename must match the version output exactly, and the file must contain non-empty Markdown release notes.
2. Curate the complete notes for the release range from merged PR metadata. Include the PRs that should ship and omit only the unwanted PR; do not move the comparison baseline past a PR in the middle of the range, since that also drops earlier changes.
3. Commit the notes file, then dispatch the release workflow for that same branch. Confirm the `Version` step still reports the version used in the filename. The workflow checks for that exact file, creates a draft from it, and skips Release Drafter; without a matching file, the normal Release Drafter path remains in effect.
4. Do not create a draft manually before dispatching. `Release - Delete unpublished` runs first and deletes unpublished drafts; the workflow then creates the manual-notes draft and the Windows/Linux build jobs upload their assets to it. Review the notes and assets, then publish the release when ready.

Keep manual notes version-specific: a file for one version does not change note generation for later versions, which continue to use Release Drafter unless their own matching notes file is present.

## Git and Commits

- Do not initiate commits unless explicitly requested.
