public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        //fkey of numDict=exact number in the array nums 
        //value of numDict = its index position
        //check if exist a new int
        Dictionary <int, int> numDict = new Dictionary<int,int> (nums.Length);

        for(int i = 0; i<nums.Length; i++)
        {
            int checker = target - nums[i];  //1st iteration - 7-3 = 4 //2nd - 7-4=3
            if(numDict.ContainsKey(checker)) //1st iteration - false //2nd - True
            {
                return [numDict[checker],i]; //2nd - [0,1]
            }
            else
            {
                numDict.Add(nums[i],i); // 1st iteration - numDict - 3 -> 0
            }
        }
        return [];
    }
}
//target = nums[i] + nums[i+n]
//target - nums[i] = nums[i+n]
//nums = [3,4,5,6] target =7
//3+4 = 7 so 0,1