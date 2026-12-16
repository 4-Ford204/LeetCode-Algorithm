public class Solution {
    public int LongestSubarray(int[] nums) {
        int n = nums.Length, result = 1;
        var L = Enumerable.Repeat(1, n).ToArray();
        var R = Enumerable.Repeat(1, n).ToArray();

        for (int i = 1; i < n; i++) {
            if (nums[i] >= nums[i - 1]) L[i] = L[i - 1] + 1;
            result = Math.Max(result, L[i]);
        }

        for (int i = n - 2; i >= 0; i--) {
            if (nums[i] <= nums[i + 1]) R[i] = R[i + 1] + 1;
        }
        
        result = Math.Min(result + 1, n);

        for (int i = 1; i < n - 1; i++) {
            if (nums[i - 1] <= nums[i + 1])
                result = Math.Max(result, L[i - 1] + R[i + 1] + 1);
        }

        return result;
    }
}