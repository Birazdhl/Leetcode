using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.LeetCodeProblems
{
    public partial class Solution
    {
        public int Leetcode1343(int[] arr, int k, int threshold)
        {
            int count = 0;
            int sum = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
                if (i >= k)
                    sum -= arr[i - k];
                if (i >= k - 1 && sum / k >= threshold)
                    count++;
            }
            return count;
        }
    }
}
