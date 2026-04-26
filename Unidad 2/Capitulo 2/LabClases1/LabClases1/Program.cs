using Clases;

namespace LabClases1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            A a1 = new A();
            a1.MostrarNombre();

            A a2 = new A("Julia");
            a2.MostrarNombre();

            a2.M1();
            a2.M2();
            a2.M3();

            // ----- CLASE B (HERENCIA) -----
            B b1 = new B();

            b1.MostrarNombre(); // heredado de A
            b1.M1();            // heredado
            b1.M2();            // heredado
            b1.M3();            // heredado
            b1.M4();            // propio de B

            Console.ReadKey();
        }
    }
}