using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practiciAlgo.Helpers
{
    internal class CaesarCipher
    {
        public static string Encrypt(string text, int shift)
        {
            return ShiftText(text, shift);
        }

        public static string Decrypt(string text, int shift)
        {
            return ShiftText(text, -shift);
        }

        private static string ShiftText(string text, int shift)
        {
            char ShiftChar(char c)
            {
                if (!char.IsLetter(c))
                    return c;

                bool isUpper = char.IsUpper(c);
                char offset = isUpper ? 'A' : 'a';
                return (char)(((c - offset + shift + 26) % 26) + offset);
            }

            char[] result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
                result[i] = ShiftChar(text[i]);

            return new string(result);
        }
    }
}
