public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length!=t.Length)
        return false;
        Dictionary <char,int> sDict = new Dictionary <char, int> (s.Length);
        Dictionary <char,int> tDict = new Dictionary <char, int> (t.Length);
        
        foreach (char c in s)
        {
            if(sDict.ContainsKey(c))
            {
                sDict[c]++;
            }
            else
            {
                sDict.Add(c,1);
            }
        }
        foreach (char c in t)
        {
            if(tDict.ContainsKey(c))
            {
                tDict[c]++;
            }
            else
            {
                tDict.Add(c,1);
            }
        }
    return !sDict.Except(tDict).Any();
    }
}
