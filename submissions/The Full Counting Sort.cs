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

    // Complete the countSort function below.
    static void countSort(List<List<string>> arr) {
        int[] freq = new int[100];
        List<string>[] f2s = new List<string>[freq.Length];
        
        int midpoint = arr.Count() / 2;
        // Console.WriteLine($"midpoint={midpoint}");
        for (int i=0; i < arr.Count(); i++) {
            var x = int.Parse(arr[i][0]);
            // Console.WriteLine($"arr[{i}][0]={x}, arr[{i}][1]={arr[i][1]}");
            string s = null;
            if (i < midpoint ) {
                s = "-";
            } else {
                s = arr[i][1];
            }
            // Console.WriteLine($"s={s}");
            
            freq[x] += 1;
            // Console.WriteLine($"freq[{x}]={freq[x]}");
            if (f2s[x] == null) {
                f2s[x] = new List<string>();
                // Console.WriteLine($"f2s[{x}] initialized");
            }
            f2s[x].Add(s);
        }
        
        StringBuilder sb = new StringBuilder();
        
        for (int x=0; x < freq.Length; x++) {
            if (freq[x] > 0) {
                for (int i=0; i < f2s[x].Count(); i++) {
                    if (i > 0) {
                        sb.Append(" ");
                    }
                    sb.Append(f2s[x][i]);
                }
                sb.Append(" ");
            }
        }
        
        Console.WriteLine(sb.ToString());
    }

    static void Main(string[] args) {
        int n = Convert.ToInt32(Console.ReadLine().Trim());

        List<List<string>> arr = new List<List<string>>();

        for (int i = 0; i < n; i++) {
            arr.Add(Console.ReadLine().TrimEnd().Split(' ').ToList());
        }

        countSort(arr);
    }
}
