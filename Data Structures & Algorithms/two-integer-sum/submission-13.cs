public class Solution {
    public int[] TwoSum(int[] nums, int target)
        {
            int[][] kps = new int[nums.Length][];
            for (int i = 0; i < nums.Length; i++)
            {
                kps[i] = new int[2];
                kps[i][0] = nums[i];
                kps[i][1] = i;
            }

            Array.Sort(kps, (a, b) => a[0].CompareTo(b[0]));

            int left = 0, right = nums.Length - 1;

            while (left < right)
            {
                if (kps[left][0] + kps[right][0] > target)
                {
                    right--;
                }
                else if (kps[left][0] + kps[right][0] == target)
                {
                    if(kps[left][1]>kps[right][1])
                    return new int[] {kps[right][1], kps[left][1]};
                    else 
                    return new int[] {kps[left][1], kps[right][1]};
                }
                else
                {
                    left++;
                }
            }
            return new int[2];
        }
}
