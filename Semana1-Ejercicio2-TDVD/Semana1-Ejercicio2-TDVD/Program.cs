using Semana1_Ejercicio2_TDVD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_Ejercicio2_TDVD
{
    class Program
    {
        static void Main(string[] args)
        {
            bool continuar = true;

            Console.WriteLine("=== CALCULADORA DE ÁREAS DE FIGURAS GEOMÉTRICAS ===\n");

            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        CalcularAreaRectangulo();
                        break;
                    case "2":
                        CalcularAreaCirculo();
                        break;
                    case "3":
                        CalcularAreaTriangulo();
                        break;
                    case "4":
                        Console.WriteLine("\n¡Gracias por usar el programa!");
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("\n¡Opción no válida! Intente nuevamente.\n");
                        break;
                }

                if (continuar && opcion != "4")
                {
                    Console.Write("\n¿Desea calcular el área de otra figura? (S/N): ");
                    string respuesta = Console.ReadLine().ToUpper();

                    if (respuesta == "N" || respuesta == "NO")
                    {
                        Console.WriteLine("\n¡Gracias por usar el programa!");
                        continuar = false;
                    }
                    else
                    {
                        Console.WriteLine();
                    }
                }
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        static void MostrarMenu()
        {
            Console.WriteLine("--- MENÚ DE FIGURAS ---");
            Console.WriteLine("1. Rectángulo");
            Console.WriteLine("2. Círculo");
            Console.WriteLine("3. Triángulo");
            Console.WriteLine("4. Salir");
            Console.Write("\nSeleccione la figura que desea operar: ");
        }

        static void CalcularAreaRectangulo()
        {
            Console.WriteLine("\n=== RECTÁNGULO ===");

            double baseRect = LeerNumeroPositivo("Ingrese la base del rectángulo: ");
            double altura = LeerNumeroPositivo("Ingrese la altura del rectángulo: ");

            Rectangulo rectangulo = new Rectangulo(baseRect, altura);

            double area = rectangulo.CalcularArea();

            Console.WriteLine("\n--- RESULTADO ---");
            Console.WriteLine($"Base: {rectangulo.Base}");
            Console.WriteLine($"Altura: {rectangulo.Altura}");
            Console.WriteLine($"Área del rectángulo: {area:F2}");
        }

        static void CalcularAreaCirculo()
        {
            Console.WriteLine("\n=== CÍRCULO ===");

            double radio = LeerNumeroPositivo("Ingrese el radio del círculo: ");

            Circulo circulo = new Circulo(radio);

            double area = circulo.CalcularArea();

            Console.WriteLine("\n--- RESULTADO ---");
            Console.WriteLine($"Radio: {circulo.Radio}");
            Console.WriteLine($"Área del círculo: {area:F2}");
            Console.WriteLine($"(π = {Math.PI:F4})");
        }

        static void CalcularAreaTriangulo()
        {
            Console.WriteLine("\n=== TRIÁNGULO ===");

            double baseTriangulo = LeerNumeroPositivo("Ingrese la base del triángulo: ");
            double altura = LeerNumeroPositivo("Ingrese la altura del triángulo: ");

            Triangulo triangulo = new Triangulo(baseTriangulo, altura);

            double area = triangulo.CalcularArea();

            Console.WriteLine("\n--- RESULTADO ---");
            Console.WriteLine($"Base: {triangulo.Base}");
            Console.WriteLine($"Altura: {triangulo.Altura}");
            Console.WriteLine($"Área del triángulo: {area:F2}");
        }

        static double LeerNumeroPositivo(string mensaje)
        {
            double numero;

            do
            {
                Console.Write(mensaje);
                while (!double.TryParse(Console.ReadLine(), out numero))
                {
                    Console.Write("Por favor, ingrese un número válido: ");
                }

                if (numero <= 0)
                {
                    Console.WriteLine("¡Error! El número debe ser positivo y mayor que cero.");
                }

            } while (numero <= 0);

            return numero;
        }
    }
}
