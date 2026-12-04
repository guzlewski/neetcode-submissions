public class Solution {
    private int CalculateArea(int[][] grid, int y, int x) {
        if (y < 0 || y >= grid.Length || x < 0 || x >= grid[y].Length || grid[y][x] == 0) {
            return 0;
        }

        grid[y][x] = 0;

        return 1 + CalculateArea(grid, y - 1, x) + CalculateArea(grid, y + 1, x) +
               CalculateArea(grid, y, x - 1) + CalculateArea(grid, y, x + 1);
    }

    public int MaxAreaOfIsland(int[][] grid) {
        int max = 0;

        for (int y = 0; y < grid.Length; y++) {
            for (int x = 0; x < grid[y].Length; x++) {
                if (grid[y][x] == 1) {
                    max = Math.Max(max, CalculateArea(grid, y, x));
                }
            }
        }

        return max;
    }
}
