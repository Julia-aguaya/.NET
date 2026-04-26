using System;

namespace ParaPensar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese la cantidad de pares de primos gemelos que desea ver:");
            int n = int.Parse(Console.ReadLine());

            int contador = 0;
            int numero = 2;

            while (contador < n)
            {
                if (EsPrimo(numero) && EsPrimo(numero + 2))
                {
                    Console.WriteLine($"Par primo gemelo {contador + 1}: {numero} y {numero + 2}");
                    contador++;
                }

                numero++;
            }

            Console.ReadKey();
        }

        static bool EsPrimo(int num)
        {
            if (num < 2)
                return false;

            for (int i = 2; i < num; i++)
            {
                if (num % i == 0)
                    return false;
            }

            return true;
        }
    }
}
