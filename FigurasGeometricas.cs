using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea2
{
    internal class FigurasGeometricas
    {
        private List<figura> GrupoFiguras;
        float opcion;
        float Variable1, Variable2;
        string nombre;
        public void ejecutar()
        {
            testeoFiguras();
        }
        private void testeoFiguras()
        {
            GrupoFiguras = new List<figura>();
            bool salir=false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("que figura quieres agregar?");
                Console.WriteLine("1.triangulo");
                Console.WriteLine("2.cuadrado");
                Console.WriteLine("3.circulo");
                Console.WriteLine("4.rectangulo");
                Console.WriteLine("5.figuras que hay");
                Console.WriteLine("6.salir");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("escribe el nombre de la figura");
                        nombre = Console.ReadLine();
                        Console.WriteLine("escribe la base");
                        Variable1 = float.Parse(Console.ReadLine());
                        Console.WriteLine("escribe el altura");
                        Variable2 = float.Parse(Console.ReadLine());
                        GrupoFiguras.Add(new triangulo($"{nombre}", Variable1, Variable2));
                        break;
                    case 2:
                        Console.WriteLine("escribe el nombre de la figura");
                        nombre = Console.ReadLine();
                        Console.WriteLine("escribe el lado");
                        Variable1 = float.Parse(Console.ReadLine());
                        GrupoFiguras.Add(new cuadrado($"{nombre}", Variable1));
                        break;
                    case 3:
                        Console.WriteLine("escribe el nombre de la figura");
                        nombre = Console.ReadLine();
                        Console.WriteLine("escribe el radio");
                        Variable1 = float.Parse(Console.ReadLine());
                        GrupoFiguras.Add(new circulo($"{nombre}", Variable1));
                        break;
                    case 4:
                        Console.WriteLine("escribe el nombre de la figura");
                        nombre = Console.ReadLine();
                        Console.WriteLine("escribe la base");
                        Variable1 = float.Parse(Console.ReadLine());
                        Console.WriteLine("escribe el altura");
                        Variable2 = float.Parse(Console.ReadLine());
                        GrupoFiguras.Add(new rectangulo($"{nombre}", Variable1, Variable2));
                        break;
                    case 5:
                        foreach (figura FIGURA in GrupoFiguras)
                        {
                            Console.WriteLine($"{FIGURA.Nombre}----{FIGURA.obtenerArea()}");
  
                        }
                        Console.ReadLine();
                        break;
                    case 6:
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("no existe esa opcion");
                        break;
                }

                Console.WriteLine();
            }

           
        }

    }
}
