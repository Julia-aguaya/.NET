using System;

namespace Iteracion
{
    public class Iteracion
    {
        static void Main(string[] args)
        {
            int cantIteraciones = 5;
            string[] textos = new string[cantIteraciones];

            for (int i = 0; i < cantIteraciones; i++)
            {
                Console.WriteLine("Ingrese texto:");
                textos[i] = Console.ReadLine();
            }

            Console.WriteLine("Resultados en orden inverso:");
            for (int j = cantIteraciones - 1; j >= 0; j--)
            {
                Console.WriteLine(textos[j]);
            }

        }
       
    }
}