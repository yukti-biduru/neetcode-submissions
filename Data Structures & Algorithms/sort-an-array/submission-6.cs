public class Solution {
    public int[] SortArray(int[] nums) {
        // counting sort 
        int min = int.MaxValue, max = int.MinValue; 
        foreach(int num in nums)
        {
            if(num > max) max = num;
            if(num < min) min = num;
        }

        int[] res = new int[nums.Length];
        int[] freq = new int[max-min+1];
        for(int i=0; i<nums.Length; i++)
        {
            freq[nums[i]-min]++;
        }
        int prefixsum = 0;
        for(int i=0; i<max-min+1; i++)
        {
            freq[i] += prefixsum;
            prefixsum = freq[i];
        }
        int index = 0;
        for(int i=0; i<nums.Length; i++)
        {
            res[freq[nums[i]-min]-1] = nums[i];
            freq[nums[i]-min]--;
        }
        return res;
    }
}