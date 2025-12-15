namespace Day3;

public class JoltageCalculator
{
    public static void Main(string[] args)
    {
        string[] batteryJoltage = [
            "987654321111111",
            "811111111111119",
            "234234234234278",
            "818181911112111"
        ];

        int total = 0;
        foreach (string joltage in batteryJoltage)
        {
            int firstLargest = 0;
            int secondLargest = 0;
            int index = 0;
            int[] battery = joltage.Select(c => c - '0').ToArray();

            for (int i = 0; i < joltage.Length - 1; i++)
            {
                if (battery[i] > firstLargest)
                {
                    firstLargest = battery[i];
                    index = i;
                }
            }
            for (int j = index + 1; j < joltage.Length; j++)
            {
                if (battery[j] > secondLargest)
                {
                    secondLargest = battery[j];
                }
            }

            string firstLargestStr = firstLargest.ToString();
            string secondLargestStr = secondLargest.ToString();
            string[] totalStr = [ firstLargestStr, secondLargestStr ];
            string joinedNumbers = string.Join("", totalStr);
            int.TryParse(joinedNumbers, out int number);
            Console.WriteLine($"number: {number}");
            total += number;
            Console.WriteLine($"Total: {total}");
        }
    }
}
