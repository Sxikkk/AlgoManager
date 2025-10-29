using practiciAlgo.Helpers;
using practiciAlgo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practiciAlgo.Practices
{
    internal class LinearAlgorithmsPractice: IPractice
    {
        public Practice CreatePractice()
        {
            Practice p = new("Программирование линейных алгоритмов");

            p.AddMethod(Перевод_Из_Двоичной_В_Десятичную);
            p.AddMethod(Перевод_Из_Десятичной_В_Двоичную);
            p.AddMethod(Вычисление_Времени_Доставки);

            return p;
        }

        void Перевод_Из_Двоичной_В_Десятичную()
        {
            Console.Write("Введите двоичное число (до 8 бит): ");
            string input = Console.ReadLine()?.Trim() ?? "";

            if (input.Length == 0 || input.Length > 8)
            {
                Console.WriteLine("Ошибка: длина должна быть от 1 до 8 символов.");
                return;
            }

            if (!input.All(c => c == '0' || c == '1'))
            {
                Console.WriteLine("Ошибка: ввод должен содержать только 0 и 1.");
                return;
            }

            int result = Convert.ToInt32(input, 2);
            Console.WriteLine($"Десятичное значение: {result}");
        }

        void Перевод_Из_Десятичной_В_Двоичную()
        {
            Console.Write("Введите десятичное число (0–255): ");
            if (!int.TryParse(Console.ReadLine(), out int number) || number < 0 || number > 255)
            {
                Console.WriteLine("Ошибка: введите число от 0 до 255.");
                return;
            }

            string binary = Convert.ToString(number, 2).PadLeft(8, '0');
            Console.WriteLine($"Двоичное значение: {binary}");
        }
    
        void Вычисление_Времени_Доставки()
        {
            try
            {
                int N = InputHelpers.ReadValidNumber("Введите часы (0-23): ", 0, 23);
                int M = InputHelpers.ReadValidNumber("Введите минуты (0-59): ", 0, 59);
                int T = InputHelpers.ReadValidNumber("Введите время доставки в минутах (30-1000000000): ", 30, 1000000000);

                DateTime deliveryTime = TimeCalculator.CalculateDeliveryTime(N, M, T);

                Console.WriteLine($"Время доставки: {deliveryTime:HH:mm}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }
        }
    }
}
