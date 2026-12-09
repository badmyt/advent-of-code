using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AdventOfCode.Days;
using static AdventOfCode.Extensions;

namespace AdventOfCode.Days
{
    public class Day6 : DayBase
    {
        public Day6(int year) : base(year) { }

        private readonly List<(int dI, int dJ)> _directions =
        [
            (0, 1), // right
            (1, 0), // down
            (0, -1),// left
            (-1, 0) // up
        ];

        private static readonly bool IsExample = false;

        private (int, int) light_1 = IsExample ? (11, 20) : (47, 30);
        private (int, int) light_2 = IsExample ? (10, 22) : (29, 59);
        private (int, int) light_3 = IsExample ? (12, 20) : (56, 35);

        private int rotationCount = 0;
        private int flipCountTotal = 0;
        private int RotationCountMod => rotationCount % 4;

        public override void Run()
        {
            var nodeDictionary = GetNodeDictionary();
            var writeableDictionary = GetNodeDictionary();

            // part 1

            var (matrix, width) = BuildEmptyMatrix(writeableDictionary);
            var middleElement = TraverseDictionary(writeableDictionary, matrix, width, nodeDictionary);

            Console.WriteLine($"Id of the middle element of the grid: {middleElement}");

            // part 2

            var actions = new List<Func<string[][], int, string[][]>>
            {
                (matrix, width) => matrix, // initial

                RotateMatrix,
                RotateMatrix,
                RotateMatrix,

                FlipMatrix,

                RotateMatrix,
                RotateMatrix,
                RotateMatrix,
            };

            var currentMatrix = matrix;
            bool correctPositionFound = false;
            foreach (var action in actions)
            {
                if (IsMatrixCorrect(currentMatrix, width, light_1, light_2, light_3))
                {
                    correctPositionFound = true;
                    Console.WriteLine($"Correct position and angle of matrix found! Rotated {RotationCountMod} times, flipped: {flipCountTotal} times");
                    break;
                }
                currentMatrix = action(currentMatrix, width);
            }

            if (correctPositionFound)
            {
                var coordinateDiff = GetRelativeCoordinateDiff(currentMatrix, width);
                var targetLightOnExampleMap = FindLightCoordinates(currentMatrix, width, IsExample ? "7" : "2026");
                var targetLightOnGiantMap = (targetLightOnExampleMap.X + coordinateDiff.x_relative_diff, targetLightOnExampleMap.Y + coordinateDiff.y_relative_diff);

                Console.WriteLine($"Coordinates of target id light on the giant map: {targetLightOnGiantMap.Item1},{targetLightOnGiantMap.Item2}");
            }
            else
            {
                Console.WriteLine($"Correct grid position NOT found.");
            }
        }

        private (int x_relative_diff,  int y_relative_diff) GetRelativeCoordinateDiff(string[][] matrix, int width)
        {
            (int giant_light_1_x, int giant_light_1_y) = (light_1.Item1, light_1.Item2);
            (int real_light_1_x, int real_light_1_y) = FindLightCoordinates(matrix, width, "1");

            var x_relative_diff = giant_light_1_x - real_light_1_x;
            var y_relative_diff = giant_light_1_y - real_light_1_y;

            return (x_relative_diff, y_relative_diff);
        }

        private static bool IsMatrixCorrect(string[][] matrix, int width, (int,int) light1, (int,int) light2, (int,int) light3)
        {
            var correct_diff_l1_l2_x = light2.Item1 - light1.Item1;
            var correct_diff_l1_l2_y = light2.Item2 - light1.Item2;

            var correct_diff_l1_l3_x = light3.Item1 - light1.Item1;
            var correct_diff_l1_l3_y = light3.Item2 - light1.Item2;

            var correct_diff_l2_l3_x = light3.Item1 - light2.Item1;
            var correct_diff_l2_l3_y = light3.Item2 - light2.Item2;

            int l1_x = 0, l2_x = 0, l3_x = 0, l1_y = 0, l2_y = 0, l3_y = 0;

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    if (matrix[i][j] == "1")
                    {
                        l1_x = j;
                        l1_y = i;
                    }
                    else if (matrix[i][j] == "2")
                    {
                        l2_x = j;
                        l2_y = i;
                    }
                    else if (matrix[i][j] == "3")
                    {
                        l3_x = j;
                        l3_y = i;
                    }
                }
            }

            var actual_diff_l1_l2_x = l2_x - l1_x;
            var actual_diff_l1_l2_y = l2_y - l1_y;

            var actual_diff_l1_l3_x = l3_x - l1_x;
            var actual_diff_l1_l3_y = l3_y - l1_y;

            var actual_diff_l2_l3_x = l3_x - l2_x;
            var actual_diff_l2_l3_y = l3_y - l2_y;

            var isCorrect =
                actual_diff_l1_l2_x == correct_diff_l1_l2_x &&
                actual_diff_l1_l2_y == correct_diff_l1_l2_y &&
                actual_diff_l1_l3_x == correct_diff_l1_l3_x &&
                actual_diff_l1_l3_y == correct_diff_l1_l3_y &&
                actual_diff_l2_l3_x == correct_diff_l2_l3_x &&
                actual_diff_l2_l3_y == correct_diff_l2_l3_y;

            return isCorrect;
        }

        private string[][] RotateMatrix(string[][] matrix, int width) // clockwise
        {
            var result = new string[width][];
            rotationCount++;

            for (int i = 0; i < width; i++)
            {
                result[i] = new string[width];

                for (int j = 0; j < width; j++)
                {
                    result[i][j] = matrix[width - 1 - j][i];
                }
            }

            return result;
        }

        private string[][] FlipMatrix(string[][] matrix, int width)
        {
            var result = new string[width][];
            flipCountTotal++;

            for (int i = 0; i < width; i++)
            {
                result[i] = new string[width];

                for (int j = 0; j < width; j++)
                {
                    result[i][j] = matrix[i][width - 1 - j];
                }
            }

            return result;
        }

        private (int X, int Y) FindLightCoordinates(string[][] matrix, int width, string id)
        {
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    if (matrix[i][j] == id)
                        return (j, i);
                }
            }
            return (0, 0);
        }

        private string TraverseDictionary(Dictionary<string, HashSet<string>> writeableDictionary, string[][] matrix, int width, Dictionary<string, HashSet<string>> nodeDictionary)
        {
            int layerOffset = 0;
            string nextCornerId = null;
            while (writeableDictionary.Count > 1)
            {
                nextCornerId = WriteOuterLayerToMatrix(writeableDictionary, matrix, width, layerOffset, nodeDictionary, nextCornerId);
                RemoveOuterLayer(writeableDictionary);

                layerOffset++;
            }

            var middleElement = writeableDictionary.First().Key;

            matrix[width / 2][width / 2] = middleElement;

            return middleElement;
        }

        private string WriteOuterLayerToMatrix(Dictionary<string, HashSet<string>> writeableDictionary, string[][] matrix, int width, int layerOffset, Dictionary<string, HashSet<string>> originalNodes, string firstCornerId = null)
        {
            var nodeLayer = writeableDictionary.Where(x => x.Value.Count <= 3).Select(x => new Node { Id = x.Key, Connections = [.. x.Value] }).ToHashSet();
            var layerIds = nodeLayer.Select(x => x.Id).ToHashSet();
            var firstNode = firstCornerId == null ? nodeLayer.First(x => x.Connections.Count == 2) : nodeLayer.First(x => x.Id == firstCornerId);

            var currentId = firstNode.Id;
            var nextId = firstNode.Connections.First();
            var currentNodeConnections = writeableDictionary[currentId];
            var previousId = firstNode.Connections.Last();

            var nextCornerId = writeableDictionary.First(x => x.Value.Count == 4 && x.Value.Contains(nextId) && x.Value.Contains(previousId)).Key;

            var directionId = -1;
            var direction = _directions.First();
            var (i, j) = (layerOffset, layerOffset);

            while (true)
            {
                matrix[i][j] = currentId; // set matrix value

                nextId = writeableDictionary[currentId].First(x => x != currentId && x != previousId && layerIds.Contains(x)); // move forward through the layer
                currentNodeConnections = writeableDictionary[currentId];
                previousId = currentId;
                currentId = nextId;

                if (currentNodeConnections.Count == 2) // turn right when reaching the corner
                    directionId++;

                direction = _directions[directionId % 4];

                i += direction.dI;
                j += direction.dJ;

                if (nextId == firstNode.Id)
                    break;
            }

            return nextCornerId;
        }

        private static (string[][] Matrix, int Width) BuildEmptyMatrix(Dictionary<string, HashSet<string>> nodeDictionary)
        {
            var squareWidth = Convert.ToInt32(Math.Sqrt(nodeDictionary.Count));
            string[][] matrix = new string[squareWidth][];
            for (int i = 0; i < squareWidth; i++)
            {
                matrix[i] = new string[squareWidth];
            }
            return (matrix, squareWidth);
        }

        private static HashSet<Node> RemoveOuterLayer(Dictionary<string, HashSet<string>> nodeDictionary)
        {
            var removedNodes = nodeDictionary.Where(x => x.Value.Count <= 3).Select(x => new Node { Id = x.Key, Connections = [.. x.Value] }).ToHashSet();
            var removedValues = removedNodes.Select(x => x.Id).ToHashSet();
            foreach (var node in nodeDictionary)
            {
                if (removedValues.Contains(node.Key))
                {
                    nodeDictionary.Remove(node.Key);
                }
                else
                {
                    foreach (var connection in node.Value)
                    {
                        if (removedValues.Contains(connection))
                        {
                            node.Value.Remove(connection);
                        }
                    }
                }
            }
            return removedNodes;
        }


        private Dictionary<string, HashSet<string>> GetNodeDictionary()
        {
            var lines = File.ReadAllLines(InputPath);
            var nodes = lines.Select(Node.Parse).ToHashSet();
            var result = new Dictionary<string, HashSet<string>>();

            foreach (var node in nodes)
            {
                if (!result.ContainsKey(node.Id))
                {
                    result[node.Id] = [.. node.Connections];
                }
                else
                {
                    foreach (var connection in node.Connections)
                    {
                        result[node.Id].Add(connection);
                    }
                }

                foreach (var connection in node.Connections)
                {
                    if (!result.ContainsKey(connection))
                    {
                        result[connection] = [node.Id];
                    }
                    else
                    {
                        result[connection].Add(node.Id);
                    }
                }
            }

            return result;
        }

        private class Node
        {
            public string Id { get; set; }
            public HashSet<string> Connections { get; set; } = [];

            public static Node Parse(string line)
            {
                var split = line.Split("-").ToArray();
                var node = new Node
                {
                    Id = split[0],
                    Connections = [.. split[1].Split(",")]
                };
                return node;
            }

            public override string ToString()
            {
                return $"{Id}-{string.Join(",", Connections)}";
            }
        }
    }
}
