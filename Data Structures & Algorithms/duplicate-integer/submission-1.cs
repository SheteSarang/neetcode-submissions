public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> hashset = new HashSet<int> ();
        foreach(int i in nums){
            if(hashset.Contains(i)){
                return true;
            }
            else {
                hashset.Add(i);
            }
        }
        return false;
    }
}