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
        StringBuilder sb = new(s);
        // move back 1 if can after removing duplicates
        var index = 0;
        while (sb.Length > 0 && index < sb.Length) {
            Console.WriteLine($"index={index}, sb={sb.ToString()}");
            if (index + 1 < sb.Length && sb[index] == sb[index + 1]) {
                sb.Remove(index, 2);
                if (index > 0) index--;
                continue;
            }
            index++;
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
