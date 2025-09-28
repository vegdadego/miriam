using System;
using ArreglosApp.Controllers;

namespace ArreglosApp
{
    /// <summary>
    /// Clase principal del programa que maneja la ejecución de la aplicación de arreglos
    /// </summary>
    class Program
    {
        /// <summary>
        /// Punto de entrada principal de la aplicación
        /// </summary>
        /// <param name="args">Argumentos de línea de comandos</param>
        static void Main(string[] args)
        {
            Console.WriteLine("=== APLICACIÓN DE EJERCICIOS CON ARREGLOS ===");
            Console.WriteLine("Desarrollado para resolver ejercicios de matrices y arreglos");
            Console.WriteLine();

            var menu = new Menu();
            menu.MostrarMenu();
        }
    }
}
