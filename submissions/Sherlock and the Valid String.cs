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
        // create frequency hashmap
        // once done collect distinct frequency values
        // it can have at most 2 and still be valid if the second
        // only differs from the first by 1?
        Dictionary<char, int> f = new();
        foreach (var c in s) {
            f[c] = f.GetValueOrDefault(c, 0) + 1;
        }
        
        // use hashmap for freq counts
        // if Count == 1 return "YES"
        // if Count == 2 then the bigger one must have frequency of smaller one + 1
        Dictionary<int, int> ff = new();
        foreach (var kvp in f) {
            // Console.WriteLine($"kvp.Key={kvp.Key},kvp.Value={kvp.Value},ff.Count={ff.Count}");
            ff[kvp.Value] = ff.GetValueOrDefault(kvp.Value, 0) + 1;
            if (ff.Count > 2) return "NO";
        }
        // foreach (var ffkvp in ff) {
        //     Console.WriteLine($"ffkvp.Key={ffkvp.Key},ffkvp.Value={ffkvp.Value},ff.Count={ff.Count}");
        // }
        if (ff.Count == 1) return "YES";
        if (ff.Count == 2) {
            // sort keys
            int[] sortedKeys = ff.Keys.OrderBy(x => x).ToArray();
            int smallerFreq = sortedKeys[0];
            int smallerFreqFreq = ff[smallerFreq];
            // Console.WriteLine($"smallerFreq={smallerFreq},smallerFreqFreq={smallerFreqFreq}");
            
            int expectedBiggerFreq = smallerFreq + 1; // should only see this once
            int expectedBiggerFreqFreq = 1;
            // Console.WriteLine($"expectedBiggerFreq={expectedBiggerFreq}, expectedBiggerFreqFreq={expectedBiggerFreqFreq}");
            
            int biggerFreq = sortedKeys[1];
            int biggerFreqFreq = ff[biggerFreq];
            // Console.WriteLine($"biggerFreq={biggerFreq},biggerFreqFreq={biggerFreqFreq}");
            
            // handles abccba case
            if ((biggerFreq == expectedBiggerFreq && biggerFreqFreq == expectedBiggerFreqFreq) ||
                (smallerFreq == 1 && smallerFreqFreq == 1)) {
                return "YES";
            }
            
            // what about aabbc case? smallerFreqFreq must be 1
            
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
