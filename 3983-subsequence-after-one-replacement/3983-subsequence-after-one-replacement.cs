public class Solution {
    public bool CanMakeSubsequence(string s, string t) {
        int n = s.Length, start = 0, end = 0;

        if (n > t.Length) return false;

        foreach (var character in t) {
            if (end == n) return true;
            if (s[end] == character) end++;
            if (end < start + 1) end = start + 1;
            if (s[start] == character) start++;
        }
        
        return end == n;
    }
}