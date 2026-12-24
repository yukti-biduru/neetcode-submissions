public class Solution {
    public List<List<int>> CombinationSum(int[] nums, int target) {
        List<List<int>> result = new List<List<int>>(); 
        List<int> curr = new List<int>(); 
        helper(nums, target, result, curr, 0); 
        return result;
    }

    public void helper(int[] nums, int target, List<List<int>> result, List<int> curr, int index)
    {
        if(target == 0)
        {
            result.Add(new List<int>(curr)); 
            return; 
        }
        if(target < 0)
        {
            return;
        }

        for(int i=index; i<nums.Length; i++)
        {
            curr.Add(nums[i]);
            helper(nums, target - nums[i], result, curr, i);
            curr.Remove(nums[i]);
        }
    }
}
