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
     * Complete the 'isBalanced' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts STRING s as parameter.
     */

    public static string isBalanced(string s)
    {
        if (s.Length == 0) return "YES";
        if (s.Length == 1) return "NO";
        
        // stack, edge cases
        Dictionary<char, char> c2o = new() { {')','('}, {']', '['}, {'}', '{'} };
        Stack<char> stack = new();
        foreach (var c in s) {
            if (c2o.ContainsKey(c)) { // close bracket
                var open = c2o[c];
                if (stack.Count == 0) return "NO";
                var top = stack.Pop();
                if (top != open) return "NO";
            } else { // open bracket
                stack.Push(c);
            }
        }
        if (stack.Count == 0) return "YES";
        return "NO";
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int t = Convert.ToInt32(Console.ReadLine().Trim());

        for (int tItr = 0; tItr < t; tItr++)
        {
            string s = Console.ReadLine();

            string result = Result.isBalanced(s);

            textWriter.WriteLine(result);
        }

        textWriter.Flush();
        textWriter.Close();
    }
}
