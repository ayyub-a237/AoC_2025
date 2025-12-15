using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Aoc;
[TestClass]
public class Day1Test
{
    [TestMethod]
    public void TestTurnRight()
    {
        string[] directions = ["L68", "L30", "R48"];
        foreach (string direction in directions)
        {
            bool conversion = int.TryParse(direction, out int directionNumber);
            if (direction.Contains("R") && conversion)
            {
                Assert.AreEqual(true, conversion);
                Assert.IsTrue(directionNumber == 48);
            }
        }
    }
    [TestMethod]
    public void TestTurnLeft()
    {
        string[] directions = ["L68", "L30", "R48"];
        foreach (string direction in directions)
        {
            bool conversion = int.TryParse(direction, out int directionNumber);
            if (direction.Contains("L") && conversion)
            {
                Assert.AreEqual(true, conversion);
                Assert.IsTrue(directionNumber == 68 && directionNumber == 30);
            }
        }
    }
}