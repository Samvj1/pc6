using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prac6
{
    public class LibreriaNotas
    {
        
    public static int BuscarNota(int[] notas, int cantidad, int posicion)
        {
            if (posicion >= 0 && posicion < cantidad)
                return notas[posicion];
            else
                return -1;
        }

      
        public static double CalcularPromedio(int[] notas, int cantidad)
        {
            if (cantidad == 0) return 0;
            int suma = 0;
            for (int i = 0; i < cantidad; i++)
            {
                suma += notas[i];
            }
            return (double)suma / cantidad;
        }

        public static int ContarNotas(int[] notas, int cantidad)
        {
            return cantidad;
        }
        public static void MostrarNotas(int[] notas, int cantidad)
        {
            if (cantidad == 0)
            {
                Console.WriteLine("No hay notas registradas.");
                return;
            }

            Console.WriteLine("Listado de notas:");
            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine("Posición {0}: {1}", i, notas[i]);
            }
        }

        public static void ModificarNota(ref int[] notas, int cantidad, int posicion, int nuevaNota)
        {
            if (posicion >= 0 && posicion < cantidad && nuevaNota >= 0 && nuevaNota <= 20)
            {
                notas[posicion] = nuevaNota;
                Console.WriteLine("Nota modificada correctamente.");
            }
            else
            {
                Console.WriteLine("Posición o nota inválida.");
            }
        }

        public static void InsertarNota(ref int[] notas, ref int cantidad, int nuevaNota)
        {
            if (cantidad < notas.Length && nuevaNota >= 0 && nuevaNota <= 20)
            {
                notas[cantidad] = nuevaNota;
                cantidad++;
                Console.WriteLine("Nota registrada correctamente.");
            }
            else
            {
                Console.WriteLine("No se pudo insertar la nota (arreglo lleno o valor inválido).");
            }
        }    }
}
