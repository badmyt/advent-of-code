using System;
using System.Collections.Generic;

namespace AdventOfCode.Common
{
    public class Point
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
