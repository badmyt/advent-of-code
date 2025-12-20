using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AdventOfCode.Days;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day7 : DayBase
    {
        public Day7(int year) : base(year) { }

        public override void Run()
        {
            var lines = File.ReadAllLines(InputPath)
                .Select(x => x.ToArray()).ToArray();
            var width = lines[0].Length;
            var height = lines.Length;
            var splitCounter = TraceRays(lines);

            var timelines = new Dictionary<Point, long>();
            for (int i = height-1; i >= 0; i--)
            {
                for (int j = 0; j < width; j++)
                {
                    var p = new Point(i, j);
                    var lowerPoint = new Point(i + 1, j);
                    var lowerPointExists = lowerPoint.InBounds(width, height);
                    var symbol = lines[i][j];
                    if (symbol == '|' || symbol == 'S')
                    {
                        timelines[p] = lowerPointExists ? timelines[lowerPoint] : 1;
                    }
                    else if (symbol == '^')
                    {
                        var upperSymbol = lines[i - 1][j];
                        if (upperSymbol != '|')
                        {
                            // splitter is not reached by any ray
                            continue;
                        }

                        var lowerLeftPoint = new Point(p.Row + 1, p.Col - 1);
                        var lowerRightPoint = new Point(p.Row + 1, p.Col + 1);
                        timelines[p] = timelines[lowerLeftPoint] + timelines[lowerRightPoint];
                    }
                }
            }

            var totalTimelines = timelines.OrderByDescending(x => x.Value).First();
            
            Console.WriteLine($"Part 1: tachyon beam was split {splitCounter} times");
            Console.WriteLine($"Part 1: tachyon beam reached the end in {totalTimelines} timelines!");
        }

        private static long TraceRays(char[][] lines)
        {
            var splitCounter = 0;
            var width = lines[0].Length;
            for (int i = 0; i < lines.Length - 1; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    var symbol = lines[i][j];
                    if (symbol == '.' || symbol == '^')
                    {
                        continue;
                    }
                    else if (symbol == 'S')
                    {
                        lines[i + 1][j] = '|';
                        continue;
                    }
                    else if (symbol == '|')
                    {
                        var isSplit = lines[i + 1][j] == '^';
                        if (isSplit)
                        {
                            lines[i + 1][j - 1] = '|';
                            lines[i + 1][j + 1] = '|';
                            splitCounter++;
                        }
                        else
                        {
                            lines[i + 1][j] = '|';
                        }
                    }
                }
            }

            return splitCounter;
        }

        private class Point
        {
            public Point(int row, int col) { Row = row; Col = col; }
            public int Row { get; set; }
            public int Col { get; set; }
            public bool InBounds<T>(List<List<T>> area) => area.Count > 1 && Row >= 0 && Col >= 0 && Row < area.Count && Col < area[0].Count;
            public bool InBounds(int width, int height) => Row >= 0 && Row < height && Col >= 0 && Col < width;
            public Point Add(Point vector, int times = 1) => new(Row + vector.Row * times, Col + vector.Col * times);
            public override string ToString() => $"{Row}:{Col}";
            public static Point Parse(string point) => new(int.Parse(point.Split(":")[0]), int.Parse(point.Split(":")[1]));
            public override bool Equals(object obj) => obj is Point p && Row == p.Row && Col == p.Col;
            public override int GetHashCode() => HashCode.Combine(Row, Col);
        }
    }
}
