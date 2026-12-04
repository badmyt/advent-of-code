using AdventOfCode.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdventOfCode.Days
{
    public class Day3 : DayBase
    {
        public Day3(int year) : base(year) { }

        private readonly List<Point> _directions = [new(0, 1), new(0, -1), new(1, 0), new(-1, 0)];

        public override void Run()
        {
            // p1
            
            var input = File.ReadAllLines(InputPath);
            var lines = GetLines(input);
            var squares = GetRectangles(lines, squares: true);

            Console.WriteLine($"Found {squares.Count} squares");

            // p2
            
            var treeSet = GetTrees(input).Select(x => $"{x}").ToHashSet();
            var treeList = GetTrees(input).ToList();

            var allSquares = new List<Rectangle>();
            for (int i = 0; i < treeList.Count - 1; i++)
            {
                for (int j = i + 1; j < treeList.Count; j++)
                {
                    var squaresForLine = GetSquaresForLine(treeList[i], treeList[j], treeSet);
                    allSquares.AddRange(squaresForLine);
                }
            }
            
            var dedupedSquares = allSquares.GroupBy(x => $"{x}").Select(x => x.First()).ToList();
            Console.WriteLine($"Found {dedupedSquares.Count} squares of any angles! (with duplicates: {allSquares.Count})");
        }

        private List<Rectangle> GetSquaresForLine(Point p1, Point p2, HashSet<string> trees)
        {
            var result = new List<Rectangle>();
            
            // 1 side
            var dRow = p2.Row - p1.Row;
            var dCol = p2.Col - p1.Col;
            var dVector = new Point(dRow, dCol);

            var p2_p3_vector = TurnRight(dVector);
            var p3 = p2.Add(p2_p3_vector);

            var p3_p4_vector = TurnRight(p2_p3_vector);
            var p4 = p3.Add(p3_p4_vector);

            // 2 side
            var p5 = p1.Add(p3_p4_vector);
            var p6 = p5.Add(dVector);

            var hasP3 = trees.Contains($"{p3}");
            var hasP4 = trees.Contains($"{p4}");

            if (hasP3 && hasP4 && new[] { $"{p1}", $"{p2}", $"{p3}", $"{p4}" }.ToHashSet().Count == 4)
            {
                result.Add(new Rectangle(p1,p2,p3,p4));
            }
                    
            var hasP5 = trees.Contains($"{p5}");
            var hasP6 = trees.Contains($"{p6}");

            if (hasP5 && hasP6 && new[] { $"{p1}", $"{p2}", $"{p5}", $"{p6}" }.ToHashSet().Count == 4)
            {
                result.Add(new Rectangle(p1,p2,p5,p6));
            }

            return result;
        }

        private List<Rectangle> GetRectangles(List<Line> lines, bool squares = false)
        {
            var result = new List<Rectangle>();

            foreach (var line in lines)
            {
                var dy = line.From.Row - line.To.Row;
                var dx = line.From.Col - line.To.Col;

                if (dy != 0 && dx != 0)
                    throw new Exception("damn");

                var isVertical = dy != 0;

                var adjacentLines = lines.FindAll(x =>
                    isVertical
                        ? x.From.Row == line.From.Row && x.To.Row == line.To.Row
                        : x.From.Col == line.From.Col && x.To.Col == line.To.Col);

                foreach (var adjacentLine in adjacentLines)
                {
                    if ($"{line}" == $"{adjacentLine}")
                        continue;

                    if (isVertical)
                    {
                        var dxFrom = Math.Abs(adjacentLine.From.Col - line.From.Col);
                        var dxTo = Math.Abs(adjacentLine.To.Col - line.To.Col);
                        var dyLine = Math.Abs(line.To.Row - line.From.Row);

                        var isSquare = dxFrom == dxTo && dxTo == dyLine;
                        if (squares && !isSquare)
                            continue;
                    }
                    else
                    {
                        var dyFrom = Math.Abs(adjacentLine.From.Row - line.From.Row);
                        var dyTo = Math.Abs(adjacentLine.To.Row - line.To.Row);
                        var dxLine = Math.Abs(line.To.Col - line.From.Col);

                        var isSquare = dyFrom == dyTo && dyTo == dxLine;
                        if (squares && !isSquare)
                            continue;
                    }

                    var square = new Rectangle(line.From, line.To, adjacentLine.From, adjacentLine.To);
                    result.Add(square);
                }
            }

            var deduped = result.GroupBy(x => $"{x}").Select(x => x.First()).ToList();
            return deduped;
        }

        private List<Line> GetLines(string[] input)
        {
            var lines = new List<Line>();
            for (int row = 0; row < input.Length; row++)
            {
                for (int col = 0; col < input[row].Length; col++)
                {
                    if (input[row][col] == '#')
                    {
                        var linesInAllDirections = new List<Line>();
                        foreach (var direction in _directions)
                        {
                            var linesInDirection = FindLinesInDirection(input, row, col, direction.Row, direction.Col);
                            linesInAllDirections.AddRange(linesInDirection);
                        }
                        lines.AddRange(linesInAllDirections);
                    }
                }
            }

            var deduped = lines.GroupBy(x => $"{x}").Select(x => x.First()).ToList();
            return deduped;
        }

        private List<Line> FindLinesInDirection(string[] input, int row, int col, int dx, int dy)
        {
            var lines = new List<Line>();

            var height = input.Length;
            var width = input[0].Length;

            for (int i = row, j = col ; i < height && i >= 0 && j < width && j >= 0; i += dy, j += dx)
            {
                if (i == row && j == col)
                    continue;

                if (input[i][j] == '#')
                {
                    lines.Add(new Line(new Point(row, col), new Point(i, j)));
                }
            }

            return lines;
        }

        private HashSet<Point> GetTrees(string[] input)
        {
            var result = new HashSet<Point>();
            for (int row = 0; row < input.Length; row++)
            {
                for (int col = 0; col < input[row].Length; col++)
                {
                    if (input[row][col] == '#')
                    {
                        result.Add(new Point(row, col));
                    }
                }
            }
            return result;
        }

        private class Line
        {
            public Line(Point p1, Point p2)
            {
                Trees = new[] { p1, p2 }.OrderBy(x => $"{x}").ToList();
                Code = $"[{Trees[0]}, {Trees[1]}]";
            }

            public List<Point> Trees { get; }

            public Point From => Trees[0];
            public Point To => Trees[1];

            public string Code { get; }

            public override string ToString()
            {
                return Code;
            }
        }

        private class Rectangle
        {
            public Rectangle(Point p1, Point p2, Point p3, Point p4)
            {
                Trees = new[] { p1, p2, p3, p4 }.OrderBy(x => $"{x}").ToList();
                Code = $"[{Trees[0]}, {Trees[1]}, {Trees[2]}, {Trees[3]}]";
            }

            public List<Point> Trees { get; }

            public string Code { get; }

            public override string ToString()
            {
                return Code;
            }
        }

        private Point TurnRight(Point vector) => new (vector.Col, vector.Row * -1);
    }
}
