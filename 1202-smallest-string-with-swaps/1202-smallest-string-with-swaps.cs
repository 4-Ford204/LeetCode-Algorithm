public class Solution {
    public string SmallestStringWithSwaps(string s, IList<IList<int>> pairs) {
        var map = new Dictionary<int, List<int>>();
        var arr = new bool[s.Length];
        var result = s.ToArray();

        foreach (var p in pairs) {
            if (!map.ContainsKey(p[0])) map[p[0]] = new List<int>();
            if (!map.ContainsKey(p[1])) map[p[1]] = new List<int>();
            map[p[0]].Add(p[1]);
            map[p[1]].Add(p[0]);
        }

        foreach (var index in map.Keys) {
            if (arr[index]) continue;

            var seen = new bool[s.Length];
            var queue = new Queue<int>();
            seen[index] = true;
            queue.Enqueue(index);

            while (queue.Count > 0) {
                int i = queue.Dequeue();

                for (int j = 0; j < map[i].Count; j++) {
                    if (!seen[map[i][j]]) {
                        seen[map[i][j]] = true; queue.Enqueue(map[i][j]);
                    }
                }
            }

            var indices = new List<int>();
            var characters = new List<char>();

            for (int i = 0; i < s.Length; i++) {
                if (seen[i]) {
                    arr[i] = true; indices.Add(i); characters.Add(s[i]);
                }
            }

            characters.Sort();

            for (int i = 0; i < indices.Count; i++)
                result[indices[i]] = characters[i];
        }

        return new string(result);
    }
}