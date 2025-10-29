using practiciAlgo.Helpers;
using practiciAlgo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practiciAlgo.Practices
{
    internal class StringsPractice: IPractice
    {
        public Practice CreatePractice()
        {
            Practice p = new("Работа со строками");

            p.AddMethod(Разделение_Строки_По_Входным_Данным);
            p.AddMethod(Количество_Введеного_Символа);
            p.AddMethod(Шифр_Цезаря);

            return p;
        }

        void Разделение_Строки_По_Входным_Данным()
        {
            string baseString = StringHelpers.ReadValidString("Введите строку для 'сплита': ");
            char charToSplit = StringHelpers.ReadValidChar("Введите символ для 'сплита': ");

            string[] splittedString = baseString.Split(charToSplit);

            Console.WriteLine("Состовляющие вашей строки: ");
            foreach (string str in splittedString) {
                Console.WriteLine(str);
            }
        }

        void Количество_Введеного_Символа()
        {
            string text = StringHelpers.ReadValidString("Введите строку: ");
            char symbol = StringHelpers.ReadValidChar("Введите символ: ");

            int count = 0;
            char[] chars = text.ToCharArray();

            for (int i = 0; i < chars.Length; i++)
            {
                if (chars[i] == symbol)
                {
                    count++;
                    chars[i] = char.ToUpper(chars[i]);
                }
            }

            string modified = new string(chars);

            Console.WriteLine($"\nКоличество вхождений символа '{symbol}': {count}");
            Console.WriteLine($"Изменённая строка: {modified}");
        }

        void Шифр_Цезаря()
        {
            Console.Write("Введите слово: ");
            string input = Console.ReadLine() ?? "";

            Console.Write("Введите сдвиг (число): ");
            int shift = int.Parse(Console.ReadLine() ?? "0");

            string encrypted = CaesarCipher.Encrypt(input, shift);
            string decrypted = CaesarCipher.Decrypt(encrypted, shift);

            Console.WriteLine($"\nЗашифровано: {encrypted}");
            Console.WriteLine($"Расшифровано: {decrypted}");
        }
    }
}
