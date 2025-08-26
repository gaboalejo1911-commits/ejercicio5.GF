using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio5.GF
{
    class Program
    {
        static void Main(string[] args)
        {
            double bas, altura, area;
            Console.Write("Ingresa la base del triángulo: ");
            bas = double.Parse(Console.ReadLine());
            Console.Write("Ingresa la altura del triángulo: ");
            altura = double.Parse(Console.ReadLine());
            area = (bas * altura) / 2;
            Console.WriteLine("El área del triángulo es: " + area);
        }
    }
}
