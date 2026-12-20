using System;
using System.Collections.Generic;
using System.IO;
class Solution {
    static void Main(String[] args) {
        /* Enter your code here. Read input from STDIN. Print output to STDOUT. Your class should be named Solution */
        Stack<int> stack = new Stack<int>();
        
        int numQueries = int.Parse(Console.ReadLine());
        int max = 0;
        for (int qIter=0; qIter < numQueries; qIter++) {
            string line = Console.ReadLine();
            //Console.WriteLine($"line={line}");

            if (line[0] == '1') {
                var substr = line.Substring(2);
                //Console.WriteLine($"substr={substr}");
                var parsed = int.Parse(substr);
                if (parsed > max) {
                    max = parsed;
                }
                stack.Push(parsed);
            } else if (line[0] == '2') {
                var pop = stack.Pop();

                if (pop == max) {
                    max = 0;
                    
                    foreach (int v in stack) {
                        if (v > max) {
                            max = v;
                        }
                    }
                }
            } else {
                Console.WriteLine(max);
            }
        }
    }
}
