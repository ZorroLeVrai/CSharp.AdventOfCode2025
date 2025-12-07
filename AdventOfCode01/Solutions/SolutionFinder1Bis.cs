namespace AdventOfCode01.Solutions;

internal class SolutionFinder1Bis
{
    private const int DIAL_SIZE = 100;
    private const int ORIGINAL_POSITION = 50;
    private IEnumerable<string> _commands;
    private int _originalPosition;

    public SolutionFinder1Bis(string filePath)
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

    private int mirrorPosition(int position)
    {
        return (100 - position) % DIAL_SIZE;
    }

    private int GetNbZeroPosition()
    {
        var nbZeroHit = 0;
        foreach (var command in _commands)
        {
            var offset = GetOffSet(command);
            var hasToMirrorPosition = offset < 0;
            var relativePosition = hasToMirrorPosition ? mirrorPosition(_originalPosition) : _originalPosition;
            var newPosition = relativePosition + Math.Abs(offset);

            var quotient = Math.DivRem(newPosition, DIAL_SIZE, out var remainder);
            nbZeroHit += quotient;
            newPosition = remainder;

            if (hasToMirrorPosition)
                newPosition = mirrorPosition(newPosition);

            _originalPosition = newPosition;
        }
        return nbZeroHit;
    }

    public int GetResult()
    {
        return GetNbZeroPosition();
    }
}
