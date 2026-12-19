public class Solution {
    public bool IsPrefixString(string s, string[] words) {
        int n = s.Length, i = 0;

        foreach (string word in words) {
            foreach (char character in word) {
                if (i < n && character == s[i]) i++;
                else return false;
            }

            if (i == n) return true;
        }

        return false;
    }
}