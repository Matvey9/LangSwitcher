# LangSwitcher

A Windows tray app: **Left Alt+Shift** cycles the input language only through the languages you check.
Other languages stay installed but are skipped (for example, Hebrew when you don't need it right now).

Keywords: keyboard layout switcher, input language switcher, skip / exclude a language from the Alt+Shift (Win+Space) cycle, switch only between two of three languages, Windows 11, Windows 10, system tray, C#, WinForms.

## Usage

- **Left Alt+Shift** — switch to the next checked language.
- **Click the globe in the tray** — language menu; a check mark means the language is in the cycle. Click again to close the menu.
- **Ctrl+Shift** or **Win+Space** — the built-in Windows switch through all languages (fallback).
- **Exit** — via Task Manager; there is no Exit menu item on purpose.

## Build and setup

- `build.cmd` — closes the running copy, builds `LangSwitcher.exe` and starts it.
  Nothing to install: it uses the .NET Framework 4.8 that ships with Windows.
- Once in Windows: Text Services and Input Languages → Change Key Sequence —
  set Switch Input Language to anything **but** Left Alt+Shift (e.g. Ctrl+Shift), and Switch Keyboard Layout to Not Assigned.
- Autostart: put a shortcut to `LangSwitcher.exe` into the Startup folder (Win+R → `shell:startup`). Delete it to turn autostart off.

## What to change where

Everything configurable is in `Config.cs`: hotkey, default languages, menu offset, icon color.
Checked languages are saved to `settings.ini` next to the `.exe`.

| File | Contents |
| --- | --- |
| `Config.cs` | Configurable constants |
| `App.cs` | Startup, tray icon, menu |
| `KeyboardHook.cs` | Detects the hotkey |
| `Languages.cs` | Languages and switching (the switching method lives only in `SwitchTo`) |
| `Settings.cs` | Reads and writes `settings.ini` |
| `TrayIcon.cs` | Draws the globe icon |
| `Native.cs` | Windows API declarations |

## Known limitations

- In the Windows Settings search box (Win+I), Left Alt+Shift does not work — use Ctrl+Shift there.
- In windows running as administrator, the language does not switch.
- Start menu search was only tested with StartAllBack.

## More

- Rules for AI agents — [AGENTS.md](AGENTS.md).
- Ideas for the future — [docs/IDEAS.md](docs/IDEAS.md).
- License — [The Unlicense](LICENSE): public domain, use it however you like.