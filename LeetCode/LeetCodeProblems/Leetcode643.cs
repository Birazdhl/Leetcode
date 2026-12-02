using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.LeetCodeProblems
{
    public partial class Solution
    {
        public double Leetcode643(int[] nums, int k)
        {
            double currentSum = 0;

            for (int i = 0; i < k; i++)
                currentSum += nums[i];

            double maxSum = currentSum;

            for (int i = k; i < nums.Length; i++)
            {
                
                currentSum = currentSum + nums[i] - nums[i - k];
                maxSum = Math.Max(currentSum, maxSum);
            }
            return maxSum / k;
        }
    }
}
