using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Geometria
{
    public class Rectangulo : Poligono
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

        public override double CalcularPerimetro()
        {
            return 2 * (m_base + m_altura);
        }

        public override double CalcularSuperficie()
        {
            return m_base * m_altura;
        }
    }
}