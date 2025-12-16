using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EgysegTeszt_BerekBarnabas
{
    public class Rectangle
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("A téglalap egyik oldala: ");
                double width = Convert.ToDouble(Console.ReadLine());

                Console.Write("A téglalap másik oldala: ");
                double height = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine($"A téglalap területe: {Rectangle.CalculateArea(width, height)}");
            }
            catch (Exception exception)
            {
                Console.WriteLine($"Hiba történt: {exception.Message}");
            }

            Console.ReadKey();
        }

        public static double CalculateArea(double width, double height)
        {
            if (width < 0 || height < 0)
            {
                throw new ArgumentException("Az oldalak hossza nem lehet negatív!");
            }

            return width * height;
        }
    }
}

