using System.Diagnostics;
using System.Diagnostics.Contracts;
using Microsoft.VisualBasic;

namespace Aoc
{
    public class Day1
    {
        string[] directions = ["L50", "L15", "R15"];
        int dial = 50;
        int zeroCount = 0;
        public void TurnLeft()
        {
            foreach (string direction in directions)
            {
                bool conversion = int.TryParse(direction, out int directionNumber);
                if (direction.Contains("L") && conversion)
                {
                    dial -= directionNumber;
                    return dial;

                    // if (dial == 0)
                    // {
                    //     zeroCount++;
                    // }
                    // else if (dial < 0)
                    // {
                    //     dial = 100 - dial;
                    // }
                }
            }
        }
        public void TurnRight()
        {
            foreach (string direction in directions)
            {
                bool conversion = int.TryParse(direction, out int directionNumber);
                if (direction.Contains("R") && conversion)
                {
                    dial += directionNumber;
                    return dial;

                    // if (dial == 100)
                    // {
                    //     zeroCount++;
                    // }
                    // else if (dial > 100)
                    // {
                    //     dial = 0 + dial;
                    // }
                }
            }
        }
        public static void Main()
        {
            
        }
    }
}