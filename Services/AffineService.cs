using System;
using System.Text;

namespace SecurityAlgorithmsDashboard.Services
{
    public class AffineService
    {
        public string Encrypt(string input, int a, int b)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            if (Gcd(a, 26) != 1) return "Error: 'a' must be coprime to 26.";
            string result = "";
            foreach (char c in input)
            {
                if (char.IsLetter(c))
                {
                    char sub = char.IsUpper(c) ? 'A' : 'a';
                    int x = c - sub;
                    int enc = (a * x + b) % 26;
                    result+=((char)(enc + sub));
                }
                else
                {
                    result.Append(c);
                }
            }
            return result;
        }

        public string Decrypt(string input, int a, int b)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            if (Gcd(a, 26) != 1) return "Error: 'a' must be coprime to 26.";

            int aInverse = ModInverse(a, 26);
            if (aInverse == -1) return "Error: Modular inverse not found.";

            string result = "";
            foreach (char c in input)
            {
                if (char.IsLetter(c))
                {
                    char sub = char.IsUpper(c) ? 'A' : 'a';
                    int y = c - sub;
                    int dec = (aInverse * (y - b)) % 26;
                    if (dec < 0) dec += 26;
                    result+=((char)(dec + sub));
                }
                else
                {
                    result+=(c);
                }
            }
            return result;
        }

        private int Gcd(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
        // 1 = ????? % ????? ??????? * ??????
        private int ModInverse(int a, int m)
        {
            for (int x = 1; x < m; x++)
            {
                // (x*a)%m =1
                // 
                if (((a % m) * (x % m)) % m == 1)
                    return x;
            }
            return -1;
        }
    }
}
