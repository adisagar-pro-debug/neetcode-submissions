public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> seen = new();

        foreach(int n in nums)
        {
            if (!seen.Add(n))
            {
                return true;
            }

            //if (seen.Contains(n))
            //{
            //    return true;
            //}

            //seen.Add(n);
        }

        return false;
    }
}