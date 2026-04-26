using System;

namespace Ejercicio_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string claveCorrecta = "1234";
            int intentos = 0;
            bool acceso = false;

            while (intentos < 4)
            {
                intentos++;

                Console.WriteLine("Introduzca clave:");
                string clave = Console.ReadLine();

                if (clave == claveCorrecta)
                {
                    Console.WriteLine("Clave correcta");
                    acceso = true;
                    break;
                }
                else
                {
                    Console.WriteLine("Clave incorrecta");
                }
            }

            if (!acceso)
            {
                Console.WriteLine("Se alcanzó el número máximo de intentos.");
            }

            Console.ReadKey();
        }
    }
}
