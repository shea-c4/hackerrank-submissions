using System;
using System.Collections.Generic;
using System.IO;
class Solution {
    static void Main(String[] args) {
        /* Enter your code here. Read input from STDIN. Print output to STDOUT. Your class should be named Solution */
        
        var q = Convert.ToInt32(Console.ReadLine());
        List<string> queries = new();
        for (int i = 0; i < q; i++) {
            var line = Console.ReadLine();
            if (line != null) queries.Add(line);
        }
        // Console.WriteLine($"q={q},queries={string.Join(',', queries)}");
        AppQueue appQueue = new();
        foreach (var query in queries) {
            string[] parts = query.Split(' ');//, StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);
            int op = Convert.ToInt32(parts[0]);
            if (op == 1) {
                int a = Convert.ToInt32(parts[1]);
                appQueue.Enqueue(a);
            } else if (op == 2) {
                appQueue.Dequeue();
            } else {
                int head = appQueue.Peek();
                Console.WriteLine($"{head}");
            }
        }
    }
public class AppQueue
{
    private readonly Stack<int> inStack = new();
    private readonly Stack<int> outStack = new();

    public void Enqueue(int x)
    {
        inStack.Push(x);
    }

    public int Dequeue()
    {
        ShiftStacks();
        return outStack.Pop();
    }

    public int Peek()
    {
        ShiftStacks();
        return outStack.Peek();
    }

    private void ShiftStacks()
    {
        if (outStack.Count == 0)
        {
            while (inStack.Count > 0)
            {
                outStack.Push(inStack.Pop());
            }
        }
    }
}    
    public class AppQueue2 {
        Stack<int> s1;
        Stack<int> s2;
        public AppQueue2() {
            s1 = new();
            s2 = new();
        }
        
        public void Enqueue(int x) {
            // costly push alg
            // two stacks s1 and s2
            // move s1 to s2
            // push to s2
            // move s2 to s1 (reverses order)
            // dequeue pops from s1
            while (s1.Count > 0) {
                s2.Push(s1.Pop());
            }
            s2.Push(x);
            while (s2.Count > 0) {
                s1.Push(s2.Pop());
            }
        }
        
        public int Dequeue() {
            return s1.Pop();
        }
        
        public int Peek() {
            return s1.Peek();
        }
    }
}
