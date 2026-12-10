using System.Diagnostics;

namespace TeorieC2b251210
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Debug.WriteLine("jsem debug");
            Metoda1();
            Metoda2();

            Console.ReadKey();
        }

        static void Metoda1()
        {
            Console.WriteLine("Jsem metoda 1");
        }

        static void Metoda2()
        {
            Console.WriteLine("Jsem metoda 2");
        }
    }
}
