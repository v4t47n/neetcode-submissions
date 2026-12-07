public class Solution {
    public int[] ReplaceElements(int[] arr) {
        int rightMax=-1;
        for(int i=arr.Length-1;i>=0;i--)
        {
            int current = arr[i];
            arr[i] = rightMax;
            rightMax = Math.Max(rightMax, current);
            
        }
        return arr;
    }
}
//[2,4,5,3,1,2] -> 2(index - 0) -> [4,5,3,1,2](rem arr) -> 5(max) -> math.Max(4, ans[1])
//[2,4,5,3,1,2] -> 4(index - 1) -> [5,3,1,2](rem arr) -> 5(max) -> math.Max(4, ans[2])
//[2,4,5,3,1,2] -> 5(index - 2) -> [3,1,2](rem arr) -> 3(max)
//[2,4,5,3,1,2] -> 3(index - 3) -> [1,2](rem arr) -> 2(max)
//[2,4,5,3,1,2] -> 1(index - 4) -> [2](rem arr) -> 2(max)
//[2,4,5,3,1,2] -> 2(index - 5) -> [-1](rem arr) -> -1;


//