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
    static void getMaxMin(int[] brr, out int brrMax, out int brrMin) {
        brrMin = brrMax = brr[0];
        
        for(int brrIndex=0; brrIndex < brr.Length; brrIndex++) {
            if (brr[brrIndex] < brrMin) {
                brrMin = brr[brrIndex];
            }
            if (brr[brrIndex] > brrMax) {
                brrMax = brr[brrIndex];
            }
        }        
    }
    // Complete the missingNumbers function below.
    static int[] missingNumbers(int[] arr, int[] brr) {
        getMaxMin(brr, out var brrMax, out var brrMin);
        Console.WriteLine($"brrMin={brrMin}, brrMax={brrMax}");
        
        int brrCountSize = brrMax - brrMin + 1;
        Console.WriteLine($"brrCountSize={brrCountSize}");
        
        int[] brrCount = new int[brrCountSize];
        int[] arrCount = new int[brrCountSize];
         
        // go through brr to update brrCount
        for (int brrIndex=0; brrIndex < brr.Length; brrIndex++) {
            int brrCountIndex = brr[brrIndex] - brrMin;
            brrCount[brrCountIndex] += 1;
        }

        for (int arrIndex=0; arrIndex < arr.Length; arrIndex++) {
            int arrCountIndex = arr[arrIndex] - brrMin;
            if (arrCountIndex >=0 && arrCountIndex < brrCountSize) {
                arrCount[arrCountIndex] += 1;
            }
        }        

        for (int i=0; i < brrCount.Length; i++) {
            Console.WriteLine($"brrCount[{i}] = {brrCount[i]}");
        }
        
        for (int i=0; i < arrCount.Length; i++) {
            Console.WriteLine($"arrCount[{i}] = {arrCount[i]}");
        }
        
        // it's missing if brrCount[i] > 0 and brrCount[i] != arrCount[i];
        List<int> missing = new List<int>();
        for (int brrCountIndex = 0; brrCountIndex < brrCountSize; brrCountIndex++) {
            if (brrCount[brrCountIndex] > 0 && brrCount[brrCountIndex] !=arrCount[brrCountIndex]) {
                missing.Add(brrMin + brrCountIndex);
            }
        }
        
        return missing.ToArray();
    }

    static void Main(string[] args) {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int n = Convert.ToInt32(Console.ReadLine());

        int[] arr = Array.ConvertAll(Console.ReadLine().Split(' '), arrTemp => Convert.ToInt32(arrTemp))
        ;
        int m = Convert.ToInt32(Console.ReadLine());

        int[] brr = Array.ConvertAll(Console.ReadLine().Split(' '), brrTemp => Convert.ToInt32(brrTemp))
        ;
        int[] result = missingNumbers(arr, brr);

        textWriter.WriteLine(string.Join(" ", result));

        textWriter.Flush();
        textWriter.Close();
    }
}
