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



class Result
{

    /*
     * Complete the 'isNonTrivialRotation' function below.
     *
     * The function is expected to return a BOOLEAN.
     * The function accepts following parameters:
     *  1. STRING s1
     *  2. STRING s2
     */

    public static bool isNonTrivialRotation(string s1, string s2)
    {
        if (s1.Equals(s2, StringComparison.InvariantCultureIgnoreCase)) return false;
        // 2 pointers, bounds
        // try to find starting point of s1 in s2
        int n = s2.Length;
        int s1idx = 0;
        for (int s2start = 0; s2start < n; s2start++) {
            if (s2[s2start] != s1[s1idx]) continue;
            // we matched the first letter, match the rest with wrap
            int count = 1;
            int s2idx = s2start + 1;
            s1idx++;
            while (count < n && s1idx < n) {
                if (s2idx == n) { // wrap
                    s2idx = 0;
                }
                if (s2[s2idx] == s1[s1idx]) {
                    count++; s2idx++; s1idx++;
                } else {
                    break;
                }
            }
            if (count == n) return true;
            s1idx = 0;
        }
        
        return false;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        string s1 = Console.ReadLine();

        string s2 = Console.ReadLine();

        bool result = Result.isNonTrivialRotation(s1, s2);

        Console.WriteLine((result ? 1 : 0));
    }
}
