public class Solution {
    public int OrangesRotting(int[][] grid) {
        int fresh = 0;
        Queue<(int y, int x)> queue = [];
        for (int y = 0; y < grid.Length; y++) {
            for (int x = 0; x < grid[y].Length; x++) {
                int cell = grid[y][x];

                if (cell == 1) {
                    fresh++;
                } else if (cell == 2) {
                    queue.Enqueue((y, x));
                    grid[y][x] = 1;
                    fresh++;
                }
            }
        }

        if (fresh == 0) {
            return 0;
        }

        int time = -2;
        while (queue.Count != 0) {
            Queue<(int y, int x)> tmp = [];
            while (queue.Count != 0) {
                (int y, int x) = queue.Dequeue();

                if (y < 0 || y >= grid.Length || x < 0 || x >= grid[y].Length || grid[y][x] != 1) {
                    continue;
                }

                fresh--;
                grid[y][x] = 2;

                tmp.Enqueue((y - 1, x));
                tmp.Enqueue((y + 1, x));
                tmp.Enqueue((y, x - 1));
                tmp.Enqueue((y, x + 1));
            }

            queue = tmp;
            time++;
        }

        return fresh == 0 ? time : -1;
    }
}
