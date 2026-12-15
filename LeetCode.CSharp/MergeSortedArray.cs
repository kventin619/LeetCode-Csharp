using System;

namespace LeetCode.CSharp;

public class MergeSortedArray
{
    public MergeSortedArray()
    {
    }

    /*
    int[] nums1 = {1,2,3,0,0,0} ;
    int m = 3;
    int[] nums2 = {2,5,6}; 
    int n = 3;

    sozdatj sorted list razmerom m + n 
    projtisj foreach na kazhdij massiv i esli != 0 to dobavitj v list
    iteraciej idti po listu bratj element i klastj ego v num1 s tem zhe indexom

    */

    public void Merge(int[] nums1, int m, int[] nums2, int n)
    {
        int i = m - 1;
        int j = n -1;
        int k = nums1.Length - 1;


        

            while(j >= 0)
            {
                
        
            if(nums1[i] >= 0 && nums1[i] > nums2[j])
            {
                nums1[k] = nums1[i];
                k--;
                i--;
                
            } 
            else
            {
                nums1[k] = nums2[j];
                k--;
                j--;
    
            }
            
        }

        foreach(int number in nums1)
        {
            System.Console.WriteLine(number);
        }
    } 

}
