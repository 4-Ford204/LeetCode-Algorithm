public class Solution {
    public int MinDeletion(string s, int k) {
        int n = s.Length, sum = 0;
        var map = new int[26];

        for (int i = 0; i < n; i++) map[s[i] - 'a']++;
        
        Array.Sort(map, (a, b) => b.CompareTo(a));

        for (int i = 0; i < k; i++) sum += map[i];

        return n - sum;
    }
}