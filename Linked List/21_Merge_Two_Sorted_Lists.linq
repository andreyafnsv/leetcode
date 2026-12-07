<Query Kind="Statements" />

// https://leetcode.com/problems/merge-two-sorted-lists

var s = new Solution();

s.MergeTwoLists(Helper.Convert([1,2,4]), Helper.Convert([1,3,4])).Dump();
s.MergeTwoLists(Helper.Convert([]), Helper.Convert([])).Dump();

public class ListNode {
     public int val;
     public ListNode next;
     public ListNode(int val=0, ListNode next=null) {
         this.val = val;
         this.next = next;
     }
}

public class Solution {
    public ListNode MergeTwoLists(ListNode list1, ListNode list2) {
        
    }
}

public static class Helper{
	public static ListNode Convert(this int[] head){
		ListNode headNode = head.Length>0 ? new ListNode(head[0]) : null;
		var curr = headNode;

		for(int i=1;i<head.Length;i++){
			curr.next=new ListNode(head[i]);		
			curr=curr.next;
		}
		
		return headNode;
	}
}