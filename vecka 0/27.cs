namespace leetcode.P27;
public class Solution // Man ta ej bort ett element bara ändra det 
{
    public int RemoveElement(int[] nums, int val) 
    {
        int k = 0;

        for(int i = 0; i < nums.Length; i++) // gå igenom varje plats i arreyn
        {
            if(nums[i] != val) // om talet inte e lika med val
            {
                nums[k] = nums[i];  //skriver över plats k med värdet i
                k++;
            }
        }
        return k;
    }
}