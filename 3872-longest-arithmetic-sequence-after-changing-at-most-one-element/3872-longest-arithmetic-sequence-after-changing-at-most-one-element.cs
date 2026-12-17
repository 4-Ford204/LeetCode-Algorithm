public class Solution {
    public int LongestArithmetic(int[] nums) {
        int n = nums.Length, result = 3;
        var d = new int[n];
        var L = Enumerable.Repeat(2, n).ToArray();
        var R = Enumerable.Repeat(2, n).ToArray();
        
        L[0] = 1; R[n - 1] = 1;

        for (int i = 1; i < n; i++) d[i] = nums[i] - nums[i - 1];
        
        for (int i = 2; i < n; i++) {
            if (d[i] == d[i - 1]) L[i] = L[i - 1] + 1;
        }

        for (int i = n - 3; i >= 0; i--) {
            if (d[i + 1] == d[i + 2]) R[i] = R[i + 1] + 1;
        }

        for (int i = 0; i < n; i++) {
            result = Math.Max(result, Math.Max(L[i], R[i]));

            if (i > 0) result = Math.Max(result, L[i - 1] + 1);
            if (i < n - 1) result = Math.Max(result, R[i + 1] + 1);
            if (i > 0 && i < n - 1) {
                int current = nums[i + 1] - nums[i - 1];

                if (current % 2 != 0) continue;
                
                int j = 3;
                current /= 2;

                if (i > 1 && current == d[i - 1]) j += L[i - 1] - 1;
                if (i < n - 2 && current == d[i + 2]) j += R[i + 1] - 1;
                    
                result = Math.Max(result, j);
            }
        }

        return result;
    }
}