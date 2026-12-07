<Query Kind="Statements" />

// https://leetcode.com/problems/reverse-linked-list

var s = new Solution();

s.ReverseList(Helper.Convert([1,2,3,4,5])).Dump();
s.ReverseList(Helper.Convert([1,2])).Dump();
s.ReverseList(Helper.Convert([])).Dump();

public class ListNode {
     public int val;
     public ListNode next;
     public ListNode(int val=0, ListNode next=null) {
         this.val = val;
         this.next = next;
     }
}
 
public class Solution {
    public ListNode ReverseList(ListNode head) {
        ListNode newHead = null;

        while (head != null) {
            var next = head.next;
            head.next = newHead;
            newHead = head;
            head = next;
        }

        return newHead;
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