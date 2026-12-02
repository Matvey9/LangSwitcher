using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

namespace LangSwitcher
{
    // Значок в трее, меню с галочками и связка всего вместе.
    class App : ApplicationContext
    {
        // Если меню закрылось меньше этого времени назад, клик по значку его не открывает (см. BuildMenu).
        const int ReopenGuardMs = 300;

        readonly NotifyIcon tray;
        readonly KeyboardHook hook;
        readonly HashSet<int> enabled = Settings.LoadEnabled(); // коды отмеченных языков
        int menuClosedAt;                                       // Environment.TickCount при закрытии меню

        App()
        {
            tray = new NotifyIcon();
            tray.Icon = TrayIcon.Create(SystemInformation.SmallIconSize.Width, Config.IconColor);
            tray.Text = Config.AppName;
            tray.ContextMenuStrip = BuildMenu();
            tray.MouseUp += OnTrayMouseUp;
            tray.Visible = true;

            hook = new KeyboardHook(Config.Hotkey);
            hook.Pressed += OnHotkey;
        }

        // ---------- Переключение ----------

        void OnHotkey()
        {
            List<Lang> cycle = EnabledLanguages();
            if (cycle.Count == 0) return;
            Languages.SwitchTo(Languages.Next(cycle, Languages.Current()));
        }

        // Установленные языки с галочкой, в порядке Windows.
        List<Lang> EnabledLanguages()
        {
            return Languages.Installed().FindAll(l => enabled.Contains(l.Id));
        }

        void Toggle(int id)
        {
            if (enabled.Contains(id))
            {
                if (EnabledLanguages().Count <= 1) return; // последний отмеченный язык не снимаем
                enabled.Remove(id);
            }
            else
            {
                enabled.Add(id);
            }
            Settings.SaveEnabled(enabled);
        }

        // ---------- Меню ----------

        ContextMenuStrip BuildMenu()
        {
            var menu = new ContextMenuStrip();
            // Зеркальное меню — чтобы стандартные квадратики с галочками были справа, ближе к значку.
            menu.RightToLeft = RightToLeft.Yes;
            menu.Renderer = new LeftTextRenderer();
            FillMenu(menu); // пустое меню WinForms не открывает, поэтому заполняем сразу

            menu.Opening += (s, e) =>
            {
                // Клик по значку при открытом меню: меню закрывается уже на нажатии кнопки мыши,
                // а на отпускании открылось бы снова. Поэтому сразу после закрытия не открываем.
                if (unchecked(Environment.TickCount - menuClosedAt) < ReopenGuardMs) { e.Cancel = true; return; }
                FillMenu(menu);
            };
            menu.Opened += delegate { menu.Top -= Config.MenuLift; };
            menu.Closed += delegate { menuClosedAt = Environment.TickCount; };
            return menu;
        }

        // Меню пересобирается при каждом открытии, поэтому список языков в нём всегда актуальный.
        // Пункта Exit нет намеренно: закрыть программу — build.cmd (сам перезапускает) или Диспетчер задач.
        void FillMenu(ContextMenuStrip menu)
        {
            while (menu.Items.Count > 0) menu.Items[0].Dispose();

            foreach (Lang lang in Languages.Installed())
            {
                int id = lang.Id;
                var item = new ToolStripMenuItem(lang.Name);
                item.Checked = enabled.Contains(id);
                item.Click += delegate { Toggle(id); };
                menu.Items.Add(item);
            }
        }

        // Меню открывается и по левому клику. У NotifyIcon для этого нет публичного метода,
        // поэтому вызываем его внутренний ShowContextMenu — стандартный приём для WinForms.
        void OnTrayMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            MethodInfo show = typeof(NotifyIcon).GetMethod("ShowContextMenu", BindingFlags.Instance | BindingFlags.NonPublic);
            if (show != null) show.Invoke(tray, null);
        }

        // ---------- Запуск и выход ----------

        // Выход по завершении сеанса Windows: убираем хук и значок, чтобы не остался «мёртвый» значок.
        protected override void ExitThreadCore()
        {
            hook.Dispose();
            tray.Visible = false;
            tray.Dispose();
            base.ExitThreadCore();
        }

        [STAThread]
        static void Main()
        {
            bool isFirst;
            using (new Mutex(true, @"Local\" + Config.AppName, out isFirst))
            {
                if (!isFirst) return; // уже запущен
                Native.SetProcessDPIAware(); // чёткий значок и меню при масштабе экрана 125% и выше
                Application.EnableVisualStyles();
                SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
                Application.Run(new App());
            }
        }
    }

    // Меню зеркальное, чтобы галочки были справа. Этот рендерер возвращает тексту
    // обычный вид: слева направо и по левому краю.
    class LeftTextRenderer : ToolStripProfessionalRenderer
    {
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextFormat = (e.TextFormat & ~(TextFormatFlags.Right | TextFormatFlags.HorizontalCenter | TextFormatFlags.RightToLeft))
                           | TextFormatFlags.Left;
            base.OnRenderItemText(e);
        }
    }
}