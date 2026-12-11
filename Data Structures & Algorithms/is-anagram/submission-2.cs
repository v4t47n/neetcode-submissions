public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length!=t.Length) return false;
        Dictionary <char,int> sDict = new Dictionary <char, int> (26);
        Dictionary <char,int> tDict = new Dictionary <char, int> (26);
        
        for(int i=0; i<s.Length;i++)
        {
            sDict[s[i]] = sDict.GetValueOrDefault(s[i])+1;
            tDict[t[i]] = tDict.GetValueOrDefault(t[i])+1;
        }
        if(sDict!.Count!=tDict.Count) return false;
     
        foreach(var pair in sDict)
        {
            if(!tDict.TryGetValue(pair.Key, out int count) || count!=pair.Value)
            return false;
        }
        return true;
    }
}
