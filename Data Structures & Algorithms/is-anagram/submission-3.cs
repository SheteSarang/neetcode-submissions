// Use dictionary- traverse 2 stings/character arrays and put all the characters into dict as keys.initial value will be 1.if another instance is found, increase the value, compare
public class Solution
{
    public bool IsAnagram(string s, string t)
    {
        if (s.Length != t.Length)
        {
            return false;
        }

        Dictionary<char, int> dict_s = new();
        Dictionary<char, int> dict_t = new();

        for (int i = 0; i < s.Length; i++)
        {
            if (dict_s.ContainsKey(s[i]))
            {
                dict_s[s[i]]++;
            }
            else
            {
                dict_s[s[i]] = 1;
            }

            if (dict_t.ContainsKey(t[i]))
            {
                dict_t[t[i]]++;
            }
            else
            {
                dict_t[t[i]] = 1;
            }
        }
//compare 2 dict

        foreach (var pair in dict_s)
        {
            if (!dict_t.ContainsKey(pair.Key))
                return false;

            if (dict_t[pair.Key] != pair.Value)
                return false;
        }

        return true;
    }
}