using System;
using System.Collections.Generic;
using System.IO;
class Solution {
    static void Main(String[] args) {
        /* Enter your code here. Read input from STDIN. Print output to STDOUT. Your class should be named Solution */
        // 1 append, 2 delete, 3 print, 4 undo
        Stack<string> stack = new();
        var qCount = int.Parse(Console.ReadLine());
        System.Text.StringBuilder sb = new();
        for (int i = 0; i < qCount; i++) {
            string[] parts = Console.ReadLine().Split(' ');
            string op = parts[0];
            switch (op) {
                case "1":
                    sb.Append(parts[1]);
                    stack.Push(sb.ToString());
                    break;
                case "2":
                    var old = sb.ToString();
                    int del = int.Parse(parts[1]);
                    var newStr = old.Substring(0, old.Length - del);
                    sb.Clear();
                    sb.Append(newStr);
                    stack.Push(newStr);
                    break;
                case "3":
                    int index = int.Parse(parts[1]) - 1;
                    var str = sb.ToString();
                    Console.WriteLine(str[index]);
                    break;
                case "4":
                    if (stack.Count > 0) stack.Pop();
                    sb.Clear();
                    if (stack.Count > 0) sb.Append(stack.Peek());
                    break;
            }
        }
    }
}
