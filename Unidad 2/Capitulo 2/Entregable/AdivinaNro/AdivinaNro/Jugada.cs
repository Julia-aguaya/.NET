using System;

namespace AdivinaNro
{
    internal class Jugada
    {
        private bool _adivino;
        private int _intentos;
        private int _numero;

        public bool Adivino
        {
            get { return _adivino; }
        }

        public int Intentos
        {
            get { return _intentos; }
        }

        public int Numero
        {
            get { return _numero; }
            private set { _numero = value; }
        }

        public Jugada(int maxNumero)
        {
            Random rnd = new Random();
            Numero = rnd.Next(maxNumero);

            _intentos = 0;
            _adivino = false;
        }

        // 🔥 IMPORTANTE: virtual
        public virtual void Comparar(int numeroIngresado)
        {
            _intentos++;

            if (numeroIngresado == Numero)
            {
                _adivino = true;
                Console.WriteLine("¡Correcto! Adivinaste el número.");
            }
            else if (numeroIngresado < Numero)
            {
                Console.WriteLine("El número es mayor.");
            }
            else
            {
                Console.WriteLine("El número es menor.");
            }
        }
    }
}