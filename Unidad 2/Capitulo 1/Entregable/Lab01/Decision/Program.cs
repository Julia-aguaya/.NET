using System;

    namespace Decision
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese un texto:");
            string inputTexto = Console.ReadLine();

            if (string.IsNullOrEmpty(inputTexto))
            {
                Console.WriteLine("No ingresó ningún texto. Fin del programa.");
                return;
            }

            Console.WriteLine("Seleccioná una opción:");
            Console.WriteLine("1- Mostrar en MAYÚSCULA");
            Console.WriteLine("2- Mostrar en minúscula");
            Console.WriteLine("3- Cantidad de caracteres");

            ConsoleKeyInfo opcion = Console.ReadKey();
            Console.WriteLine(); // Salto de línea después de la opción

            if (opcion.Key == ConsoleKey.D1 || opcion.Key == ConsoleKey.NumPad1)
            {
                Console.WriteLine("Texto en MAYÚSCULA: " + inputTexto.ToUpper());
            }
            else if (opcion.Key == ConsoleKey.D2 || opcion.Key == ConsoleKey.NumPad2)
            {
                Console.WriteLine("Texto en minúscula: " + inputTexto.ToLower());
            }
            else if (opcion.Key == ConsoleKey.D3 || opcion.Key == ConsoleKey.NumPad3)
            {
                Console.WriteLine("Cantidad de caracteres: " + inputTexto.Length);
            }
            else
            {
                Console.WriteLine("Opción no válida. Fin del programa.");
            }



        }
    }

}

namespace DecisionCase
{
    internal class Program2
    {
    static void Main(string[] args)
        {
            Console.WriteLine("Ingrese un texto:");
            string inputTexto = Console.ReadLine();

            if (string.IsNullOrEmpty(inputTexto))
            {
                Console.WriteLine("No ingresó ningún texto. Fin del programa.");
                return;
            }

            Console.WriteLine("Seleccioná una opción:");
            Console.WriteLine("1- Mostrar en MAYÚSCULA");
            Console.WriteLine("2- Mostrar en minúscula");
            Console.WriteLine("3- Cantidad de caracteres");

            ConsoleKeyInfo opcion = Console.ReadKey();
            Console.WriteLine(); // Salto de línea después de la opción

            switch (opcion.Key)
            {
                case ConsoleKey.D1:
                    Console.WriteLine("Texto en MAYÚSCULA: " + inputTexto.ToUpper());
                    break;
                case ConsoleKey.D2:
                    Console.WriteLine("Texto en minúscula: " + inputTexto.ToLower());
                    break;
                case ConsoleKey.D3:
                    Console.WriteLine("Cantidad de caracteres: " + inputTexto.Length);
                    break;
                default:
                    Console.WriteLine("Opción no válida. Fin del programa.");
                    break;
            }

        }


    }
}
