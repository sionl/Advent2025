using Advent2025.Interfaces;
using Advent2025.Utils;

namespace Advent2025.Day1;

internal sealed class Solution : ISolution
{
    private const int DialSize = 100;
    private const int StartPosition = 50;

    public void Run()
    {
        string[] lines = FileHelper.ReadFile("Day1\\Input.txt");

        int position = StartPosition;

        int part1ZeroHits = 0;   // end-of-rotation hits (your original logic)
        long part2ZeroHits = 0;  // all clicks that land on 0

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

            if (distance < 0)
            {
                throw new InvalidOperationException($"Negative distance not supported in line: '{line}'");
            }

            // PART 2: count all clicks that land on 0 for this rotation,
            // starting from the current position
            part2ZeroHits += CountZerosHit(position, direction, distance);

            // Update position for both parts (we can safely mod distance for final position)
            position = ApplyRotation(position, direction, distance);

            // PART 1: only count if the dial ends on 0 after the rotation
            if (position == 0)
            {
                part1ZeroHits++;
            }
        }

        // Save both answers
        FileHelper.SaveOutput(part1ZeroHits.ToString(), "Day1\\OutputPart1.txt");
        FileHelper.SaveOutput(part2ZeroHits.ToString(), "Day1\\OutputPart2.txt");
    }

    private static int ApplyRotation(int position, char direction, int distance)
    {
        int distanceModulo = distance % DialSize;

        if (direction == 'L')
        {
            // Ensure we never get a negative result
            position = (position - distanceModulo + DialSize) % DialSize;
        }
        else // 'R'
        {
            position = (position + distanceModulo) % DialSize;
        }

        return position;
    }

    private static long CountZerosHit(int position, char direction, int distance)
    {
        if (distance <= 0)
        {
            return 0;
        }

        int firstStep;

        if (direction == 'R')
        {
            // Going right: from position to 0 takes (100 - position) steps, unless position == 0
            firstStep = position == 0 ? DialSize : DialSize - position;
        }
        else // 'L'
        {
            // Going left: from position to 0 takes position steps, unless position == 0
            firstStep = position == 0 ? DialSize : position;
        }

        if (firstStep > distance)
        {
            return 0;
        }

        // First hit at 'firstStep', then every full turn (100 clicks) after that
        return 1L + (distance - firstStep) / DialSize;
    }
}
