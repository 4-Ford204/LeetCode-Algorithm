public class Solution {
    public int[] ArrayChange(int[] nums, int[][] operations) {
        int n = nums.Length, m = operations.Length;
        var map = new Dictionary<int, int>();

        for (int i = 0; i < n; i++) map[nums[i]] = i;

        foreach (var operation in operations) {
            map[operation[1]] = map[operation[0]];
            map.Remove(operation[0]);
        }

        foreach (var (num, index) in map) nums[index] = num;

        return nums;
    }
}