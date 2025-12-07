using AdventOfCode01.DummyNumbers;

namespace AdventOfCode01.Solutions;

internal class SolutionFinder2
{
    private DummyNumbersFinder _numberFinder;

    public SolutionFinder2(string filePath)
    {
        _numberFinder = new DummyNumbersFinder(filePath, new DoubleDummyNumbersSearch());
    }

    public long GetResult()
    {
        return _numberFinder.GetSum();
    }
}
