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



    static void Main(string[] args) {
        int[][] arr = new int[6][];

        for (int i = 0; i < 6; i++) {
            arr[i] = Array.ConvertAll(Console.ReadLine().Split(' '), arrTemp => Convert.ToInt32(arrTemp));
        }
        
        int maxSum = -64;
        for (int iCenter=1; iCenter < 5; iCenter++) {
            for (int jCenter=1; jCenter < 5; jCenter++) {
                int sum = calcSum(iCenter, jCenter, arr);
                if (sum >= maxSum) {
                    maxSum = sum;
                }
            }
        }
        
        Console.WriteLine(maxSum);
    }
    
    static int calcSum(int i, int j, int[][] arr) {
        return arr[i-1][j-1] + arr[i-1][j] + arr[i-1][j+1] +
            arr[i][j] +
            arr[i+1][j-1] + arr[i+1][j] + arr[i+1][j+1];
    }
}
