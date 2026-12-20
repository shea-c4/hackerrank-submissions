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
        // [5,6,8,11]
        // [0,5,11,19,30] left sum
        // [30,25,19,11,0] right sum
        // arr[0], left sum = 0 = lsum[0], right sum = 25 = rsum[1]
        // arr[1], lsum[1] = 5, rsum[2] = 19
        // arr[i], lsum[i] == rsum[i + 1]
        
        List<long> lsums = new();
        Stack<long> rstack = new();
        long lsum = 0;
        long rsum = 0;        
        lsums.Add(lsum);
        rstack.Push(rsum);
        for (int i=0; i < arr.Count; i++) {
            lsum += arr[i];
            rsum += arr[arr.Count - i - 1];
            lsums.Add(lsum);
            rstack.Push(rsum);                        
        }
        
        List<long> rsums = rstack.ToList();
        for (int i = 0; i < arr.Count; i++) {            
            if (lsums[i] == rsums[i + 1]) {
                return "YES";
            }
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
