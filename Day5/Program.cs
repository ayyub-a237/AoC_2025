namespace Day5;

public class IngredientCheck
{
    public static void Main(string[] args)
    {
        List<(long start, long end)> newList = new List<(long start, long end)>();
        
        string[] idRanges = File.ReadAllLines("Ranges.txt");
        long[] ids = File.ReadAllLines("Ids.txt").Select(long.Parse).ToArray();

        foreach (string ID in idRanges)
        {
            string[] parts = ID.Split('-');
            long lower = long.Parse(parts[0]);
            long upper = long.Parse(parts[1]);
            newList.Add((lower, upper));
        }

        List<long> idList = new List<long>();

        int fresh = 0;

        foreach (long id in ids)
        {
            foreach (var (start, end) in newList)
            {
                if (id >= start && id <= end)
                {
                    idList.Add(id);

                    List<long> freshValues = idList.Distinct().ToList();
                    fresh = freshValues.Count;
                 }
            }
        }
        Console.WriteLine(fresh);
    }
}