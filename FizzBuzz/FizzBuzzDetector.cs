using System.Text;

namespace FizzBuzz
{
    public class FizzBuzzDetector
    {
        private const string Fizz = "Fizz", Buzz = "Buzz", FizzBuzz = "FizzBuzz";

        public FizzBuzzResult getOverlappings(string input)
        {
            int count = 0;
            int replaceCount = 0;
            int r = 0;

            StringBuilder result = new StringBuilder();

            while (r < input.Length)
            {
                if (!char.IsLetterOrDigit(input[r]))
                {
                    result.Append(input[r]);
                    r++;
                    continue;
                }

                int l = r;

                while (r < input.Length)
                {
                    if (char.IsLetterOrDigit(input[r]))
                        r++;
                    else if (input[r] == '\'' && r + 1 < input.Length && char.IsLetterOrDigit(input[r + 1]))
                        r++;
                    else
                        break;
                }

                    string word = input.Substring(l, r - l);

                count++;

                if (count % 15 == 0)
                {
                    result.Append(FizzBuzz);
                    replaceCount++;
                }
                else if (count % 3 == 0)
                {
                    result.Append(Fizz);
                    replaceCount++;
                }
                else if (count % 5 == 0)
                {
                    result.Append(Buzz);
                    replaceCount++;
                }
                else
                {
                    result.Append(word);
                }
            }

            return new FizzBuzzResult( result.ToString(), replaceCount);
        }
    }
}
