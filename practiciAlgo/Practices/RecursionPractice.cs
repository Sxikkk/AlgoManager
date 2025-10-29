using practiciAlgo.Helpers;
using practiciAlgo.Interfaces;
using System;

namespace practiciAlgo.Practices
{
    internal class RecursionPractice : IPractice
    {
        public Practice CreatePractice()
        {
            var p = new Practice("Программирование рекурсий");

            p.AddMethod(Факториал);
            p.AddMethod(Ряд_Фибоначчи);
            p.AddMethod(Максимум_в_массиве);

            return p;
        }

        void Факториал()
        {
            Console.WriteLine("=== Вычисление факториала (рекурсивно) ===");

            int n = InputHelpers.ReadValidNumber("Введите неотрицательное целое число n (0 ≤ n ≤ 20): ", 0, 20);

            long result = Factorial(n);

            Console.WriteLine($"Факториал {n}! = {result}");
        }

        void Ряд_Фибоначчи()
        {
            Console.WriteLine("=== Ряд Фибоначчи (рекурсивно) ===");

            int count = InputHelpers.ReadValidNumber("Введите количество чисел Фибоначчи (1 ≤ n ≤ 40): ", 1, 40);

            Console.WriteLine($"Первые {count} чисел Фибоначчи:");
            for (int i = 0; i < count; i++)
            {
                Console.Write(Fibonacci(i) + " ");
            }
            Console.WriteLine();
        }

        void Максимум_в_массиве()
        {
            Console.WriteLine("=== Нахождение максимума в массиве (рекурсивно) ===");

            int size = InputHelpers.ReadValidNumber("Введите размер массива (1 ≤ n ≤ 100): ", 1, 100);
            int[] array = InputHelpers.ReadIntArray(size, "Введите элемент");

            Console.WriteLine("Введённый массив:");
            ArrayHelpers.PrintArray(array);

            int max = FindMax(array, 0, array.Length - 1);

            Console.WriteLine($"Максимальное значение в массиве: {max}");
        }

        private long Factorial(int n)
        {
            if (n < 0)
                return 0;
            if (n == 0 || n == 1)
                return 1;
            return n * Factorial(n - 1);
        }

        private long Fibonacci(int n)
        {
            if (n <= 0)
                return 0;
            if (n == 1)
                return 1;
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }

        private int FindMax(int[] array, int left, int right)
        {
            if (left == right)
                return array[left];

            int mid = (left + right) / 2;
            int maxLeft = FindMax(array, left, mid);
            int maxRight = FindMax(array, mid + 1, right);

            return Math.Max(maxLeft, maxRight);
        }
    }
}