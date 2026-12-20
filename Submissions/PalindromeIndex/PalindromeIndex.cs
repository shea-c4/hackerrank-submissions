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

namespace PalindromeIndex;

public class Result
{

    /*
     * Complete the 'palindromeIndex' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts STRING s as parameter.
     */

    public static int palindromeIndex(string s)
    {
        // two pointers, israngepalindrome check
        int n = s.Length;
        
        // edge case already a palindrome
        if (IsRangePalindrome(s, 0, n - 1)) return -1;
        // edge case nothing droppable
        if (n < 3) return -1;
        
        int left = 0;
        int right = n - 1;
        while (left < right) {
            if (s[left] != s[right]) {
                // try dropping left or right
                if (IsRangePalindrome(s, left + 1, right)) {
                    return left;
                }
                if (IsRangePalindrome(s, left, right - 1)) {
                    return right;
                }
            }
            left++;
            right--;
        }
        return -1;
    }
    
    private static bool IsRangePalindrome(string s, int left, int right) {
        while (left < right && left >=0 && right < s.Length) {
            if (s[left] != s[right]) return false;
            left++;
            right--;
        }
        return true;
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

            int result = Result.palindromeIndex(s);

            textWriter.WriteLine(result);
        }

        textWriter.Flush();
        textWriter.Close();
    }
}
