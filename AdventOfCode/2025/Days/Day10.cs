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
    public class Day10 : DayBase
    {
        public Day10(int year) : base(year) { }

        public override void Run()
        {
            var lines = File.ReadAllLines(InputPath);
            var machines = lines.Select(Machine.Parse).ToList();

            foreach (var machine in machines)
            {
                int lights = 0;
                var target = machine.TargetLights;
                var currentButtonsPressed = 1;
                var buttonsCount = machine.Buttons.Count;

                while (lights != target)
                {
                    lights = 0;
                    var combinations = GetIndexCombinations(buttonsCount, currentButtonsPressed);
                    foreach (var combo in combinations)
                    {
                        foreach (var buttonIndex in combo)
                        {
                            // press button - flip the bits
                        }
                    }
                }

            }

            Console.WriteLine($"");
        }

        public static Combinations<int> GetIndexCombinations(int arraySize, int length)
        {
            return new Combinations<int>(
                Enumerable.Range(1, arraySize),
                length
            );
        }

        private class Machine
        {
            public int TargetLights { get; set; } // bitmask
            public List<List<int>> Buttons { get; set; }
            public List<int> Voltages { get; set; }

            public string Text { get; set; }
            public int LightsCount { get; set; }

            public static Machine Parse(string line)
            {
                var split = line.Split(" ", StringSplitOptions.RemoveEmptyEntries).ToArray();
                var lights = split[0];
                int targetLights = 0;
                var lightsCount = 0;
                for (int i = lights.Length-2; i > 0; i--)
                {
                    lightsCount++;
                    var symbol = lights[i];
                    var isTrue = symbol == '#';
                    if (isTrue)
                    {
                        // invert N'th bit (N starts from zero)
                        // bit ^= (1 << N);
                        targetLights ^= 1 << (i-1);
                    }
                }

                var buttons = new List<List<int>>();
                for (int i = 1; i < split.Length - 1; i++)
                {
                    var lightsToggled = split[i]
                        .Replace("(", string.Empty)
                        .Replace(")", string.Empty)
                        .Split(",", StringSplitOptions.RemoveEmptyEntries)
                        .Select(int.Parse)
                        .ToList();
                    buttons.Add(lightsToggled);
                }

                var voltages = (split[split.Length - 1])
                    .Replace("{", string.Empty)
                    .Replace("}", string.Empty)
                    .Split(",", StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToList();

                return new Machine
                {
                    TargetLights = targetLights,
                    Buttons = buttons,
                    Voltages = voltages,
                    Text = line,
                    LightsCount = lightsCount
                };
            }

            public static (int Mask, int LightsCount) ParseMask(string lights)
            {
                int targetLights = 0;
                int lightsCount = 0;
                for (int i = lights.Length - 2; i > 0; i--)
                {
                    lightsCount++;
                    var symbol = lights[i];
                    var isTrue = symbol == '#';
                    if (isTrue)
                    {
                        targetLights ^= (1 << (i - 1)); // flipping the # bit
                    }
                }
                return (targetLights, lightsCount);
            }

            public static string ShowLights(int mask, int lightsCount)
            {
                var sb = new StringBuilder();
                sb.Append('[');

                for (int i = 0; i < lightsCount; i++)
                {
                    bool isOn = (mask & (1 << i)) != 0;
                    sb.Append(isOn ? '#' : '.');
                }

                sb.Append(']');
                return sb.ToString();
            }

            public override string ToString() => Text;
        }
    }
}
