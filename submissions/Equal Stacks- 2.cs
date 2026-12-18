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
        h1.Reverse();
        h2.Reverse();
        h3.Reverse();
        Stack<int> s1 = new(h1);
        Stack<int> s2 = new(h2);
        Stack<int> s3 = new(h3);
        // Console.WriteLine($"s1={string.Join(',', s1)}");
        long sum1, sum2, sum3;
        sum1 = sum2 = sum3 = 0;
        foreach (var s in s1) sum1 += s;
        foreach (var s in s2) sum2 += s;
        foreach (var s in s3) sum3 += s;
        
        // long sum1 = s1.Sum();
        // long sum2 = s2.Sum();
        // long sum3 = s3.Sum();
        while (sum1 != sum2 || sum2 != sum3) {            
            if (s1.Count == 0 && s2.Count == 0 && s3.Count == 0) break;
            if (sum1 >= sum2 && sum1 >= sum3) {
                if (s1.Count > 0) sum1 -= s1.Pop();
            } else if (sum2 >= sum1 && sum2 >= sum3) {
                if (s2.Count > 0) sum2 -= s2.Pop();
            } else {
                if (s3.Count > 0) sum3 -= s3.Pop();
            }
        }
        
        return (int)sum1;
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
