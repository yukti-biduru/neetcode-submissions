public class Solution {
    public int MaxChunksToSorted(int[] arr) {
        int max = -1, count=0;
        for (int i=0; i<arr.Length;  i++)
        {
            max = Math.Max(max, arr[i]);
            if(max==i)
            {
                count++;
            }
        }
        return count;
    }
}

