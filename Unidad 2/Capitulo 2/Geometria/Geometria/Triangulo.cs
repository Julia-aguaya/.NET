using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Geometria
{
    internal class Triangulo
    {
        private double m_base;
        private double m_altura;
    

        public double Base
            {
                get { return m_base; }
                set { m_base = value; }
            }

            public double Altura
            {
                get { return m_altura; }
                set { m_altura = value; }
            }

        public double CalcularPerimetro()
        {
            return 0;
        }

        public double CalcularSuperficie()
        {
            return (m_base * m_altura) / 2;
        }
    }
}
