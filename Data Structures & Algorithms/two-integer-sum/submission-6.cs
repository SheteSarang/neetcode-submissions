public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int,int> hashmap = new Dictionary<int,int>();
        for(int i=0;i<nums.Length;i++)
        {
            hashmap.Add(nums[i],i);  //<3:0,4:1,5:2,6:3>
        }
        //so now you have a dictionary which contains the key and value pair of array
        //step1: iterate through the array- if target-nums[i] exist in the dictionary, return its key. Dont check the same number with itself.
        int[] result = new int[2];
        for(int i=0;i<hashmap.Count;i++){
            int second_number = target-nums[i];
            if(hashmap.ContainsKey(second_number) && hashmap[second_number] != i){
                result[0] = i;
                result[1] = hashmap[second_number];
                return result;
            }
        }
        int[] a = new int[0];
        return a;  //if condition never becomes true then there is nothing to return. so return an empty array
    }
}

