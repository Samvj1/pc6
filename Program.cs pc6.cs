using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prac6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int MAX = 30;
            int[] notas = new int[MAX];
            int cantidad = 0;
            int opcion;

            do
            {
                LibreriaMensajes.MostrarMenu();
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese la nota (0-20): ");
                        int nuevaNota = int.Parse(Console.ReadLine());
                        LibreriaNotas.InsertarNota(ref notas, ref cantidad, nuevaNota);
                        break;

                    case 2:
                        LibreriaNotas.MostrarNotas(notas, cantidad);
                        break;

                    case 3:
                        Console.Write("Ingrese la posición a buscar (0 a {0}): ", cantidad - 1);
                        int pos = int.Parse(Console.ReadLine());
                        int resultado = LibreriaNotas.BuscarNota(notas, cantidad, pos);
                        if (resultado != -1)
                            Console.WriteLine("Nota encontrada en posición {0}: {1}", pos, resultado);
                        else
                            LibreriaMensajes.MensajeError("Posición inválida.");
                        break;

                    case 4:
                        Console.Write("Ingrese la posición a modificar: ");
                        int posMod = int.Parse(Console.ReadLine());
                        Console.Write("Ingrese la nueva nota: ");
                        int nueva = int.Parse(Console.ReadLine());
                        LibreriaNotas.ModificarNota(ref notas, cantidad, posMod, nueva);
                        break;

                    case 5:
                        Console.Write("Ingrese la nueva nota a insertar: ");
                        int notaIns = int.Parse(Console.ReadLine());
                        LibreriaNotas.InsertarNota(ref notas, ref cantidad, notaIns);
                        break;

                    case 6:
                        double promedio = LibreriaNotas.CalcularPromedio(notas, cantidad);
                        Console.WriteLine("El promedio de notas es: {0:F2}", promedio);
                        break;

                    case 7:
                        LibreriaMensajes.Despedida();
                        break;

                    default:
                        LibreriaMensajes.MensajeError("Opción no válida.");

                        break;
                }


            } while (opcion != 7);
        }
    }
}

                
            

