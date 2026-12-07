public class Solution {
    public int[] GetConcatenation(int[] nums) {
        int numsLength = nums.Length;
        int resultLength = 2*numsLength;
        int[] resultArray = new int[resultLength];
        for(int i=0; i<numsLength; i++)
        {
            resultArray[i] = nums[i];//res[0]=nums[0]
            resultArray[i+numsLength]=nums[i];//res[0+4]=nums[0]
        }
        return resultArray;
    }
}