using static System.Console;

namespace Clases
{
    public class A
    {
        public string NombreInstancia { get; set; }

        public A()
        {
            NombreInstancia = "Instancia por defecto";
        }
        public A(string nombre)
        {
            NombreInstancia = nombre;
        }

        public void MostrarNombre()
        {
            WriteLine($"El nombre de la instancia es: {NombreInstancia}");
        }

        public void M1()
        {
            WriteLine("Método M1 invocado");
        }

        public void M2()
        {
            WriteLine("Método M2 invocado");
        }

        public void M3()
        {
            WriteLine("Método M3 invocado");

        }
    }
}
