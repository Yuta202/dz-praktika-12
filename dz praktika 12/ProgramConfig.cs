using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_praktika_12
{
    internal class ProgramConfig
    {
        private const string version = "9.0.306";
        private const string name = "Шрек";
        public static void ShowInfo()
        {
            Console.WriteLine($"Версия программы: {version}");
            Console.WriteLine($"Разработчик: {name}");
        }
    }
}
