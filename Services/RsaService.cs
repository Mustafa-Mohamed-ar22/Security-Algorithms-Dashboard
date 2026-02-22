using SecurityAlgorithmsDashboard.ViewModels;
using System;
using System.Numerics;
using System.Text;

namespace SecurityAlgorithmsDashboard.Services
{
    public class RsaService
    {
        // Encrypt: C = M^e mod n
        // Decrypt: M = C^d mod n
        public string Encrypt(string inputText, int P, int Q,int e)
        {
            int n = P * Q;
            int phay = (P - 1) * (Q - 1);
            if(Gcd(e,phay)==1&&e>1&&e<phay)
            {
                
            int dig = Convert.ToInt32(inputText);
            BigInteger cipher = BigInteger.ModPow(dig, e, n);
            if (cipher < 0)
                cipher += n;
      
                return cipher.ToString();
            }
            else return "Error: Invalid 'E'.";
        }
        public string Decrypt(string inputText, int n, int d)
        {
            int cipherValue = Convert.ToInt32(inputText);

            BigInteger message = BigInteger.ModPow(cipherValue, d, n);

            return message.ToString();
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

        private int ModInverse(int a, int m)
        {
            for (int x = 1; x < m; x++)
            {
                // (x*a)%m 
                if (((a % m) * (x % m)) % m == 1)
                    return x;
            }
            return -1;
        }
      
    }
}
