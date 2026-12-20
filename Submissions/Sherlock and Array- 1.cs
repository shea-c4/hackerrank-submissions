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
     * Complete the 'balancedSums' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts INTEGER_ARRAY arr as parameter.
     */

    public static string balancedSums(List<int> arr)
    {
        // create list leftsums and stack rightsums
        // return yes if for any arr[i] left[i] == right[i + 1];
        
        List<long> left = new();
        Stack<long> stack = new();
        long lsum = 0;
        long rsum = 0;
        left.Add(lsum);
        stack.Push(rsum);
        for (int i = 0; i < arr.Count; i++) {
            lsum += arr[i];
            left.Add(lsum);
            rsum += arr[arr.Count - i - 1];
            stack.Push(rsum);
        }
        
        List<long> right = stack.ToList();
        for (int i = 0; i < arr.Count; i++) {
            if (left[i] == right[i + 1]) return "YES";
        }
        
        return "NO";
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int T = Convert.ToInt32(Console.ReadLine().Trim());

        for (int TItr = 0; TItr < T; TItr++)
        {
            int n = Convert.ToInt32(Console.ReadLine().Trim());

            List<int> arr = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(arrTemp => Convert.ToInt32(arrTemp)).ToList();

            string result = Result.balancedSums(arr);

            textWriter.WriteLine(result);
        }

        textWriter.Flush();
        textWriter.Close();
    }
}
