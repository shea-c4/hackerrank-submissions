using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Solution {

    static bool isLeft(char c)
    {
        return c == '{' || c == '[' || c == '(';
    }
    
    static bool isRight(char c)
    {
        return c == '}' || c == ']' || c == ')';
    }

    static string isBalanced(string s)
    {
        Stack<char> stack = new Stack<char>();

        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];

            if (isLeft(c))
            {
                stack.Push(c);
            }
            else if (isRight(c))
            {
                if (stack.Count == 0) return "NO";

                char t = stack.Peek();
                if ((t == '{' && c == '}') ||
                    (t == '[' && c == ']') ||
                    (t == '(' && c == ')'))
                {
                    stack.Pop();
                }
                else
                {
                    return "NO";
                }
            }
        }

        return stack.Count == 0 ? "YES" : "NO";
    }
    
    static void Main(string[] args) {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int t = Convert.ToInt32(Console.ReadLine());

        for (int tItr = 0; tItr < t; tItr++) {
            string s = Console.ReadLine();

            string result = isBalanced(s);

            textWriter.WriteLine(result);
        }

        textWriter.Flush();
        textWriter.Close();
    }
}
