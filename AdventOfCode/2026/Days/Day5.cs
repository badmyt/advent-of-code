using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static AdventOfCode.Extensions;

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
            Console.WriteLine($"Their sum is: {sum}");


            Console.WriteLine($"P2, Starting the grind..... {DateTime.UtcNow}");
            var random = new Random(DateTime.UtcNow.Millisecond);
            var val = 0;
            var counts = new HashSet<int>() { val };
            while (counts.Count < int.MaxValue) // need to break at some point
            {
                var nextButton = random.Next(0, buttons.Count);
                val = PressButton(val, buttons[nextButton]);
                counts.Add(val);
            }

            var p2sum = counts.Sum();
            Console.WriteLine($"P2 sum: {p2sum}");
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
            var output = int.Parse(Convert.ToString(input, 8));
            return (output > 9999) ? input : output;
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
            var output = input * mul;
            return output > 9999 ? input : output;
        }
        private static int Div(int input, int div)
        {
            return input / div;
        }
        private static int Rpl(int input, string replaced, string replacer)
        {
            if (replaced.Length != 1 || replacer.Length != 1)
                throw new InvalidOperationException("Boom");

            var result = $"{input}".Replace($"{replaced}", $"{replacer}");
            return int.Parse(result); ;
        }
        private static int App(int input, int appendix)
        {
            var output = int.Parse($"{input}{appendix}");
            return output > 9999 ? input : output;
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
