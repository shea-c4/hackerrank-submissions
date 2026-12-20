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
        // two pointers, circling around?
        // try starting from each position in s2
        // continue for length with wraparound if needed
        // if mismatch then resume search from last start + 1
        int n = s1.Length;
        int start = 0;
        int mcount = 0;
        bool matchStart = false;
        for (int i = 0; i < n; i++) { // starting points in s2
            // Console.WriteLine($"i={i},s1[0]={s1[0]},s2[i]={s2[i]}");
            if (s1[0] == s2[i]) {
                int s2idx = i + 1;
                mcount = 1;
                int j = 1;
                while (mcount < n && j < n) {
                    // Console.WriteLine($"s2idx={s2idx},mcount={}")
                    if (s2idx >= n) { // wrap around
                        s2idx = 0;
                    }
                    if (s2[s2idx] == s1[j]) {
                        mcount++;
                        j++;
                        s2idx++;
                    } else {
                        break;
                    }
                }
                if (mcount == n) {
                    return true;
                }
            }            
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
