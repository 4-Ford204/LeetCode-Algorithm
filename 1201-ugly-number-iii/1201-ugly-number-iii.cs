public class Solution {
    public int NthUglyNumber(int n, int a, int b, int c) {
        int start = 1, end = int.MaxValue;
        var ab = ComputeLCM(a, b);
        var bc = ComputeLCM(b, c);
        var ca = ComputeLCM(c, a);
        var abc = ComputeLCM((int)ab, c);

        while (start <= end) {
            var mid = start + (end - start) / 2;
            var count = (
                mid / a - mid / ab +
                mid / b - mid / bc +
                mid / c - mid / ca +
                mid / abc
            );

            if (count >= n) end = mid - 1;
            else start = mid + 1;
        }

        return start;
    }

    public long ComputeGCD(int a, int b) {
        while (b != 0) (a, b) = (b, a % b);
        return a;
    }

    public long ComputeLCM(int a, int b) {
        return (long)a * b / ComputeGCD(a, b);
    }
}