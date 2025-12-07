namespace AdventOfCode01.DummyNumbers;

public class DoubleDummyNumbersSearch : BaseDummyNumbersSearch
{
    public override bool IsDummyNumber(long number)
    {
        var nbDigits = Convert.ToInt32(Math.Floor(Math.Log10(number))) + 1;
        var oddNbDigits = (nbDigits & 1) == 1;

        if (oddNbDigits)
            return false;

        var halfNbDigits = nbDigits / 2;
        var splitDivider = Power10(halfNbDigits);
        var quotient = Math.DivRem(number, splitDivider, out var remainder);
        return quotient == remainder;
    }

    private static long Power10(int nbDigits)
    {
        if (nbDigits == 0)
            return 1L;

        return 10 * Power10(nbDigits - 1);
    }
}
