using System;

class Program
{
    static void Main()
    {
        int n = ReadInt("Введiть розмiрнiсть матрицi n (>0): ", 1, 100);
        int[,] A = new int[n, n];
        int[,] B = new int[n, n];
        Random rnd = new Random();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== МЕНЮ ===");
            Console.WriteLine("1 - Ввести матрицi з клавiатури");
            Console.WriteLine("2 - Заповнити матрицi випадковими числами [-100, 100]");
            Console.WriteLine("3 - Вивести матрицi");
            Console.WriteLine("4 - Замiнити парнi стовпцi А на непарнi рядки B");
            Console.WriteLine("0 - Вихiд");
            Console.Write("Ваш вибiр: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Введiть матрицю А:");
                    InputMatrix(A);
                    Console.WriteLine("Введiть матрицю B:");
                    InputMatrix(B);
                    break;

                case "2":
                    FillRandomMatrix(A, rnd);
                    FillRandomMatrix(B, rnd);
                    Console.WriteLine("Матрицi згенеровано випадковими числами.");
                    break;

                case "3":
                    Console.WriteLine("Матриця А:");
                    PrintMatrix(A);
                    Console.WriteLine("Матриця B:");
                    PrintMatrix(B);
                    break;

                case "4":
                    ReplaceEvenColumns(A, B);
                    Console.WriteLine("Парнi стовпцi А замiнено на непарнi рядки B:");
                    PrintMatrix(A);
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Невiрний вибiр!");
                    break;
            }

            Console.WriteLine("\nНатиснiть будь-яку клавiшу для продовження...");
            Console.ReadKey();
        }
    }

    static int ReadInt(string message, int min, int max)
    {
        int value;
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out value) && value >= min && value <= max)
                return value;
            Console.WriteLine("Некоректне значення. Спробуйте ще раз.");
        }
    }

    static void InputMatrix(int[,] matrix)
    {
        int n = matrix.GetLength(0);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                matrix[i, j] = ReadInt($"Елемент [{i},{j}]: ", -1000000, 1000000);
            }
        }
    }

    static void FillRandomMatrix(int[,] matrix, Random rnd)
    {
        int n = matrix.GetLength(0);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                matrix[i, j] = rnd.Next(-100, 101);
    }

    static void PrintMatrix(int[,] matrix)
    {
        int n = matrix.GetLength(0);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                Console.Write(matrix[i, j] + "\t");
            Console.WriteLine();
        }
    }

    static void ReplaceEvenColumns(int[,] A, int[,] B)
    {
        int n = A.GetLength(0);
        for (int j = 1; j < n; j += 2) // парні стовпці (1,3,5... в 0-індексації)
        {
            for (int i = 0; i < n; i++)
            {
                int rowB = i % 2 == 0 ? 0 : i; // непарні рядки B (1,3,5...)
                if (rowB >= n) rowB = n - 1;
                A[i, j] = B[rowB, j];
            }
        }
    }
}
