public class Solution {
    public char FindTheDifference(string s, string t) {
        var map = new int[26];

        foreach (var character in s) map[character - 'a']++;
        
        foreach (var character in t) {
            if (map[character - 'a']-- == 0) return character;
        }

        return 'd';
    }
}