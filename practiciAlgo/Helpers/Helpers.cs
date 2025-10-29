using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practiciAlgo.Helpers
{
    public static class InputHelpers
    {
        public static int ReadValidNumber(string prompt, int minValue, int maxValue)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("Ошибка: ввод не может быть пустым.");
                        continue;
                    }

                    int number = int.Parse(input);
                    
                    if (number < minValue || number > maxValue)
                    {
                        Console.WriteLine($"Ошибка: число должно быть в диапазоне от {minValue} до {maxValue}.");
                        continue;
                    }

                    return number;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: введите целое число.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Ошибка: число слишком большое.");
                }
            }
        }

        public static int[] ReadIntArray(int size, string elementPrompt = "Элемент")
        {
            int[] array = new int[size];
            for (int i = 0; i < size; i++)
            {
                array[i] = ReadValidNumber($"{elementPrompt} {i + 1}: ", int.MinValue, int.MaxValue);
            }
            return array;
        }

        public static string ReadNonEmptyString(string prompt)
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
                
                return input;
            }
        }
    }

    public static class ArrayHelpers
    {
        public static void PrintReverse<T>(T[] array)
        {
            Console.WriteLine("Элементы в обратном порядке:");
            for (int i = array.Length - 1; i >= 0; i--)
            {
                Console.Write(array[i] + " ");
            }
            Console.WriteLine();
        }

        public static void PrintArray<T>(T[] array, string message = "Элементы массива:")
        {
            Console.WriteLine(message);
            foreach (var item in array)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }
    }

    public static class StringHelpers
    {
        public static string AlternateCase(string input)
        {
            char[] chars = input.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                chars[i] = i % 2 == 0 ? char.ToUpper(chars[i]) : char.ToLower(chars[i]);
            }
            return new string(chars);
        }
        public static string ReadValidString(string prompt, int minLength = 1, int maxLength = 100)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ошибка: ввод не может быть пустым или состоять только из пробелов.");
                    continue;
                }

                input = input.Trim();

                if (input.Length < minLength)
                {
                    Console.WriteLine($"Ошибка: строка должна содержать минимум {minLength} символов.");
                    continue;
                }

                if (input.Length > maxLength)
                {
                    Console.WriteLine($"Ошибка: строка не должна превышать {maxLength} символов.");
                    continue;
                }

                if (input.Any(ch => char.IsControl(ch)))
                {
                    Console.WriteLine("Ошибка: ввод содержит недопустимые символы управления.");
                    continue;
                }

                return input;
            }
        }

        public static char ReadValidChar(string prompt, bool allowDigit = true, bool allowLetter = true, bool allowSymbol = true)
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

                input = input.Trim();

                if (input.Length != 1)
                {
                    Console.WriteLine("Ошибка: введите ровно один символ.");
                    continue;
                }

                char ch = input[0];

                if (char.IsControl(ch))
                {
                    Console.WriteLine("Ошибка: введён управляющий символ.");
                    continue;
                }

                if ((!allowDigit && char.IsDigit(ch)) ||
                    (!allowLetter && char.IsLetter(ch)) ||
                    (!allowSymbol && !char.IsLetterOrDigit(ch)))
                {
                    Console.WriteLine("Ошибка: данный символ не разрешён.");
                    continue;
                }

                return ch;
            }
        }
    }

    public static class TimeCalculator
    {
        public static DateTime CalculateDeliveryTime(int hours, int minutes, int deliveryMinutes)
        {
            DateTime currentTime = new DateTime(2024, 1, 1, hours, minutes, 0);
            DateTime deliveryTime = currentTime.AddMinutes(deliveryMinutes);
            return deliveryTime;
        }

        public static string FormatTimeForDisplay(DateTime time)
        {
            return time.ToString("HH:mm");
        }
    }
}