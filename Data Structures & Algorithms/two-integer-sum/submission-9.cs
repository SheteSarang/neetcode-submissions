//if target-array value is there in the dict, return its value, if not add next number of array in dictionary
public class Solution
{
    public int[] TwoSum(int[] nums, int target)
    {
        Dictionary<int, int> dict = new Dictionary<int, int>();
        int[] result = new int[2];

        for (int i = 0; i < nums.Length; i++)
        {
            int need = target - nums[i];

            if (dict.ContainsKey(need))
            {
                result[0] = dict[need];
                result[1] = i;

                return result;
            }
            else
            {
                dict.Add(nums[i], i);
            }
        }

        return new int[] { };
    }
}