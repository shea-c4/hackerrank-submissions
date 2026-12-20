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

    // Complete the plusMinus function below.
    static void plusMinus(int[] arr) {
        var p = 0;
        var n = 0;
        var z = 0;
        
        foreach(var x in arr) {
            if (x > 0) {
                p += 1;
            } else if (x < 0) {
                n += 1;
            } else {
                z += 1;
            }
        }
        
        double pr = ((double)p)/arr.Length;
        double nr = ((double)n)/arr.Length;
        double zr = ((double)z)/arr.Length;
        Array.ForEach(new [] {pr, nr, zr}, x => Console.WriteLine($"{x:F6}"));
    }

    static void Main(string[] args) {
        int n = Convert.ToInt32(Console.ReadLine());

        int[] arr = Array.ConvertAll(Console.ReadLine().Split(' '), arrTemp => Convert.ToInt32(arrTemp))
        ;
        plusMinus(arr);
    }
}
