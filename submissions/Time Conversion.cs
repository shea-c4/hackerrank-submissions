using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Solution {

    /*
     * Complete the timeConversion function below.
     */
    static string timeConversion(string s) {
        /*
         * Write your code here.
         */
        if (s[8] == 'A') {
            if (s.Substring(0,2) == "12") {
                return $"00:{s.Substring(3,5)}";
            } else {
                return s.Substring(0, 8);
            }
        } else {
            int hh24 = 0;
            int hh = int.Parse(s.Substring(0,2));
            if (hh < 12) {
                hh24 = 12 + hh;
            } else {
                hh24 = 12;
            }
            return $"{hh24}:{s.Substring(3,5)}";
        }
    }

    static void Main(string[] args) {
        TextWriter tw = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string s = Console.ReadLine();

        string result = timeConversion(s);

        tw.WriteLine(result);

        tw.Flush();
        tw.Close();
    }
}
