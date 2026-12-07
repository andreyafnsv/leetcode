<Query Kind="Statements" />

var s = new Solution();

s.IsValid("()").Dump();
s.IsValid("()[]{}").Dump();
s.IsValid("(]").Dump();
s.IsValid("([])").Dump();
s.IsValid(")").Dump();

public class Solution {
    public bool IsValid(string s) {
        var openBr = new Stack<char>();
		var dict = new Dictionary<char, char>{
			{')', '('},
			{'}', '{'},
			{']', '['}
		};
		
		foreach(var c in s){
			if(c == '(' || c == '{' || c == '['){
				openBr.Push(c);
			}
			else if(openBr.Count>0 && openBr.Peek()==dict[c]){
				openBr.Pop();				
			}
			else{
				return false;			
			}
		}
		
		return openBr.Count == 0 ? true : false;
    }
}