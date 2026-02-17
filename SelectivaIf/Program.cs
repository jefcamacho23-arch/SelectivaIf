using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelectivaIf
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ejemplos de selectivas: if, if-else, switch-case\n");

            IfExample();
            IfElseExample();
            SwitchExample();

            Console.WriteLine("\nPresione una tecla para salir...");
            Console.ReadKey();
        }

        // Ejemplo simple de 'if' (sin else): sólo ejecuta el bloque si la condición es true.
        private static void IfExample()
        {
            int number = 3;
            Console.WriteLine($"If example: number = {number}");
            if (number % 2 == 0)
            {
                Console.WriteLine("El número es par.");
            }
        }

        // Ejemplo de 'if-else': elige entre dos caminos mutuamente excluyentes.
        private static void IfElseExample()
        {
            int edad = 15;
            Console.WriteLine($"\nIf-Else example: edad = {edad}");
            if (edad >= 18)
            {
                Console.WriteLine("Es mayor de edad.");
            }
            else
            {
                Console.WriteLine("Es menor de edad.");
            }
        }

        // Ejemplo de 'switch-case': selecciona según el valor de una variable.
        private static void SwitchExample()
        {
            int opcion = 2;
            Console.WriteLine($"\nSwitch example: opcion = {opcion}");
            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Opción 1 seleccionada.");
                    break;
                case 2:
                    Console.WriteLine("Opción 2 seleccionada.");
                    break;
                case 3:
                    Console.WriteLine("Opción 3 seleccionada.");
                    break;
                default:
                    Console.WriteLine("Opción desconocida.");
                    break;
            }
        }
    }
}
