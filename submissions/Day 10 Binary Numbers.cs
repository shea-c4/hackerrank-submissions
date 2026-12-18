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



    static void Main(string[] args) {
        int n = Convert.ToInt32(Console.ReadLine());
        
        StringBuilder curOnes = new StringBuilder();
        List<string> ones = new List<string>();
        int rem = 0;
        while (n > 0) {
            //Console.WriteLine($"n={n}, curOnes={curOnes}");
            n = Math.DivRem(n, 2, out rem);
            if (rem == 1) {
                curOnes.Append("1");
            } else {
                if (curOnes.Length > 0) {
                    ones.Add(curOnes.ToString());
                    curOnes.Clear();
                }
            }
        }
        
        if (rem == 1) {
            if (curOnes.Length > 0) {
                ones.Add(curOnes.ToString());
            }
        }
        
        int max = 0;
        foreach(string s in ones) {
            if (s.Length > max) {
                max = s.Length;
            }
        }
        
        Console.WriteLine(max);
    }
}
