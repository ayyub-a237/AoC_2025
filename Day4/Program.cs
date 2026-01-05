namespace Day4;

public class RollCounter
{
    public static void Main(string[] args)
    {
        string[,] paperRolls =
        {
            {"..@@.@@@@."},
            {"@@@.@.@.@@"},
            {"@@@@@.@.@@"},
            {"@.@@@@..@."},
            {"@@.@@@@.@@"},
            {".@@@@@@@.@"},
            {".@.@.@.@@@"},
            {"@.@@@.@@@@"},
            {".@@@@@@@@."},
            {"@.@.@@@.@."}
        };

        int rollCount = 0;

        int[,] adjacentPos =
        {
            {-1, -1},
            {-1, 0},
            {-1, 1},
            {0, -1},
            {0, 1},
            {1, -1},
            {1, 0},
            {1, 1}
        };

        for (int row = 0; row < paperRolls.GetLength(0); row++)
        {
            for (int column = 0; column < paperRolls.GetLength(1); column++)
            {
                Console.WriteLine(paperRolls[row, column]);
                int adjacentCount = 0;

                for (int k = 0; k < adjacentPos.GetLength(0); k++)
                {
                    int newRow = row + adjacentPos[k, 0];
                    int newColumn = column + adjacentPos[k, 1];

                    if (newRow >= 0 && newRow < paperRolls.GetLength(0) &&
                        newColumn >= 0 && newColumn < paperRolls.GetLength(1))
                    {
                        if (paperRolls[newRow, newColumn][k] == '@')
                        {
                            adjacentCount++;
                            Console.WriteLine($"{newRow}, {newColumn}");

                            if (adjacentCount < 4)
                            {
                                rollCount++;
                                Console.WriteLine(rollCount);
                            }
                        }
                    }
                }
            }
        }
    }
}