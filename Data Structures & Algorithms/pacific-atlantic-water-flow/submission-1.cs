public class Solution {
    private record Cell(int y, int x);

    private void TryAdd(int[][] heights, Queue<Cell> queue, Cell current, Cell next) {
        if (next.y < 0 || next.y >= heights.Length || next.x < 0 ||
            next.x >= heights[next.y].Length ||
            heights[current.y][current.x] > heights[next.y][next.x]) {
            return;
        }

        queue.Enqueue(next);
    }

    private HashSet<Cell> BFS(int[][] heights, IEnumerable<Cell> startingPoints) {
        Queue<Cell> toProcess = new(startingPoints);
        HashSet<Cell> reached = [];

        while (toProcess.Count != 0) {
            Queue<Cell> tmp = [];
            while (toProcess.TryDequeue(out Cell cell)) {
                if (reached.Contains(cell)) {
                    continue;
                }

                reached.Add(cell);

                TryAdd(heights, tmp, cell, new Cell(cell.y - 1, cell.x));
                TryAdd(heights, tmp, cell, new Cell(cell.y + 1, cell.x));
                TryAdd(heights, tmp, cell, new Cell(cell.y, cell.x - 1));
                TryAdd(heights, tmp, cell, new Cell(cell.y, cell.x + 1));
            }

            toProcess = tmp;
        }

        return reached;
    }

    private IEnumerable<Cell> GetCells(int[][] heights, int row, int column) {
        for (int x = 0; x < heights[row].Length; x++) {
            yield return new(row, x);
        }

        for (int y = 0; y < heights.Length; y++) {
            yield return new(y, column);
        }
    }

    public List<List<int>> PacificAtlantic(int[][] heights) {
        HashSet<Cell> reached = BFS(heights, GetCells(heights, 0, 0));

        reached.IntersectWith(
            BFS(heights, GetCells(heights, heights.Length - 1, heights[^1].Length - 1)));
        return [..reached.Select(cell => new List<int>() { cell.y, cell.x })];
    }
}
