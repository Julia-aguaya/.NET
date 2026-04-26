using System;

namespace Ejercicio_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese un número entero:");
            int numero = int.Parse(Console.ReadLine());

            if (numero <= 0 || numero > 3999)
            {
                Console.WriteLine("Ingrese un número entre 1 y 3999.");
                return;
            }

            string romano = "";

            while (numero >= 1000)
            {
                romano += "M";
                numero -= 1000;
            }

            while (numero >= 900)
            {
                romano += "CM";
                numero -= 900;
            }

            while (numero >= 500)
            {
                romano += "D";
                numero -= 500;
            }

            while (numero >= 400)
            {
                romano += "CD";
                numero -= 400;
            }

            while (numero >= 100)
            {
                romano += "C";
                numero -= 100;
            }

            while (numero >= 90)
            {
                romano += "XC";
                numero -= 90;
            }

            while (numero >= 50)
            {
                romano += "L";
                numero -= 50;
            }

            while (numero >= 40)
            {
                romano += "XL";
                numero -= 40;
            }

            while (numero >= 10)
            {
                romano += "X";
                numero -= 10;
            }

            while (numero >= 9)
            {
                romano += "IX";
                numero -= 9;
            }

            while (numero >= 5)
            {
                romano += "V";
                numero -= 5;
            }

            while (numero >= 4)
            {
                romano += "IV";
                numero -= 4;
            }

            while (numero >= 1)
            {
                romano += "I";
                numero -= 1;
            }

            Console.WriteLine("Número romano: " + romano);
            Console.ReadKey();
        }
    }
}
