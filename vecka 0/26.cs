namespace leetcode.p26;
//Går igenom en array o hittar unika tal, k håller koll på hur många,
//  talen efter spelar ingen roll vi retunera bara k
public class Solution 
{
    public int RemoveDuplicates(int[] nums) 
    {
        int k = 1;
        int p = nums[0];

        for(int i = 1; i < nums.Length; i++)
        {
            if(nums[i] != p) //om talet skiljer sig från föregående
            {
                nums[k] = nums[i]; //flyttar fram
                k++;
            }
            p = nums[i];
        }
        return k;

    }
    
}
