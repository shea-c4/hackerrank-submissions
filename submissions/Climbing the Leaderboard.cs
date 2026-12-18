using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'climbingLeaderboard' function below.
     *
     * The function is expected to return an INTEGER_ARRAY.
     * The function accepts following parameters:
     *  1. INTEGER_ARRAY ranked
     *  2. INTEGER_ARRAY player
     */

    public static List<int> climbingLeaderboard(List<int> ranked, List<int> player)
    {
        // ranked is in descending order
        // player is in ascending order
        int n = ranked.Count;
        var distinct = new List<int>();
        for (int i = 0; i < n; i++) {
            // dedup by checking that the last number has changed
            if (distinct.Count == 0 || distinct[distinct.Count - 1] != ranked[i]) {
                distinct.Add(ranked[i]);                
            }
        }
        // distinct = [100, 90, 80]
        // idx starts at 2
        // score = 70, not >= distinct[2], idx = 2
        // 
        int m = player.Count;
        var result = new List<int>(m);
        int idx = distinct.Count - 1;
        foreach (var score in player) {
            // distinct is in descending order
            // Console.WriteLine($"score={score},idx={idx}");
            while (idx >= 0 && score >= distinct[idx]) {
                idx--;
            }
            // Console.WriteLine($"idx={idx}");
            result.Add(idx + 2);
        }
        return result;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int rankedCount = Convert.ToInt32(Console.ReadLine().Trim());

        List<int> ranked = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(rankedTemp => Convert.ToInt32(rankedTemp)).ToList();

        int playerCount = Convert.ToInt32(Console.ReadLine().Trim());

        List<int> player = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(playerTemp => Convert.ToInt32(playerTemp)).ToList();

        List<int> result = Result.climbingLeaderboard(ranked, player);

        textWriter.WriteLine(String.Join("\n", result));

        textWriter.Flush();
        textWriter.Close();
    }
}
