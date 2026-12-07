<Query Kind="Statements" />

var s = new Solution();

s.ContainsDuplicate([1,2,3,1]).Dump();
s.ContainsDuplicate([1,2,3,4]).Dump();
s.ContainsDuplicate([1,1,1,3,3,4,3,2,4,2]).Dump();

public class Solution {
    public bool ContainsDuplicate(int[] nums) {
    	var visited = new HashSet<int>();
		
		foreach(var el in nums){
			if(visited.Contains(el)) return true;
			
			visited.Add(el);
		}
		
		return false;
    }
}