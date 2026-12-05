public class Solution {
    public string ResultingString(string s) {
        var b = new StringBuilder();

        foreach (var character in s) {
            if (b.Length > 0) {
                int d = Math.Abs(b[b.Length - 1] - character);

                if (d == 1 || d == 25) {
                    b.Length -= 1;
                    continue;
                }
            }

            b.Append(character);
        }

        return b.ToString();
    }
}