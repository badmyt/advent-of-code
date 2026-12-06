using AdventOfCode.Days;
using Combinatorics.Collections;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using static AdventOfCode.Extensions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdventOfCode.Days
{
    public class Day5 : DayBase
    {
        public Day5(int year) : base(year) { }

        private const int ButtonPresses = 3;

        public override void Run()
        {
            var buttons = File.ReadAllText(InputPath)
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Replace("]", string.Empty).Replace("[", string.Empty))
                .ToList();
            var buttonPermutations = GetPermutations(Enumerable.Range(0, buttons.Count), ButtonPresses);

            var reachableNumbers = new List<(int Number, List<string> Buttons)>();
            foreach (var permutation in buttonPermutations)
            {
                var number = 0;
                var buttonStrings = new List<string>();

                foreach (var buttonAction in permutation)
                {
                    var button = buttons[buttonAction];
                    number = PressButton(number, button);
                    buttonStrings.Add(button);
                }

                reachableNumbers.Add((number, buttonStrings));
            }

            var grouped = reachableNumbers.GroupBy(x => x.Number).Select(x => x.First()).ToList();
            var ordered = grouped.OrderBy(x => x.Number).ToList();
            var sum = ordered.Sum(x => x.Number);
            Console.WriteLine($"Reachable numbers for {ButtonPresses} button presses:");
            foreach (var number in ordered)
            {
                Console.WriteLine($"{number.Number}: {string.Join("", number.Buttons.Select(y => $"[{y}]").ToArray())}");
            }

            // 14627 - too low
            Console.WriteLine($"Their sum is: {sum}");
        }

        private int PressButton(int input, string button)
        {
            if (button == "oct")
                return Oct(input);
            else if (button == "bksp")
                return Bksp(input);
            else if (button[0] == '*')
                return Mul(input, int.Parse(new string(button.Skip(1).ToArray())));
            else if (button[0] == '/')
                return Div(input, int.Parse(new string(button.Skip(1).ToArray())));
            else if (button.Contains("->"))
                return Rpl(input, button.Split("->").ToArray()[0], button.Split("->").ToArray()[1]);
            else
                return App(input, int.Parse(button));
        }

        private static int Oct(int input)
        {
            return int.Parse(Convert.ToString(input, 8));
        }
        private static int Bksp(int input)
        {
            var inputString = $"{input}";
            if (inputString.Length <= 1)
            {
                return 0;
            }
            var result = int.Parse(inputString.Substring(0, inputString.Length - 1));
            return result;
        }
        private static int Mul(int input, int mul)
        {
            return input * mul;
        }
        private static int Div(int input, int div)
        {
            return input / div;
        }
        private static int Rpl(int input, string replaced, string replacer)
        {
            if (input == 0)
                return int.Parse($"{replacer}");

            if (replaced.Length != 1 || replacer.Length != 1)
                throw new InvalidOperationException("Boom");

            var result = $"{input}".Replace($"{replaced}", $"{replacer}");
            return int.Parse(result); ;
        }
        private static int App(int input, int appendix)
        {
            return int.Parse($"{input}{appendix}");
        }

        private List<IReadOnlyList<int>> GetPermutations(IEnumerable<int> options, int length)
        {
            var values = options.ToArray();
            var result = new List<IReadOnlyList<int>>();

            if (length <= 0 || values.Length == 0)
                return result;

            var buffer = new int[length];

            void Generate(int depth)
            {
                if (depth == length)
                {
                    result.Add(buffer.ToArray());
                    return;
                }

                foreach (var value in values)
                {
                    buffer[depth] = value;
                    Generate(depth + 1);
                }
            }

            Generate(0);

            return result;
        }
    }
}
