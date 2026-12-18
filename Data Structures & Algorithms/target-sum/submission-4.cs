public class Solution {
    enum Operation { Add, Subtract }

    private readonly Dictionary<(int index, int current), int> cache = [];

    private int DFS(int[] nums, int index, int current, int target) {
        if (index == nums.Length) {
            return current == target ? 1 : 0;
        }

        if (cache.ContainsKey((index, current))) {
            return cache[(index, current)];
        }

        cache[(index, current)] = DFS(nums, index + 1, current + nums[index], target) +
                                  DFS(nums, index + 1, current - nums[index], target);

        return cache[(index, current)];
    }

    public int FindTargetSumWays(int[] nums, int target) {
        return DFS(nums, 0, 0, target);
    }
}
