using practiciAlgo.Helpers;
using practiciAlgo.Interfaces;
using System;

namespace practiciAlgo.Practices
{
    internal class ArraysPractice : IPractice
    {
        public Practice CreatePractice()
        {
            var p = new Practice("Работа с массивами");

            p.AddMethod(Динамический_Массив);
            p.AddMethod(Перемешанное_Заполнение);
            p.AddMethod(Двухмерный_Массив_Статистика);

            return p;
        }

        void Динамический_Массив()
        {
            Console.WriteLine("=== Динамическое создание массива ===");

            int size = InputHelpers.ReadValidNumber("Введите размер массива: ", 1, 100);
            int[] array = new int[size];

            Console.WriteLine($"Введите {size} элементов массива:");
            for (int i = 0; i < size; i++)
            {
                array[i] = InputHelpers.ReadValidNumber($"Элемент {i + 1}: ", int.MinValue, int.MaxValue);
            }

            Console.WriteLine("\nСозданный массив:");
            ArrayHelpers.PrintArray(array);
        }

        void Перемешанное_Заполнение()
        {
            Console.WriteLine("=== Перемешанное заполнение массива ===");

            int size = InputHelpers.ReadValidNumber("Введите размер массива: ", 1, 100);
            int[] array = new int[size];

            int left = 0, right = size - 1, counter = 1;

            while (left <= right)
            {
                if (left <= right) array[right--] = counter++;
                if (left <= right) array[left++] = counter++;
            }

            Console.WriteLine("\nМассив после перемешанного заполнения:");
            ArrayHelpers.PrintArray(array);

            Console.WriteLine("\nМассив в правильном порядке:");
            for (int i = 0; i < size; i++)
                Console.Write(array[i] + " ");
            Console.WriteLine();
        }

        void Двухмерный_Массив_Статистика()
        {
            Console.WriteLine("=== Двухмерный массив 10x10 ===");

            const int rows = 10, cols = 10;
            int[,] matrix = new int[rows, cols];
            var random = new Random();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = random.Next(1, 10);
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }

            int[] rowSums = new int[rows];
            long[] colProducts = new long[cols];
            Array.Fill(colProducts, 1L);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    rowSums[i] += matrix[i, j];
                    colProducts[j] *= matrix[i, j];
                }
            }

            Console.WriteLine("\nСуммы строк:");
            for (int i = 0; i < rows; i++)
                Console.WriteLine($"Строка {i + 1}: {rowSums[i]}");

            Console.WriteLine("\nПроизведения столбцов:");
            for (int j = 0; j < cols; j++)
                Console.WriteLine($"Столбец {j + 1}: {colProducts[j]}");

            int maxRowSum = rowSums[0], maxRowIndex = 0;
            long maxColProduct = colProducts[0];
            int maxColIndex = 0;

            for (int i = 1; i < rows; i++)
            {
                if (rowSums[i] > maxRowSum)
                {
                    maxRowSum = rowSums[i];
                    maxRowIndex = i;
                }
            }

            for (int j = 1; j < cols; j++)
            {
                if (colProducts[j] > maxColProduct)
                {
                    maxColProduct = colProducts[j];
                    maxColIndex = j;
                }
            }

            Console.WriteLine($"\nСамая большая сумма строки: {maxRowSum} (строка {maxRowIndex + 1})");
            Console.WriteLine($"Самое большое произведение столбца: {maxColProduct} (столбец {maxColIndex + 1})");
        }
    }
}