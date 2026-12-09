public class Solution {
    public int UniquePathsWithObstacles(int[][] obstacleGrid) {
        int m = obstacleGrid.Length, n = obstacleGrid[0].Length; 
        int[,] memo = new int[m,n];
        return helper (0, 0, m, n, obstacleGrid, memo);
    }

    public int helper (int a, int b, int m, int n, int[][] grid, int[,] memo)
    {
        if(a==m ||b==n||grid[a][b]==1)
        {
            return 0;
        }
        if (a==m-1&&b==n-1)
        {
            return 1;
        }
        if(memo[a,b]!=0)
        {
            return memo[a,b];
        }
        memo[a,b] = helper(a+1, b, m, n, grid, memo)+helper(a,b+1,m,n,grid, memo);
        return memo[a,b];
    }
}
