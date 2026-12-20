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
     * Complete the 'isAlphabeticPalindrome' function below.
     *
     * The function is expected to return a BOOLEAN.
     * The function accepts STRING code as parameter.
     */

    public static bool isAlphabeticPalindrome(string code)
    {
        if (code.Length == 0) return true;
        
        // strip non-letters then check with two pointers outward in
        // Console.WriteLine($"code={code}");
        StringBuilder sb = new();
        foreach (var c in code) {
            if (char.IsLetter(c)) sb.Append($"{char.ToLower(c)}");
        }
        string str = sb.ToString();
        if (str.Length == 0) return true;
        // Console.WriteLine($"str={str}");
        int n = str.Length;
        int left = 0;
        int right = n - 1;
        while (left < right) {
            if (str[left] != str[right]) return false;
            left++;
            right--;
        }
        return true;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        string code = Console.ReadLine();

        bool result = Result.isAlphabeticPalindrome(code);

        Console.WriteLine((result ? 1 : 0));
    }
}
