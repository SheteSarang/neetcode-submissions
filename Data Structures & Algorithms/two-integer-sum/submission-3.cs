public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int start = 0;
        int end = nums.Length-1;
        int[] output = new int [2];
        Array.Sort(nums);
        while (start < end)
        {
            if (nums[start] + nums[end] == target)
            {
                output[0] = start;
                output[1] = end;

                return output;
                break;
            } 

            if (nums[start] + nums[end] > target)
            {
                end--;
            }
            else
            {
                start++;
            }
        }

        return output;
        
    }
    
}
