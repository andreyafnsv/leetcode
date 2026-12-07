<Query Kind="Statements" />

// https://leetcode.com/problems/valid-anagram/description/

var s = new Solution();

s.IsAnagram("anagram", "nagaram").Dump();
s.IsAnagram("rat", "car").Dump();

public class Solution {
    public bool IsAnagram(string s, string t) {
        var dict = new Dictionary<char, int>();
		
		foreach(var el in s){
			if(dict.ContainsKey(el)) dict[el]++;
			else dict[el]=1;
		}
		
		foreach(var el in t){
			if(dict.ContainsKey(el)){
				if(dict[el]==1) dict.Remove(el);
				else dict[el]--;
			}
			else{
				return false;
			}
		}
		
		return dict.Count == 0;
    }
}