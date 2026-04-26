using System;

namespace Ejercicio_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese la cantidad de términos:");
            int n = int.Parse(Console.ReadLine());

            int a = 0;
            int b = 1;
            int suma = 0;

            for (int i = 0; i < n; i++)
            {
                suma += a;

                int siguiente = a + b;

                a = b;
                b = siguiente;
            }

            Console.WriteLine("La suma de la serie de Fibonacci hasta el término " + n + " es: " + suma);

            Console.ReadKey();

        }
    }
}