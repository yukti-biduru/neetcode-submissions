public class Solution {
    public List<List<int>> Subsets(int[] nums) {
        List<List<int>> result = new List<List<int>>(); 
        List<int> curr = new List<int>(); 
        helper(nums, result, curr, 0, 0); 
        return result;
    }

    public void helper(int[] nums, List<List<int>> result, List<int> curr, int sub_len, int index)
    {
        if(curr.Count() == sub_len)
        {
            result.Add(new List<int>(curr));
        }
        for(int i=index; i<nums.Length; i++)
        {
            curr.Add(nums[i]); 
            helper(nums, result, curr, sub_len+1, i+1); 
            curr.Remove(nums[i]);
        }
    }
}
