public class Solution {
    public int[] TwoSum(int[] nums, int target)
        {
            int[][] kps = new int[nums.Length][];
            int[] res = new int[2];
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
                    res[0] = kps[left][1];
                    res[1] = kps[right][1];
                    Array.Sort(res);
                    return res;
                }
                else
                {
                    left++;
                }
            }
            return new int[2];
        }
}
