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
     * Complete the 'pickingNumbers' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts INTEGER_ARRAY a as parameter.
     */

    public static int pickingNumbers(List<int> a)
    {
        // frequency map, adjacency
        Dictionary<int, int> f = new();
        foreach (var n in a) {
            f[n] = f.GetValueOrDefault(n, 0) + 1;
        }
        
        int[] keys = f.Keys.ToArray();
        Array.Sort(keys);
        int longest = 0;
        for (int i = 0; i < keys.Length; i++) {
            int count = f[keys[i]];
            if ( f.ContainsKey(keys[i] + 1) ) {
                count += f[keys[i] + 1];
            }
            if (count > longest) longest = count;
        }
        
        return longest;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int n = Convert.ToInt32(Console.ReadLine().Trim());

        List<int> a = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(aTemp => Convert.ToInt32(aTemp)).ToList();

        int result = Result.pickingNumbers(a);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
