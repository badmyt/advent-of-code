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
            var lines = File.ReadAllLines(InputPath);
            var rotations = lines.Select(x =>
            {
                var sign = x[0] == 'L' ? -1 : 1;
                return long.Parse(x.Substring(1)) * sign;
            }).ToArray();

            long start = 0;
            long end = 99;
            long width = end - start + 1;
            long current = 50;

            /*long start = 0;
            long end = 1;
            long width = end - start + 1;
            long current = 0;*/

            long zeroCounterPartOne = 0;
            long zeroCounterPartTwo = 0;

            for (int i = 0; i < rotations.Length; i++)
            {
                var rotationRaw = rotations[i];
                var rotation = rotationRaw % width;
                if (rotation == 0)
                {
                    // edge case when its exactly X circles
                    var spins = rotationRaw / width;
                    zeroCounterPartTwo += Math.Abs(spins);
                    continue;
                }

                var isNegative = rotation < 0;
                var next = current + rotation;
                var zeroCrossed = (next < start && current != 0) || (next > end && current != end);
                long clicks = Math.Abs(rotationRaw / width + (zeroCrossed ? 1 : 0));
                long diff = 0;
                if (next < start)
                {
                    diff = next + 1;
                    diff %= width;
                    current = end + diff; // + because value is negative
                }
                else if (next > end)
                {
                    diff = next - end - 1;
                    diff %= width;
                    current = diff;
                }
                else
                {
                    current = next;
                    if (current == 0)
                        clicks++;
                }

                if (current == 0)
                    zeroCounterPartOne++;

                zeroCounterPartTwo += clicks;
            }

            // 2017 too low
            // 5556 too low
            // 5744 too low
            // 5745 too low


            // stupid solution
            long currentStupid = 50;
            var zeroCountStupid = 0;
            for (int i = 0; i < rotations.Length; i++)
            {
                var sign = Math.Sign(rotations[i]);
                var rotation = Math.Abs(rotations[i]);
                for (int j = 0; j < rotation; j++)
                {
                    currentStupid += 1 * sign;

                    if (currentStupid < 0)
                        currentStupid = end;

                    if (currentStupid > end)
                        currentStupid = 0;

                    if (currentStupid == 0)
                        zeroCountStupid++;
                }
            }

            Console.WriteLine($"Zero was hit {zeroCounterPartOne} times at the end of rotations");
            Console.WriteLine($"Zero was hit {zeroCounterPartTwo} totally");
            Console.WriteLine($"Zero was hit {zeroCountStupid} totally, counted stupidly");
        }
    }
}
