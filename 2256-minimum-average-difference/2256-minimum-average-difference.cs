public class Solution {
    public int MinimumAverageDifference(int[] nums) {
        int n = nums.Length, min = int.MaxValue, result = 0;
        long sum = 0, prefix = 0;

        foreach (var num in nums) sum += num;

        for (int i = 0; i < n; i++) {
            prefix += nums[i];
            var L = prefix / (i + 1);
            var R = (n - i - 1) == 0 ? 0 : (sum - prefix) / (n - i - 1);
            var current = Math.Abs(L - R);
            
            if (current < min) {
                min = (int)current;
                result = i;
            }
        }

        return result;
    }
}