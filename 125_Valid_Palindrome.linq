<Query Kind="Statements" />

var s = new Solution();

s.IsPalindrome("A man, a plan, a canal: Panama").Dump();
s.IsPalindrome("race a car").Dump();
s.IsPalindrome(" ").Dump();
s.IsPalindrome(".,").Dump();

public class Solution {
    public bool IsPalindrome(string s) {
        s=s.ToLowerInvariant().Replace(" ", "");
		int i=0, j=s.Length-1;
		
		while(i<j){
			while(i<s.Length && !char.IsAsciiLetter(s[i]) && !char.IsAsciiDigit(s[i])) i++;
			while(j >= 0 && !char.IsAsciiLetter(s[j]) && !char.IsAsciiDigit(s[j])) j--;
			
			if(i<j){
				if(s[i]!=s[j]) {
					return false;
				}
				
				i++;
				j--;
			}
		}
		
		return true;
    }
}