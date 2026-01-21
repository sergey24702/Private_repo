using System;

class Program
{
    static void Main()
    {
        Random rand = new Random();
        int rowsA = 3, colsA = 3; // Размер первой матрицы NxM
        int colsB = 3; // Размер второй матрицы MxP (colsA == rowsB)

        // Генерация матриц A (rowsA x colsA) и B (colsA x colsB)
        int[,] A = new int[rowsA, colsA];
        int[,] B = new int[colsA, colsB];
        for (int i = 0; i < rowsA; i++)
            for (int j = 0; j < colsA; j++)
                A[i, j] = rand.Next(100, 300);

        for (int i = 0; i < colsA; i++)
            for (int j = 0; j < colsB; j++)
                B[i, j] = rand.Next(100, 300);

        // Умножение: C = A * B (rowsA x colsB)
        int[,] C = MultiplyMatrices(A, B);

        PrintMatrix("Матрица A:", A);
        PrintMatrix("Матрица B:", B);
        PrintMatrix("Результат C = A * B:", C);
    }

    static int[,] MultiplyMatrices(int[,] A, int[,] B)
    {
        int rowsA = A.GetLength(0);
        int colsA = A.GetLength(1);
        int colsB = B.GetLength(1);

        if (colsA != B.GetLength(0))
            throw new InvalidOperationException("Невозможно умножить: столбцы A != строки B");

        int[,] C = new int[rowsA, colsB];
        for (int i = 0; i < rowsA; i++)
            for (int j = 0; j < colsB; j++)
                for (int k = 0; k < colsA; k++)
                    C[i, j] += A[i, k] * B[k, j];

        return C;
    }

    static void PrintMatrix(string title, int[,] matrix)
    {
        Console.WriteLine(title);
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
                Console.Write($"{matrix[i, j],4}");
            Console.WriteLine();
        }
        Console.WriteLine();
    }
}