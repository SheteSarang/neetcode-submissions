//sort the stings and compare
public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length){
            return false;
        }
      
        Char[] s_char = s.ToCharArray();
        Char[] t_char = t.ToCharArray();
        Array.Sort(s_char);
        Array.Sort(t_char);
        return s_char.SequenceEqual(t_char); //dont compare the array diretly.references will be compared

    }
}
