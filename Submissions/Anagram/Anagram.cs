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

namespace Anagram;

public class Result
{

    /*
     * Complete the 'anagram' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts STRING s as parameter.
     */

    public static int anagram(string s)
    {
        // anagram if frequency arrays for both halves are the same
        // approach: sum of changes needed to make s1's frequency array
        // equal to s2 (BUT NOT THE OTHER WAY AROUND)
        
        // edge case
        if (s.Length%2 != 0) return -1;
        
        // split into char arrays for each half
        int n = s.Length / 2;
        string s1 = s.Substring(0, n);
        string s2 = s.Substring(n);
        
        // frequency arrays for each half
        char[] f1 = new char[26], f2 = new char[26];
        // populate frequency arrays
        for (int i = 0; i < n; i++) {
            f1[s1[i] - 'a']++;
            f2[s2[i] - 'a']++;
        }
        // sum positive f1 - f2 diffs
        int sum = 0;
        for (int i = 0; i < 26; i++) { // 26 letters of the alphabet
            int diff = f1[i] - f2[i];
            if (diff > 0) sum += diff;
        }
        
        return sum;
    }

}

public class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int q = Convert.ToInt32(Console.ReadLine().Trim());

        for (int qItr = 0; qItr < q; qItr++)
        {
            string s = Console.ReadLine();

            int result = Result.anagram(s);

            textWriter.WriteLine(result);
        }

        textWriter.Flush();
        textWriter.Close();
    }
}
