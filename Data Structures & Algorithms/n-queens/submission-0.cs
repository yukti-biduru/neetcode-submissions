public class Solution {
    public List<List<string>> SolveNQueens(int n)
        {
            var result = new List<List<string>>();
            char[,] board = new char[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    board[i, j] = '.';
                }
            }
            helper(n, board, result, 0);
            return result;

        }

        public void helper(int n, char[,] board, List<List<string>> result, int row)
        {
            if (row == n)
            {
                result.Add(ConstructResult(board, n));
            }

            for (int i = 0; i < n; i++)
            {
                if (isValid(board, row, i, n))
                {
                    board[row, i] = 'Q';
                    helper(n, board, result, row + 1);
                    board[row, i] = '.';
                }
            }
        }

        public bool isValid(char[,] board, int row, int col, int n)
        {
            // top 
            for (int i = row - 1; i >= 0; i--)
            {
                if (board[i, col] == 'Q')
                {
                    return false;
                }
            }

            // top - left 
            for (int i = row - 1, j = col - 1; i >= 0 && j >= 0; i--, j--)
            {
                if (board[i, j] == 'Q')
                    return false;
            }

            // top - right
            for (int i = row - 1, j = col + 1; i >= 0 && j < n; i--, j++)
            {
                if (board[i, j] == 'Q')
                    return false;
            }
            return true;
        }
        public List<string> ConstructResult(char[,] board, int n)
        {
            List<string> res = new List<string>();
            string temp;
            for (int i = 0; i < n; i++)
            {
                temp = "";
                for (int j = 0; j < n; j++)
                {
                    temp += board[i, j];
                }
                res.Add(temp);
            }
            return res;
        }
}
