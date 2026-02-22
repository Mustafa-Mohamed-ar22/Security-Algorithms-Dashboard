namespace SecurityAlgorithmsDashboard.Services
{
    public class RailFenceService
    {
        public string Encrypt(string input, int rails)
        {
            if (string.IsNullOrEmpty(input) || rails <= 1)
                return input;

            // string for each row
            
            List<string> rows = new List<string>();
            for (int i = 0; i < rails; i++)
                rows.Add("");

            int index = 0;

            // column by column
            //  
            //  
            // 
            while (index < input.Length)
            {
                for (int i = 0; i < rails && index < input.Length; i++)
                {
                    rows[i]+=input[index];
                    index++;
                }
            }
            // row by row
            string result = "";
            foreach (var row in rows)
                result+=row;

            return result.ToUpper();
        }

        public string Decrypt(string input, int rails)
        {
            if (string.IsNullOrEmpty(input) || rails <= 1)
                return input;

            int len = input.Length;
            int fullCols = len / rails;
            int extra = len % rails;

            // number of characters in each rail
            int[] railLengths = new int[rails];
            for (int i = 0; i < rails; i++)
            {
                railLengths[i] = fullCols + (i < extra ? 1 : 0);
            }

            // fill
            string[] railsArr = new string[rails];
            int pos = 0;
            for (int i = 0; i < rails; i++)
            {
                railsArr[i] = input.Substring(pos, railLengths[i]);
                pos += railLengths[i];
            }

            // read column by column
            string result = "";
            int[] railIndexes = new int[rails];

            bool charsLeft = true;

            while (charsLeft)
            {
                charsLeft = false;

                for (int r = 0; r < rails; r++)
                {
                    if (railIndexes[r] < railsArr[r].Length)
                    {
                        result += railsArr[r][railIndexes[r]];
                        railIndexes[r]++;
                        charsLeft = true;
                    }
                }
            }
            return result.ToUpper();
        }
    }
}
