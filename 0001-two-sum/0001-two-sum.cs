public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int,int> map=new Dictionary<int,int>();
        for(int i=0;i<nums.Length;i++){
            int need=target-nums[i];
            if(map.ContainsKey(need)){
                return new int[]{map[need],i};
            }else{
                map[nums[i]]=i;
            }
        }
        return new int[]{};
    }
}