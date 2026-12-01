using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.LeetCodeProblems
{
    public partial class Solution
    {
        public int Leetcode1749(int[] nums)
        {
            int negativeMax = nums[0];
            int positiveMax = nums[0];
            int currentPositive = nums[0];
            int currentNegative = nums[0];

            for (int i = 1; i < nums.Length; i++)
            {
                currentPositive = Math.Max(nums[i], nums[i] + currentPositive);
                currentNegative = Math.Min(nums[i], nums[i] + currentNegative);

                negativeMax = Math.Min(negativeMax, currentNegative);
                positiveMax = Math.Max(currentPositive, positiveMax);
            }

            return Math.Max(Math.Abs(negativeMax), positiveMax);
        }
    }
}
