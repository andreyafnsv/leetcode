<Query Kind="Statements" />

var s = new Solution();

int[] nums1 = [1,2,3,0,0,0];
s.Merge(nums1, 3, [2,5,6], 3);
nums1.Dump();

int[] nums1_2 = [1];
s.Merge(nums1_2, 1, [], 0);
nums1_2.Dump();

int[] nums1_3 = [0];
s.Merge(nums1_3, 0, [1], 1);
nums1_3.Dump();

int[] nums1_4 = [4,5,6,0,0,0];
s.Merge(nums1_4, 3, [1,2,3], 3);
nums1_4.Dump();


//Time complexity: O(m+n), Space complexity: O(n)
/*
public class Solution {
    public void Merge(int[] nums1, int m, int[] nums2, int n) {
    	int i=0, j=0;
		var list = new LinkedList<int>();
		
		while(i<m){
			if(j<n && nums1[i]>nums2[j]) list.AddLast(nums2[j++]);
			else list.AddLast(nums1[i++]);
		}
		
		while(j<n) list.AddLast(nums2[j++]);
		
		int c=0;
		foreach(var el in list){
			nums1[c++]=el;
		}
	}
}
*/

//Time complexity: O(m+n), Space complexity: O(1)
public class Solution {
    public void Merge(int[] nums1, int m, int[] nums2, int n) {
		int i=m-1, j=n-1, k=m+n-1;
		
		while(i>=0 && j>=0){
			nums1[k--] = nums2[j]>nums1[i] ? nums2[j--] : nums1[i--];
		}
		
		while(i>=0) nums1[k--]=nums1[i--];
		while(j>=0) nums1[k--]=nums2[j--];
	}
}