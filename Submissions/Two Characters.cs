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
     * Complete the 'alternate' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts STRING s as parameter.
     */

    public static int alternate(string s)
    {
        // find unique chars
        // for each pair w/ indexes i, j create include string, update maxlen if longer
        HashSet<char> u = new();
        foreach (char c in s) u.Add(c);
        char[] arr = u.ToArray();
        StringBuilder sb = new();
        int maxlen = 0;
        for (int i = 0; i < arr.Length; i++) {
            for (int j = i + 1; j < arr.Length; j++) {
                // create include string
                sb.Clear();
                foreach (char c in s) {
                    if (c == arr[i] || c == arr[j]) {
                        sb.Append($"{c}");
                    }
                }
                string str = sb.ToString();
                if (IsAlternatingString(str) && str.Length > maxlen) {
                    maxlen = str.Length;
                }
            }
        }
        return maxlen;
    }
    private static bool IsAlternatingString(string s) {
        if (s.Length < 2) return false;
        // match odd and even index chars
        char even = s[0];
        char odd = s[1];
        for (int i = 0; i < s.Length; i++) {
            if (i%2 == 0 && s[i] != even) return false;
            if (i%2 == 1 && s[i] != odd) return false;
        }
        return true;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int l = Convert.ToInt32(Console.ReadLine().Trim());

        string s = Console.ReadLine();

        int result = Result.alternate(s);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
