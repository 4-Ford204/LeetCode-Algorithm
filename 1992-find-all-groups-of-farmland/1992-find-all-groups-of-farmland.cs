public class Solution {
    public int[][] FindFarmland(int[][] land) {
        int m = land.Length, n = land[0].Length;
        var result = new List<int[]>();

        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (land[i][j] == 0) continue;

                int a = i, b = j;

                while (a < m && land[a][j] == 1) a++;
                while (b < n && land[i][b] == 1) b++;

                for (int x = i; x < a; x++) {
                    for (int y = j; y < b; y++) land[x][y] = 0;
                }

                result.Add(new int[] { i, j, --a, --b });
            }
        }

        return result.ToArray();
    }
}