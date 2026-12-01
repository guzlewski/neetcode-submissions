public class Solution {
    private bool IsPalindrome(string s) {
        for (int i = 0; i <= s.Length / 2; i++) {
            if (s[i] != s[s.Length - 1 - i]) {
                return false;
            }
        }

        return true;
    }

    public int CountSubstrings(string s) {
        int palindromes = 0;

        for (int start = 0; start < s.Length; start++) {
            for (int end = start; end < s.Length; end++) {
                string current = s[start..(end + 1)];

                if (IsPalindrome(current)) {
                    palindromes++;
                }
            }
        }

        return palindromes;
    }
}
