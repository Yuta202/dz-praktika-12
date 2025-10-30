using dz_praktika_12;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
internal class Program
{
     static void Main(string[] args)
     {
      //задание 1
        int result = Calculator1.Plus(10, 8);
        Console.WriteLine($"10 + 8 = {result}");
       int result1 = Calculator1.Minus(10, 8);
        Console.WriteLine($"10 - 8 = {result1}");
       int result2 = Calculator1.Proizv(10, 8);
        Console.WriteLine($"10 * 8 = {result2}"); 
        double result3 = Calculator1.Del(10, 5);
        Console.WriteLine($"10 / 8 = {result3}");
        //задание 2
        ProgramConfig.ShowInfo();
        // задание 3
        ObjectCounter obj1 = new ObjectCounter();
        ObjectCounter obj2 = new ObjectCounter();
        ObjectCounter obj3 = new ObjectCounter();
        ObjectCounter.ShowInfo();
        // задание 4
        Book b = new Book(154876 , "хроники безносого", "Волондеморт");
        b.Info();
        // задание 5
        Settings.Get();
       


    }
}
