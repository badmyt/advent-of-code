using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day9 : DayBase
    {
        public Day9(int year) : base(year) { }

        public override void Run()
        {
            var input = File.ReadAllLines(InputPath);
            var points = input.Select(x => new Point(int.Parse(x.Split(",")[0]), int.Parse(x.Split(",")[1]))).ToList();
            SolvePartOne(points);
            var lines = GetLines(points);

            var minX = points.Min(p => p.X);
            var minY = points.Min(p => p.Y);
            var maxX = points.Max(p => p.X);
            var maxY = points.Max(p => p.Y);

            var midX = (minX + maxX) / 2;
            var midY = (minY + maxY) / 2;
            var center = new Point(midX, midY);
            var distances = points.Select(x => x.Distance(center)).OrderBy(x => x).ToList();
            var averageDistance = points.Select(x => x.Distance(center)).Average();
            var averageDistanceDeviations = distances.Select(x =>
            {
                return Math.Abs(x - averageDistance);
            }).OrderByDescending(x => x).ToList();
            var avgAvgDistanceDeviation = averageDistanceDeviations.Average();
            var innerPoints = points.FindAll(x =>
                Math.Abs(x.Distance(center) - averageDistance) >= avgAvgDistanceDeviation * 3
            );
            var innerPointsSet = innerPoints.ToHashSet();
            var midLines = lines
                .FindAll(x => innerPointsSet.Contains(x.From) || innerPointsSet.Contains(x.To))
                .OrderBy(x => x.From.Distance(x.To))
                .Skip(1) // skip short vertical line so we have only two long horizontal lines
                .OrderByDescending(x => x.From.Y) // having upper one first
                .ToList();
            var borderPoints = points.FindAll(x => !innerPointsSet.Contains(x));

            var leftTopPoints = borderPoints.Where(p => p.X < midX && p.Y >= midLines[0].From.Y)
                .OrderByDescending(p => p.Y).ToList();
            var leftBotPoints = borderPoints.Where(p => p.X < midX && p.Y <= midLines[1].From.Y)
                .OrderByDescending(p => p.Y).ToList();
            var rightTopPoints = borderPoints.Where(p => p.X >= midX && p.Y >= midLines[0].From.Y)
                .OrderByDescending(p => p.Y).ToList();
            var rightBotPoints = borderPoints.Where(p => p.X >= midX && p.Y <= midLines[1].From.Y)
                .OrderByDescending(p => p.Y).ToList();

            var leftTopLines = lines.FindAll(l =>
                (l.From.X <= midX && l.From.Y >= midY) ||
                (l.To.X <= midX && l.To.Y >= midY)
            );
            var leftBotLines = lines.FindAll(l =>
                (l.From.X <= midX && l.From.Y <= midY) ||
                (l.To.X <= midX && l.To.Y <= midY)
            );
            var rightTopLines = lines.FindAll(l =>
                (l.From.X >= midX && l.From.Y >= midY) ||
                (l.To.X >= midX && l.To.Y >= midY)
            );
            var rightBotLines = lines.FindAll(l =>
                (l.From.X >= midX && l.From.Y <= midY) ||
                (l.To.X >= midX && l.To.Y <= midY)
            );

            long largestArea = 0;
            Point largestAreaP1 = null, largestAreaP2 = null;

            for (int i = 0; i < rightTopPoints.Count; i++)
            {
                var current = rightTopPoints[i];
                var y = current.Y;
                var horizontalPoint = leftTopPoints
                    .Where(p => p.Y == y)
                    .OrderBy(p => p.X)
                    .FirstOrDefault();
                if (horizontalPoint == null)
                {
                    // okay
                    continue;
                }
                var diagonalPoint = new Point(horizontalPoint.X, midLines[0].From.Y);
                var area = current.CalculateArea(diagonalPoint);
                if (area > largestArea)
                {
                    largestArea = area;
                    largestAreaP1 = current;
                    largestAreaP2 = diagonalPoint;
                }
            }

            Console.WriteLine($"Largest area of top part of the image was: {largestArea}");
            Console.WriteLine($"P1: {largestAreaP1}, P2: {largestAreaP2}");

            largestArea = 0;
            largestAreaP1 = null;
            largestAreaP2 = null;

            for (int i = 0; i < rightBotPoints.Count; i++)
            {
                var current = rightBotPoints[i];
                var y = current.Y;
                var horizontalPoint = leftBotPoints
                    .Where(p => p.Y == y)
                    .OrderBy(p => p.X)
                    .FirstOrDefault();
                if (horizontalPoint == null)
                {
                    // okay
                    continue;
                }
                var diagonalPoint = new Point(horizontalPoint.X, midLines[1].From.Y);
                var area = current.CalculateArea(diagonalPoint);
                if (area > largestArea)
                {
                    largestArea = area;
                    largestAreaP1 = current;
                    largestAreaP2 = diagonalPoint;
                }
            }

            Console.WriteLine($"Largest area of bottom part of the image was: {largestArea}");
            Console.WriteLine($"P1: {largestAreaP1}, P2: {largestAreaP2}");

            largestArea = 0;
            largestAreaP1 = null;
            largestAreaP2 = null;
            Point largestAreaP3 = null;

            for (int i = 0; i < leftTopPoints.Count; i++)
            {
                //diagonal rectangle search TOP

                var current = leftTopPoints[i];
                var lowerBlockingPoints = leftTopPoints.FindAll(p => p.Y < current.Y && p.X > current.X);
                if (lowerBlockingPoints.Any())
                {
                    //anlaki
                    continue;
                }

                if ($"{current}" == "(3355,40106)")
                {
                    //debug
                }

                var y = current.Y;
                var diagonalPoint = innerPoints[0]; // 0 - higher one
                var p3 = new Point(diagonalPoint.X, current.Y);
                var lowerBlockingPoints_p3 = rightTopPoints.FindAll(p => p.Y < p3.Y && p.X < p3.X);
                if (lowerBlockingPoints_p3.Any())
                {
                    //anlaki
                    continue;
                }

                var area = current.CalculateArea(diagonalPoint);
                if (area > largestArea)
                {
                    largestArea = area;
                    largestAreaP1 = current;
                    largestAreaP2 = diagonalPoint;
                    largestAreaP3 = p3;
                }
            }

            Console.WriteLine($"Largest area of top part of the image WITH DIAGONAL rectangle was: {largestArea}");
            Console.WriteLine($"P1: {largestAreaP1}, P2: {largestAreaP2}, P3: {largestAreaP3}");

            largestArea = 0;
            largestAreaP1 = null;
            largestAreaP2 = null;
            largestAreaP3 = null;

            for (int i = 0; i < leftBotPoints.Count; i++)
            {
                //diagonal rectangle search BOT

                var current = leftBotPoints[i];
                var higher = leftBotPoints.FindAll(p => p.Y > current.Y && p.X > current.X);
                if (higher.Any())
                {
                    //anlaki
                    continue;
                }

                if ($"{current}" == "(3355,40106)")
                {
                    //debug
                }

                var y = current.Y;
                var diagonalPoint = innerPoints[1]; // lower
                var p3 = new Point(diagonalPoint.X, current.Y);
                var higherBlockingPoints_p3 = rightBotPoints.FindAll(p => p.Y > p3.Y && p.X < p3.X);
                if (higherBlockingPoints_p3.Any())
                {
                    //anlaki
                    continue;
                }

                var area = current.CalculateArea(diagonalPoint);
                if (area > largestArea)
                {
                    largestArea = area;
                    largestAreaP1 = current;
                    largestAreaP2 = diagonalPoint;
                    largestAreaP3 = p3;
                }
            }

            Console.WriteLine($"Largest area of bottom part of the image WITH DIAGONAL rectangle was: {largestArea}");
            Console.WriteLine($"P1: {largestAreaP1}, P2: {largestAreaP2}, P3: {largestAreaP3}");

            // not 2314292336 - too high
            // not 2314189425 - too high
            // not 1554542650 - too high
            // not 1543334550 - not right (top diagonal)
            // not 1494134136 - not right (bottom diagonal)
            // not 1369920618 - not right (bottom diagonal fixed)
            // 1429596008 - correct
        }

        private static void SolvePartOne(List<Point> points)
        {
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

        private static List<Line> GetLines(List<Point> points)
        {
            var result = new List<Line>(points.Count);
            for (int i = 1; i < points.Count; i++)
            {
                var line = new Line { From = points[i - 1], To = points[i] };
                result.Add(line);
            }
            return result;
        }

        private class Line
        {
            public Point From { get; set; }
            public Point To { get; set; }
            public override string ToString() => $"From: {From}, To: {To}";
        }

        private class Point
        {
            public Point(int x, int y) { X = x; Y = y; }
            public int X { get; set; }
            public int Y { get; set; }
            public bool InBounds<T>(List<List<T>> area) => area.Count > 1 && X >= 0 && Y >= 0 && X < area.Count && Y < area[0].Count;
            public Point Add(Point vector, int times = 1) => new(X + vector.X * times, Y + vector.Y * times);
            public override string ToString() => $"({X},{Y})";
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

            public double Distance(Point p)
            {
                long x1 = X;
                long x2 = p.X;
                long y1 = Y;
                long y2 = p.Y;

                // sqrt((x2-x1)^2 + (y2-y1)^2)
                var result = Math.Sqrt(((x2 - x1) * (x2 - x1)) + ((y2 - y1) * (y2 - y1)));
                if ($"{result}" == "NaN")
                {
                    //debug
                }

                return result;
            }
        }
    }
}
