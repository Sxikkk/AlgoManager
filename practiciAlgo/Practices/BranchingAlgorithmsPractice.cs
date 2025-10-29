using practiciAlgo.Interfaces;
using practiciAlgo.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practiciAlgo.Practices
{
    internal class BranchingAlgorithmsPractice : IPractice
    {
        public Practice CreatePractice()
        {
            Practice p = new("Программирование ветвящихся алгоритмов");

            p.AddMethod(Калькулятор);

            return p;
        }

        void Калькулятор()
        {
            Console.WriteLine("=== КАЛЬКУЛЯТОР ===");
            Console.WriteLine("Выберите уровень сложности по оценке:");
            
            int level = InputHelpers.ReadValidNumber(
                "Ваш выбор (3/4/5): ",
                3, 5
            );

            double a = 0, b = 0;

            if (level >= 3 && level <= 5)
            {
                Console.WriteLine("\n--- Базовые операции ---");
                Console.WriteLine("Введите два числа (вещественные):");

                a = ReadDouble("a = ");
                b = ReadDouble("b = ");

                Console.WriteLine($"\nРезультаты для a = {a}, b = {b}:");
                Console.WriteLine($"Сложение: {a} + {b} = {a + b}");
                Console.WriteLine($"Вычитание: {a} - {b} = {a - b}");
                Console.WriteLine($"Умножение: {a} * {b} = {a * b}");

                if (Math.Abs(b) > 1e-10)
                    Console.WriteLine($"Деление: {a} / {b} = {a / b}");
                else
                    Console.WriteLine("Деление: невозможно (деление на 0)");
            }

            if (level >= 4)
            {
                Console.WriteLine("\n--- Дополнительные операции ---");

                Console.WriteLine($"Возведение в степень: {a} ^ {b} = {Math.Pow(a, b)}");

                if (a >= 0)
                    Console.WriteLine($"Корень из {a} = {Math.Sqrt(a)}");
                else
                    Console.WriteLine($"Корень из {a} = невозможно (отрицательное под корнем)");

                if (Math.Abs(b) > 1e-10)
                    Console.WriteLine($"Остаток от деления {a} % {b} = {a % b}");
                else
                    Console.WriteLine("Остаток: невозможно (деление на 0)");
            }

            if (level == 5)
            {
                Console.WriteLine("\n--- Решение квадратного уравнения ax² + bx + c = 0 ---");

                double coeffA = ReadDouble("Введите коэффициент a: ");
                if (Math.Abs(coeffA) < 1e-10)
                {
                    Console.WriteLine("Ошибка: коэффициент a не может быть равен 0.");
                    return;
                }

                double coeffB = ReadDouble("Введите коэффициент b: ");
                double coeffC = ReadDouble("Введите коэффициент c: ");

                double discriminant = coeffB * coeffB - 4 * coeffA * coeffC;
                Console.WriteLine($"Дискриминант D = b² - 4ac = {discriminant}");

                if (discriminant > 0)
                {
                    double x1 = (-coeffB + Math.Sqrt(discriminant)) / (2 * coeffA);
                    double x2 = (-coeffB - Math.Sqrt(discriminant)) / (2 * coeffA);
                    Console.WriteLine("Два действительных корня:");
                    Console.WriteLine($"x1 = {x1}");
                    Console.WriteLine($"x2 = {x2}");
                }
                else if (Math.Abs(discriminant) < 1e-10)
                {
                    double x = -coeffB / (2 * coeffA);
                    Console.WriteLine("Один действительный корень:");
                    Console.WriteLine($"x = {x}");
                }
                else
                {
                    Console.WriteLine("Действительных корней нет (D < 0).");
                }
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
        private static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ошибка: ввод не может быть пустым.");
                    continue;
                }

                if (double.TryParse(input, out double result))
                {
                    return result;
                }

                Console.WriteLine("Ошибка: введите корректное вещественное число.");
            }
        }
    }
}