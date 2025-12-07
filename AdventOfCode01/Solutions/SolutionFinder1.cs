namespace AdventOfCode01.Solutions;

internal class SolutionFinder1
{
    private const int DIAL_SIZE = 100;
    private const int ORIGINAL_POSITION = 50;
    private IEnumerable<string> _commands;
    private int _originalPosition;

    public SolutionFinder1(string filePath)
    {
        var inputCommands = new ReadSafeInput(filePath);
        _commands = inputCommands.Lines;
        _originalPosition = ORIGINAL_POSITION;
    }

    private static int GetOffSet(string command)
    {
        if (string.IsNullOrEmpty(command))
            return 0;

        switch (command[0])
        {
            case 'L':
                return -1 * int.Parse(command.Substring(1));
            case 'R':
                return int.Parse(command.Substring(1));
            default:
                throw new ArgumentException($"Unknown command: {command[0]}");
        }
    }

    private int GetNbZeroPosition()
    {
        var nbZeroHit = 0;
        foreach (var command in _commands)
        {
            _originalPosition = (_originalPosition + GetOffSet(command)) % DIAL_SIZE;
            if (_originalPosition == 0)
            {
                ++nbZeroHit;
            }
        }
        return nbZeroHit;
    }

    public int GetResult()
    {
        return GetNbZeroPosition();
    }
}
