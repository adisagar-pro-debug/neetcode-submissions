public class Solution {
    public bool IsAnagram(string s, string t) {

        if (s.Length != t.Length) return false;

        char[] sData = s.ToCharArray();
        char[] tData = t.ToCharArray();

        Array.Sort(sData);
        Array.Sort(tData);

        return sData.SequenceEqual(tData);

    }
}
