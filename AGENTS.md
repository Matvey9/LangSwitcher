# AGENTS.md

Rules for AI agents working on this project.
Read [README.md](README.md) first: what the app does, code layout, what to change where, known limitations.

## Main rule

This is a small personal tool for one person, not a product. Keep the code small and simple.
- Abstractions only where they genuinely make changes easier. No layers,
  "future-proof" interfaces, DI, factories, etc.
- Anything someone may want to change is a constant in `Config.cs`, in one place.
- The language switching method changes only in `Languages.SwitchTo`.
- Don't add features nobody asked for. Ideas for the future live only in `docs/IDEAS.md`,
  nowhere else; don't implement them unless asked.
- Don't "fix" the known limitations from the README unless asked.
- Don't bloat the documentation: README fits on one screen, no duplication between files.

## Hard constraints

- Windows 11 Home 23H2 (build 22631). The OS must not be upgraded — solutions must work on it.
- No third-party programs or libraries. No AutoHotkey.
- C# on the built-in .NET Framework 4.8, compiler
  `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe` — that is **C# 5**:
  no `$"..."`, `?.`, `nameof`, expression-bodied members (`=>`), `using static`.
- Don't change Windows language settings: only read the language list and switch the active window.
- Code comments are in Russian, short, about "why" rather than "what".

## Build

- Every `.cs` in the folder root goes into the build — don't put extra `.cs` files here (tests, drafts).
- Don't run `build.cmd` through a tool that waits for output to end: because of `start` at the end
  the command may hang. Instead: `taskkill /im LangSwitcher.exe /f`, then the same `csc.exe`
  call as in `build.cmd`, then start the `.exe` separately (e.g. `Start-Process`).

## Testing

- The hook ignores programmatically sent keystrokes (`LLKHF_INJECTED`), so an agent cannot test
  the hotkey — the user tests it manually.
- The menu and icon look can be checked without a screen: a temporary program outside the project
  folder uses reflection to create `LangSwitcher.App` / call `LangSwitcher.TrayIcon.Create`
  and saves the result to PNG (`DrawToBitmap`).