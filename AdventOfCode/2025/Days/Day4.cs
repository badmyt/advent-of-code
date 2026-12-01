using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AdventOfCode.Days;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day4 : DayBase
    {
        public Day4(int year) : base(year) { }

        public override void Run()
        {
            var debug = false;
            var grid = File.ReadAllLines(InputPath)
                .Select(x => x.ToList())
                .ToList();

            var liftedRolls = new Queue<Point>();
            var nextGrid = grid.Select(x => x.ToList()).ToList();

            // p1
            var counterPart1 = 0;
            for (int i = 0; i < grid.Count; i++)
            {
                for(int j = 0; j < grid[i].Count; j++)
                {
                    var symbol = grid[i][j];
                    var p = new Point(i, j);

                    if (symbol != '@')
                        continue;

                    var adjacentPoints = _adjacentVectors
                        .Select(x => p.Add(x))
                        .Where(x => x.InBounds(grid))
                        .ToList();
                    var rolls = adjacentPoints.Count(x => grid[x.Row][x.Col] == '@');
                    if (rolls < 4)
                    {
                        counterPart1++;
                        liftedRolls.Enqueue(p); // p2
                        nextGrid[i][j] = 'x';
                    }
                }
            }

            grid = nextGrid;

            Console.WriteLine($"\nPart 1: Rolls of paper can be accessed by a forklift: {counterPart1}");

            //p2

            var iteration = 0;
            var visited = new HashSet<Point>();
            while (liftedRolls.TryDequeue(out var startPoint))
            {
                visited.Add(startPoint);

                var pointsToCheck = _adjacentVectors
                    .Select(x => startPoint.Add(x))
                    .Where(x => x.InBounds(grid))
                    .ToList();
                foreach (var p in pointsToCheck)
                {
                    var symbol = grid[p.Row][p.Col];
                    if (symbol != '@')
                        continue;

                    var adjacentPoints = _adjacentVectors
                        .Select(x => p.Add(x))
                        .Where(x => x.InBounds(grid))
                        .ToList();
                    var rolls = adjacentPoints.FindAll(x => grid[x.Row][x.Col] == '@');
                    if (rolls.Count < 4)
                    {
                        grid[p.Row][p.Col] = 'x';
                        foreach (var roll in rolls)
                        {
                            if (!visited.Contains(roll))
                                liftedRolls.Enqueue(p);
                        }
                    }
                }

                if (debug)
                {
                    Console.WriteLine($"------------- {iteration}");
                    Print(grid);
                    iteration++;
                }
            }

            var removedRolls = grid.Sum(x => x.Count(y => y == 'x'));
            Console.WriteLine($"\nPart 2: Total rolls that can be removed: {removedRolls}");
            Console.ReadKey();
        }

        private class Point
        {
            public Point(int row, int col) { Row = row; Col = col; }
            public int Row { get; set; }
            public int Col { get; set; }
            public bool InBounds<T>(List<List<T>> area) => area.Count > 1 && Row >= 0 && Col >= 0 && Row < area.Count && Col < area[0].Count;
            public Point Add(Point vector, int times = 1) => new(Row + vector.Row * times, Col + vector.Col * times);
            public override string ToString() => $"{Row}:{Col}";
            public static Point Parse(string point) => new(int.Parse(point.Split(":")[0]), int.Parse(point.Split(":")[1]));
            public override bool Equals(object obj) => obj is Point p && Row == p.Row && Col == p.Col;
            public override int GetHashCode() => HashCode.Combine(Row, Col);
        }

        private static readonly List<Point> _adjacentVectors = new()
        {
            new Point(-1,-1),
            new Point(-1, 0),
            new Point(-1, 1),

            new Point(0,-1),
            new Point(0, 1),

            new Point(1,-1),
            new Point(1, 0),
            new Point(1, 1),
        };
    }
}
