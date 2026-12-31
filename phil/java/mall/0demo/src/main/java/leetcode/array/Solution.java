package leetcode.array;

import java.util.Arrays;
import java.util.HashMap;
import java.util.Map;

/** LeetCode 数组题模板：在 main 中调试，替换输入并添加题目要求的方法。 */
public class Solution {
    public static void main(String[] args) {
        Solution solution = new Solution();
        int[] nums = {2, 7, 11, 15};

        // 在这里设置断点，修改输入、调用你的解法并打印结果。
        System.out.println(Arrays.toString(nums));
        // 示例：System.out.println(Arrays.toString(solution.twoSum(nums, 9)));

        System.out.println("双重循环：" + Arrays.toString(solution.twoSum(nums, 9)));
        System.out.println("HashMap：" + Arrays.toString(solution.twoSum2(nums, 9)));


    }

    // 在这里编写 LeetCode 要求的方法。


    public int[] twoSum(int[] nums, int target) {
        for (int i = 0; i < nums.length; i++) {
            for (int j = i + 1; j < nums.length; j++) {
                if ( nums[i] + nums[j] == target ) {
                    return new int[]{i, j};
                }
            }
        }

        System.out.println("Solution.twoSum");
        return new int[]{0, 0};
    }

    /**
     * 一次遍历：平均时间复杂度 O(n)，额外空间复杂度 O(n)。
     * Map 保存「已经遍历过的数字 -> 下标」。
     */
    public int[] twoSum2(int[] nums, int target) {
        Map<Integer, Integer> seen = new HashMap<>();
        for (int i = 0; i < nums.length; i++) {
            int complement = target - nums[i];
            // 断点：观察 i、complement 和 seen，查找前面是否出现过需要的另一个数字。
            Integer previousIndex = seen.get(complement);
            if (previousIndex != null) {
                return new int[]{previousIndex, i};
            }
            // 先查找再保存，避免把当前元素使用两次；也支持 [3, 3]、target=6。
            seen.put(nums[i], i);
        }
        throw new IllegalArgumentException("没有找到和为 target 的两个元素");
    }
}
