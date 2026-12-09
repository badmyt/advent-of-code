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
            var lines = File.ReadAllLines(InputPath);
            
            
            
            Console.WriteLine($"");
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
                switch (Type)
                {
                    case PointType.Exact:
                        return $"{Id} is at {X},{Y}";
                    case PointType.Diff:
                        return $"{Id} is {X},{Y} from {From}";
                    case PointType.Between:
                        return $"{Id} is between {A} and {B}";
                }

                return $"empty";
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
