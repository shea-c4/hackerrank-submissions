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
     * Complete the 'pangrams' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts STRING s as parameter.
     */

    public static string pangrams(string s)
    {
        // frequency, case insensitive
        string s2 = s.ToLower();
        Dictionary<char, int> f = new();
        foreach(char c in s2) {
            if (char.IsLetter(c)) {
                f[c] = f.GetValueOrDefault(c, 0) + 1;
            }            
        }
        
        // make sure there are 26 keys, 1 for each letter of the alphabet
        if (f.Count(kvp => kvp.Value > 0) == 26) {
            return "pangram";
        }
        return "not pangram";

    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string s = Console.ReadLine();

        string result = Result.pangrams(s);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
