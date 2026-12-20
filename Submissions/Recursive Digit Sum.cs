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
using System.Numerics;

class Solution {

    // Complete the superDigit function below.
    static int superDigit(string n, int k) {
        BigInteger sum = 0;
        for (int i=0; i < n.Length; i++) {
            sum += (k * int.Parse(n[i].ToString()));
        }
        
        Console.WriteLine($"sum={sum}");
        
        return superDigitSum(sum.ToString());
    }
    
    static int superDigitSum(string p) {
        if (p.Length == 1) {
            return int.Parse(p);
        } else {
            BigInteger sum = 0;
            foreach (var digit in p) {
                sum += int.Parse(digit.ToString());
            }
            
            return superDigitSum(sum.ToString());
        }
    }

    static void Main(string[] args) {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string[] nk = Console.ReadLine().Split(' ');

        string n = nk[0];

        int k = Convert.ToInt32(nk[1]);

        int result = superDigit(n, k);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
