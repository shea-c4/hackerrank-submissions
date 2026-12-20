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

    // Complete the flatlandSpaceStations function below.
    static int flatlandSpaceStations(int n, int[] c) {
        // binary search returns insertion index.
        // if > 0 it represents number of elements strictly less than target
        // if < 0 ~idx bitwise complement is where it would be inserted
        Array.Sort(c);
        int maxDist = int.MinValue;
        for (int i = 0; i < n; i++) {
            int idx = Array.BinarySearch(c, i);
            //Console.WriteLine($"i={i},idx={idx}");
            int dist;
            if (idx >= 0) {
                // city is at this space station
                dist = 0;
                //Console.WriteLine($"dist={dist}");
                if (dist > maxDist) {
                    maxDist = dist;
                }
            } else {
                int insertAt = ~idx;
                //Console.WriteLine($"insertAt={insertAt}");
                
                // check left and right if they exist
                int leftDist = int.MinValue;
                int rightDist = int.MinValue;
                if (insertAt > 0) { // we have a left neighbor
                    leftDist = Math.Abs(i - c[insertAt - 1]);
                    //Console.WriteLine($"leftDist={leftDist}");
                    // if (dist > maxDist) {
                    //     maxDist = dist;
                    // }
                }
                if (insertAt < c.Length) {
                    // we have a right neighbor
                    rightDist = Math.Abs(c[insertAt] - i);
                    //Console.WriteLine($"rightDist={rightDist}");
                    // if (dist > maxDist) {
                    //     maxDist = dist;
                    // }
                }
                if (leftDist == int.MinValue) {
                    if (maxDist < rightDist) {
                        maxDist = rightDist;
                    }
                } else if (rightDist == int.MinValue) {
                    if (maxDist < leftDist) {
                        maxDist = leftDist;
                    }
                } else {
                    if (maxDist < Math.Min(leftDist, rightDist)) {
                        maxDist = Math.Min(leftDist, rightDist);
                    }
                }
            }
            //Console.WriteLine($"maxDist={maxDist}");
        }
        return maxDist;
    }

    static void Main(string[] args) {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string[] nm = Console.ReadLine().Split(' ');

        int n = Convert.ToInt32(nm[0]);

        int m = Convert.ToInt32(nm[1]);

        int[] c = Array.ConvertAll(Console.ReadLine().Split(' '), cTemp => Convert.ToInt32(cTemp))
        ;
        int result = flatlandSpaceStations(n, c);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
