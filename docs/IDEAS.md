# Ideas for the future

None of this is required. Only worth doing if the project continues.

## Icon and menu

- [ ] **State-aware icon**. The icon changes, e.g. shows whether Hebrew is in the cycle.
- [ ] **Menu offset not in pixels**. `Config.MenuLift` is currently fixed pixels.
      Options: anchor the menu to the top edge of the taskbar (`Screen.WorkingArea`)
      so it always sits right above it; or define the offset in DPI-dependent units.
- [ ] **Icon color follows the Windows theme**. White on a dark taskbar, dark on a light one —
      read the theme from the registry (`SystemUsesLightTheme`) and redraw when it changes.
- [ ] **Menu stays open after clicking a language**. To toggle several check marks at once.
- [ ] **Windows 11-style flyout instead of the menu**. Dark, rounded corners,
      like the Quick Settings panel. Noticeably more code in WinForms.
- [ ] **Icon for the `.exe` itself**. The globe is drawn only in the tray; a file icon
      in Explorer needs an `.ico` and the `/win32icon` switch for `csc.exe`.
- [ ] **Hidden way to exit**. There is no Exit item on purpose. If needed —
      e.g. exit only on Shift+click or with a confirmation.

## Switching

- [ ] **Windows Settings search box**. Left Alt+Shift does not work there yet.
      See how Switchy 2.4.0 handles it (UWP/WinUI windows, open source, MIT):
      https://github.com/WoozyMasta/Switchy — change only `Languages.SwitchTo`.
- [ ] **Windows running as administrator**. Run LangSwitcher elevated
      via Task Scheduler.

## Development

- [ ] **Modern C#**. The built-in `csc.exe` only supports C# 5. If that gets limiting —
      install the .NET SDK and move to modern C#.