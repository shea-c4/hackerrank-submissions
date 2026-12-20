using System;
using System.Collections.Generic;
using System.IO;
class Solution {
    static void Main(String[] args) {
        /* Enter your code here. Read input from STDIN. Print output to STDOUT. Your class should be named Solution */
        Dictionary<string, string> nn = new Dictionary<string, string>();
        
        int n = int.Parse(Console.ReadLine());
        for (int i=0; i < n; i++) {
            string[] parts = Console.ReadLine().Split(' ');
            nn.Add(parts[0], parts[1]);
        }

        string q;        
        while ( !string.IsNullOrEmpty(q=Console.ReadLine()) ) {
            if (nn.ContainsKey(q)) {
                var v = nn[q];
                Console.WriteLine($"{q}={v}");
            } else {
                Console.WriteLine("Not found");
            }
        }
    }
}
