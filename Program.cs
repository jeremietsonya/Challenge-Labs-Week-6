using System;

class Program
{
    static void Main()
    {
        // Example 1
        int[][] matrix1 = new int[][]
        {
            new[] {1,2,3},
            new[] {4,5,6},
            new[] {7,8,9}
        };

        Console.WriteLine("Input:");
        PrintMatrix(matrix1);
        Rotate(matrix1);
        Console.WriteLine("Rotated:");
        PrintMatrix(matrix1);

        // Example 2
        int[][] matrix2 = new int[][]
        {
            new[] {5,1,9,11},
            new[] {2,4,8,10},
            new[] {13,3,6,7},
            new[] {15,14,12,16}
        };

        Console.WriteLine();
        Console.WriteLine("Input:");
        PrintMatrix(matrix2);
        Rotate(matrix2);
        Console.WriteLine("Rotated:");
        PrintMatrix(matrix2);
    }

    // Rotate the n x n matrix by 90 degrees clockwise in-place.
    // Implementation: manual transpose then manual row reversal.
    static void Rotate(int[][] matrix)
    {
        int n = matrix.Length;
        if (n == 0) return;

        // Transpose in-place: swap matrix[i][j] with matrix[j][i] for i < j
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                int tmp = matrix[i][j];
                matrix[i][j] = matrix[j][i];
                matrix[j][i] = tmp;
            }
        }

        // Reverse each row in-place (manual swap)
        for (int i = 0; i < n; i++)
        {
            int left = 0, right = n - 1;
            while (left < right)
            {
                int tmp = matrix[i][left];
                matrix[i][left] = matrix[i][right];
                matrix[i][right] = tmp;
                left++; right--;
            }
        }
    }

    static void PrintMatrix(int[][] matrix)
    {
        for (int i = 0; i < matrix.Length; i++)
        {
            for (int j = 0; j < matrix[i].Length; j++)
            {
                Console.Write(matrix[i][j]);
                if (j + 1 < matrix[i].Length) Console.Write(",");
            }
            Console.WriteLine();
        }
    }
}
