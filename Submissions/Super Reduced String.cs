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
     * Complete the 'superReducedString' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts STRING s as parameter.
     */

    public static string superReducedString(string s)
    {
        List<char> arr = new();
        foreach (char c in s) {
            arr.Add(c);
        }
        var index = 0;
        while (arr.Count > 0 && index < arr.Count) {
            Console.WriteLine($"index={index}, arr={string.Join(',', arr)}");
            if (index < arr.Count && index + 1 < arr.Count) {
                if (arr[index] == arr[index + 1]) {
                    Console.WriteLine($"removing 2 from index={index}, arr.Count={arr.Count}");
                    arr.RemoveRange(index, 2);
                    Console.WriteLine($"arr.Count={arr.Count}, arr={string.Join(',', arr)}");
                    if (index > 0) index--;
                    continue;
                }
            }
            index++;
        }
        
        StringBuilder sb = new();
        foreach (var c in arr) {
            sb.Append(c);
        }
        if (sb.Length == 0) return "Empty String";
        return sb.ToString();
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string s = Console.ReadLine();

        string result = Result.superReducedString(s);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
