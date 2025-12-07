using AdventOfCode01.DummyNumbers;

namespace AdventOfCode01.Solutions;

internal class SolutionFinder2Bis
{
    private DummyNumbersFinder _numberFinder;

    public SolutionFinder2Bis(string filePath)
    {
        _numberFinder = new DummyNumbersFinder(filePath, new MultipleDummyNumbersSearch());
    }

    public long GetResult()
    {
        return _numberFinder.GetSum();
    }
}
