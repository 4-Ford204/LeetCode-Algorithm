/* The isBadVersion API is defined in the parent class VersionControl.
    bool IsBadVersion(int version); */

public class Solution : VersionControl {
    public int FirstBadVersion(int n) {
        int start = 1, end = n;

        while (start <= end) {
            var mid = start + (end - start) / 2;

            if (IsBadVersion(mid)) end = mid - 1;
            else start = mid + 1;
        }

        return start;
    }
}