using practiciAlgo.Helpers;
using practiciAlgo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practiciAlgo.Practices
{
    internal class LoopAlgorithmsPractice: IPractice
    {
        public Practice CreatePractice()
        {
            Practice p = new("Программирование цикличных алгоритмов");

            p.AddMethod(Смена_Регистра);
            p.AddMethod(Вывод_Чисел);
            p.AddMethod(Обратный_Порядок_Массива);

            return p;
        }

        void Смена_Регистра()
        {
            Console.Write("Введите базовую строку: ");
            string input = InputHelpers.ReadNonEmptyString("Введите строку: ");
            string result = StringHelpers.AlternateCase(input);
            Console.WriteLine($"Результат: {result}");
        }

        void Вывод_Чисел()
        {
            int number = InputHelpers.ReadValidNumber("Введите число до 1000: ", 0, 1000);
            Console.WriteLine($"Числа от 0 до {number}:");
            for (int i = 0; i <= number; i++)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
        }

        void Обратный_Порядок_Массива()
        {
            int[] numbers = InputHelpers.ReadIntArray(5, "Число");
            ArrayHelpers.PrintReverse(numbers);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
