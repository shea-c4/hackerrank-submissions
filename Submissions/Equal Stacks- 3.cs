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
     * Complete the 'equalStacks' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts following parameters:
     *  1. INTEGER_ARRAY h1
     *  2. INTEGER_ARRAY h2
     *  3. INTEGER_ARRAY h3
     */

    public static int equalStacks(List<int> h1, List<int> h2, List<int> h3)
    {
        // while stacks unequal, pop from largest
        h1.Reverse(); h2.Reverse(); h3.Reverse();
        Stack<int> s1 = new(h1);
        Stack<int> s2 = new(h2);
        Stack<int> s3 = new(h3);
        Console.WriteLine($"s1={string.Join(',', s1)}");
        long e1 = 0, e2 = 0, e3 = 0; // e as in summation E
        foreach (int x1 in s1) e1 += x1;
        foreach (int x2 in s2) e2 += x2;
        foreach (int x3 in s3) e3 += x3;
        while (e1 != e2 || e2 != e3) {
            if (e1 >= e2 && e1 >= e3) {
                if (s1.Count > 0) e1 -= s1.Pop();
            } else if (e2 >= e1 && e2 >= e3) {
                if (s2.Count > 0) e2 -= s2.Pop();
            } else {
                if (s3.Count > 0) e3 -= s3.Pop();
            }
        }
        return (int)e1;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string[] firstMultipleInput = Console.ReadLine().TrimEnd().Split(' ');

        int n1 = Convert.ToInt32(firstMultipleInput[0]);

        int n2 = Convert.ToInt32(firstMultipleInput[1]);

        int n3 = Convert.ToInt32(firstMultipleInput[2]);

        List<int> h1 = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(h1Temp => Convert.ToInt32(h1Temp)).ToList();

        List<int> h2 = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(h2Temp => Convert.ToInt32(h2Temp)).ToList();

        List<int> h3 = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(h3Temp => Convert.ToInt32(h3Temp)).ToList();

        int result = Result.equalStacks(h1, h2, h3);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
