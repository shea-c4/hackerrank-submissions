using System;
using System.Collections.Generic;
using System.IO;
class Solution {
    static void Main(String[] args) {
        string qstr = Console.ReadLine()!;
        int q = Convert.ToInt32(qstr);
        AppQueue appq = new();
        for (int i = 0; i < q; i++) {
            string queryLine = Console.ReadLine()!;
            string[] queryParts = queryLine.Split(' ');
            int op = Convert.ToInt32(queryParts[0]); // operation
            if (op == 1) {
                int x = Convert.ToInt32(queryParts[1]);
                appq.Enqueue(x);
            } else if (op == 2) {
                appq.Dequeue();
            } else if (op == 3) {
                int x = appq.Peek();
                Console.WriteLine(x);
            }
        }
    }
    
    // costly deQ: fill outstack if empty on deQ and peek
    public class AppQueue {
        Stack<int> inStack;
        Stack<int> outStack;
        
        public AppQueue() {
            inStack = new();
            outStack = new();
        }
        
        public void Enqueue(int x) {
            inStack.Push(x);
        }
        
        public int Dequeue() {
            FillIfEmpty();
            return outStack.Pop();
        }
        
        public int Peek() {
            FillIfEmpty();
            return outStack.Peek();
        }
        
        private void FillIfEmpty() {
            if (outStack.Count == 0) {
                while (inStack.Count > 0) {
                    outStack.Push(inStack.Pop());
                }
            }
        }
    }
}
