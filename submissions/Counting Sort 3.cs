using System;
using System.Collections.Generic;
using System.IO;
class Solution {
    static void Main(String[] args) {
        /* Enter your code here. Read input from STDIN. Print output to STDOUT. Your class should be named Solution */
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];
        int[] freq = new int[100];
        
        for (int i=0; i < n; i++) {
            arr[i] = int.Parse(Console.ReadLine().Split(' ')[0]);
            freq[arr[i]] += 1;
        }
        
        int sum = 0;
        for (int i=0; i < 100; i++) {
            sum = sum + freq[i];
            if (i > 0) {
                Console.Write(" ");
            }
            Console.Write(sum);
        }
    }
}
