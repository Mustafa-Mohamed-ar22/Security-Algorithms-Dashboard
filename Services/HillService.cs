using System;
using System.Text;
using System.Linq;

namespace SecurityAlgorithmsDashboard.Services
{
    public class HillService
    {
        public string Encrypt(string input, string keyString)
        {
            var keyMatrix = ParseKey(keyString);
            if (keyMatrix == null) return "Error: Invalid Key Matrix.";

            input = PrepareInput(input);
            string result = "";
            
            for (int i = 0; i < input.Length; i += 2)
            {
                int p1 = char.ToUpper(input[i]) - 'A';
                int p2 = char.ToUpper(input[i + 1]) - 'A';
                // ?? ??? ???? ???
                int c1 = (keyMatrix[0, 0] * p1 + keyMatrix[0, 1] * p2) % 26;
                // ?? ???? ???? ???
                int c2 = (keyMatrix[1, 0] * p1 + keyMatrix[1, 1] * p2) % 26;

                result+=((char)(c1 + 'A'));
                result+=((char)(c2 + 'A'));
            }

            return result;
        }

        public string Decrypt(string input, string keyString)
        {
            var keyMatrix = ParseKey(keyString);
            if (keyMatrix == null) return "Error: Invalid Key Matrix.";
            int det = (keyMatrix[0, 0] * keyMatrix[1, 1] - keyMatrix[0, 1] * keyMatrix[1, 0]) % 26;
            if (det < 0) det += 26;
            
            int detInv = ModInverse(det, 26);
            if (detInv == -1) 
                return "Error: Key matrix is not invertible (determinant has no modular inverse).";

            // Inverse Matrix
            // [ d  -b ]
            // [ -c  a ] * detInv
            int[,] invMatrix = new int[2, 2];
            invMatrix[0, 0] = (keyMatrix[1, 1] * detInv) % 26;
            invMatrix[0, 1] = (-keyMatrix[0, 1] * detInv) % 26;
            invMatrix[1, 0] = (-keyMatrix[1, 0] * detInv) % 26;
            invMatrix[1, 1] = (keyMatrix[0, 0] * detInv) % 26;

            // negatives
            for(int r=0; r<2; r++)
                for(int c=0; c<2; c++)
                    if(invMatrix[r,c] < 0) invMatrix[r,c] += 26;

            string result = "";

            
             for (int i = 0; i < input.Length; i += 2)
             {
                int c1 = char.ToUpper(input[i]) - 'A';
                int c2 = char.ToUpper(input[i + 1]) - 'A';

                int p1 = (invMatrix[0, 0] * c1 + invMatrix[0, 1] * c2) % 26;
                int p2 = (invMatrix[1, 0] * c1 + invMatrix[1, 1] * c2) % 26;

                result+=((char)(p1 + 'A'));
                result+=((char)(p2 + 'A'));
             }

            return result.ToString();
        }

        private int[,] ParseKey(string key)
        {
            //  "3 3 2 5" -> [[3,3],[2,5]]
            try
            {
                var parts = key.Split(new[] { ' ', ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                               .Select(int.Parse).ToArray();
                if (parts.Length != 4) return null;
                return new int[,] { { parts[0], parts[1] }, { parts[2], parts[3] } };
            }
            catch
            {
                return null;
            }
        }

        private string PrepareInput(string input)
        {
            string res = "";
            foreach (char c in input)
            {
                if (char.IsLetter(c))
                    res+=(char.ToUpper(c));
            }
            if (res.Length % 2 != 0) res+='X'; 
            return res;
        }
        
         private int ModInverse(int a, int m)
         {
            for (int x = 1; x < m; x++)
            {
                if (((a % m) * (x % m)) % m == 1)
                    return x;
            }
            return -1;
         }
    }
}