using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace LangSwitcher
{
    // Значок в трее — глобус, нарисованный кодом, без отдельного .ico-файла.
    // Линии выровнены по пикселям, чтобы на 16–24 px глобус был чётким, а не размытым.
    static class TrayIcon
    {
        public static Icon Create(int size, Color color)
        {
            using (var bmp = new Bitmap(size, size))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                using (var pen = new Pen(color, size >= 32 ? 2 : 1))
                {
                    float c = (size - 1) / 2f;     // центр (целые координаты — центры пикселей)
                    float r = c - 0.5f;            // радиус контура
                    float rx = r * 0.45f;          // полуширина меридиана

                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawEllipse(pen, c - r, c - r, 2 * r, 2 * r);       // контур
                    g.DrawEllipse(pen, c - rx, c - r, 2 * rx, 2 * r);     // меридиан

                    g.SmoothingMode = SmoothingMode.None;                 // прямые — без сглаживания, ровно по пикселям
                    HorizontalLine(g, pen, c, r, 0);                      // экватор
                    HorizontalLine(g, pen, c, r, -r * 0.55f);             // параллели
                    HorizontalLine(g, pen, c, r, r * 0.55f);
                }
                // Значок создаётся один раз за запуск, поэтому дескриптор не освобождаем.
                return Icon.FromHandle(bmp.GetHicon());
            }
        }

        // Горизонтальная линия внутри круга на высоте dy от центра.
        static void HorizontalLine(Graphics g, Pen pen, float c, float r, float dy)
        {
            float y = (float)Math.Round(c + dy);
            float d = y - c;
            float half = (float)Math.Sqrt(Math.Max(0, r * r - d * d)) - 0.5f;
            g.DrawLine(pen, (float)Math.Round(c - half), y, (float)Math.Round(c + half), y);
        }
    }
}
