
using System;
using System.Collections.Generic;
using System.Linq;

namespace Actividad_mayor_o_menor_de_edad
{
    internal class Persona
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {

            int cantidad = LeerEnteroValido("Ingresa la cantidad de personas a clasificar: ");

            List<Persona> listaPersonas = new List<Persona>();

            for (int i = 1; i <= cantidad; i++)
            {
                Console.Write($"\nNombre de la persona {i}: ");
                string nombre = Console.ReadLine();

                int edad = LeerEnteroValido($"Edad de {nombre}: ");

                listaPersonas.Add(new Persona { Nombre = nombre, Edad = edad });
            }

            MostrarResultados(listaPersonas);
        }

        static int LeerEnteroValido(string mensaje)
        {
            int resultado;
            while (true)
            {
                Console.Write(mensaje);
                string entrada = Console.ReadLine();

                if (int.TryParse(entrada, out resultado) && resultado >= 0)
                {
                    return resultado;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("¡Error! Debes ingresar un número entero positivo.");
                Console.ResetColor();
            }
        }

        static void MostrarResultados(List<Persona> lista)
        {
            Console.WriteLine("\n==============================");
            var mayores = lista.Where(p => p.Edad >= 18);
            var menores = lista.Where(p => p.Edad < 18);

            Console.WriteLine("-- Personas Mayores --");
            foreach (var p in mayores) Console.WriteLine($"{p.Nombre} ({p.Edad} años)");

            Console.WriteLine("\n-- Personas Menores --");
            foreach (var p in menores) Console.WriteLine($"{p.Nombre} ({p.Edad} años)");
        }
    }
}
