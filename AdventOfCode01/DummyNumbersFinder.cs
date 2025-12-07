using AdventOfCode01.DummyNumbers;

namespace AdventOfCode01;

public class DummyNumbersFinder
{
    private IEnumerable<Interval> _intervals;
    private BaseDummyNumbersSearch _dummyNumbers;

    public DummyNumbersFinder(string filePath, BaseDummyNumbersSearch dummyNumbers)
    {
        _dummyNumbers = dummyNumbers;
        var inputCommands = new ReadSafeInput(filePath);
        var firstLine = inputCommands.Lines.First();
        _intervals = firstLine
            .Split(",")
            .Select(ToInterval)
            .ToArray();
    }

    private Interval ToInterval(string strInterval)
    {
        var splitIndex = strInterval.IndexOf("-");
        ReadOnlySpan<char> spanPart1 = strInterval.AsSpan(0, splitIndex);
        ReadOnlySpan<char> spanPart2 = strInterval.AsSpan(splitIndex + 1);
        return new Interval(long.Parse(spanPart1), long.Parse(spanPart2));
    }

    public long GetSum()
    {
        return _intervals
            .Select(_dummyNumbers.GetDummyNumbersSum)
            .Sum();
    }
}
