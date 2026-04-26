using System;

namespace Ejercicio_5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese un mes:");
            string mes = Console.ReadLine().ToLower();

            int numero;

            switch (mes)
            {
                case "enero":
                    numero = 1;
                    break;
                case "febrero":
                    numero = 2;
                    break;
                case "marzo":
                    numero = 3;
                    break;
                case "abril":
                    numero = 4;
                    break;
                case "mayo":
                    numero = 5;
                    break;
                case "junio":
                    numero = 6;
                    break;
                case "julio":
                    numero = 7;
                    break;
                case "agosto":
                    numero = 8;
                    break;
                case "septiembre":
                    numero = 9;
                    break;
                case "octubre":
                    numero = 10;
                    break;
                case "noviembre":
                    numero = 11;
                    break;
                case "diciembre":
                    numero = 12;
                    break;
                default:
                    Console.WriteLine("Mes inválido");
                    return;
            }

            Console.WriteLine($"{mes} {numero}");

            Console.ReadKey();

        }
    }
}