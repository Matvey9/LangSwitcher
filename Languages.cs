using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

namespace LangSwitcher
{
    // Один установленный в Windows язык ввода (раскладка).
    class Lang
    {
        public readonly IntPtr Hkl;

        public Lang(IntPtr hkl) { Hkl = hkl; }

        // Код языка: 0x0409, 0x0419, 0x040D...
        public int Id { get { return (int)(Hkl.ToInt64() & 0xFFFF); } }

        public string Name
        {
            get
            {
                try { return CultureInfo.GetCultureInfo(Id).DisplayName; }
                catch (CultureNotFoundException) { return Id.ToString("X4"); }
            }
        }
    }

    // Всё общение с Windows про языки — здесь.
    static class Languages
    {
        public static List<Lang> Installed()
        {
            int count = Native.GetKeyboardLayoutList(0, null);
            var hkls = new IntPtr[count];
            Native.GetKeyboardLayoutList(count, hkls);
            return new List<Lang>(Array.ConvertAll(hkls, h => new Lang(h)));
        }

        // Язык активного окна, или null, если активного окна нет.
        public static Lang Current()
        {
            IntPtr window;
            uint thread = ForegroundThread(out window);
            return window == IntPtr.Zero ? null : new Lang(Native.GetKeyboardLayout(thread));
        }

        // Следующий язык из cycle после текущего. Если текущего в cycle нет — первый.
        public static Lang Next(List<Lang> cycle, Lang current)
        {
            int i = current == null ? -1 : cycle.FindIndex(l => l.Id == current.Id);
            return cycle[(i + 1) % cycle.Count];
        }

        // Единственное место, где выбран способ переключения.
        // Просим элемент с фокусом ввода (а если его не узнать — само активное окно) сменить язык.
        public static void SwitchTo(Lang lang)
        {
            IntPtr window;
            uint thread = ForegroundThread(out window);
            if (window == IntPtr.Zero) return;

            var info = new Native.GUITHREADINFO();
            info.cbSize = Marshal.SizeOf(info);
            IntPtr target = Native.GetGUIThreadInfo(thread, ref info) && info.hwndFocus != IntPtr.Zero
                ? info.hwndFocus
                : window;
            Native.PostMessage(target, Native.WM_INPUTLANGCHANGEREQUEST, IntPtr.Zero, lang.Hkl);
        }

        // Активное окно и его поток.
        static uint ForegroundThread(out IntPtr window)
        {
            window = Native.GetForegroundWindow();
            return window == IntPtr.Zero ? 0 : Native.GetWindowThreadProcessId(window, IntPtr.Zero);
        }
    }
}