public class Solution {
    public long MaxProduct(int[] nums) {
        int first = int.MinValue, second = int.MinValue;

        foreach (var num in nums) {
            var current = Math.Abs(num);          
            if (current > first) (first, second) = (current, first);
            else if (current > second) second = current;
        }

        return 100_000L * first * second;
    }
}