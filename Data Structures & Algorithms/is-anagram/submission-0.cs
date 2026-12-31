public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) return false;

        Dictionary<char, int> data = new();

        for (int i = 0; i < s.Length; i++)
        {
            if (data.ContainsKey(s[i]))
            {
                data[s[i]]++;
            }
            else
            {
                data[s[i]] = 1;
            }
        }

        for (int j = 0; j < t.Length; j++)
        {
            if (!data.TryGetValue(t[j], out int count) || count == 0)
            {
                return false;
            }

            data[t[j]]--;
        }

        return true;
    }
}
