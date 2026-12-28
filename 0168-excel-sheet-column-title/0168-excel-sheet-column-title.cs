public class Solution {
    public string ConvertToTitle(int columnNumber) {
        var result = "";

        while (columnNumber > 0) {
            columnNumber--;
            result = (char)(columnNumber % 26 + 'A') + result;
            columnNumber /= 26;
        }

        return result;
    }
}