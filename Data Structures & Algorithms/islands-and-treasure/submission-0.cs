public class Solution {
    public void islandsAndTreasure(int[][] grid) {
        Queue<(int y, int x)> coords = [];

        for (int y = 0; y < grid.Length; y++) {
            for (int x = 0; x < grid[y].Length; x++) {
                if (grid[y][x] == 0) {
                    coords.Enqueue((y, x));
                    grid[y][x] = int.MaxValue;
                }
            }
        }

        int distance = 0;
        while (coords.Count != 0) {
            Queue<(int y, int x)> next = [];

            while (coords.Count != 0) {
                (int y, int x) = coords.Dequeue();

                if (y < 0 || y >= grid.Length || x < 0 || x >= grid[y].Length ||
                    grid[y][x] != int.MaxValue) {
                    continue;
                }

                grid[y][x] = distance;

                next.Enqueue((y + 1, x));
                next.Enqueue((y - 1, x));
                next.Enqueue((y, x + 1));
                next.Enqueue((y, x - 1));
            }

            coords = next;
            distance++;
        }
    }
}
