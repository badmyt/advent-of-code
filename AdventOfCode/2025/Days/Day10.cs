using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AdventOfCode.Days;
using Combinatorics.Collections;
using Google.OrTools.Sat;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day10 : DayBase
    {
        public Day10(int year) : base(year) { }

        public override void Run()
        {
            var lines = File.ReadAllLines(InputPath);
            var machines_part1 = lines.Select(Machine.Parse).ToList();
            SolvePart1(machines_part1);

            var machines_part2 = lines.Select(Machine.Parse).ToList();
            SolvePart2(machines_part2);

            Console.WriteLine($"Part 1:");
            Console.WriteLine($"{string.Join(", ", machines_part1.Select(x => x.ResultPressesNeeded))}");
            Console.WriteLine($"Total presses needed: {machines_part1.Sum(x => x.ResultPressesNeeded)}");

            Console.WriteLine($"\nPart 2:");
            Console.WriteLine($"Total presses needed: {machines_part2.Sum(x => x.ResultPressesNeeded)}");
        }

        private static void SolvePart2(List<Machine> machines)
        {
            foreach (var machine in machines)
            {
                var targetJoltages = machine.TargetJoltages;
                var constraints = new List<IntVar>();

                //create cp model (constraint-programming model)
                var model = new CpModel();

                for (int i = 0; i < targetJoltages.Count; i++)
                {
                    // add constraints
                    var xN = model.NewIntVar(0, targetJoltages[i], $"x{i}");
                    constraints.Add(xN);
                    model.Add(xN == targetJoltages[i]);
                }

                // create solver
                var solver = new CpSolver();
                var status = solver.Solve(model);

                long buttonsPressedTotal = 0;

                Console.WriteLine($"Machine: {machine}");

                var index = 1;
                foreach (var constraint in constraints)
                {
                    var solverValue = solver.Value(constraint);
                    buttonsPressedTotal += solverValue;
                    Console.Write($"x{index} = {solverValue}, ");
                }

                Console.WriteLine($"\nTotal buttons pressed: {buttonsPressedTotal}\n");
            }
        }

        private static void PushButton(List<int> button, int[] joltages)
        {
            foreach (var levelIndex in button)
            {
                joltages[levelIndex] += 1;
            }
        }

        private static bool AreEqual(int[] arr1, int[] arr2)
        {
            if (arr1.Length != arr2.Length)
                return false;

            for (int i = 0; i < arr1.Length; i++)
            {
                if (arr1[i] != arr2[i])
                    return false;
            }

            return true;
        }

        private static void SolvePart1(List<Machine> machines)
        {
            foreach (var machine in machines)
            {
                var target = machine.TargetLights;
                var buttonsCount = machine.Buttons.Count;
                var currentButtonsPressed = 0;
                bool finished = false;
                while (!finished)
                {
                    currentButtonsPressed++;

                    var combinations = Combinations(buttonsCount, currentButtonsPressed, allowRepeats: false);
                    foreach (var combo in combinations)
                    {
                        if (combo.Length == 3
                            && combo[0] == 2
                            && combo[1] == 3
                            & combo[2] == 4)
                        {
                            //debug
                        }


                        int lights = 0;
                        var buttons = TakeByIndexes(machine.Buttons, combo);
                        foreach (var button in buttons)
                        {
                            lights = FlipBits(lights, button, machine.LightsCount); // todo: wrong

                            if (lights == target)
                            {
                                machine.ResultPressesNeeded = currentButtonsPressed;
                                finished = true;
                                break;
                            }
                        }

                        if (finished == true)
                        {
                            break;
                        }
                    }
                }
            }
        }

        public static T[] TakeByIndexes<T>(IList<T> source, int[] indexes)
        {
            var result = new T[indexes.Length];

            for (int i = 0; i < indexes.Length; i++)
                result[i] = source[indexes[i]];

            return result;
        }

        public static Combinations<int> GetIndexCombinations(int arraySize, int length)
        {
            return new Combinations<int>(
                Enumerable.Range(1, arraySize),
                length
            );
        }

        public static IEnumerable<int[]> Combinations(
            int n,
            int k,
            bool allowRepeats
        )
        {
            if (k <= 0 || n <= 0)
                yield break;

            var result = new int[k];

            for (int i = 0; i < k; i++)
                result[i] = allowRepeats ? 0 : i;

            while (true)
            {
                var copy = new int[k];
                Array.Copy(result, copy, k);
                yield return copy;

                int pos = k - 1;

                if (allowRepeats)
                {
                    // find rightmost element < n-1
                    while (pos >= 0 && result[pos] == n - 1)
                        pos--;

                    if (pos < 0)
                        yield break;

                    result[pos]++;
                    for (int i = pos + 1; i < k; i++)
                        result[i] = result[pos];
                }
                else
                {
                    // find rightmost element that can increment
                    while (pos >= 0 && result[pos] == n - k + pos)
                        pos--;

                    if (pos < 0)
                        yield break;

                    result[pos]++;
                    for (int i = pos + 1; i < k; i++)
                        result[i] = result[i - 1] + 1;
                }
            }

            /* old
            if (k <= 0 || k > n)
                yield break;

            var result = new int[k];

            // initial combination: 0,1,2,...,k-1
            for (int i = 0; i < k; i++)
                result[i] = i;

            while (true)
            {
                // emit copy
                var copy = new int[k];
                Array.Copy(result, copy, k);
                yield return copy;

                // find position to increment
                int pos;
                for (pos = k - 1; pos >= 0 && result[pos] == n - k + pos; pos--) ;

                if (pos < 0)
                    yield break;

                // increment and fix tail
                result[pos]++;
                for (int i = pos + 1; i < k; i++)
                    result[i] = result[i - 1] + 1;
            }
            old */
        }

        public static int FlipBits(int val, IEnumerable<int> bits, int bitCount)
        {
            foreach (var bit in bits)
            {
                val ^= 1 << (bitCount - bit - 1);
            }
            return val;
        }

        private class Machine
        {
            public int TargetLights { get; set; } // bitmask
            public List<List<int>> Buttons { get; set; }
            public List<int> TargetJoltages { get; set; }

            public string Text { get; set; }
            public int LightsCount { get; set; }

            public int ResultPressesNeeded { get; set; }

            public static Machine Parse(string line)
            {
                var split = line.Split(" ", StringSplitOptions.RemoveEmptyEntries).ToArray(); //"[.#...]"
                var lights = split[0][1..^1]; // ".#..."
                int targetLights = 0;
                int bitCount = lights.Length;
                for (int i = 0; i < bitCount; i++)
                {
                    if (lights[i] == '#')
                    {
                        // invert N'th bit (N starts from zero)
                        // bit ^= (1 << N);
                        // however we invert the highest bit first, so using lightsCount - i - 1
                        targetLights |= 1 << (bitCount - i - 1);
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

                var joltages = (split[split.Length - 1])
                    .Replace("{", string.Empty)
                    .Replace("}", string.Empty)
                    .Split(",", StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToList();

                return new Machine
                {
                    TargetLights = targetLights,
                    Buttons = buttons,
                    TargetJoltages = joltages,
                    Text = line,
                    LightsCount = bitCount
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
