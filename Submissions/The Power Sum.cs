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

    // Complete the powerSum function below.
    static int powerSum(int X, int N) {
        return findPowerSum(X, N, 1);
    }
    
    static int findPowerSum(int total, int power, int num) {
        int value = (int)(total - Math.Pow(num, power));
        
        if (value < 0) {
            return 0;
        } else if (value == 0) {
            // valid combination found
            return 1;
        } else {
            return findPowerSum(value, power, num + 1) + 
                findPowerSum(total, power, num + 1);
        }
    }

    static void Main(string[] args) {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int X = Convert.ToInt32(Console.ReadLine());

        int N = Convert.ToInt32(Console.ReadLine());

        int result = powerSum(X, N);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}

