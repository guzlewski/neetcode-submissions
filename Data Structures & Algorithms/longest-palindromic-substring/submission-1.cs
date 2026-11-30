public class Solution {
    public string LongestPalindrome(string s) {
        ReadOnlySpan<char> longest = default;

        for (int i = 0; i < s.Length; i++) {
            int size = 0;

            while (i - size >= 0 && i + size < s.Length && s[i - size] == s[i + size]) {
                if (2 * size + 1 > longest.Length) {
                    longest = s.AsSpan(i - size, 2 * size + 1);
                }

                size++;
            }

            int start = i, end = i + 1;

            while (start >= 0 && end < s.Length && s[start] == s[end]) {
                if (end - start + 1 > longest.Length) {
                    longest = s.AsSpan(start, end - start + 1);
                }

                start--;
                end++;
            }
        }

        return new string(longest);
    }
}
