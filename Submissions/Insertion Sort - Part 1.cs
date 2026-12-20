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
    static void printArray(int[] arr) {
        for (int j=0; j < arr.Length; j++) {
            if (j > 0) Console.Write(" ");
            Console.Write(arr[j]);
        }
        Console.WriteLine();
    }
    // Complete the insertionSort1 function below.
    static void insertionSort1(int n, int[] arr) {
        int val = arr[arr.Length - 1];

        for (int i=arr.Length - 1; i >= 0; i--) {
            if (i > 0) {
                arr[i] = arr[i-1];
            }
            else {
                arr[i] = val;
                printArray(arr);
                break;
            }
            
            if ( arr[i] < val) {
                arr[i] = val;
                printArray(arr);
                break;
            } else {
                printArray(arr);
            }            
        }

    }

    static void Main(string[] args) {
        int n = Convert.ToInt32(Console.ReadLine());

        int[] arr = Array.ConvertAll(Console.ReadLine().Split(' '), arrTemp => Convert.ToInt32(arrTemp))
        ;
        insertionSort1(n, arr);
    }
}
