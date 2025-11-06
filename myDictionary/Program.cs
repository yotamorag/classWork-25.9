using System;

namespace myDictionary
{
    internal class Program
    {
        public static void RunMission2()
        {
            Dictionary<string, int> highScores = new Dictionary<string, int>();
            highScores.Add("NinjaMan", 9500);
            highScores.Add("CodeQueen", 12000);
            highScores.Add("PixelPal", 7200);
            highScores["NinjaMan"] = 9900;
            if (highScores.ContainsKey("Shadow"))
            {
                Console.WriteLine(highScores["Shadow"]);
            }
            else { Console.WriteLine("Shadow player doesnt exist"); }

            int highest = highScores["NinjaMan"];
            foreach (KeyValuePair<string, int> pair in highScores)
            {
                Console.WriteLine($"Key: {pair.Key}, Value: {pair.Value}");
            }
            highScores.Remove("PixelPal");
        }
    }
}
