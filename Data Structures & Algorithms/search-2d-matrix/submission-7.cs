public class Solution {
    
    public  bool SearchMatrix(int[][] matrix, int target)
    {
        int m = matrix.Length, n = matrix[0].Length, mid, i, j;
        int left = 0, right = m * n - 1;
        if (target > matrix[m - 1][n - 1] || target < matrix[0][0]) return false;
        while (left <= right)
        {
            //m=3, n=4 
            mid = left + (right - left) / 2;
            // 3 - (0,3)
            // 6 - (1,2)
            i = mid / n;
            j = mid % n;

            if (matrix[i][j] == target) { return true; }
            else if (matrix[i][j] > target)
            {
                right = mid - 1;
            }
            else { left = mid + 1; }
        }
        return false;
    }
}
