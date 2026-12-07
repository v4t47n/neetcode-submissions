public class Solution {
    //initial max=-1
    //reverse iteration
    //new max=max(oldmax,arr[i])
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


//i=5 -> current=arr[5]=2 -> arr[5]=rightMax=-1 -> rightMax=max(rightMax, current)=max(-1,2)=2 -> arr = [2,4,5,3,1,-1] 

//i=4 -> current=arr[4]=1 -> arr[4]=rightMax=2 -> rightMax=max(2,1)=2 -> arr=[2,4,5,3,2,-1]

//i=3 -> current=arr[3]=3 -> arr[3]=rightMax=2 -> rightMax=max(2,3)=3 -> arr[2,4,5,2,2,-1]

//i=2 ->current=arr[2]=5 -> arr[2]=rightMax=3 -> rightMax=max(3,5)=5

//i=1 ->current=arr[1]=4 -> arr[1]=rightMax=5 -> rightMax=max(5,4)=5

//i=0 ->current=arr[0]=2 -> arr[0]=rightMax=5 -> rightMax=max(5,2)=5




