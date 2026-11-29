using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.Principles.Array
{
    public class SlidingWindow
    {
        public bool ContainsNearbyDuplicate(int[] nums, int k)
        {
            var dict = new Dictionary<int, int>((int)(nums.Length * 1.5f));
            for (int i = 0; i < nums.Length; i++)
            {
                int num = nums[i];
                if (dict.ContainsKey(num))
                {
                    if (i - dict[num] <= k)
                        return true;
                }
                dict[num] = i;
            }
            return false;
        }
    }
}


















//HashSet<int> set = new HashSet<int>();
//for (int i = 0; i < nums.Length; i++)
//{
//    if (set.Contains(nums[i]))
//    {
//        return true;
//    }
//    set.Add(nums[i]);
//    if (set.Count > k)
//    {
//        set.Remove(nums[i - k]);
//    }
//}
//return false;