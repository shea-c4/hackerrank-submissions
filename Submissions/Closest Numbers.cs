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

class Solution {

    // Complete the closestNumbers function below.
    static int[] closestNumbers(int[] arr) {
        Dictionary<int, List<int[]>> dp = new Dictionary<int, List<int[]>>();
        int minDiff = 200000001;
        Array.Sort(arr);
        
        for (int i = 0; i < arr.Length; i++) {
            int j = i + 1;
            if (j == arr.Length) {
                break;
            }
            
            var diff = arr[j] - arr[i];
            if (diff < minDiff) {
                minDiff = diff;
            }
            if (dp.TryGetValue(diff, out var pairs)) {
                pairs.Add(new int[]{arr[i], arr[j]});
            } else {
                dp.Add(diff, new List<int[]>{new int[]{arr[i], arr[j]}});
            }
        }
        
        var pairsList = dp[minDiff];
        var flatPairs = new int[2 * pairsList.Count()];
        int fpIndex = 0;
        for (int i = 0; i < pairsList.Count(); i++) {
            flatPairs[fpIndex++] = pairsList[i][0];
            flatPairs[fpIndex++] = pairsList[i][1];
        }
        
        return flatPairs;
    }

    static void Main(string[] args) {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int n = Convert.ToInt32(Console.ReadLine());

        int[] arr = Array.ConvertAll(Console.ReadLine().Split(' '), arrTemp => Convert.ToInt32(arrTemp))
        ;
        int[] result = closestNumbers(arr);

        textWriter.WriteLine(string.Join(" ", result));

        textWriter.Flush();
        textWriter.Close();
    }
}
