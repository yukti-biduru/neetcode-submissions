public class Solution {
    public int NumIdenticalPairs(int[] nums) {
        Dictionary<int, int> kps = new Dictionary<int, int>();
        foreach (int num in nums)
        {
            if (kps.ContainsKey(num))
            {
                kps[num]++;
            }
            else
                kps[num] = 1;
        }
        int sum = 0;
        foreach (var kp in kps)
        {
            if (kp.Value > 1)
            {
                sum += kp.Value*(kp.Value-1)/2;
            }
        }
        return sum; 

    }
}