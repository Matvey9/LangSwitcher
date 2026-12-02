using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace LangSwitcher
{
    // Ловит сочетание клавиш через низкоуровневый хук клавиатуры.
    // Клавиши не перехватываются: дальше в систему они проходят как обычно,
    // поэтому сочетания программ вроде Alt+Shift+стрелки продолжают работать.
    class KeyboardHook : IDisposable
    {
        public event Action Pressed;

        readonly HashSet<Keys> combo;
        readonly HashSet<Keys> down = new HashSet<Keys>();
        readonly Native.LowLevelKeyboardProc proc; // держим ссылку, иначе сборщик мусора удалит делегат
        readonly SynchronizationContext ui;
        IntPtr handle;
        bool armed; // сочетание нажато, и ничего лишнего пока не было

        public KeyboardHook(Keys[] keys)
        {
            combo = new HashSet<Keys>(keys);
            ui = SynchronizationContext.Current;
            proc = HookProc;
            handle = Native.SetWindowsHookEx(Native.WH_KEYBOARD_LL, proc, Native.GetModuleHandle(null), 0);
            if (handle == IntPtr.Zero)
                throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                var info = (Native.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Native.KBDLLHOOKSTRUCT));
                bool injected = (info.flags & Native.LLKHF_INJECTED) != 0; // нажатия от других программ не считаем
                if (!injected)
                {
                    int msg = wParam.ToInt32();
                    OnKey((Keys)info.vkCode, msg == Native.WM_KEYDOWN || msg == Native.WM_SYSKEYDOWN);
                }
            }
            return Native.CallNextHookEx(handle, nCode, wParam, lParam);
        }

        void OnKey(Keys key, bool isDown)
        {
            if (isDown)
            {
                ForgetReleasedKeys(key);
                down.Add(key);
                if (!combo.Contains(key))
                    armed = false;               // посторонняя клавиша — отмена
                else if (down.SetEquals(combo))
                    armed = true;                // нажато ровно сочетание
            }
            else
            {
                down.Remove(key);
                if (armed && combo.Contains(key))
                {
                    armed = false;
                    // Работу делаем после выхода из хука: хук должен возвращаться мгновенно.
                    ui.Post(delegate { var handler = Pressed; if (handler != null) handler(); }, null);
                }
            }
        }

        // Отпускание клавиши иногда не доходит до хука (экран блокировки, окно UAC).
        // Перед каждым нажатием убираем из списка клавиши, которые на самом деле уже отпущены.
        void ForgetReleasedKeys(Keys current)
        {
            down.RemoveWhere(k => k != current && (Native.GetAsyncKeyState((int)k) & 0x8000) == 0);
        }

        public void Dispose()
        {
            if (handle != IntPtr.Zero)
            {
                Native.UnhookWindowsHookEx(handle);
                handle = IntPtr.Zero;
            }
        }
    }
}
