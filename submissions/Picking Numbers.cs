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
        // sort, then dynamic sliding window
        // dont forget last element check
        a.Sort();
        int left = 0;
        int right = 0;
        int longest = int.MinValue;        
        while (left <= right && right < a.Count) {
            // Console.WriteLine($"left={left},right={right},a[left]={a[left]},a[right]={a[right]}");
            if (a[right] - a[left] > 1) {
                int width = right - left;
                if (width > longest) {
                    longest = width;
                }
                left = right;                
            }
            right += 1;
            if (right == a.Count) {
                int width = right - left;
                if (width > longest) {
                    longest = width;
                }
            }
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
