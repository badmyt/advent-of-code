using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AdventOfCode.Days;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day2 : DayBase
    {
        public Day2(int year) : base(year) { }

        public override void Run()
        {
            var lines = File.ReadAllText(InputPath).Replace("\n", "").Replace("\r","").Split(",").ToList();

            long invalidIdSumPart1 = 0;
            long invalidIdSumPart2 = 0;

            foreach (var line in lines)
            {
                var start = long.Parse(line.Split("-")[0]);
                var end = long.Parse(line.Split("-")[1]);

                for (long i = start; i <= end; i++)
                {
                    //part1

                    var text = i.ToString();
                    if (text.Length % 2 != 0)
                        continue;

                    var left = text.Substring(0, text.Length / 2);
                    var right = text.Substring(text.Length / 2);
                    if (left == right)
                        invalidIdSumPart1 += i;
                }

                for (long i = start; i <= end; i++)
                {
                    //part 2
                    var text = i.ToString();

                    for (int repeats = 2; repeats <= text.Length; repeats++)
                    {
                        if (text.Length % repeats != 0)
                            continue;

                        var prevPart = text.Substring(0, text.Length / repeats);
                        var partLength = text.Length / repeats;
                        var invalid = true;
                        for (int index = partLength; index < text.Length; index += partLength)
                        {
                            var nextPart = text.Substring(index, partLength);
                            if (nextPart != prevPart)
                            {
                                invalid = false;
                                break;
                            }
                        }

                        if (invalid)
                        {
                            invalidIdSumPart2 += i;
                            break; //dont count same number twice
                        }
                    }
                }
            }
            
            Console.WriteLine($"Invalid ids sum part 1: {invalidIdSumPart1}");
            Console.WriteLine($"Invalid ids sum part 2: {invalidIdSumPart2}");
        }
    }
}
