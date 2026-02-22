using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SecurityAlgorithmsDashboard.Services
{
    public class RowTranspositionService
    {
        public string Encrypt(string input, string key)
        {
            if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(key)) return string.Empty;


            int[] keyOrder = ParseKey(key);
            if (keyOrder == null) return "Error: Invalid Key. Use space-separated integers (e.g., '3 1 4 2') " +
                    "or a single word.";

            int colCount = keyOrder.Length;
            int rowCount = (int)Math.Ceiling((double)input.Length / colCount);
            
            // pad input
            char[,] grid = new char[rowCount, colCount];
            int charIndex = 0;
            
            for (int r = 0; r < rowCount; r++)
            {
                for (int c = 0; c < colCount; c++)
                {
                    if (charIndex < input.Length)
                        grid[r, c] = input[charIndex++];
                    else
                        grid[r, c] = 'X'; 
                }
            }
            //[2 1 3 4]
            StringBuilder result = new StringBuilder();
            for (int k = 1; k <= colCount; k++)
            {
                int colIndex = Array.IndexOf(keyOrder, k); 
                if (colIndex == -1) return "Error";

                for (int r = 0; r < rowCount; r++)
                {
                    result.Append(grid[r, colIndex]);
                }
            }

            return result.ToString();
        }

        public string Decrypt(string input, string key)
        {
            if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(key))
                return string.Empty;

            int[] keyOrder = ParseKey(key);
            if (keyOrder == null) return "Error: Invalid Key.";

            int colCount = keyOrder.Length;
            int rowCount = (int)Math.Ceiling((double)input.Length / colCount);
            
            char[,] grid = new char[rowCount, colCount];
            int charIndex = 0;

            // fill
            for (int k = 1; k <= colCount; k++)
            {
                int colIndex = Array.IndexOf(keyOrder, k);
                if (colIndex == -1) return "Error.";

                for (int r = 0; r < rowCount; r++)
                {
                    if (charIndex < input.Length)
                        grid[r, colIndex] = input[charIndex++];
                }
            }

            StringBuilder result = new StringBuilder();
            for (int r = 0; r < rowCount; r++)
            {
                for (int c = 0; c < colCount; c++)
                {
                    result.Append(grid[r, c]);
                }
            }

            return result.ToString().TrimEnd('X'); 
        }

        private int[] ParseKey(string key)
        {
            // numbers
            try 
            {
                var parts = key.Replace(",", " ").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.All(p => int.TryParse(p, out _)))
                {
                    return parts.Select(int.Parse).ToArray();
                }
            }
            catch {}

            
            var chars = key.ToUpper().Where(char.IsLetter).ToArray();
            if (chars.Length == 0) return null;

            var sorted = chars.Select((c, i) => new { Char = c, OriginalIndex = i })
                              .OrderBy(x => x.Char)
                              .ThenBy(x => x.OriginalIndex)
                              .ToList();
            
            int[] ranks = new int[chars.Length];
            for (int rank = 1; rank <= chars.Length; rank++)
            {
                ranks[sorted[rank - 1].OriginalIndex] = rank;
            }
            
            return ranks;
        }
    }
}
