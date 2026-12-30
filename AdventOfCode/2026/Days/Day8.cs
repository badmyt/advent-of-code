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
            var passwordStartInt = Convert.ToInt32(lines[1].Split(": ")[1]);
            var passwordLength = Convert.ToInt32(lines[2].Split(": ")[1]);
            Console.WriteLine($"Input: Seed - {seed}\nPwdStart - {passwordStartInt}\nPwdLen - {passwordLength}");
           
            var line = new StringBuilder(seed);
            var step = 1;
            //while (line.Length <= lineMaxLength)
            while (line.Length <= 6000)
            {
                var substring = new string(line.ToString().Substring(step - 1, step).Reverse().ToArray());
                line.Append(substring);
                step++;
            }

            var password = line.ToString().Substring(passwordStartInt - 1, passwordLength);
            Console.WriteLine("---------------------");
            Console.WriteLine($"Line is(take600):\n{line.ToString().Substring(0,6000)}\n---------------------");
            Console.WriteLine($"The password is: {password}");
            
            // pt 2
            long pwdStartLong = long.Parse($"1000000000000{passwordStartInt}");
            Console.WriteLine($"Pt2: pwdStartLong: {pwdStartLong}");
            
            var pwd = new StringBuilder();
            for (int i = 0; i < passwordLength; i++)
            {
                long pos = pwdStartLong - 1 + i;
                pwd.Append(GetCharAt(pos, seed));
            }

            Console.WriteLine($"Password at {pwdStartLong} (pt2): {pwd}"); // not nfhhsmjdsnhrjdsn , nsdjrhnsdjmshhfn
        }
        
        private static char GetCharAt(long pos, string seed)
        {
            while (pos >= seed.Length)
            {
                long d = pos - seed.Length;
                long n = (long)Math.Floor(
                    (Math.Sqrt(8.0 * d + 1) - 1) / 2
                ) + 1;

                while (n * (n - 1) / 2 > d)
                    n--;

                while (n * (n + 1) / 2 <= d)
                    n++;

                long j = d - n * (n - 1) / 2;
                long pNext = 2 * n - 2 - j;

                pos = pNext;
            }

            return seed[(int)pos];
        }

    }
}
