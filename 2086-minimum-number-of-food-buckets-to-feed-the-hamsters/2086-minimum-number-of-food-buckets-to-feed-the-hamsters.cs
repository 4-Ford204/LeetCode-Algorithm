public class Solution {
    public int MinimumBuckets(string hamsters) {
        int n = hamsters.Length, result = 0;

        for (int i = 0; i < n; i++) {
            if (hamsters[i] != 'H') continue;

            if (i + 1 < n && hamsters[i + 1] == '.') { result++; i += 2; } 
            else if (i - 1 >= 0 && hamsters[i - 1] == '.') result++;
            else return -1;
        }

        return result;
    }
}