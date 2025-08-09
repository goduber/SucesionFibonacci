// Ejecutar la sucesión de Fibonacci hasta un número dado
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SucesionFibonacci
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese un número para calcular la sucesión de Fibonacci:");
            if (int.TryParse(Console.ReadLine(), out int n) && n >= 0)
            {
                var fibonacci = CalcularFibonacci(n);
                Console.WriteLine($"La sucesión de Fibonacci hasta {n} es: {string.Join(", ", fibonacci)}");
            }
            else
            {
                Console.WriteLine("Por favor, ingrese un número entero no negativo.");
            }
        }
        static IEnumerable<int> CalcularFibonacci(int n)
        {
            int a = 0, b = 1;
            for (int i = 0; i <= n; i++)
            {
                yield return a;
                int temp = a;
                a = b;
                b = temp + b;
            }
        }
    }
}
