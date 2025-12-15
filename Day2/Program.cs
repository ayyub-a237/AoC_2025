using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Day2;

public class IdChecker
{
    public static void Main(string[] args)
    {
        List<(long Start, long End)> newList = new List<(long, long)>();

        string[] IDs = ["110-223", "11-22", "1000-1500","11111-55555", "1111111-2222222",/*"132454-182049","42382932-42449104","685933-804865","5330496-5488118","21-41","289741-376488","220191-245907","49-70",
                        "6438484-6636872","2-20","6666660113-6666682086","173-267","59559721-59667224","307-390","2672163-2807721","658272-674230",
                        "485679-647207","429-552","72678302-72815786","881990-991937","73-111","416063-479542","596-934","32825-52204",
                        "97951700-98000873","18335-27985","70203-100692","8470-11844","3687495840-3687599608","4861-8174","67476003-67593626",
                        "2492-4717","1442-2129","102962-121710","628612213-628649371","1064602-1138912"*/];

        foreach (string ID in IDs)
        {
            string[] parts = ID.Split('-');
            string stringLower = parts[0];
            string stringUpper = parts[1];
            long lower = long.Parse(parts[0]);
            long upper = long.Parse(parts[1]);
            newList.Add((lower, upper));
        }
        List<long> invalidIDs = new List<long>();

        foreach (var (Start, End) in newList)
        {
            for (long IdCount = Start; IdCount <= End; IdCount++)
            {
                string stringCount = IdCount.ToString();
                int countLength = stringCount.Length;

                // if (firstHalf == secondHalf && countLength % 2 == 0)
                // {
                //     invalidIDs.Add(IdCount);
                //     Console.WriteLine(IdCount);
                // }
                switch ((Start, End))
                {
                    case var _ when countLength % 2 == 0:
                        {
                            int halfLength = countLength / 2;
                            string firstHalf = stringCount.Substring(0, halfLength);
                            string secondHalf = stringCount.Substring(halfLength, halfLength);
                            if (firstHalf == secondHalf)
                            {
                                invalidIDs.Add(IdCount);
                                Console.WriteLine(IdCount);
                            }
                            break;
                        }
                    case var _ when countLength % 3 == 0:
                        {
                            int thirdLength = countLength / 3;
                            string firstThird = stringCount.Substring(0, thirdLength);
                            string secondThird = stringCount.Substring(thirdLength, thirdLength);
                            string finalThird = stringCount.Substring(thirdLength * 2, thirdLength);
                            if (firstThird == secondThird && firstThird == finalThird)
                            {
                                invalidIDs.Add(IdCount);
                                Console.WriteLine(IdCount);
                            }
                            break;
                        }
                    case var _ when countLength % 5 == 0:
                        {
                            int fifthLength = countLength / 5;
                            string firstFifth = stringCount.Substring(0, fifthLength);
                            string thirdFifth = stringCount.Substring(fifthLength * 2, fifthLength);
                            string firstHalf = stringCount.Substring(fifthLength, fifthLength * 2);
                            string secondHalf = stringCount.Substring(fifthLength * 3, fifthLength * 2);
                            if (firstHalf == secondHalf && firstFifth == thirdFifth)
                            {
                                invalidIDs.Add(IdCount);
                                Console.WriteLine(IdCount);
                            }
                            break;
                        }
                    case var _ when countLength % 7 == 0:
                        {
                            int seventhLength = countLength / 5;
                            string firstSeventh = stringCount.Substring(0, seventhLength);
                            string fourthSeventh = stringCount.Substring(seventhLength * 3, seventhLength);
                            string firstHalf = stringCount.Substring(seventhLength, seventhLength * 2);
                            string secondHalf = stringCount.Substring(seventhLength * 5, seventhLength * 2);
                            if (firstHalf == secondHalf)
                            {
                                invalidIDs.Add(IdCount);
                                Console.WriteLine(IdCount);
                            }
                            break;
                        }
                }
            }
        }
        long totalSum = invalidIDs.Sum();
        Console.WriteLine(totalSum);
    }
}