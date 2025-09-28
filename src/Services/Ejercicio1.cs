using System;

namespace ArreglosApp.Services
{
    /// <summary>
    /// Clase que implementa el Ejercicio 1: Contar ceros por renglón de una matriz
    /// </summary>
    public class Ejercicio1
    {

        /// <summary>
        /// Ejecuta el ejercicio 1
        /// </summary>
        public void Ejecutar()
        {
            Console.WriteLine("=== EJERCICIO 1: CONTAR CEROS POR RENGLÓN ===");
            Console.WriteLine();

            try
            {
                int[,] matriz = CrearMatriz();
                Console.WriteLine();
                MostrarMatriz(matriz);
                Console.WriteLine();
                ContarCerosPorRenglon(matriz);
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
        /// Crea una matriz solicitando las dimensiones y elementos al usuario
        /// </summary>
        /// <returns>Matriz creada por el usuario</returns>
        private int[,] CrearMatriz()
        {
            int filas, columnas;

            // Solicitar número de filas
            do
            {
                Console.Write("Ingrese el número de filas de la matriz: ");
                string input = Console.ReadLine();
                if (!int.TryParse(input, out filas) || filas <= 0)
                {
                    Console.WriteLine("Error: Debe ingresar un número entero positivo para las filas.");
                }
            } while (filas <= 0);

            // Solicitar número de columnas
            do
            {
                Console.Write("Ingrese el número de columnas de la matriz: ");
                string input = Console.ReadLine();
                if (!int.TryParse(input, out columnas) || columnas <= 0)
                {
                    Console.WriteLine("Error: Debe ingresar un número entero positivo para las columnas.");
                }
            } while (columnas <= 0);

            int[,] matriz = new int[filas, columnas];

            Console.WriteLine($"\nIngrese los elementos de la matriz {filas}x{columnas}:");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    bool entradaValida = false;
                    while (!entradaValida)
                    {
                        Console.Write($"Elemento [{i + 1},{j + 1}]: ");
                        string input = Console.ReadLine();

                        if (int.TryParse(input, out int elemento))
                        {
                            matriz[i, j] = elemento;
                            entradaValida = true;
                        }
                        else
                        {
                            Console.WriteLine("Error: Debe ingresar un número entero válido.");
                        }
                    }
                }
            }

            return matriz;
        }

        /// <summary>
        /// Muestra la matriz en consola
        /// </summary>
        /// <param name="matriz">Matriz a mostrar</param>
        private void MostrarMatriz(int[,] matriz)
        {
            int filas = matriz.GetLength(0);
            int columnas = matriz.GetLength(1);

            Console.WriteLine("Matriz ingresada:");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write($"{matriz[i, j],4}");
                }
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Cuenta los ceros en cada renglón de la matriz
        /// </summary>
        /// <param name="matriz">Matriz a analizar</param>
        private void ContarCerosPorRenglon(int[,] matriz)
        {
            int filas = matriz.GetLength(0);
            int columnas = matriz.GetLength(1);

            Console.WriteLine("Resultado del conteo de ceros por renglón:");
            Console.WriteLine("==========================================");

            for (int i = 0; i < filas; i++)
            {
                int contadorCeros = 0;
                
                for (int j = 0; j < columnas; j++)
                {
                    if (matriz[i, j] == 0)
                    {
                        contadorCeros++;
                    }
                }

                Console.WriteLine($"Fila {i + 1}: {contadorCeros} ceros");
            }
        }
    }
}
