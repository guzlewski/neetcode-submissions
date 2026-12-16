public class Solution {
    public int Change(int amount, int[] coins) {
        int[,] dp = new int[coins.Length, amount + 1];

        for (int c = 0; c < coins.Length; c++) {
            int coin = coins[c];
            dp[c, 0] = 1;

            for (int i = 1; i < amount + 1; i++) {
                dp[c, i] = (c > 0 ? dp[c - 1, i] : 0) + (i >= coin ? dp[c, i - coin] : 0);
            }
        }

        return dp[coins.Length - 1, amount];
    }
}
