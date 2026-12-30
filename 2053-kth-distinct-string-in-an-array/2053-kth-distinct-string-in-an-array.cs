public class Solution {
    public string KthDistinct(string[] arr, int k) {
        int count = 0;
        var map = new Dictionary<string, int>();

        foreach (var s in arr) {
            if (!map.ContainsKey(s)) map[s] = 0;
            map[s]++;
        }

        foreach (var kvp in map) {
            if (kvp.Value == 1) count++;
            if (count == k) return kvp.Key;
        }

        return string.Empty;
    }
}