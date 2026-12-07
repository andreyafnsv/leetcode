<Query Kind="Statements" />

var s = new Solution();

s.TwoSum([2,7,11,15], 9).Dump();
s.TwoSum([3,2,4], 6).Dump();
s.TwoSum([3,3], 6).Dump();
s.TwoSum([-1,-2,-3,-4,-5], -8).Dump();


public class Solution {
    public int[] TwoSum(int[] nums, int target) {
		for(int i=0;i<nums.Length;++i){
			for(int j=i+1;j<nums.Length;++j){
				if(nums[i]+nums[j]==target){
					return [i, j];
				}
			}
		}
		
		return [];
    }
}