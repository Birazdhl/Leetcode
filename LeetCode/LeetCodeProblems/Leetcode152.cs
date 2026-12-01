using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.LeetCodeProblems
{
    public partial class Solution
    {
        public int Leetcode152(int[] nums)
        { 
            int maxHere = nums[0];
            int minHere = nums[0];
            int result = nums[0];

            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] < 0)
                {
                    (maxHere, minHere) = (minHere, maxHere);
                }

                maxHere = Math.Max(nums[i], nums[i] * maxHere);
                minHere = Math.Min(nums[i], nums[i] * minHere);

                result = Math.Max(result, maxHere);
            }

            return result;
        }
    }
}
