using System;
using System.Text;

namespace SecurityAlgorithmsDashboard.Services
{
    public class VigenereService
    {
        public string Encrypt(string input, string key)
        {
            return Process(input, key, true);
        }

        public string Decrypt(string input, string key)
        {
            return Process(input, key, false);
        }

        private string Process(string input, string key, bool encrypt)
        {
            if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(key))
                return string.Empty;

            string result = "";
            string cleanKey = key.ToUpper();
            int keyIndex = 0;

            foreach (char c in input)
            {
                if (char.IsLetter(c))
                {
                    char sub = char.IsUpper(c) ? 'A' : 'a';
                    int p = c - sub;
                    int k = cleanKey[keyIndex % cleanKey.Length] - 'A';
                    
                    int val;
                    if (encrypt)
                        val = (p + k) % 26;
                    else
                    {
                        val = (p - k ) % 26;
                        if (val < 0)
                            val += 26;
                    }
                    result+=(char)(val + sub);
                    keyIndex++;
                }
                else
                {
                    result.Append(c);
                }
            }
            return result;
        }
    }
}