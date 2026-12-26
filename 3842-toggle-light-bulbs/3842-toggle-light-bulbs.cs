public class Solution {
    public IList<int> ToggleLightBulbs(IList<int> bulbs) {
        var status = new bool[101];
        var result = new List<int>();

        foreach (var b in bulbs) status[b] = !status[b];

        for (int i = 1; i <= 100; i++) {
            if (status[i]) result.Add(i);
        }

        return result;
    }
}