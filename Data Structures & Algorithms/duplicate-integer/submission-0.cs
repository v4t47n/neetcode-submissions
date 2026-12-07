public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> check = new HashSet<int>();
        bool flag = false;
        for(int i = 0; i < nums.Length; i++)
        {
            if(!check.Contains(nums[i]))
            check.Add(nums[i]);
            else 
            flag = true;
        }
    return flag;
    }
}