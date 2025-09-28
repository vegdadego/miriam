using System;

namespace ArreglosApp.Services
{
    /// <summary>
    /// Clase que implementa el Ejercicio 3: Operaciones entre dos matrices 2x2
    /// </summary>
    public class Ejercicio3
    {
        private const int TAMAÑO_MATRIZ = 2;

        /// <summary>
        /// Ejecuta el ejercicio 3
        /// </summary>
        public void Ejecutar()
        {
            Console.WriteLine("=== EJERCICIO 3: OPERACIONES ENTRE MATRICES 2x2 ===");
            Console.WriteLine();

            try
            {
                Console.WriteLine("Ingrese los elementos de la primera matriz 2x2:");
                int[,] matriz1 = SolicitarElementosMatriz("Matriz 1");

                Console.WriteLine();
                Console.WriteLine("Ingrese los elementos de la segunda matriz 2x2:");
                int[,] matriz2 = SolicitarElementosMatriz("Matriz 2");

                Console.WriteLine();
                Console.WriteLine("=== MATRICES INGRESADAS ===");
                MostrarMatrices(matriz1, matriz2);

                Console.WriteLine();
                Console.WriteLine("=== RESULTADOS DE OPERACIONES ===");

                // Suma
                int[,] suma = SumarMatrices(matriz1, matriz2);
                Console.WriteLine("Suma (Matriz1 + Matriz2):");
                MostrarMatriz(suma);

                Console.WriteLine();

                // Resta
                int[,] resta = RestarMatrices(matriz1, matriz2);
                Console.WriteLine("Resta (Matriz1 - Matriz2):");
                MostrarMatriz(resta);

                Console.WriteLine();

                // Producto simple (elemento a elemento)
                int[,] producto = MultiplicarMatricesElementoAElemento(matriz1, matriz2);
                Console.WriteLine("Producto simple (elemento a elemento):");
                MostrarMatriz(producto);

                Console.WriteLine();

                // División simple (elemento a elemento)
                double[,] division = DividirMatricesElementoAElemento(matriz1, matriz2);
                Console.WriteLine("División simple (elemento a elemento):");
                MostrarMatrizDouble(division);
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
        /// Solicita al usuario los elementos de una matriz 2x2
        /// </summary>
        /// <param name="nombreMatriz">Nombre de la matriz para mostrar en mensajes</param>
        /// <returns>Matriz con los elementos ingresados</returns>
        private int[,] SolicitarElementosMatriz(string nombreMatriz)
        {
            int[,] matriz = new int[TAMAÑO_MATRIZ, TAMAÑO_MATRIZ];

            Console.WriteLine($"Elementos de {nombreMatriz}:");
            for (int i = 0; i < TAMAÑO_MATRIZ; i++)
            {
                for (int j = 0; j < TAMAÑO_MATRIZ; j++)
                {
                    bool entradaValida = false;
                    while (!entradaValida)
                    {
                        Console.Write($"  [{i + 1},{j + 1}]: ");
                        string input = Console.ReadLine();

                        if (int.TryParse(input, out int elemento))
                        {
                            matriz[i, j] = elemento;
                            entradaValida = true;
                        }
                        else
                        {
                            Console.WriteLine("    Error: Debe ingresar un número entero válido.");
                        }
                    }
                }
            }

            return matriz;
        }

        /// <summary>
        /// Muestra las dos matrices ingresadas
        /// </summary>
        /// <param name="matriz1">Primera matriz</param>
        /// <param name="matriz2">Segunda matriz</param>
        private void MostrarMatrices(int[,] matriz1, int[,] matriz2)
        {
            Console.WriteLine("Matriz 1:");
            MostrarMatriz(matriz1);
            Console.WriteLine();

            Console.WriteLine("Matriz 2:");
            MostrarMatriz(matriz2);
        }

        /// <summary>
        /// Muestra una matriz 2x2 en formato de tabla
        /// </summary>
        /// <param name="matriz">Matriz a mostrar</param>
        private void MostrarMatriz(int[,] matriz)
        {
            for (int i = 0; i < TAMAÑO_MATRIZ; i++)
            {
                for (int j = 0; j < TAMAÑO_MATRIZ; j++)
                {
                    Console.Write($"{matriz[i, j],6}");
                }
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Muestra una matriz 2x2 de double en formato de tabla
        /// </summary>
        /// <param name="matriz">Matriz a mostrar</param>
        private void MostrarMatrizDouble(double[,] matriz)
        {
            for (int i = 0; i < TAMAÑO_MATRIZ; i++)
            {
                for (int j = 0; j < TAMAÑO_MATRIZ; j++)
                {
                    Console.Write($"{matriz[i, j],8:F2}");
                }
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Suma dos matrices 2x2
        /// </summary>
        /// <param name="matriz1">Primera matriz</param>
        /// <param name="matriz2">Segunda matriz</param>
        /// <returns>Matriz resultado de la suma</returns>
        private int[,] SumarMatrices(int[,] matriz1, int[,] matriz2)
        {
            int[,] resultado = new int[TAMAÑO_MATRIZ, TAMAÑO_MATRIZ];

            for (int i = 0; i < TAMAÑO_MATRIZ; i++)
            {
                for (int j = 0; j < TAMAÑO_MATRIZ; j++)
                {
                    resultado[i, j] = matriz1[i, j] + matriz2[i, j];
                }
            }

            return resultado;
        }

        /// <summary>
        /// Resta dos matrices 2x2 (matriz1 - matriz2)
        /// </summary>
        /// <param name="matriz1">Primera matriz</param>
        /// <param name="matriz2">Segunda matriz</param>
        /// <returns>Matriz resultado de la resta</returns>
        private int[,] RestarMatrices(int[,] matriz1, int[,] matriz2)
        {
            int[,] resultado = new int[TAMAÑO_MATRIZ, TAMAÑO_MATRIZ];

            for (int i = 0; i < TAMAÑO_MATRIZ; i++)
            {
                for (int j = 0; j < TAMAÑO_MATRIZ; j++)
                {
                    resultado[i, j] = matriz1[i, j] - matriz2[i, j];
                }
            }

            return resultado;
        }

        /// <summary>
        /// Multiplica dos matrices 2x2 elemento a elemento
        /// </summary>
        /// <param name="matriz1">Primera matriz</param>
        /// <param name="matriz2">Segunda matriz</param>
        /// <returns>Matriz resultado de la multiplicación elemento a elemento</returns>
        private int[,] MultiplicarMatricesElementoAElemento(int[,] matriz1, int[,] matriz2)
        {
            int[,] resultado = new int[TAMAÑO_MATRIZ, TAMAÑO_MATRIZ];

            for (int i = 0; i < TAMAÑO_MATRIZ; i++)
            {
                for (int j = 0; j < TAMAÑO_MATRIZ; j++)
                {
                    resultado[i, j] = matriz1[i, j] * matriz2[i, j];
                }
            }

            return resultado;
        }

        /// <summary>
        /// Divide dos matrices 2x2 elemento a elemento
        /// </summary>
        /// <param name="matriz1">Primera matriz</param>
        /// <param name="matriz2">Segunda matriz</param>
        /// <returns>Matriz resultado de la división elemento a elemento</returns>
        private double[,] DividirMatricesElementoAElemento(int[,] matriz1, int[,] matriz2)
        {
            double[,] resultado = new double[TAMAÑO_MATRIZ, TAMAÑO_MATRIZ];

            for (int i = 0; i < TAMAÑO_MATRIZ; i++)
            {
                for (int j = 0; j < TAMAÑO_MATRIZ; j++)
                {
                    if (matriz2[i, j] != 0)
                    {
                        resultado[i, j] = (double)matriz1[i, j] / matriz2[i, j];
                    }
                    else
                    {
                        resultado[i, j] = double.PositiveInfinity;
                    }
                }
            }

            return resultado;
        }
    }
}
