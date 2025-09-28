using System;

namespace ArreglosApp.Services
{
    /// <summary>
    /// Clase que implementa el Ejercicio 4: Crear matriz cuadrada con 1 en diagonal principal y 0 en el resto
    /// </summary>
    public class Ejercicio4
    {
        /// <summary>
        /// Ejecuta el ejercicio 4
        /// </summary>
        public void Ejecutar()
        {
            Console.WriteLine("=== EJERCICIO 4: MATRIZ IDENTIDAD ===");
            Console.WriteLine();

            try
            {
                int tamaño = SolicitarTamañoMatriz();
                int[,] matrizIdentidad = CrearMatrizIdentidad(tamaño);

                Console.WriteLine();
                Console.WriteLine($"Matriz identidad de {tamaño}x{tamaño}:");
                MostrarMatriz(matrizIdentidad, tamaño);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine();
            Console.WriteLine("Presione Enter para regresar al menú principal...");
            Console.ReadLine();
        }

        /// <summary>
        /// Solicita al usuario el tamaño de la matriz cuadrada
        /// </summary>
        /// <returns>El tamaño de la matriz</returns>
        private int SolicitarTamañoMatriz()
        {
            int tamaño;
            do
            {
                Console.Write("Ingrese el tamaño de la matriz cuadrada (n): ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out tamaño) || tamaño <= 0)
                {
                    Console.WriteLine("Error: Debe ingresar un número entero positivo.");
                }
            } while (tamaño <= 0);

            return tamaño;
        }

        /// <summary>
        /// Crea una matriz identidad del tamaño especificado
        /// </summary>
        /// <param name="tamaño">Tamaño de la matriz cuadrada</param>
        /// <returns>Matriz identidad</returns>
        private int[,] CrearMatrizIdentidad(int tamaño)
        {
            int[,] matriz = new int[tamaño, tamaño];

            for (int i = 0; i < tamaño; i++)
            {
                for (int j = 0; j < tamaño; j++)
                {
                    // Si está en la diagonal principal, asignar 1, sino 0
                    if (i == j)
                    {
                        matriz[i, j] = 1;
                    }
                    else
                    {
                        matriz[i, j] = 0;
                    }
                }
            }

            return matriz;
        }

        /// <summary>
        /// Muestra la matriz en consola con formato de tabla
        /// </summary>
        /// <param name="matriz">Matriz a mostrar</param>
        /// <param name="tamaño">Tamaño de la matriz</param>
        private void MostrarMatriz(int[,] matriz, int tamaño)
        {
            Console.WriteLine();

            // Imprimir encabezado de columnas
            Console.Write("   ");
            for (int j = 0; j < tamaño; j++)
            {
                Console.Write($"   {j + 1}");
            }
            Console.WriteLine();

            // Imprimir separador
            Console.Write("   ");
            for (int j = 0; j < tamaño; j++)
            {
                Console.Write("  --");
            }
            Console.WriteLine();

            // Imprimir matriz con números de fila
            for (int i = 0; i < tamaño; i++)
            {
                Console.Write($"{i + 1,2} |");
                for (int j = 0; j < tamaño; j++)
                {
                    Console.Write($"  {matriz[i, j]}");
                }
                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine("Explicación:");
            Console.WriteLine("- Los elementos en la diagonal principal (donde fila = columna) tienen valor 1");
            Console.WriteLine("- Todos los demás elementos tienen valor 0");
            Console.WriteLine("- Esta matriz se llama 'matriz identidad' porque al multiplicarla por cualquier");
            Console.WriteLine("  matriz del mismo tamaño, el resultado es la matriz original");
        }
    }
}
