public class Solution {
    public int SecondHighest(string s) {
        int first = -1, second = -1;

        foreach (var character in s) {
            if (char.IsDigit(character)) {
                int num = character - '0';

                if (num > first) (first, second) = (num, first);
                else if (num < first && num > second) second = num;
            }
        }

        return second;
    }
}