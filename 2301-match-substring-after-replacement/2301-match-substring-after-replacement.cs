public class Solution {
    public bool MatchReplacement(string s, string sub, char[][] mappings) {
        var map = new bool[128, 128];

        foreach (char[] p in mappings) map[p[0], p[1]] = true;

        for (int i = 0; i <= s.Length - sub.Length; i++) {
            var matched = true;

            for (int j = 0; j < sub.Length; j++) {
                if (s[i + j] != sub[j] && !map[sub[j], s[i + j]]) {
                    matched = false;
                    break;
                }
            }

            if (matched) return true;
        }

        return false;
    }
}