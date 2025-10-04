using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_Ejercicio2_TDVD
{
    class Rectangulo
    {
        private double baseRect;
        private double altura;
               
        public Rectangulo(double baseRect, double altura)
        {
            this.baseRect = baseRect;
            this.altura = altura;
        }
                
        public double CalcularArea()
        {
            return baseRect * altura;
        }

        public double Base
        {
            get { return baseRect; }
        }

        public double Altura
        {
            get { return altura; }
        }
    }
}
