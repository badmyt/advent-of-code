using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AdventOfCode.Days;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day8 : DayBase
    {
        public Day8(int year) : base(year) { }

        public override void Run()
        {
            var lines = File.ReadAllLines(InputPath);
            var seed = lines[0].Split(": ")[1];
            var passwordStart = Convert.ToInt32(lines[1].Split(": ")[1]);
            var passwordLength = Convert.ToInt32(lines[2].Split(": ")[1]);
            var lineMaxLength = passwordStart + passwordLength + 1;
            var line = new StringBuilder(seed);
            var step = 1;
            while (line.Length <= lineMaxLength)
            {
                var substring = new string(line.ToString().Substring(step - 1, step).Reverse().ToArray());
                line.Append(substring);
                step++;
            }

            var password = line.ToString().Substring(passwordStart - 1, passwordLength);
            
            Console.WriteLine($"Line is: {line}\n--------------");
            Console.WriteLine($"The password is: {password}");
        }
    }
}
