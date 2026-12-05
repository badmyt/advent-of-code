using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AdventOfCode.Days;
using Combinatorics.Collections;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day4 : DayBase
    {
        private const string Colors = "roygbv";
        
        public Day4(int year) : base(year) { }

        public override void Run()
        {
            var lines = File.ReadAllLines(InputPath);
            var totalInstructions = 0;

            foreach (var line in lines)
            {
                var validColors = new HashSet<char>();
                var illegibleColors = 0;
                foreach (var symbol in line)
                {
                    if (symbol == '?')
                        illegibleColors++;
                    else
                        validColors.Add(symbol);
                }

                if (validColors.Count <= 1)
                {
                    totalInstructions += 1;
                    continue;
                }
                
                var combinations = new Combinations<char>(
                    validColors,
                    illegibleColors
                ).ToList();

                var minInstruction = line.Length;
                
                foreach (var combination in combinations)
                {
                    var i = 0;
                    var sb = new StringBuilder();
                    foreach (var symbol in line)
                    {
                        if (symbol == '?')
                        {
                            sb.Append(combination[i]);
                            i++;
                        }
                        else
                        {
                            sb.Append(symbol);
                        }
                    }
                    var completedLine = sb.ToString();

                    var instructionLength = 0;
                }

                totalInstructions += minInstruction;
            }
            
            Console.WriteLine($"Total least instructions count: {totalInstructions}");
        }
    }
}
