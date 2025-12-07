using System.Text;

namespace AdventOfCode01.DummyNumbers;

public class MultipleDummyNumbersSearch : BaseDummyNumbersSearch
{
    public override bool IsDummyNumber(long number)
    {
        var numInStr = number.ToString();
        var nbDigits = numInStr.Length;
        for (var i = 1; i < nbDigits; ++i)
        {
            if (IsCurrentLengthDivisorOfNbDigits(i)
                && IsNumberContainsMultiple(numInStr.AsSpan(0, i)))
                return true;
        }

        return false;

        bool IsCurrentLengthDivisorOfNbDigits(int nbLength)
            => nbDigits % nbLength == 0;

        bool IsNumberContainsMultiple(ReadOnlySpan<char> duplicatedText)
        {
            var nbDuplication = nbDigits / duplicatedText.Length;
            var generatedString = GenerateString(duplicatedText, nbDuplication);
            return string.Equals(generatedString, numInStr, StringComparison.Ordinal);
        }

        string GenerateString(ReadOnlySpan<char> text, int nbTimes)
        {
            var result = new StringBuilder();
            for (var i = 0; i < nbTimes; ++i)
            {
                result.Append(text);
            }
            return result.ToString();
        }
    }
}
