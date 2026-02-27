using System;
using System.Linq;
using DBLibrary;

namespace DBInit
{
    class Program
    {
        static void Main(string[] args)
        {
            // добавление данных
            using (ApplicationContext db = new ApplicationContext())
            Console.WriteLine("test"); 
        }
    }
}