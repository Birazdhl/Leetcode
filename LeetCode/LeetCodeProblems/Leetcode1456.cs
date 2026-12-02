using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.LeetCodeProblems
{
    public partial class Solution
    {
        public int Leetcode1456(string s, int k)
        {
            int maxCount = 0;
            char[] vowels = { 'a' , 'e','i','o','u' };

            for (int i = 0; i < k; i++)
            {
                if (vowels.Contains(s[i]))
                    maxCount++;
            }

            if (maxCount == k)
                return k;

            int currentCount = maxCount;

            for (int i = k; i < s.Length; i++)
            {
                if (vowels.Contains(s[i]))
                {
                    currentCount++;
                }
                if (vowels.Contains(s[i-k]))
                {
                    currentCount--;
                }

                maxCount = Math.Max(maxCount, currentCount);

                if (maxCount == k)
                    return k;
            }

            return maxCount;
        }
    }
}
