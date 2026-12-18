using System;
using System.Collections.Generic;
using System.IO;
class Solution {
    static void Swap(int[] arr, int i, int j) {
        int temp = arr[i];
        arr[i] = arr[j];
        arr[j] = temp;
    }
    
    static void QuickSort(int[] arr, int lo, int hi) {
        if (lo < hi) {
            var p = Partition(arr, lo, hi);
            
            Console.WriteLine(string.Join(" ", arr));
            
            QuickSort(arr, lo, p - 1);
            QuickSort(arr, p + 1, hi);
        }
    }
    
    static int Partition(int[] a, int lo, int hi) {
        var pivot = a[hi];
        var i = lo;
        for (int j=lo; j <= hi; j++) {
            // Console.WriteLine(
            //     $"pivot={pivot}, i={i}, j={j}, a[i]={a[i]}, a[j]={a[j]}" +
            //     $", a=[{string.Join(",", a)}]");
            if (a[j] < pivot) {
                Swap(a, i, j);
                i += 1;
            }
        }
        
        Swap(a, i, hi);
        return i;
    }
    
    static void Main(String[] args) {
        /* Enter your code here. Read input from STDIN. Print output to STDOUT. Your class should be named Solution */
        int n = int.Parse(Console.ReadLine());
        int[] arr = Array.ConvertAll(Console.ReadLine().Split(' '), x => int.Parse(x));

        QuickSort(arr, 0, arr.Length - 1);        
    }
}
