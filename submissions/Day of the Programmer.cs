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
     * Complete the 'dayOfProgrammer' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts INTEGER year as parameter.
     */

    public static string dayOfProgrammer(int year)
    {
        // 256th day of year
        // leap year: div by 400 OR div by 4 and NOT 100 (2000 yes, 1800 no)
        // year 1700 to 2700
        // russia switched to gregorian in 1918
        // in 1918 feb 14 was the 32nd day of the year
        // feb has 29 days during a leap year.
        // find 256th day of the year
        
        int[] monthDays = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};
        int[] monthDaysLeap = {31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};
        
        bool isJulian = year < 1918 ? true : false;
        
        // is it a leap year?
        bool isLeap = false;
        if (isJulian) {
            if (year%4 == 0) isLeap = true;
        } else {
            if (year%400 == 0) isLeap = true;
            else if (year%4 == 0 && year%100 != 0) isLeap = true;
        }        
        
        bool isCalTransYear = year == 1918 ? true : false;
        // Console.WriteLine($"isLeap={isLeap},isJulian={isJulian},isCalTransYear={isCalTransYear}");
        
        // figure out which month day 256 is in
        int sum = 0;
        int index = 0;
        int lastMonthDays = 0;
        while (sum < 256) {
            lastMonthDays = isLeap ? monthDaysLeap[index] : monthDays[index];
            sum += lastMonthDays;
            if (index == 1 && isCalTransYear) sum -= 13;            
            index++;
        }
        // Console.WriteLine($"sum={sum},index={index},lastMonthDays={lastMonthDays}");
        sum -= lastMonthDays;
        index -= 1;
        int dayOfMonth = 256 - sum;
        string result = $"{dayOfMonth:D2}.{index+1:D2}.{year}";
        // Console.WriteLine($"dd.mm.yyyy={result}");
        return result;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int year = Convert.ToInt32(Console.ReadLine().Trim());

        string result = Result.dayOfProgrammer(year);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
