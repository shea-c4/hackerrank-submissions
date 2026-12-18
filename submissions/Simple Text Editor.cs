using System;
using System.Collections.Generic;
using System.IO;
class Solution {
    static void Main(String[] args) {
        /* Enter your code here. Read input from STDIN. Print output to STDOUT. Your class should be named Solution */
        // 1 append, 2 delete, 3 print, 4 undo
        System.Text.StringBuilder sb = new();
        int numOps = int.Parse(Console.ReadLine());
        Stack<string> stack = new();
        for (int i = 0; i < numOps; i++) {            
            string line = Console.ReadLine();
            // Console.WriteLine($"begin:i={i},sb={sb.ToString()},stack={string.Join(',', stack)},line={line}");
            string[] parts = line.Split(' ');
            string op = parts[0];
            if (op == "1") {
                sb.Append(parts[1]);
                stack.Push(sb.ToString());
            } else if (op == "2") {
                int numDelete = int.Parse(parts[1]);
                var oldStr = sb.ToString();
                string newStr = oldStr.Substring(0, oldStr.Length - numDelete);
                stack.Push(newStr);
                sb.Clear();
                sb.Append(newStr);
            } else if (op == "3") {
                int index = int.Parse(parts[1]) - 1;
                Console.WriteLine(sb.ToString()[index]);
            } else if (op == "4") {
                sb.Clear();
                stack.Pop();
                if (stack.Count > 0) {
                    sb.Append(stack.Peek());
                }
            }
            // Console.WriteLine($"end:i={i},sb={sb.ToString()},stack={string.Join(',', stack)}");
        }
    }
}
