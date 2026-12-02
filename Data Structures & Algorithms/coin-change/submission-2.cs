public class Solution {
    public int CoinChange(int[] coins, int amount) {
        int[] change = new int[amount + 1];

        Array.Fill(change, amount + 1);
        change[0] = 0;

        foreach (var coin in coins.OrderByDescending(x => x)) {
            for (int i = coin; i < change.Length; i++) {
                change[i] = Math.Min(change[i], change[i - coin] + 1);
            }
        }

        return change[^1] != amount + 1 ? change[^1] : -1;
    }
}
