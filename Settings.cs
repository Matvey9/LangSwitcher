using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace LangSwitcher
{
    // Отмеченные языки хранятся в settings.ini рядом с .exe, одной строкой:
    //   Enabled=0409,0419
    static class Settings
    {
        const string Key = "Enabled=";

        static string FilePath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Config.SettingsFile); }
        }

        public static HashSet<int> LoadEnabled()
        {
            try
            {
                foreach (string line in File.ReadAllLines(FilePath))
                {
                    if (!line.StartsWith(Key)) continue;
                    var result = new HashSet<int>();
                    foreach (string part in line.Substring(Key.Length).Split(','))
                    {
                        int id;
                        if (int.TryParse(part.Trim(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out id))
                            result.Add(id);
                    }
                    if (result.Count > 0) return result;
                }
            }
            catch (IOException) { }                  // файла нет — берём значения по умолчанию
            catch (UnauthorizedAccessException) { }
            return new HashSet<int>(Config.DefaultEnabled);
        }

        public static void SaveEnabled(IEnumerable<int> ids)
        {
            var parts = new List<string>();
            foreach (int id in ids) parts.Add(id.ToString("X4"));
            parts.Sort();
            try { File.WriteAllText(FilePath, Key + string.Join(",", parts) + Environment.NewLine); }
            catch (IOException) { }                  // не сохранилось — галочки всё равно действуют до выхода
            catch (UnauthorizedAccessException) { }
        }
    }
}
