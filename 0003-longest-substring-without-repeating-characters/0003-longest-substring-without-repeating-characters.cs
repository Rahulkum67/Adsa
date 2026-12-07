public class Solution {
    public int LengthOfLongestSubstring(string s) {
        int ans=0;
        int j=0;
        //Dictionary<char,int> map=new Dictionary<char,int>();
        HashSet<char> set=new HashSet<char>();
        for(int i=0;i<s.Length;i++){
            char ch=s[i];
            while(set.Contains(ch)){
                char chl=s[j];
                set.Remove(chl);
                j++;
            }
            set.Add(ch);
            ans=Math.Max(ans,i-j+1);
        }
        return ans;
    }
}