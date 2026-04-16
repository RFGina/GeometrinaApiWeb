using GeometrinaApiWeb.Models;

namespace GeometrinaApiWeb.Logic
{
    public class Calculos2D
    {
        public double AreaCuadrado(double lado) 
        {
                return lado * lado;
        }

        public double PerimetroCuadrado(double lado)
        {
            return 4 * lado;
        }

        public double DiagonalCuadrado(double lado)
        {
            return Math.Sqrt(2) * lado;
        }

        public double AreaRectangulo(double b, double h)
        {
            return b * h;
        }
        public double PerimetroRectangulo(double b, double h)
        {
            return 2 * (b + h);
        }

        public double DiagonalRectangulo(double b, double h)
        {
            return Math.Sqrt(((b * b) + (h * h)));
        }

        public double AreaTriangulo(double b, double h)
        {
            return (b * h) / 2;
        }

        public double AreaCirculoR(double radio)
        {
            double pi = Math.PI;
            return pi * (radio * radio);
        }

        public double AreaCirculoD(double diametro)
        {
            double pi = Math.PI;
            return (pi * (diametro * diametro)) / 4;
        }

        public double Circuferencia(double radio)
        {
            double pi = Math.PI;
            return 2 * pi * radio;
        }

        public double CircunferenciaDiametro(double diametro)
        {
            return Math.PI * diametro;
        }


        public double AreaTrapecio(double bmayor, double bmenor, double h)
        {
            return (h * (bmayor + bmenor)) / 2;
        }
    
    }
}
