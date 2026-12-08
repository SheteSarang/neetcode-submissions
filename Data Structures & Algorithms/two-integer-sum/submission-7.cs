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
            if(hashmap.ContainsKey(second_number) && hashmap[second_number] != i){  //this is the most imp step.We are checking that in dictionary we check the difference between target and array element(which we have added in dict) so this difference number we are checking in the dict if it exist or not- except that number we are checking. But what if there are same numbers repeated in the array? thats an issue. So need to find optimum solution
                result[0] = i;
                result[1] = hashmap[second_number];
                return result;
            }
        }
        int[] a = new int[0];
        return a;  //if condition never becomes true then there is nothing to return. so return an empty array
    }
}

