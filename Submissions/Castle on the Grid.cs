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
        // BFS using dist[r, c] to indicate distance from prior 
        // and that r, c has been visited
        // also need a Queue of coordinates (iterative BFS)
        int n = grid.Count;
        var dist = new int[n, n];
        var q = new Queue<(int r, int c)>();
        int r = startX, c = startY;
        // L, R, U, D
        var offsets = new List<(int dr, int dc)>{(-1, 0), (1, 0),(0, -1),(0, 1)};
        // int[] dr = {-1, 1, 0, 0};
        // int[] dc = {0, 0, -1, 1};
        
        q.Enqueue((r, c));
        while (q.Count > 0) {
            (r, c) = q.Dequeue();
            // Console.WriteLine($"dq r={r},c={c},dist[r,c]={dist[r,c]}");
            
            foreach (var o in offsets) {
            //for (int dir = 0; dir < 4; dir++) {
                // (int nr, int nc) = (r + dr[dir], c + dc[dir]);
                // (int nr, int nc) = (r + offsets[dir].dr, c + offsets[dir].dc);
                
                // from the same starting point we go as far as we can in a single direction
                (int nr, int nc) = (r + o.dr, c + o.dc);
                
                // keep going in the current direction until we hit edge or X
                while (nr >= 0 && nr < n && nc >= 0 && nc < n && grid[nr][nc] != 'X') {
                    // Console.WriteLine($"nr={nr},nc={nc},dist[nr,nc]={dist[nr,nc]},grid[nr][nc]={grid[nr][nc]}");
                    if (dist[nr, nc] == 0) {
                        // we use dist[r, c] + 1 so that every coordinate checked while
                        // moving in a single direction has the same distance
                        dist[nr, nc] = dist[r, c] + 1;
                        if (nr == goalX && nc == goalY) {
                            return dist[nr, nc];
                        }
                        // Console.WriteLine($"enq:nr={nr},nc={nc},dist[nr,nc]={dist[nr,nc]}");
                        q.Enqueue((nr, nc));                        
                    }
                    // here we increment nr/nc to keep going in this direction
                    // (nr, nc) = (nr + dr[dir], nc + dc[dir]);
                    // (nr, nc) = (nr + offsets[dir].dr, nc + offsets[dir].dc);
                    (nr, nc) = (nr + o.dr, nc + o.dc);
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
