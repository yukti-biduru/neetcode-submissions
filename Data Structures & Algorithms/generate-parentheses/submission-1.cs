public class Solution {  
        public List<string> GenerateParenthesis(int n)
        {
            List<string> result = new List<string>();
            helper(0,0,n,result, new string(""));
            return result;
        }

        public void helper(int open, int closed, int n, List<string> result, string curr)
        {
            if(curr.Length == 2*n)
            {
                result.Add(curr);
                return;
            }

            if(open < n)
            {
                helper(open+1, closed, n, result, curr + "(");  
            }
            if(closed <open)
            {
                helper(open, closed+1, n, result, curr + ")");
            }
        }
}
