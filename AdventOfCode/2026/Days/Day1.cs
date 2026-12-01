using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AdventOfCode.Days;

namespace AdventOfCode.Days
{
    public class Day1 : DayBase
    {
        public Day1(int year) : base(year) { }

        public override void Run()
        {
            var numbers = File.ReadAllLines(InputPath).Select(x => int.Parse(x)).ToList();
            var grouped = numbers.GroupBy(x => x).OrderByDescending(x => x.Count()).ToList();
            var top3 = grouped.Take(3).Select(x => x.First()).ToList();
            long mul = top3.Aggregate(1, (x, y) => x * y);

            Console.WriteLine($"Top 3 numbers are: {string.Join(", ", top3)}");
            Console.WriteLine($"Multiply: {mul}");

            var grouped2 = numbers.GroupBy(x => x).OrderBy(x => x.Count()).ToList();
            var bot3 = grouped2.Take(3).Select(x => x.First()).ToList();
            var mul_part2 = bot3.Aggregate(1, (x, y) => x * y);

            Console.WriteLine($"Bot 3 numbers are: {string.Join(", ", bot3)}");
            Console.WriteLine($"Multiply pt2: {mul_part2}");
        }
    }
}
