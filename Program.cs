using System;

namespace mssa_6._2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums1 = { 1, 2, 3, 4 };
            int[] result1 = ProductExceptSelf(nums1);
            Console.WriteLine(string.Join(",", result1)); // Output: 24,12,8,6

            int[] nums2 = { -1, 1, 0, -3, 3 };
            int[] result2 = ProductExceptSelf(nums2);
            Console.WriteLine(string.Join(",", result2)); // Output: 0,0,9,0,0
        }

        static int[] ProductExceptSelf(int[] nums)
        {
            int n = nums.Length;
            int[] answer = new int[n];

            
            answer[0] = 1;
            for (int i = 1; i < n; i++)
            {
                answer[i] = answer[i - 1] * nums[i - 1];
            }

            
            int suffix = 1;
            for (int i = n - 1; i >= 0; i--)
            {
                answer[i] *= suffix;
                suffix *= nums[i];
            }

            return answer;
        }
    }
}
