using System;

namespace ParaPensar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese cantidad de filas:");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                // Espacios
                for (int j = 1; j <= n - i; j++)
                {
                    Console.Write(" ");
                }

                // Asteriscos
                for (int k = 1; k <= (2 * i - 1); k++)
                {
                    Console.Write("*");
                }

                Console.WriteLine(); // salto de línea
            }

            Console.ReadKey();
        }
    }
}