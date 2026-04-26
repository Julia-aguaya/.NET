using System;

namespace AdivinaNro
{
    internal class Juego
    {
        private int _record;

        public void ComenzarJuego()
        {
            do
            {
                Console.Clear();
                Console.WriteLine("Adivine el número");
                Console.WriteLine("-----------------");

                int maxNumero = PreguntarMaximo();
                Jugada jugada = new JugadaConAyuda(maxNumero);

                while (!jugada.Adivino)
                {
                    int numero = PreguntarNumero();
                    jugada.Comparar(numero);
                }

                Console.WriteLine("Intentos: " + jugada.Intentos);

                CompararRecord(jugada.Intentos);

            } while (Continuar());
        }

        public void CompararRecord(int intentos)
        {
            if (_record == 0 || intentos < _record)
            {
                _record = intentos;
                Console.WriteLine("¡Nuevo récord!");
            }

            Console.WriteLine("Récord actual: " + _record);
        }

        public bool Continuar()
        {
            Console.WriteLine("¿Desea jugar otra vez? (s/n)");
            string r = Console.ReadLine();

            return r.ToLower() == "s";
        }

        public int PreguntarMaximo()
        {
            return PedirNumero("Ingrese el número máximo:");
        }

        public int PreguntarNumero()
        {
            return PedirNumero("Ingrese un número:");
        }

        private int PedirNumero(string mensaje)
        {
            int numero;
            bool valido;

            do
            {
                Console.WriteLine(mensaje);
                string input = Console.ReadLine();

                valido = int.TryParse(input, out numero);

                if (!valido)
                {
                    Console.WriteLine("Ingrese un número válido");
                }

            } while (!valido);

            return numero;
        }
    }
}