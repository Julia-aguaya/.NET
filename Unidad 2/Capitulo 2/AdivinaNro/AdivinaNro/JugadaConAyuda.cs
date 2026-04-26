using System;

namespace AdivinaNro
{
    internal class JugadaConAyuda : Jugada
    {
        public JugadaConAyuda(int maxNumero) : base(maxNumero)
        {
        }

        public override void Comparar(int numeroIngresado)
        {
            base.Comparar(numeroIngresado);

            if (!Adivino)
            {
                int diferencia = Math.Abs(numeroIngresado - Numero);

                if (diferencia >= 100)
                {
                    Console.WriteLine("Estás muy lejos.");
                }
                else if (diferencia <= 5)
                {
                    Console.WriteLine("Estás cerca.");
                }
                else
                {
                    Console.WriteLine("Estás a una distancia intermedia.");
                }
            }
        }
    }
}