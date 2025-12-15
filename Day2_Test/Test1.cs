namespace Day2_Test;

[TestClass]
public sealed class Test1
{
    // [TestMethod]
    // public void TestIntParsing()
    // {
    //     string[] IDs = ["11-22", "95-115", "998-1012"];
    //     foreach (var ID in IDs)
    //     {
    //         bool result = ID.IntParsing();
    //     }
    // }
    [TestMethod]
    public void TestInvalidID()
    {
        string[] IDs = ["11-22", "95-115", "998-1012", "1698522-1698528"];
        foreach (string ID in IDs)
        {
            string[] parts = ID.Split('-');
            string lower = parts[0];
            string upper = parts[1];

            if (lower.Length % 2 == 0 || upper.Length % 2 == 0)
            {
                Assert.IsTrue(parts[0] == "11" || parts[0] == "95" || parts[0] == "998");
            }
            else if (lower.Length % 2 != 0 && upper.Length % 2 != 0)
            {
                Assert.IsTrue(parts[0] == "1698522");
            }
        }
    }
    [TestMethod]
    public void TestThirds()
    {
        
    }
}
