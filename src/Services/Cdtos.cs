// ...existing code...
using System;
using System.Linq;
using mirian.Api.Services.Contracts;

namespace mirian.Api.Services
{
    public class Cdtos : ICdtos
    {
        // ejercicio1 - cuenta ceros en una matriz 2D
        public int GetCountZero(int[,] Array)
        {
            if (Array == null) throw new ArgumentNullException(nameof(Array));
            int rows = Array.GetLength(0);
            int cols = Array.GetLength(1);
            int count = 0;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    if (Array[i, j] == 0) count++;
            return count;
        }

        // ejercicio2 - verifica si la matriz es un "magic square"
        public bool CheckMagic(int[,] Matrix)
        {
            if (Matrix == null) throw new ArgumentNullException(nameof(Matrix));
            int n0 = Matrix.GetLength(0);
            int n1 = Matrix.GetLength(1);
            if (n0 != n1) return false; // debe ser cuadrada

            int n = n0;
            int target = 0;
            for (int j = 0; j < n; j++) target += Matrix[0, j];

            // filas
            for (int i = 1; i < n; i++)
            {
                int sum = 0;
                for (int j = 0; j < n; j++) sum += Matrix[i, j];
                if (sum != target) return false;
            }

            // columnas
            for (int j = 0; j < n; j++)
            {
                int sum = 0;
                for (int i = 0; i < n; i++) sum += Matrix[i, j];
                if (sum != target) return false;
            }

            // diagonal principal
            int diag1 = 0;
            for (int i = 0; i < n; i++) diag1 += Matrix[i, i];
            if (diag1 != target) return false;

            // diagonal secundaria
            int diag2 = 0;
            for (int i = 0; i < n; i++) diag2 += Matrix[i, n - 1 - i];
            if (diag2 != target) return false;

            return true;
        }

        // ejercicio3 - realiza una "operación" entre dos matrices.
        // Aquí: suma elemento a elemento y devuelve la suma total de la matriz resultante.
        public int OperacionMatrix(int[,] Matrix1, int[,] Matrix2)
        {
            if (Matrix1 == null) throw new ArgumentNullException(nameof(Matrix1));
            if (Matrix2 == null) throw new ArgumentNullException(nameof(Matrix2));
            if (Matrix1.GetLength(0) != Matrix2.GetLength(0) || Matrix1.GetLength(1) != Matrix2.GetLength(1))
                throw new ArgumentException("Las matrices deben tener las mismas dimensiones.");

            int rows = Matrix1.GetLength(0);
            int cols = Matrix1.GetLength(1);
            int total = 0;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    total += Matrix1[i, j] + Matrix2[i, j];

            return total;
        }

        // ejercicio4 - ejemplo: devuelve el elemento máximo de la matriz
        public int GebericMatrix(int[,] GenMatrix)
        {
            if (GenMatrix == null) throw new ArgumentNullException(nameof(GenMatrix));
            int rows = GenMatrix.GetLength(0);
            int cols = GenMatrix.GetLength(1);
            if (rows == 0 || cols == 0) return 0;

            int max = GenMatrix[0, 0];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    if (GenMatrix[i, j] > max) max = GenMatrix[i, j];

            return max;
        }

        // ejercicio5 - genera una matriz aleatoria 3x3 y devuelve el promedio (entero)
        public int RandoMatrixProm()
        {
            var rnd = new Random();
            int rows = 3, cols = 3;
            int total = 0;
            int count = rows * cols;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    total += rnd.Next(0, 101); // valores 0..100

            return (int)Math.Round((double)total / count);
        }

        // ejercicio6 - ejemplo: suma total de un conjunto de "compras" ficticias
        public int AnalizyBought()
        {
            // Ejemplo: matriz donde cada fila representa un cliente y columnas las compras
            int[,] bought = new int[,] {
                { 1, 2, 0 },
                { 0, 3, 1 },
                { 2, 0, 0 }
            };
            int total = 0;
            for (int i = 0; i < bought.GetLength(0); i++)
                for (int j = 0; j < bought.GetLength(1); j++)
                    total += bought[i, j];
            return total;
        }

        // ejercicio7 - ejemplo: cálculo del promedio de un conjunto de notas
        public double AnalizyGrades()
        {
            double[] grades = new double[] { 4.5, 5.0, 3.7, 4.2, 2.9 };
            if (grades.Length == 0) return 0.0;
            return grades.Average();
        }
    }
}
// ...existing code...