using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AdventOfCode.Days;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day5 : DayBase
    {
        public Day5(int year) : base(year) { }

        public override void Run()
        {
            var input = ReadInput(InputPath);
            var originalRanges = input.Item1.ToList();
            //var sameFromAndTo = originalRanges.Count(x => x.From == x.To); // add this in the end
            var ranges = input.Item1.OrderBy(x => x.From)
                //.Where(x => x.From != x.To)
                .GroupBy(x => x.From)
                .Select(x => x.OrderByDescending(y => y.To).First()) // dedupe same 'from'
                .GroupBy(x => x.To)
                .Select(x => x.OrderBy(y => y.From).First()) // dedupe same 'to'
                .ToList()
                .Select(x => new Range { From = x.From, To = x.To })
                .ToList();
            var ids = input.Item2;

            // test

            var longMax = long.MaxValue;
            var nextLong = longMax + 1;

            // test

            var part1_freshCount = GetFreshCount_Part1(ranges, ids);
            long part2_totalFreshCount = 0;
            // merge ranges

            var circles = ranges.Count;
            for (var circle = 0; circle < circles; circle++)
            {
                for (int i = 0; i < ranges.Count; i++)
                {
                    var range = ranges[i];

                    var fullInclusiveRange = ranges.FirstOrDefault(x =>
                        x != range &&
                        (x.From >= range.From && x.From <= range.To) &&
                        (x.To >= range.From && x.To <= range.To));
                    if (fullInclusiveRange != null)
                    {
                        ranges.Remove(fullInclusiveRange);
                        break;
                    }

                    var rightInclusiveRange = ranges.FirstOrDefault(x =>
                        x != range &&
                        (x.From >= range.From && x.From <= range.To) &&
                        x.To > range.To);
                    if (rightInclusiveRange == null)
                        continue;

                    range.To = rightInclusiveRange.To;
                    ranges.Remove(rightInclusiveRange);
                    break;
                }
            }

            foreach (var range in ranges)
            {
                var freshCount = range.To - range.From + 1;
                part2_totalFreshCount += freshCount;
            }

            Console.WriteLine($"Part 1: fresh ingredients - {part1_freshCount}");
            Console.WriteLine($"Part 2: total fresh ingredients - {part2_totalFreshCount}");
            Console.ReadKey();
        }

        private static long GetFreshCount_Part1(List<Range> ranges, List<long> ids)
        {
            long freshCount = 0;
            foreach (var id in ids)
            {
                foreach (var range in ranges)
                {
                    if (id >= range.From && id <= range.To)
                    {
                        freshCount++;
                        break;
                    }
                }
            }
            return freshCount;
        }

        private static (List<(long From,long To)>, List<long>) ReadInput(string inputPath)
        {
            var lines = File.ReadAllLines(inputPath);

            var ranges = new List<(long, long)>();
            var ids = new List<long>();

            var readIds = false;
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    readIds = true;
                    continue;
                }

                if (!readIds)
                {
                    var split = line.Split("-").Select(long.Parse).ToArray();
                    ranges.Add((split[0], split[1]));
                }
                else
                {
                    ids.Add(long.Parse(line));
                }
            }

            return (ranges, ids);
        }

        private class Range
        {
            public long From { get; set; }
            public long To { get; set; }
            public override string ToString() => $"{From},{To}";
        }
    }
}
