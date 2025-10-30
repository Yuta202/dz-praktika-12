using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_praktika_12
{
    internal class ObjectCounter
    {
        private static int count = 0;
        
        public ObjectCounter()
        {
            count++;
            Console.WriteLine($"Создан новый объект: {count}");
        }
        public static void ShowInfo()
        {
            Console.WriteLine($"Общее кол-во объектов: {count}");
        }

    }
}
