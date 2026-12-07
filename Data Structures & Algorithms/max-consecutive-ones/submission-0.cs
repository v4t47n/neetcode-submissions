public class Solution {
    public int FindMaxConsecutiveOnes(int[] nums) {
        int count = 0;
        int max = 0;
         for(int i=0; i<=nums.Length-1; i++)
         {          
            if(nums[i]==1) count ++;
            else count = 0;

            if(count>max) max = count;
         }
         return max;
    }
}