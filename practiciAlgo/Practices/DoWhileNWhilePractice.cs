using practiciAlgo.Helpers;
using practiciAlgo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practiciAlgo.Practices
{
    internal class DoWhileNWhilePractice : IPractice
    {
        public Practice CreatePractice()
        {
            Practice p = new("Программирование цикличных алгоритмов (while, do while)");

            p.AddMethod(Разница_Циклов);
            p.AddMethod(Последовательность_Степеней_Двойки);
            p.AddMethod(Ряд_Фибоначчи);

            return p;
        }

        void Разница_Циклов()
        {
            Console.WriteLine("=== Демонстрация различия между while и do-while ===");

            int counterWhile = 1;
            int counterDoWhile = 1;

            Console.WriteLine("\n1. Цикл WHILE (проверка условия ДО выполнения):");
            Console.WriteLine($"Начальное значение счетчика: {counterWhile}");
            Console.WriteLine("Условие: counter > 1");

            while (counterWhile < 1)
            {
                Console.WriteLine($"Этот код НЕ выполнится. Счетчик: {counterWhile}");
                counterWhile++;
            }
            Console.WriteLine("Цикл while завершен без выполнения тела цикла");

            Console.WriteLine("\n2. Цикл DO-WHILE (проверка условия ПОСЛЕ выполнения):");
            Console.WriteLine($"Начальное значение счетчика: {counterDoWhile}");
            Console.WriteLine("Условие: counter > 5");

            do
            {
                Console.WriteLine($"Этот код выполнится ОДИН раз. Счетчик: {counterDoWhile}");
                counterDoWhile++;
            }
            while (counterDoWhile < 1);

            Console.WriteLine("Цикл do-while завершен после одного выполнения");

            Console.WriteLine("\nВывод: do-while гарантирует минимум одно выполнение тела цикла,");
            Console.WriteLine("даже если условие изначально ложно.");
        }

        void Последовательность_Степеней_Двойки()
        {
            Console.WriteLine("=== Последовательность степеней двойки ===");
            Console.WriteLine("Выводим числа: 1, 2, 4, 8, 16, 32, 64... до заданного предела");

            int limit = InputHelpers.ReadValidNumber("Введите максимальное число (до 1000000): ", 1, 1000000);

            Console.WriteLine($"\nПоследовательность до {limit}:");

            int current = 1;
            int count = 0;

            while (current <= limit)
            {
                Console.Write(current);
                count++;

                if (current * 2 <= limit)
                {
                    Console.Write(" ");
                }

                current *= 2;

                if (current < 0)
                {
                    Console.WriteLine("\nДостигнуто максимальное значение для типа int");
                    break;
                }
            }

            Console.WriteLine($"\n\nВсего выведено чисел: {count}");

            Console.WriteLine("\nФормула: 2^0 = 1, 2^1 = 2, 2^2 = 4, 2^3 = 8, ...");
        }

        void Ряд_Фибоначчи()
        {
            Console.WriteLine("=== Ряд Фибоначчи ===");
            Console.WriteLine("Каждое следующее число является суммой двух предыдущих");
            Console.WriteLine("Начало: 0, 1, 1, 2, 3, 5, 8, 13, 21, 34, 55...");

            int count = InputHelpers.ReadValidNumber("Сколько чисел ряда Фибоначчи вывести? (2-50): ", 2, 50);

            Console.WriteLine($"\nПервые {count} чисел ряда Фибоначчи:");

            long a = 0;
            long b = 1;
            int current = 0;

            do
            {
                Console.Write(a);
                current++;

                if (current < count)
                {
                    Console.Write(", ");
                }

                long next = a + b;
                a = b;
                b = next;
            }
            while (current < count);

            Console.WriteLine("\n\nФормула: F(n) = F(n-1) + F(n-2), где F(0) = 0, F(1) = 1");

            if (count >= 10)
            {
                Console.WriteLine($"\nИнтересные факты:");
                Console.WriteLine($"- Отношение соседних чисел стремится к золотому сечению (≈1.618)");
                Console.WriteLine($"- Числа растут экспоненциально");
            }
        }
    }
}