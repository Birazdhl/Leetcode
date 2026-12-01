using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.LeetCodeProblems
{
    public partial class Solution
    {
        public int Leetcode1191(int[] nums, int k)
        {
            const long mod = 1000000007;

            long totalSum = 0;
            long currentSum = 0;
            long maxSum = 0;

            if (k == 1)
            {
                for (int i = 0; i < nums.Length; i++)
                {
                    currentSum = Math.Max(nums[i], currentSum + nums[i]);
                    maxSum = Math.Max(maxSum, currentSum);
                }
                return (int)(maxSum % mod);
            }

            for (int i = 0; i < nums.Length * 2; i++)
            {
                int num = nums[i % nums.Length];

                currentSum = Math.Max(num, currentSum + num);
                maxSum = Math.Max(currentSum, maxSum);

                if (i < nums.Length)
                    totalSum += num;
            }

            if (totalSum > 0)
            {
                maxSum += (k - 2L) * totalSum;
            }

            return (int)(maxSum % mod);

        }
    }
}
