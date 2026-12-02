using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.LeetCodeProblems
{
    public partial class Solution
    {
        public int Leetcode1004(int[] nums, int k)
        {
            int maxResult = 0;
            int left = 0;
            int zeroCount = 0;

            for (int right = 0; right < nums.Length; right++)
            {
                if (nums[right] == 0)
                    zeroCount++;

                while (zeroCount > k)
                {
                    if (nums[left] == 0)
                        zeroCount--;

                    if (left <= right)
                    {
                        left++;
                    }
                }

                maxResult = Math.Max(maxResult, right - left + 1);
            }

            return maxResult;
        }
    }
}
