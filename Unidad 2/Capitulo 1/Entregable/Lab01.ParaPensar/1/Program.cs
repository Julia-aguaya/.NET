using System;
    namespace Ejercicio_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese un número:");
            int numero1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingrese otro número:");
            int numero2 = Convert.ToInt32(Console.ReadLine());

            int resultado = numero1 + numero2;
            Console.WriteLine("El resultado de la suma es: " + resultado);
        }
        
    }
}
