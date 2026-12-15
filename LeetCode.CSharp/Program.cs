using LeetCode.CSharp;

public class Program
{
    
    public static void Main(string[] args)
    {
    int[] nums1 = {1,2,3,0,0,0} ;
    int m = 3;
    int[] nums2 = {2,5,6}; 
    int n = 3;

    MergeSortedArray mergeSortedArray = new MergeSortedArray();   

    mergeSortedArray.Merge(nums1, m, nums2, n); 
        
    }


}
