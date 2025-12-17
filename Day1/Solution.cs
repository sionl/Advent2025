using Advent2025.Interfaces;

namespace Advent2025.Day1;

internal class Solution : ISolution
{
    private const int DialSize = 100;
    private const int StartPosition = 50;

    public void Run()
    {
        string[] lines = File.ReadAllText("Day1\\Input1.txt").Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

        int position = StartPosition;
        int zeroHits = 0;

        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();
            if (string.IsNullOrEmpty(line))
            {
                continue;
            }

            // First character: L or R
            char direction = line[0];
            if (direction != 'L' && direction != 'R')
            {
                throw new InvalidOperationException($"Invalid direction in line: '{line}'");
            }

            // Remaining characters: distance
            if (!int.TryParse(line.AsSpan(1), out int distance))
            {
                throw new InvalidOperationException($"Invalid distance in line: '{line}'");
            }

            distance %= DialSize;

            if (direction == 'L')
            {
                position = (position - distance) % DialSize;
                if (position < 0)
                {
                    position += DialSize;
                }
            }
            else // direction == 'R'
            {
                position = (position + distance) % DialSize;
            }

            if (position == 0)
            {
                zeroHits++;
            }
        }

        using StreamWriter writer = new StreamWriter("Day1\\Output.txt");
        writer.Write(zeroHits.ToString());
    }
}
