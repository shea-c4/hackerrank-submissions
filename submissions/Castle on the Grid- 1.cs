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
     * Complete the 'minimumMoves' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts following parameters:
     *  1. STRING_ARRAY grid
     *  2. INTEGER startX
     *  3. INTEGER startY
     *  4. INTEGER goalX
     *  5. INTEGER goalY
     */

    public static int minimumMoves(List<string> grid, int startX, int startY, int goalX, int goalY)
    {
        // BFS (uses Queue of coordinates)
        // tracks step a cell was explored on in 2D array steps[r, c]
        // keep moving in a given direction as far as we can in each step
        if (startX == goalX && startY == goalY) return 0;
        
        int n = grid.Count;
        var steps = new int[n, n];
        // up, down, left, right
        var cardinalDirections = new List<(int dr, int dc)>{ (-1, 0), (1, 0), (0, -1), (0, 1)};
        // BFS
        Queue<(int r, int c)> q = new();
        q.Enqueue((startX, startY));
        while (q.Count > 0) {
            (int r, int c) = q.Dequeue();
            
            // test each cardinal direction
            foreach (var dirOffset in cardinalDirections) {
                (int nr, int nc) = (r + dirOffset.dr, c + dirOffset.dc); 
                
                // go as far as we can in the current direction
                while (nr >= 0 && nr < n && nc >= 0 && nc < n && grid[nr][nc] != 'X') {
                    if (steps[nr, nc] == 0) {
                        steps[nr, nc] = steps[r,c] + 1;
                        if (nr == goalX && nc == goalY) return steps[nr, nc];
                        q.Enqueue((nr, nc));
                    }
                    
                    // keep going in current cardinal direction
                    (nr, nc) = (nr + dirOffset.dr, nc + dirOffset.dc);
                }
            }
        }
        
        return -1;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int n = Convert.ToInt32(Console.ReadLine().Trim());

        List<string> grid = new List<string>();

        for (int i = 0; i < n; i++)
        {
            string gridItem = Console.ReadLine();
            grid.Add(gridItem);
        }

        string[] firstMultipleInput = Console.ReadLine().TrimEnd().Split(' ');

        int startX = Convert.ToInt32(firstMultipleInput[0]);

        int startY = Convert.ToInt32(firstMultipleInput[1]);

        int goalX = Convert.ToInt32(firstMultipleInput[2]);

        int goalY = Convert.ToInt32(firstMultipleInput[3]);

        int result = Result.minimumMoves(grid, startX, startY, goalX, goalY);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
