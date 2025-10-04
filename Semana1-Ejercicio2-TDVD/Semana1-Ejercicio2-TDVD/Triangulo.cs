using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_Ejercicio2_TDVD
{
    class Triangulo
    {
        private double baseTriangulo;
        private double altura;

        public Triangulo(double baseTriangulo, double altura)
        {
            this.baseTriangulo = baseTriangulo;
            this.altura = altura;
        }

        public double CalcularArea()
        {
            return (baseTriangulo * altura) / 2;
        }

        public double Base
        {
            get { return baseTriangulo; }
        }
        public double Altura
        {
            get { return altura; }
        }
    }
}
