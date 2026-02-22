using System.Text;

namespace SecurityAlgorithmsDashboard.Services
{
    public class PlayfairService
    {
        public string Encrypt(string input, string key)
        {
            if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(key)) return string.Empty;
            
            char[,] matrix = GenerateMatrix(key);
            string preparedInput = PrepareInput(input);
            return Process(preparedInput, matrix, true);
        }

        public string Decrypt(string input, string key)
        {
            if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(key)) return string.Empty;

            char[,] matrix = GenerateMatrix(key);
            string preparedInput = input.ToUpper().Replace("J", "I");
             
             preparedInput = new string(preparedInput.Where(char.IsLetter).ToArray());

            return Process(preparedInput, matrix, false);
        }

        private string Process(string input, char[,] matrix, bool encrypt)
        {
            StringBuilder result = new StringBuilder();
          
            int shift = encrypt ? 1 : -1;

            for (int i = 0; i < input.Length; i += 2)
            {
                if (i + 1 >= input.Length) break; 

                char a = input[i];
                char b = input[i + 1];

                (int r1, int c1) = FindPosition(matrix, a);
                (int r2, int c2) = FindPosition(matrix, b);

                if (r1 == r2)
                {
                    // Same row
                    result.Append(matrix[r1, Mod(c1 + shift, 5)]);
                    result.Append(matrix[r2, Mod(c2 + shift, 5)]);
                }
                else if (c1 == c2)
                {
                    // Same column
                    result.Append(matrix[Mod(r1 + shift, 5), c1]);
                    result.Append(matrix[Mod(r2 + shift, 5), c2]);
                }
                else
                {
                    result.Append(matrix[r1, c2]);
                    result.Append(matrix[r2, c1]);
                }
            }

            return result.ToString();
        }

        private int Mod(int x, int m)
        {
            return (x % m + m) % m;
        }

        private (int, int) FindPosition(char[,] matrix, char c)
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (matrix[i, j] == c) return (i, j);
                }
            }
            return (-1, -1);
        }

        private char[,] GenerateMatrix(string key)
        {
            key = key.ToUpper().Replace("J", "I");
            string alphabet = "ABCDEFGHIKLMNOPQRSTUVWXYZ"; 
            string keyString = new string((key + alphabet).Where(char.IsLetter).Distinct().ToArray());

            char[,] matrix = new char[5, 5];
            int index = 0;
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (index < keyString.Length)
                        matrix[i, j] = keyString[index++];
                }
            }
            return matrix;
        }

        private string PrepareInput(string input)
        {
            input = input.ToUpper().Replace("J", "I");
            var sb = new StringBuilder();
            
            foreach (char c in input)
            {
                if (char.IsLetter(c)) sb.Append(c);
            }

            string clean = sb.ToString();
            sb.Clear();

            for (int i = 0; i < clean.Length; i++)
            {
                sb.Append(clean[i]);
               
                // ????? ?????
                if (i + 1 < clean.Length)
                {
                    if (clean[i] == clean[i + 1])
                    {
                        sb.Append('X'); 
                    }
                    else
                    {
                        sb.Append(clean[i + 1]);
                        i++; 
                    }
                }
                else
                {
                    sb.Append('X'); // odd
                }
            }
            return sb.ToString();
        }
    }
}
