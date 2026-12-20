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
     * Complete the 'commonChild' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts following parameters:
     *  1. STRING s1
     *  2. STRING s2
     */

    public static int commonChild(string s1, string s2)
    {
        // return LongestDP(s1, s2, 0, 0);
        return LongestIter(s1, s2);
    }
    
    private static int LongestIter(string s1, string s2) {
        int m = s1.Length, n = s2.Length;
        int[,] dp = new int[m + 1, n + 1]; // auto initialized to 0
        
        for (int i = 1; i < m + 1; i++) {
            for (int j = 1; j < n + 1; j++) {
                if (s1[i - 1] == s2[j - 1]) {
                    dp[i, j] = dp[i - 1, j - 1] + 1;
                } else {
                    dp[i, j] = Math.Max(dp[i, j - 1], dp[i - 1, j]);
                }
            }
        }
        return dp[m, n];
    }
    
    private static int LongestDP(string s1, string s2, int i, int j) {
        // if i or j has fallen off the edge, return 0;
        // if s1[i] == s2[j] then consume
        // otherwise return whichever is bigger of i,j+1 vs i+1,j
        if (i >= s1.Length || j >= s1.Length) 
            // if i or j has fallen off the edge, return 0;
            return 0;
        else if (s1[i] == s2[j]) {
            // if s1[i] == s2[j] then consume (advance both)
            return 1 + LongestDP(s1, s2, i + 1, j + 1);
        } else {
            // otherwise return whichever is bigger of i,j+1 vs i+1,j
            return Math.Max(LongestDP(s1, s2, i, j + 1), LongestDP(s1, s2, i + 1, j));
        }
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string s1 = Console.ReadLine();

        string s2 = Console.ReadLine();

        int result = Result.commonChild(s1, s2);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
