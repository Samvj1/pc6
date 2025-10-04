using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prac6
{
    public class LibreriaMensajes
    {
        public static void MostrarMenu()
        {
            Console.WriteLine("\n=== MENÚ PRINCIPAL ===");
            Console.WriteLine("1. Registrar notas de los estudiantes.");
            Console.WriteLine("2. Mostrar todas las notas.");
            Console.WriteLine("3. Buscar una nota por posición.");
            Console.WriteLine("4. Modificar una nota existente.");
            Console.WriteLine("5. Insertar una nueva nota.");
            Console.WriteLine("6. Calcular el promedio.");
            Console.WriteLine("7. Salir.");
        }

     
        public static void MensajeError(string msg)
        {
            Console.WriteLine("ERROR: " + msg);
        }

        public static void Despedida()
        {
            Console.WriteLine("Gracias por usar el sistema. ¡Hasta pronto!");
        }
    }
}
