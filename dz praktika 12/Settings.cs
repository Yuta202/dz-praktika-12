using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_praktika_12
{
    internal class Settings
    {
        private static readonly string file;
        static Settings()
        {
            file = "C:\\ProgramData\\MyApp\\config.json";
            Console.WriteLine($"Путь к файлу конфигурации инициализирован.");
        }
        public static void Get()
        {
            Console.WriteLine($"Путь к файлу конфигурации: {file}");
        }
    }
}
