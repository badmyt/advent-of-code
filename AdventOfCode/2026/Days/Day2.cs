using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day2 : DayBase
    {
        public Day2(int year) : base(year) { }

        private const string Way = "roygbv";
        private readonly Dictionary<char, int> _map = Way.ToDictionary(x => x, x => Way.IndexOf(x));

        public override void Run()
        {
            var robotProgram = File.ReadAllText(InputPath);
            var totalDistance = SendRobot(robotProgram);

            Console.WriteLine($"Total distance for input program is: {totalDistance}");

            var rearrangedProgram = new string(File.ReadAllText(InputPath).OrderByDescending(x => x == 'r' ? 99999 : _map[x]).ToArray());
            var totalDistancePt2 = SendRobot(rearrangedProgram);

            Console.WriteLine($"Rearranged program is: {rearrangedProgram}");
            Console.WriteLine($"Total distance for rearranged input program is: {totalDistancePt2}");

            var totalDistanceEZ = File.ReadAllText(InputPath).Length * Way.Length - Way.Length + 1;

            Console.WriteLine($"Total distance for rearranged input program (EZ) is: {totalDistanceEZ}");
        }

        private int SendRobot(string robotProgram)
        {
            var totalDistance = 0;
            var currentPoint = 'r';
            foreach (var nextPoint in robotProgram)
            {
                var moveDistance = GetDistance(currentPoint, nextPoint);
                totalDistance += moveDistance;
                currentPoint = nextPoint;
            }

            return totalDistance;
        }

        private int GetDistance(char current, char next)
        {
            if (current == next)
                return Way.Length;

            var distance = _map[next] - _map[current];

            if (distance > 0)
                return distance;
            else
                return Way.Length + distance;
        }
    }
}
