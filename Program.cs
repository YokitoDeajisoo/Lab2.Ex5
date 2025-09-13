using System;

class Program
{
    const int MAX_N = 10;

    // Введення числа з перевіркою
    static int InputInt(string message)
    {
        int x;
        Console.Write(message);
        while (!int.TryParse(Console.ReadLine(), out x))
        {
            Console.Write("Некоректне введення! Спробуйте ще раз: ");
        }
        return x;
    }

    // Введення матриці з клавіатури
    static void InputMatrix(int[,] matrix, int n, char name)
    {
        Console.WriteLine($"\nВведiть матрицю {name}:");
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                matrix[i, j] = InputInt($"{name}[{i},{j}] = ");
    }

    // Генерація випадкової матриці
    static void RandomMatrix(int[,] matrix, int n)
    {
        Random rnd = new Random();
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                matrix[i, j] = rnd.Next(-100, 101);
    }

    // Вивід матриці
    static void PrintMatrix(int[,] matrix, int n, char name)
    {
        Console.WriteLine($"\nМатриця {name}:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                Console.Write($"{matrix[i, j],5}");
            Console.WriteLine();
        }
    }

    // Функція для заміни парних стовпців матриці A на непарні рядки матриці B
    static void ReplaceEvenColsWithIntermediate(int[,] A, int[,] B, int n)
    {
        Console.WriteLine("\nПромiжнi результати замiни:");
        for (int j = 0; j < n; j++)
        {
            if (j % 2 == 0)
            {
                for (int i = 0; i < n; i++)
                {
                    if (i % 2 == 1)
                    {
                        Console.WriteLine($"A[{i},{j}] = {A[i, j]} -> {B[i, j]} (замiнено)");
                        A[i, j] = B[i, j];
                    }
                }
            }
        }
    }

    static void Main()
    {
        int n = InputInt($"Введiть розмiр матрицi n (макс {MAX_N}): ");
        if (n > MAX_N) n = MAX_N;

        int[,] A = new int[n, n];
        int[,] B = new int[n, n];

        int choice = InputInt("Оберiть спосiб заповнення матриць:\n1 - з клавiатури\n2 - випадковi числа\nВибiр: ");

        if (choice == 1)
        {
            InputMatrix(A, n, 'A');
            InputMatrix(B, n, 'B');
        }
        else
        {
            RandomMatrix(A, n);
            RandomMatrix(B, n);
        }

        PrintMatrix(A, n, 'A');
        PrintMatrix(B, n, 'B');

        ReplaceEvenColsWithIntermediate(A, B, n);

        Console.WriteLine("\nМатриця A пiсля замiни парних стовпцiв на непарнi рядки B:");
        PrintMatrix(A, n, 'A');
    }
}
