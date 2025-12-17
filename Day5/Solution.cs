namespace Advent2025.Day5;

using System;
using System.Collections.Generic;
using Advent2025.Interfaces;
using Advent2025.Utils;

internal sealed class Solution : ISolution
{
    public void Run()
    {
        string[] lines = FileHelper.ReadFile("Day5\\Input.txt");

        var ranges = new List<(long Start, long End)>();
        var ingredientIds = new List<long>();

        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (string.IsNullOrEmpty(line))
            {
                // Ignore blank lines entirely
                continue;
            }

            // Try to parse as a range first
            var parts = line.Split('-', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2 &&
                long.TryParse(parts[0], out long start) &&
                long.TryParse(parts[1], out long end))
            {
                if (end < start)
                {
                    (start, end) = (end, start);
                }

                ranges.Add((start, end));
                continue;
            }

            // Otherwise, treat as ingredient ID (for part 1)
            if (!long.TryParse(line, out long id))
            {
                throw new InvalidOperationException($"Invalid ingredient ID line: '{line}'");
            }

            ingredientIds.Add(id);
        }

        var mergedRanges = MergeRanges(ranges);

        // Part 1: how many of the available ingredient IDs are fresh?
        long freshCountPart1 = 0;
        foreach (long id in ingredientIds)
        {
            if (IsFresh(id, mergedRanges))
            {
                freshCountPart1++;
            }
        }

        // Part 2: how many ingredient IDs are considered fresh in total?
        long freshCountPart2 = CountAllFreshIds(mergedRanges);

        FileHelper.SaveOutput(freshCountPart1.ToString(), "Day5\\OutputPart1.txt");
        FileHelper.SaveOutput(freshCountPart2.ToString(), "Day5\\OutputPart2.txt");
    }

    private static List<(long Start, long End)> MergeRanges(List<(long Start, long End)> ranges)
    {
        var result = new List<(long Start, long End)>();

        if (ranges.Count == 0)
        {
            return result;
        }

        ranges.Sort((a, b) => a.Start.CompareTo(b.Start));

        var (currentStart, currentEnd) = ranges[0];

        for (int i = 1; i < ranges.Count; i++)
        {
            var (start, end) = ranges[i];

            // Overlapping or touching: merge
            if (start <= currentEnd + 1)
            {
                if (end > currentEnd)
                {
                    currentEnd = end;
                }
            }
            else
            {
                result.Add((currentStart, currentEnd));
                (currentStart, currentEnd) = (start, end);
            }
        }

        result.Add((currentStart, currentEnd));
        return result;
    }

    private static bool IsFresh(long id, List<(long Start, long End)> ranges)
    {
        // Binary search over merged, non-overlapping ranges
        int lo = 0;
        int hi = ranges.Count - 1;

        while (lo <= hi)
        {
            int mid = lo + ((hi - lo) / 2);
            var (start, end) = ranges[mid];

            if (id < start)
            {
                hi = mid - 1;
            }
            else if (id > end)
            {
                lo = mid + 1;
            }
            else
            {
                return true; // inside this range
            }
        }

        return false;
    }

    private static long CountAllFreshIds(List<(long Start, long End)> ranges)
    {
        long total = 0;
        foreach (var (start, end) in ranges)
        {
            total += (end - start + 1);
        }

        return total;
    }
}
