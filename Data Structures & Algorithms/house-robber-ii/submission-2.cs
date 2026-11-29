public class Solution {
    public int Rob(int[] nums) {
        if (nums.Length == 0) {
            return 0;
        }

        if (nums.Length == 1) {
            return nums[0];
        }

        if (nums.Length == 2) {
            return Math.Max(nums[0], nums[1]);
        }

        int[] loot = new int[nums.Length];

        loot[0] = nums[0];
        loot[1] = Math.Max(nums[0], nums[1]);

        for (int i = 2; i < loot.Length - 1; i++) {
            loot[i] = Math.Max(loot[i - 1], loot[i - 2] + nums[i]);
        }

        int max = loot[^2];

        loot[0] = 0;
        loot[1] = nums[1];

        for (int i = 2; i < loot.Length; i++) {
            loot[i] = Math.Max(loot[i - 1], loot[i - 2] + nums[i]);
        }

        return Math.Max(max, loot[^1]);
    }
}
