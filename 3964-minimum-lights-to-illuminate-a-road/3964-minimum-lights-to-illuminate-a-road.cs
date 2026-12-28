public class Solution {
    public int MinLights(int[] lights) {
        int n = lights.Length, current = 0, result = 0;
        var map = new int[n + 1];

        for (int i = 0; i < n; i++) {
            int v = lights[i];

            if (v == 0) continue;

            map[Math.Max(0, i - v)]++;
            map[Math.Min(n - 1, i + v) + 1]--;
        }

        for (int i = 0; i < n; i++) {
            current += map[i];

            if (current > 0) continue;

            result++;
            current++;
            int j = Math.Min(n - 1, i + 1);
            map[Math.Max(0, j - 1)]++;
            map[Math.Min(n - 1, j + 1) + 1]--;
        }

        return result;
    }
}