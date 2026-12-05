using System;
using System.IO;
using System.Linq;

namespace AdventOfCode.Days
{
    public class Day4 : DayBase
    {
        public Day4(int year) : base(year) { }

        public override void Run()
        {
            var lines = File.ReadAllLines(InputPath);
            var trimmedLines = lines.Select(x => x.Replace("?", " ").TrimEnd().Replace(" ", "?")).ToList();
            var totalInstructions = GetTotalInstructions(lines);

            var oneLine = File.ReadAllText(InputPath).Replace("\r", "").Replace("\n", "");
            var instructionsPart2 = GetTotalInstructions([oneLine]);

            Console.WriteLine($"Total least instructions count: {totalInstructions}");
            Console.WriteLine($"Total least instructions count (part 2): {instructionsPart2}");
        }

        private int GetTotalInstructions(string[] lines)
        {
            var totalInstructions = 0;
            foreach (var line in lines)
            {
                if (line.Length == 0 || line.Count(x => x != '?') <= 1)
                {
                    totalInstructions++;
                    continue;
                }

                var minInstructionLength = line.Length;

                for (int instructionLength = 1; instructionLength < line.Length; instructionLength++)
                {
                    var chunks = Extensions.SplitAsArrays(line.ToArray(), instructionLength).ToList();
                    var candidate = chunks[0].ToArray();
                    var increaseLength = false;
                    for (int chunkIndex = 1; chunkIndex < chunks.Count && !increaseLength; chunkIndex++)
                    {
                        var chunk = chunks[chunkIndex];
                        for (int i = 0; i < chunk.Length; i++)
                        {
                            if (candidate[i] == '?')
                            {
                                if (chunk[i] == '?')
                                    continue;
                                else
                                    candidate[i] = chunk[i];
                            }
                            else
                            {
                                if (chunk[i] == '?')
                                    continue;
                                else if (candidate[i] != chunk[i])
                                {
                                    increaseLength = true;
                                    break;
                                }
                            }
                        }

                        if (increaseLength)
                            break;
                        
                    }

                    if (!increaseLength)
                    {
                        minInstructionLength = instructionLength;
                        break;
                    }
                }

                totalInstructions += minInstructionLength;
            }
            return totalInstructions;
        }
    }
}
