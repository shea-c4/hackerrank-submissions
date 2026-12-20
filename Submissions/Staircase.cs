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

    // Complete the staircase function below.
    static void staircase(int n) {
        StringBuilder lb = new StringBuilder();
        StringBuilder sb = new StringBuilder();
        for (int li = 1; li <= n; li++) {
            lb.Clear();
            lb.Append(' ', n - li).Append('#', li);
            sb.AppendLine(lb.ToString());
        }
        Console.Write(sb.ToString());
    }

    static void Main(string[] args) {
        int n = Convert.ToInt32(Console.ReadLine());

        staircase(n);
    }
}
