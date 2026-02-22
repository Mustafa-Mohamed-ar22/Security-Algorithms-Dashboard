using System;
using System.Text;

namespace SecurityAlgorithmsDashboard.Services
{
    public class VernamService
    {
        public string Encrypt(string input, string key)
        {
            if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(key))
                return "Error: Input and Key are required.";
            key = MakeKeyEqualInput(key, input.Length);
            string result = "";
            for(int i=0;i< input.Length;i++)
            {
                if (key[i] == input[i])
                {
                    result += "0";
                }else result += "1";
            }
            return result;
        }

        private string MakeKeyEqualInput(string key, int length)
        {
            var res="";
            // 10101
            // 10101
            for (int i = 0; i < length; i++)
            {
                res+=key[i % key.Length];
            }
            return res;
        }

    }
}
