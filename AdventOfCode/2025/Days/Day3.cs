using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AdventOfCode.Days;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day3 : DayBase
    {
        public Day3(int year) : base(year) { }

        public override void Run()
        {
            var banks = File.ReadAllLines(InputPath);

            // part1

            var totalJoltagePart1 = 0;
            foreach (var bank in banks)
            {
                int bankJoltage = 0;
                for (int i = 0; i < bank.Length - 1; i++)
                {
                    for (int j = i+1; j < bank.Length; j++)
                    {
                        var joltage = int.Parse($"{bank[i]}{bank[j]}");
                        bankJoltage = joltage > bankJoltage ? joltage : bankJoltage;
                    }
                }

                totalJoltagePart1 += bankJoltage;
            }
            
            Console.WriteLine($"Part1, Total joltage: {totalJoltagePart1}");

            // part2

            long totalJoltagePart2 = 0;
            foreach (var bank in banks)
            {
                var joltageSb = new StringBuilder();
                
                var i = 0;
                while (joltageSb.Length != 12)
                {
                    if (joltageSb.Length == 11)
                    {
                        //break;
                    }

                    var selection = bank.Substring(i, bank.Length - i - (12 - joltageSb.Length) + 1);
                    var max = 0;
                    var maxIndex = 0;
                    for (int j = 0; j < selection.Length; j++)
                    {
                        var current = selection[j] - '0'; // convert char to int
                        if (current > max)
                        {
                            max = current;
                            maxIndex = j;
                        }
                    }

                    joltageSb.Append(max.ToString());

                    i += maxIndex;
                    i++;
                }

                var bankJoltageString = joltageSb.ToString();
                var bankJoltage = long.Parse(bankJoltageString);
                totalJoltagePart2 += bankJoltage;
            }

            Console.WriteLine($"Part2, Total joltage: {totalJoltagePart2}");
            Console.ReadKey();
            Environment.Exit(0);
        }
    }
}
