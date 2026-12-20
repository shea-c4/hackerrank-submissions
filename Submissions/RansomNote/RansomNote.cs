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

namespace RansomNote;

public class Result
{

    /*
     * Complete the 'checkMagazine' function below.
     *
     * The function accepts following parameters:
     *  1. STRING_ARRAY magazine
     *  2. STRING_ARRAY note
     */

    public static void checkMagazine(List<string> magazine, List<string> note)
    {        
        // dict freq must exceed note freq per word
        Dictionary<string, int> m = new();
        foreach (var word in magazine) {
            m[word] = m.GetValueOrDefault(word, 0) + 1;
        }
        
        // go through each note, subtracting from magazine, remove when m freq hits 0
        foreach (var word in note) {
            // Console.WriteLine($"note word={word}");
            if (m.TryGetValue(word, out int freq)) {
                // Console.WriteLine($"freq={freq}");
                freq--;
                if (freq == 0) {
                    m.Remove(word);
                } else {
                    m[word] = freq;
                }
            } else {
                Console.WriteLine("No");
                return;
            }
        }
        Console.WriteLine("Yes");        
    }

}

public class Solution
{
    public static void Main(string[] args)
    {
        string[] firstMultipleInput = Console.ReadLine().TrimEnd().Split(' ');

        int m = Convert.ToInt32(firstMultipleInput[0]);

        int n = Convert.ToInt32(firstMultipleInput[1]);

        List<string> magazine = Console.ReadLine().TrimEnd().Split(' ').ToList();

        List<string> note = Console.ReadLine().TrimEnd().Split(' ').ToList();

        Result.checkMagazine(magazine, note);
    }
}
