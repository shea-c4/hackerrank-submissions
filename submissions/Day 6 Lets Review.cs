using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

class Solution {
    static void Main(String[] args) {
        /* Enter your code here. Read input from STDIN. Print output to STDOUT. Your class should be named Solution */
        int numTests = int.Parse(Console.ReadLine());
        
        for (int testIndex=0; testIndex < numTests; testIndex++) {
            string line = Console.ReadLine();
            
            StringBuilder sbEven = new StringBuilder();
            StringBuilder sbOdd = new StringBuilder();
            for (int i=0; i < line.Length; i++) {
                if ((i%2) == 0) {
                    sbEven.Append(line[i]);
                } else {
                    sbOdd.Append(line[i]);
                }
            }
            
            Console.WriteLine($"{sbEven.ToString()} {sbOdd.ToString()}");
        }        
    }
}
