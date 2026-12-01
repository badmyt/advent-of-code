using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AdventOfCode.Days;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day6 : DayBase
    {
        public Day6(int year) : base(year) { }

        public override void Run()
        {
            SolvePartOne();

            var lines = File.ReadAllLines(InputPath).ToList();
            long totalSum = 0;

            var signLine = lines[lines.Count - 1];
            var currentSign = signLine[0];
            var segmentStartIndex = 0;
            var segmentEndIndex = 0;
            for (int iterator = 1; iterator < signLine.Length; iterator++)
            {
                var newSign = signLine[iterator];
                if (newSign == ' ' && iterator != signLine.Length - 1)
                {
                    segmentEndIndex++;
                    continue;
                }

                segmentEndIndex = iterator - 2;
                if (iterator == signLine.Length - 1)
                    segmentEndIndex = iterator;

                var previousSegment = CalculateSegment(segmentStartIndex, segmentEndIndex, currentSign, lines);
                totalSum += previousSegment;

                segmentStartIndex = iterator;
                currentSign = newSign;
            }

            // 6169101504608 - too low
            Console.WriteLine($"Part 2, total sum: {totalSum}");
        }

        private static long CalculateSegment(int startIndex, int endIndex, char sign, List<string> lines)
        {
            var height = lines.Count - 1;
            long segmentResult = sign == '+' ? 0 : 1;

            for (int j = endIndex; j >= startIndex; j--)
            {
                string number = "";
                for (int i = 0; i < height; i++)
                {
                    var digit = lines[i][j];
                    if (digit == ' ')
                        continue;

                    number += digit;
                }

                number = number.Replace(" ", string.Empty);
                if (string.IsNullOrWhiteSpace(number))
                {
                    continue;
                }

                var longNumber = long.Parse(number);
                if (sign == '+')
                {
                    segmentResult += longNumber;
                }
                else
                {
                    segmentResult *= longNumber;
                }
            }

            return segmentResult;
        }

        private void SolvePartOne()
        {
            var lines = File.ReadAllLines(InputPath)
                .Select(x => x.Split(" ", StringSplitOptions.RemoveEmptyEntries))
                .ToList();
            var signs = lines[lines.Count - 1];
            var width = signs.Length;
            var numbers = lines.SkipLast(1).Select(x => x.Select(long.Parse).ToList()).ToList();
            long totalSum = 0;

            for (int j = 0; j < numbers[0].Count; j++)
            {
                var sign = signs[j];
                long columnResult = numbers[0][j];

                for (int i = 1; i < numbers.Count; i++)
                {
                    if (sign == "+")
                    {
                        columnResult += numbers[i][j];
                    }
                    else
                    {
                        columnResult *= numbers[i][j];
                    }
                }

                totalSum += columnResult;
            }

            Console.WriteLine($"Part 1, total sum: {totalSum}");
        }
    }
}
