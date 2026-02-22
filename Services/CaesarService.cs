using System;
using System.Text;

namespace SecurityAlgorithmsDashboard.Services
{
    public class CaesarService
    {
        public string Encrypt(string input, int shift)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return Shift(input, shift);
        }

        public string Decrypt(string input, int shift)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return Shift(input, -shift);
        }

        private string Shift(string input, int shift)
        {
            string result = "";
            
            foreach (char c in input)
            {
                if (char.IsLetter(c))
                {
                    char sub = char.IsUpper(c) ? 'A' : 'a';
                    int originalPos = c - sub;
                    int newPos = (originalPos + shift) % 26;
                    if (newPos < 0) newPos += 26;
                    result+=(char)(sub + newPos);
                }
                else
                {
                    result+=c;
                }
            }
            return result;
        }
    }
}
