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
     * Complete the 'countResponseTimeRegressions' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts INTEGER_ARRAY responseTimes as parameter.
     */

    public static int countResponseTimeRegressions(List<int> responseTimes)
    {
        // start at 1
        // a[1] = 200, a[0] / 1 = 100, count+=1
        // a[2] = 150, a[0] + a[1] / 2 = 100 + 200 / 2 = 300 / 2 = 150, not greater
        // a[3] = 300, a[0] + a[1] + a[2] / 3
        // keep a running sum?
        
        int n = responseTimes.Count;
        if (n < 2) return 0;
        int count = 0;
        long ps = responseTimes[0]; // ps is previous sum
        for (int i = 1; i < n; i++) {
            double pa = (double)ps / i;
            if (responseTimes[i] > pa) count += 1;
            ps += responseTimes[i];
        }
        return count;        
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        int responseTimesCount = Convert.ToInt32(Console.ReadLine().Trim());

        List<int> responseTimes = new List<int>();

        for (int i = 0; i < responseTimesCount; i++)
        {
            int responseTimesItem = Convert.ToInt32(Console.ReadLine().Trim());
            responseTimes.Add(responseTimesItem);
        }

        int result = Result.countResponseTimeRegressions(responseTimes);

        Console.WriteLine(result);
    }
}
