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
     * Complete the 'isValid' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts STRING s as parameter.
     */

    public static string isValid(string s)
    {
        // 1 valid if every char appears same number of times OR
        // 2 can be made valid by dropping a single letter at a single index
        // cases:
        // abc, aabbcc are valid all freq = 3 (1 freq only)
        // aabbccc, aaabbbcccc are made valid by dropping c  (2 freqs, larger=smaller+1 AND only appears once)
        // aabbc, aaabbbc are also made valid by dropping c  (2 frequencies appear, smaller freq is 1 AND appears once)
        Dictionary<char, int> f = new();
        foreach (var c in s) {
            f[c] = f.GetValueOrDefault(c, 0) + 1;
        }
        
        // how often does each frequency occur?
        Dictionary<int, int> ff = new();
        foreach (var kvp in f) {
            int freq = kvp.Value;
            ff[freq] = ff.GetValueOrDefault(freq, 0) + 1;
            if (ff.Count > 2) return "NO"; // valid s has at most 2 frequencies
        }
        
        // s is valid if there is only 1 freq in ff
        if (ff.Count == 1) return "YES";
        if (ff.Count == 2) {
            // two cases: case 1 is aabbccc, case 2 is aabbc
            // case 1 larger frequency is smaller frequency + 1 AND only once appears 1 more time than smaller
            // case 2 smaller frequency is 1 AND appears exactly once 
            int[] sortedFreq = ff.Keys.OrderBy(x => x).ToArray();
            
            // case 1: aabbccc
            int smallerFreq = sortedFreq[0]; // aa is 2
            int smallerFreqFreq = ff[smallerFreq]; // aa and bb are 2 so 2 appears twice, can be any N
            int expectedLargerFreq = smallerFreq + 1; // ccc is 2 + 1, can be any N + 1
            int expectedLargerFreqFreq = 1; // ccc only appears once
            int largerFreq = sortedFreq[1];
            int largerFreqFreq = ff[largerFreq];
            if (largerFreq == expectedLargerFreq && largerFreqFreq == expectedLargerFreqFreq) {
                return "YES";
            }
            
            // case 2: aabbc
            int expectedSmallerFreq = 1;
            int expectedSmallerFreqFreq = 1;
            if (smallerFreq == expectedSmallerFreq && smallerFreqFreq == expectedSmallerFreqFreq) {
                return "YES";
            }            
        }
        return "NO";
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string s = Console.ReadLine();

        string result = Result.isValid(s);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
