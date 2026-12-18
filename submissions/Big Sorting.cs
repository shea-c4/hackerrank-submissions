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
    class CustomComparer : IComparer<string>
    {
        public int Compare(string x, string y)
        {
            if (x.Length != y.Length) return x.Length - y.Length;

            // Now the length is the same.
            // Compare the number from the first digit.
            for (int i = 0; i < x.Length; i++)
            {
                char left = x[i];
                char right = y[i];
                if (left != right)
                    return left - right;
            }

            // Default: "0" means both numbers are the same.
            return 0;
        }
    }
    
    static string[] bigSorting(string[] unsorted) {
        Array.Sort(unsorted, new CustomComparer());
        
        return unsorted;
    }

    static void Main(string[] args) {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int n = Convert.ToInt32(Console.ReadLine());

        string[] unsorted = new string [n];

        for (int i = 0; i < n; i++) {
            string unsortedItem = Console.ReadLine();
            unsorted[i] = unsortedItem;
        }

        string[] result = bigSorting(unsorted);

        textWriter.WriteLine(string.Join("\n", result));

        textWriter.Flush();
        textWriter.Close();
    }
}
