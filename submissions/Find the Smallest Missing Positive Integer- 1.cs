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
     * Complete the 'findSmallestMissingPositive' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts INTEGER_ARRAY orderNumbers as parameter.
     */

    public static int findSmallestMissingPositive(List<int> orderNumbers)
    {        
        int n = orderNumbers.Count;
        if (n == 0) return 1;
        int result = 1;
        int i = 0;
        while (i < n) {
            int x = orderNumbers[i];
            int targetIndex = x - 1;
            
            // orderNUmbers[i] != orderNumbers[targetIndex] checks for duplicate
            // x >= 1 avoids argument out of range exception (-1)
            // x <= n avoids argument out of range exception (n + 1) 
            if (x >= 1 && x <= n && orderNumbers[i] != orderNumbers[targetIndex]) {
                Swap(orderNumbers, i, x - 1); // swap x into its target position
            } else {
                i++;
            }
        }
        for (i = 0; i < n; i++) {
            int expected = i + 1;
            if (orderNumbers[i] != expected) {
                return expected;
            }
        }
        return n + 1;
    }
    private static void Swap(List<int> l, int a, int b) {
        int temp = l[a];
        l[a] = l[b];
        l[b] = temp;
    }
}

class Solution
{
    public static void Main(string[] args)
    {
        int orderNumbersCount = Convert.ToInt32(Console.ReadLine().Trim());

        List<int> orderNumbers = new List<int>();

        for (int i = 0; i < orderNumbersCount; i++)
        {
            int orderNumbersItem = Convert.ToInt32(Console.ReadLine().Trim());
            orderNumbers.Add(orderNumbersItem);
        }

        int result = Result.findSmallestMissingPositive(orderNumbers);

        Console.WriteLine(result);
    }
}
