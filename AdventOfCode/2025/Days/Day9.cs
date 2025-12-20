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
            var points = lines.Select(x => new Point(int.Parse(x.Split(",")[0]), int.Parse(x.Split(",")[1]))).ToList();

            var areas = CalculateSquares(points);
            var orderedAreas = areas.OrderByDescending(x => x.Value).ToList();
            var biggestArea = orderedAreas[0];

            // compress coordinates (consider remap)
            // find LINE intersections

            Console.WriteLine($"Part 1: Biggest possible rectangle area: {biggestArea}");
        }

        private static Dictionary<string, long> CalculateSquares(List<Point> points)
        {
            var distances = new Dictionary<string, long>();

            for (int i = 0; i < points.Count - 1; i++)
            {
                var p1 = points[i];
                for (int j = i + 1; j < points.Count; j++)
                {
                    var p2 = points[j];
                    var distance = p1.CalculateArea(p2);
                    var key = $"{p1}-{p2}";
                    var mirroredKey = $"{p2}-{p1}";
                    distances[key] = distances[mirroredKey] = distance;
                }
            }

            return distances;
        }

        private class Point
        {
            public Point(int row, int col) { X = row; Y = col; }
            public int X { get; set; }
            public int Y { get; set; }
            public bool InBounds<T>(List<List<T>> area) => area.Count > 1 && X >= 0 && Y >= 0 && X < area.Count && Y < area[0].Count;
            public Point Add(Point vector, int times = 1) => new(X + vector.X * times, Y + vector.Y * times);
            public override string ToString() => $"{X}:{Y}";
            public static Point Parse(string point) => new(int.Parse(point.Split(":")[0]), int.Parse(point.Split(":")[1]));
            public override bool Equals(object obj) => obj is Point p && X == p.X && Y == p.Y;
            public override int GetHashCode() => HashCode.Combine(X, Y);

            public long CalculateArea(Point p)
            {
                long width = Math.Abs(p.X - X) + 1;
                long height = Math.Abs(p.Y - Y) + 1;
                var area = width * height;
                return area;
            }
        }
    }
}
