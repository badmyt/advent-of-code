using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AdventOfCode.Days;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day9 : DayBase
    {
        public Day9(int year) : base(year) { }

        public override void Run()
        {
            var lines = File.ReadAllLines(InputPath);


            var test0 = @"F-7
|#|
L-J"; // 50104

            var test1 = @"F-7#F7
L.....
F..JF.
L..7..
F.....
L-J#LJ"; // 26338

            var test2 = @"..........
.|.F..|...
..|....-..
...L.F-..J
L...#...-.
.....-...|
..7#L..|..
|.........
..||..-.-.
.........."; // 1853455
                
                
            Console.WriteLine($"test0 print cost: {CalculateBoard(ToCharBoard(test0))}\n{test0}");
            Console.WriteLine($"test1 print cost: {CalculateBoard(ToCharBoard(test1))}\n{test1}");
            Console.WriteLine($"test2 print cost: {CalculateBoard(ToCharBoard(test2))}\n{test2}");
        }

        private static char[][] ToCharBoard(string oneStringBoard)
        {
            return ToCharBoard(oneStringBoard.Replace("\r", string.Empty).Split("\n"));
        }
        
        private static char[][] ToCharBoard(string[] stringBoard)
        {
            return stringBoard.Select(line => line.ToCharArray()).ToArray();
        }

        private static long CalculateBoard(char[][] board)
        {
            var width = board.Length;
            long sum = 0;
            
            for (int i = 0; i < width; i++)
                for (int j = 0; j < width; j++)
                {
                    var symbol = board[i][j];
                    var colFactor = i;
                    var rowFactor = j * 1000;
                    var posFactor = 1 + colFactor + rowFactor;
                    var charCost = ToCost(symbol);
                    var totalCost = charCost * posFactor;
                    
                    sum += totalCost;
                }

            return sum;
        }

        private static int ToCost(char symbol)
        {
            return symbol switch
            {
                '|' => 2,
                '-' => 3,
                'F' => 5,
                '7' => 7,
                'L' => 11,
                'J' => 13,
                _ => 0
            };
        }
    }
}
