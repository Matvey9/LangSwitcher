using System.Drawing;
using System.Windows.Forms;

namespace LangSwitcher
{
    // Всё, что может захотеться поменять, — здесь.
    static class Config
    {
        // Сочетание переключения. Срабатывает, когда все эти клавиши нажаты,
        // а затем одна из них отпущена, и между этим не нажималось ничего другого.
        // Примеры:
        //   { Keys.LMenu, Keys.LShiftKey }  — левый Alt + левый Shift
        //   { Keys.LMenu, Keys.RShiftKey }  — левый Alt + правый Shift
        //   { Keys.CapsLock }               — Caps Lock
        public static readonly Keys[] Hotkey = { Keys.LMenu, Keys.LShiftKey };

        // Языки, отмеченные по умолчанию (код языка Windows):
        //   0x0409 English (US), 0x0419 Russian, 0x040D Hebrew
        public static readonly int[] DefaultEnabled = { 0x0409, 0x0419 };

        // На сколько пикселей поднять меню над его обычным местом (0 — не поднимать).
        public const int MenuLift = 20;

        // Цвет значка в трее (белый — под тёмную панель задач).
        public static readonly Color IconColor = Color.White;

        public const string AppName = "LangSwitcher";
        public const string SettingsFile = "settings.ini";
    }
}
