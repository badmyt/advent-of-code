using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AdventOfCode.Days;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day8 : DayBase
    {
        private const int IterationsCount = 1000; // test - 10, real - 1000
        private const int PointsCount = 1000; // test - 20, real - 1000

        public Day8(int year) : base(year) { }

        public override void Run()
        {
            var lines = File.ReadAllLines(InputPath);
            var points = lines.Select(Point3D.Parse).ToList();

            RunPart1(points);
            RunPart2(points);
        }

        private static void RunPart2(List<Point3D> points)
        {
            var distances = CalculateDistances(points);
            var orderedDistances = distances.OrderBy(x => x.Value).ToList();
            var circuits = new List<HashSet<string>>();

            int iteration = 0;
            ulong distanceFromTheBox = 0;
            bool isSingleCircuit = false;
            while (!isSingleCircuit)
            {
                iteration++;
                if (iteration == 189)
                {
                    //debug
                }

                var closestDistance = orderedDistances[0];
                var (p1, p2) = GetPoints(closestDistance.Key);
                var circuit1 = circuits.FirstOrDefault(x => x.Contains(p1));
                var circuit2 = circuits.FirstOrDefault(x => x.Contains(p2));

                var mirroredKey = MirrorDistance(closestDistance.Key);
                var mirroredDistance = new KeyValuePair<string, float>(mirroredKey, closestDistance.Value);
                orderedDistances.Remove(closestDistance);
                orderedDistances.Remove(mirroredDistance);

                if (circuit1 == null && circuit2 == null)
                {
                    var newCircuit = new HashSet<string> { p1, p2 };
                    circuits.Add(newCircuit);
                }
                else if (circuit1 != null && circuit1 == circuit2)
                {
                    // points are within the same circuit, skipping
                    continue;
                }
                else // points are within different circuits, merging circuits
                {
                    if (circuit1 != null && circuit2 != null)
                    {
                        foreach (var key in circuit2)
                        {
                            circuit1.Add(key);
                        }
                        circuits.Remove(circuit2);
                    }
                    else if (circuit1 == null && circuit2 != null)
                    {
                        circuit2.Add(p1);
                    }
                    else if (circuit1 != null && circuit2 == null)
                    {
                        circuit1.Add(p2);
                    }
                    else
                    {
                        //should never happen
                        throw new Exception("yeah");
                    }
                }

                var pointsInCircuits = circuits.Sum(x => x.Count);
                if (pointsInCircuits == PointsCount && circuits.Count == 1)
                {
                    isSingleCircuit = true;
                    var p3d_1 = Point3D.Parse(p1);
                    var p3d_2 = Point3D.Parse(p2);
                    distanceFromTheBox = ulong.Parse($"{p3d_1.X}") * ulong.Parse($"{p3d_2.X}");
                }
            }

            Console.WriteLine($"Part2: one circuit formed! Result: {distanceFromTheBox}");
        }

        private static void RunPart1(List<Point3D> points)
        {
            var distances = CalculateDistances(points);
            var orderedDistances = distances.OrderBy(x => x.Value).ToList();
            var testClosestOne = orderedDistances[0]; // should be 162,817,812 and 425,690,689
            var circuits = new List<HashSet<string>>();

            for (int i = 0; i < IterationsCount; i++)
            {
                var closestDistance = orderedDistances[0];
                var (p1, p2) = GetPoints(closestDistance.Key);
                var circuit1 = circuits.FirstOrDefault(x => x.Contains(p1));
                var circuit2 = circuits.FirstOrDefault(x => x.Contains(p2));

                var mirroredKey = MirrorDistance(closestDistance.Key);
                var mirroredDistance = new KeyValuePair<string, float>(mirroredKey, closestDistance.Value);
                orderedDistances.Remove(closestDistance);
                orderedDistances.Remove(mirroredDistance);

                if (circuit1 == null && circuit2 == null)
                {
                    var newCircuit = new HashSet<string> { p1, p2 };
                    circuits.Add(newCircuit);
                }
                else if (circuit1 != null && circuit1 == circuit2)
                {
                    // points are within the same circuit, skipping
                    continue;
                }
                else // points are within different circuits, merging circuits
                {
                    if (circuit1 != null && circuit2 != null)
                    {
                        foreach (var key in circuit2)
                        {
                            circuit1.Add(key);
                        }
                        circuits.Remove(circuit2);
                    }
                    else if (circuit1 == null && circuit2 != null)
                    {
                        circuit2.Add(p1);
                    }
                    else if (circuit1 != null && circuit2 == null)
                    {
                        circuit1.Add(p2);
                    }
                    else
                    {
                        //should never happen
                        throw new Exception("yeah");
                    }
                }
            }

            var largestCircuits = circuits.OrderByDescending(x => x.Count).Take(3).ToList();
            var result = largestCircuits[0].Count * largestCircuits[1].Count * largestCircuits[2].Count;

            Console.WriteLine($"Part1: multiplied size of 3 largest circuits: {result}");
        }

        private static Dictionary<string,float> CalculateDistances(List<Point3D> points)
        {
            var distances = new Dictionary<string, float>();

            for (int i = 0; i < points.Count - 1; i++)
            {
                var p1 = points[i];
                for (int j = i+1; j < points.Count; j++)
                {
                    var p2 = points[j];
                    var distance = p1.Distance(p2);
                    var key = $"{p1}-{p2}";
                    var mirroredKey = $"{p2}-{p1}";
                    distances[key] = distances[mirroredKey] = distance;
                }
            }

            return distances;
        }

        private static (string,string) GetPoints(string distanceKey)
        {
            var split = distanceKey.Split("-").ToArray();
            return (split[0], split[1]);
        }

        private static string MirrorDistance(string distanceKey)
        {
            var split = distanceKey.Split("-").ToArray();
            var result = split[1] + "-" + split[0];
            return result;
        }

        private class Point3D
        {
            public Point3D(int x, int y, int z) { X = x; Y = y; Z = z; }
            public int X { get; set; }
            public int Y { get; set; }
            public int Z { get; set; }
            public float Distance(Point3D p)
            {
                float deltaX = p.X - X;
                float deltaY = p.Y - Y;
                float deltaZ = p.Z - Z;
                float distance = (float)Math.Sqrt(deltaX * deltaX + deltaY * deltaY + deltaZ * deltaZ);
                return distance;
            }
            public override string ToString() => $"{X},{Y},{Z}";
            public static Point3D Parse(string point)
            {
                var split = point.Split(",").Select(int.Parse).ToList();
                return new Point3D(split[0], split[1], split[2]);
            }
            public override bool Equals(object obj) => obj is Point3D p && X == p.X && Y == p.Y && Z == p.Z;
            public override int GetHashCode() => HashCode.Combine(X,Y,Z);
        }
    }
}
