using System;

namespace ArreglosApp.Services
{
    /// <summary>
    /// Clase que implementa el Ejercicio 2: Verificar si una matriz es un cuadrado mágico
    /// </summary>
    public class Ejercicio2
    {
        /// <summary>
        /// Ejecuta el ejercicio 2
        /// </summary>
        public void Ejecutar()
        {
            Console.WriteLine("=== EJERCICIO 2: CUADRADO MÁGICO ===");
            Console.WriteLine();

            try
            {
                int tamaño = SolicitarTamañoMatriz();
                int[,] matriz = SolicitarElementosMatriz(tamaño);

                Console.WriteLine();
                MostrarMatriz(matriz, tamaño);
                Console.WriteLine();

                VerificarCuadradoMagico(matriz, tamaño);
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
        /// Solicita al usuario los elementos de la matriz
        /// </summary>
        /// <param name="tamaño">Tamaño de la matriz cuadrada</param>
        /// <returns>Matriz con los elementos ingresados</returns>
        private int[,] SolicitarElementosMatriz(int tamaño)
        {
            int[,] matriz = new int[tamaño, tamaño];

            Console.WriteLine($"Ingrese los elementos de la matriz {tamaño}x{tamaño}:");
            for (int i = 0; i < tamaño; i++)
            {
                for (int j = 0; j < tamaño; j++)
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
        /// <param name="tamaño">Tamaño de la matriz</param>
        private void MostrarMatriz(int[,] matriz, int tamaño)
        {
            Console.WriteLine("Matriz ingresada:");
            for (int i = 0; i < tamaño; i++)
            {
                for (int j = 0; j < tamaño; j++)
                {
                    Console.Write($"{matriz[i, j],4}");
                }
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Verifica si la matriz es un cuadrado mágico
        /// </summary>
        /// <param name="matriz">Matriz a verificar</param>
        /// <param name="tamaño">Tamaño de la matriz</param>
        private void VerificarCuadradoMagico(int[,] matriz, int tamaño)
        {
            int constanteMagica = CalcularConstanteMagica(tamaño);
            bool esCuadradoMagico = true;

            // Verificar filas
            for (int i = 0; i < tamaño; i++)
            {
                int sumaFila = 0;
                for (int j = 0; j < tamaño; j++)
                {
                    sumaFila += matriz[i, j];
                }
                if (sumaFila != constanteMagica)
                {
                    esCuadradoMagico = false;
                    break;
                }
            }

            // Verificar columnas
            if (esCuadradoMagico)
            {
                for (int j = 0; j < tamaño; j++)
                {
                    int sumaColumna = 0;
                    for (int i = 0; i < tamaño; i++)
                    {
                        sumaColumna += matriz[i, j];
                    }
                    if (sumaColumna != constanteMagica)
                    {
                        esCuadradoMagico = false;
                        break;
                    }
                }
            }

            // Verificar diagonal principal
            if (esCuadradoMagico)
            {
                int sumaDiagonal = 0;
                for (int i = 0; i < tamaño; i++)
                {
                    sumaDiagonal += matriz[i, i];
                }
                if (sumaDiagonal != constanteMagica)
                {
                    esCuadradoMagico = false;
                }
            }

            // Verificar diagonal secundaria
            if (esCuadradoMagico)
            {
                int sumaDiagonalSecundaria = 0;
                for (int i = 0; i < tamaño; i++)
                {
                    sumaDiagonalSecundaria += matriz[i, tamaño - 1 - i];
                }
                if (sumaDiagonalSecundaria != constanteMagica)
                {
                    esCuadradoMagico = false;
                }
            }

            // Mostrar resultado
            if (esCuadradoMagico)
            {
                Console.WriteLine($"¡Es un cuadrado mágico! Constante mágica = {constanteMagica}");
            }
            else
            {
                Console.WriteLine("No es un cuadrado mágico.");
            }
        }

        /// <summary>
        /// Calcula la constante mágica para una matriz de tamaño n
        /// </summary>
        /// <param name="tamaño">Tamaño de la matriz</param>
        /// <returns>Constante mágica</returns>
        private int CalcularConstanteMagica(int tamaño)
        {
            return (tamaño * (tamaño * tamaño + 1)) / 2;
        }
    }
}
