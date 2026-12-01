public class Solution {
    public int CountSubstrings(string s) {
        int palindromes = 0;

        for (int i = 0; i < s.Length; i++) {
            int start = i, end = i;

            while (start >= 0 && end < s.Length && s[start] == s[end]) {
                palindromes++;
                start--;
                end++;
            }

            start = i;
            end = i + 1;

            while (start >= 0 && end < s.Length && s[start] == s[end]) {
                palindromes++;
                start--;
                end++;
            }
        }

        return palindromes;
    }
}
