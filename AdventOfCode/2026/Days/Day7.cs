using System;
using System.Collections.Generic;
using System.Diagnostics;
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
            var lines = File.ReadAllLines(InputPath);
            var inputPoints = lines.Select(Point.Parse).ToList();

            var exactPoints = inputPoints.FindAll(x => x.Type == PointType.Exact).ToDictionary(x => x.Id);
            var relativePoints = inputPoints.FindAll(x => x.Type != PointType.Exact);

            while (true)
            {
                var modified = false;

                foreach (var point in relativePoints)
                {
                    if (point.Type == PointType.Diff)
                    {
                        if (exactPoints.TryGetValue(point.From, out var from))
                        {
                            var newExactPoint = new Point(point.Id, from.X + point.X, from.Y + point.Y);
                            if (exactPoints.TryAdd(newExactPoint.Id, newExactPoint))
                            {
                                modified = true;
                            }
                        }
                        if (exactPoints.TryGetValue(point.Id, out var exactThisPoint))
                        {
                            var exactFromPoint = new Point(point.From, point.X * -1 + exactThisPoint.X, point.Y * -1 + exactThisPoint.Y);
                            if (exactPoints.TryAdd(exactFromPoint.Id, exactFromPoint))
                            {
                                modified = true;
                            }
                        }
                    }
                    else if (point.Type == PointType.Between)// between
                    {
                        if (exactPoints.TryGetValue(point.A, out var a) && exactPoints.TryGetValue(point.B, out var b))
                        {
                            var newX = (a.X + b.X) / 2;
                            if (newX * 2 != a.X + b.X) Debugger.Break();  // non-integer div X 
                            var newY = (a.Y + b.Y) / 2;
                            if (newY * 2 != a.Y + b.Y) Debugger.Break();  // non-integer div Y

                            var newExactPoint = new Point(point.Id, newX, newY);
                            if (exactPoints.TryAdd(newExactPoint.Id, newExactPoint))
                            {
                                modified = true;
                            }
                        }
                        if (exactPoints.TryGetValue(point.Id, out var current_with_known_a) && exactPoints.TryGetValue(point.A, out var a_with_known_current))
                        {
                            var x_diff = current_with_known_a.X - a_with_known_current.X;
                            var y_diff = current_with_known_a.Y - a_with_known_current.Y;

                            var b_x = current_with_known_a.X + x_diff;
                            var b_y = current_with_known_a.Y + y_diff;

                            var newExactPoint = new Point(point.B, b_x, b_y);
                            if (exactPoints.TryAdd(newExactPoint.Id, newExactPoint))
                            {
                                modified = true;
                            }
                        }
                        if (exactPoints.TryGetValue(point.Id, out var current_with_known_b) && exactPoints.TryGetValue(point.B, out var b_with_known_current))
                        {
                            var x_diff = current_with_known_b.X - b_with_known_current.X;
                            var y_diff = current_with_known_b.Y - b_with_known_current.Y;

                            var a_x = current_with_known_b.X + x_diff;
                            var a_y = current_with_known_b.Y + y_diff;

                            var newExactPoint = new Point(point.A, a_x, a_y);
                            if (exactPoints.TryAdd(newExactPoint.Id, newExactPoint))
                            {
                                modified = true;
                            }
                        }
                    }
                }

                if (!modified)
                    break;
            }

            var x_points = FindPoint("X", relativePoints, exactPoints);
            var points_2 = FindPoint("RKBB", relativePoints, exactPoints); // between DTKRVN and PRTSBT
            var points_3 = FindPoint("DTKRVN", relativePoints, exactPoints); // DTKRVN is +269,+267 from WPJHB
            var points_4 = FindPoint("PRTSBT", relativePoints, exactPoints); // {RSG is between PRTSBT and MPMV}  ,  {RKBB is between DTKRVN and PRTSBT} 

            //

            exactPoints.TryGetValue("x", out var x_point);
            exactPoints.TryGetValue("X", out var X_point);

            Console.WriteLine($"All exact points found, input count: {lines.Length}, exact points count: {exactPoints.Count}, leftover points count: {relativePoints.Count}");
            Console.WriteLine(exactPoints["SHOVEL"]);
            Console.WriteLine($"X: {X_point}, x: {x_point}");
        }

        private List<Point> FindPoint(string id, List<Point> points, Dictionary<string,Point> exactPoints)
        {
            if (exactPoints.TryGetValue(id, out var exactPoint))
                return [exactPoint];

            var results = points.Where(p =>
                    (p.Type == PointType.Diff && (p.Id == id || p.From == id)) ||
                    (p.Type == PointType.Between && (p.Id == id || p.A == id || p.B == id))
                ).ToList();

            return results;
        }

        private class Point
        {
            public Point() { }
            
            public string Id { get; set; }
            
            public int X { get; set; }
            public int Y { get; set; }
            public Point(string id, int x, int y)
            {
                Id = id;
                X = x;
                Y = y;
                Type = PointType.Exact;
            }
            
            public string From { get; set; }

            public Point(string id, int x, int y, string from)
            {
                Id = id;
                X = x;
                Y = y;
                From = from;
                Type = PointType.Diff;
            }
            
            public string A { get; set; }
            public string B { get; set; }
            public Point(string id, string a, string b)
            {
                Id = id;
                A = a;
                B = b;
                Type = PointType.Between;
            }
            
            public PointType Type { get; set; }

            public override string ToString()
            {
                var xPlus = X > 0 ? "+" : "";
                var yPlus = Y > 0 ? "+" : "";

                switch (Type)
                {
                    case PointType.Exact:
                        return $"{Id} is at {X},{Y}";
                    case PointType.Diff:
                        return $"{Id} is {xPlus}{X},{yPlus}{Y} from {From}";
                    case PointType.Between:
                        return $"{Id} is between {A} and {B}";
                }

                return $"empty";
            }

            public static Point Parse(string line)
            {
                var split = line.Split(" ").ToArray();
                if (line.ToLower().Contains("at"))
                {
                    var id = split[0];
                    var coordinatesPart = split.Last();
                    var coordinates = coordinatesPart.Split(",").ToArray();
                    var x = int.Parse(coordinates[0]);
                    var y = int.Parse(coordinates[1]);
                    return new Point(id, x, y);
                }
                else if (line.ToLower().Contains("from"))
                {
                    var id = split[0];
                    var from = split.Last();
                    var coordinatesPart = split[2];
                    var coordinatesWithSigns = coordinatesPart.Split(",").ToArray();
                    var x = int.Parse(coordinatesWithSigns[0]);
                    var y = int.Parse(coordinatesWithSigns[1]);
                    return new Point(id, x, y, from);

                }
                else if (line.ToLower().Contains("between"))
                {
                    var id = split[0];
                    var a = split[3];
                    var b = split[5];
                    return new Point(id, a, b);
                }
                else
                    throw new Exception("boom");
            }
        }   

        private enum PointType
        {
            Exact,
            Diff,
            Between
        }
    }
}
