using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_praktika_12
{
    internal class Calculator1
    {
       public static int Plus(int x, int y)
       {
            return x + y;
       }
        public static int Minus(int x, int y) 
        { return x - y; }
        public static int Proizv(int x, int y)
            { return x * y; }
        public static double Del(double x, double y)
        {
            if (y < 0)
            {
                Console.WriteLine("Ошибка. Делитель не может быть меньше 0.");
                return 0;
            }
            else
            {
                return x / y;
            }
        }
    }
}
