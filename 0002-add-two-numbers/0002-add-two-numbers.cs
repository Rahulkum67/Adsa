/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution {
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2) {
        ListNode ans=new ListNode(-1);
        ListNode curr=ans;
        ListNode temp1=l1;
        ListNode temp2=l2;
        int carry=0;
        while(temp1 != null || temp2 != null){
            int sum=carry;
            if(temp1 != null){
                sum+=temp1.val;
                temp1=temp1.next;

            }
            if(temp2 != null){
                sum+=temp2.val;
                temp2=temp2.next;
                
            }
            ListNode newData=new ListNode(sum%10);
            carry=sum/10;
            curr.next=newData;
            curr=curr.next;
        }
        if(carry > 0){
            ListNode newData=new ListNode(carry);
            curr.next=newData;
            curr=curr.next;
        }
        return ans.next;
    }
}