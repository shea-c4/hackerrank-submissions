using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
class Solution {
    static void Swap(int[] arr, int i, int j) {
        int temp = arr[i];
        arr[i] = arr[j];
        arr[j] = temp;
    }
    
    static void Main(String[] args) {
        int n = Convert.ToInt32(Console.ReadLine());
        string[] a_temp = Console.ReadLine().Split(' ');
        int[] a = Array.ConvertAll(a_temp,Int32.Parse);
        
        int swapsTotal = 0;
        for (int i=0; i < a.Length; i++) {
            int swaps = 0;
            for (int j=0; j < a.Length - 1; j++) {
                
                if (a[j] > a[j+1]) {
                    Swap(a, j, j+1);
                    swaps += 1;
                }
            }
            swapsTotal += swaps;
            if (swaps == 0) {
                break;
            }
        }
        
        Console.WriteLine($"Array is sorted in {swapsTotal} swaps.");
        Console.WriteLine($"First Element: {a.First()}");
        Console.WriteLine($"Last Element: {a.Last()}");
    }
}
