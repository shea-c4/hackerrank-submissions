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
    static void printArr(int[] arr) {
        StringBuilder sb = new StringBuilder();
        
        sb.Append(arr[0]);
        for (int i=1; i < arr.Length; i++) {
            sb.Append($" {arr[i]}");
        }
        
        Console.WriteLine(sb.ToString());
    }
    
    // Complete the insertionSort2 function below.
    static void insertionSort2(int n, int[] arr) {
        int ithVal, iNext;
        
        for (int i=1; i < arr.Length; i++) {
            ithVal = arr[i];
            
            iNext = i;
            // check left of ithval until smaller encountered
            for (int j=i-1; j > -1; j--) {
                if (arr[j] > ithVal) {
                    arr[j+1] = arr[j];
                    iNext = j;                    
                } else {
                    break;
                }
            }
            
            if (iNext != i) {
                arr[iNext] = ithVal;
            }
            printArr(arr);
        }
    }

    static void Main(string[] args) {
        int n = Convert.ToInt32(Console.ReadLine());

        int[] arr = Array.ConvertAll(Console.ReadLine().Split(' '), arrTemp => Convert.ToInt32(arrTemp))
        ;
        insertionSort2(n, arr);
    }
}
