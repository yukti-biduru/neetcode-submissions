public class Solution {
    public void NextPermutation(int[] nums) {
        int n = nums.Length; 
        int i = n-2; 
        while (i>=0 && nums[i]>=nums[i+1])
        {
            i--;
        }
        if(i>=0)
        {
            int j = n-1; 
            while(nums[j]<=nums[i])
            {
                j--;
            }
            Swap(nums, i, j);
        }
        int l = i+1, r = n-1; 
        while (l<r)
        {
            Swap(nums,l++, r--);
        }

    }

    private void Swap(int[] nums, int i, int j)
    {
        int temp = nums[i]; 
        nums[i] = nums[j]; 
        nums[j] = temp;
    }
}