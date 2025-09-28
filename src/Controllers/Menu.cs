using System;
using ArreglosApp.Services;

namespace ArreglosApp.Controllers
{
    /// <summary>
    /// Clase que maneja el menú principal de la aplicación
    /// </summary>
    public class Menu
    {
        private readonly Ejercicio1 ejercicio1;
        private readonly Ejercicio2 ejercicio2;
        private readonly Ejercicio3 ejercicio3;
        private readonly Ejercicio4 ejercicio4;

        /// <summary>
        /// Constructor de la clase Menu
        /// </summary>
        public Menu()
        {
            ejercicio1 = new Ejercicio1();
            ejercicio2 = new Ejercicio2();
            ejercicio3 = new Ejercicio3();
            ejercicio4 = new Ejercicio4();
        }

        /// <summary>
        /// Muestra el menú principal y maneja la navegación
        /// </summary>
        public void MostrarMenu()
        {
            bool continuar = true;

            while (continuar)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("=== MENÚ PRINCIPAL ===");
                    Console.WriteLine("1. Contar ceros por renglón de una matriz");
                    Console.WriteLine("2. Verificar si una matriz es un cuadrado mágico");
                    Console.WriteLine("3. Operaciones entre dos matrices 2x2");
                    Console.WriteLine("4. Crear matriz cuadrada con 1 en diagonal principal y 0 en el resto");
                    Console.WriteLine("5. Salir");
                    Console.WriteLine();
                    Console.Write("Seleccione una opción (1-5): ");

                    string opcion = Console.ReadLine();

                    switch (opcion)
                    {
                        case "1":
                            Console.Clear();
                            ejercicio1.Ejecutar();
                            break;
                        case "2":
                            Console.Clear();
                            ejercicio2.Ejecutar();
                            break;
                        case "3":
                            Console.Clear();
                            ejercicio3.Ejecutar();
                            break;
                        case "4":
                            Console.Clear();
                            ejercicio4.Ejecutar();
                            break;
                        case "5":
                            continuar = false;
                            Console.WriteLine("¡Gracias por usar la aplicación!");
                            break;
                        default:
                            Console.WriteLine("Opción no válida. Presione Enter para continuar...");
                            Console.ReadLine();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inesperado: {ex.Message}");
                    Console.WriteLine("Presione Enter para continuar...");
                    Console.ReadLine();
                }
            }
        }
    }
}
