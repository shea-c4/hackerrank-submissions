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
     * Complete the 'jumpingOnClouds' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts INTEGER_ARRAY c as parameter.
     */

    public static int jumpingOnClouds(List<int> c)
    {
        // min jumps total so max jump possible
        int left = 0;
        int n = c.Count;
        // Console.WriteLine($"n={n}");
        int count = 0;
        while (left < n - 1) {
            // Console.WriteLine($"loopbegin:left={left}");
            // greedy. try 2 then 1
            int a = left + 2;
            int b = left + 1;
            // Console.WriteLine($"a={a},b={b}");
            if (a < n && c[a] == 0) {
                left = a;
                count++;
            } else if (b < n && c[b] == 0) {
                left = b;
                count++;
            }
            // Console.WriteLine($"loopend:left={left},count={count}");
        }
        return count;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int n = Convert.ToInt32(Console.ReadLine().Trim());

        List<int> c = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(cTemp => Convert.ToInt32(cTemp)).ToList();

        int result = Result.jumpingOnClouds(c);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
