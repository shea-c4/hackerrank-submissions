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
     * Complete the 'caesarCipher' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts following parameters:
     *  1. STRING s
     *  2. INTEGER k
     */

    public static string caesarCipher(string s, int k)
    {
        // a is ascii 65, z is 90
        // enc = a + k
        // eg +3, z is 93. 
        // 90 - 65 = 25, 93 - 65 = 28
        // 28 mod 25 is 3, letter 3 is c
        // ((letter + k) - 65) % 25 = enc symbol + 65 to get back to ascii
        StringBuilder sb = new();
        foreach (char c in s) {
            Console.WriteLine($"c={c}");
            if (Char.IsAsciiLetter(c)) {
                int cplusk = ((int)c) + k;                
                int first;
                int last;
                if (char.IsUpper(c)){
                    first = (int)'A';
                    last = (int)'Z';
                } else {
                    first = (int)'a';
                    last = (int)'z';
                }
                // Console.WriteLine($"(int)c={(int)c},cplusk={cplusk},first={first}={(char)first},last={last}={(char)last}");
                int encsym;
                // if (cplusk >= first && cplusk <= last) {
                //     encsym = (char)cplusk;                    
                // } else {
                    encsym = (cplusk - first) % 26 + first;
                // }
                char enc = (char)(encsym);
                sb.Append(enc);                
            } else {
                sb.Append(c);
            }
        }
        
        return sb.ToString();
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int n = Convert.ToInt32(Console.ReadLine().Trim());

        string s = Console.ReadLine();

        int k = Convert.ToInt32(Console.ReadLine().Trim());

        string result = Result.caesarCipher(s, k);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
