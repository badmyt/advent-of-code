using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day22 : DayBase
    {
        public Day22(int year) : base(year) { }

        public override void Run()
        {
            //var lines = File.ReadAllLines(InputPath);


            // task: we have 2 boxes, with weight 20 and 20
            // we need to maximum efficiently pack array of items with their weights into these 2 boxes

            var boxes = new[] { 20, 20 }.ToList();
            //var items = new[] { 7, 2, 3, 13, 5, 1, 1, 6, 2, 4, 9 }.ToList();
            var items = new[] { 7, 10, 3, 17, 5, 1, 1}.ToList();


            var result = Pack(boxes, items);

            Console.WriteLine($"Boxes: {string.Join(", ", boxes)}");
            Console.WriteLine($"Items: {string.Join(", ", items)}");
            Console.WriteLine($"Distributed items: ");
            foreach (var item in result)
            {
                Console.WriteLine($"{string.Join(", ", item)}");
            }


            var combinations = GetAllCombinations(items.ToArray());
            Console.WriteLine($"Total combinations: {combinations.Count}");
            foreach (var combination in combinations)
            {
                Console.WriteLine($"{string.Join(", ", combination)}");
            }
        }

        private static List<List<int>> Pack(List<int> boxes, List<int> items)
        {

            return new List<List<int>>();
        }

        static List<List<T>> GetAllCombinations<T>(T[] items)
        {
            var result = new List<List<T>> { new List<T>() }; // start with empty set

            foreach (var item in items)
            {
                var newCombos = new List<List<T>>();

                foreach (var combo in result)
                {
                    var newCombo = new List<T>(combo) { item };
                    newCombos.Add(newCombo);
                }

                result.AddRange(newCombos);
            }

            return result;
        }
    }
}
