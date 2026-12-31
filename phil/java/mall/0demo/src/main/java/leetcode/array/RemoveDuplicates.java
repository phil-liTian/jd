package leetcode.array;

import java.util.Arrays;

/**
 * LeetCode 26：删除有序数组中的重复项。
 *
 * 给定非严格递增（非递减）排列的整数数组 nums，原地去重，
 * 使每个元素只出现一次，保持相对顺序，返回唯一元素个数 k。
 * 修改后的 nums 前 k 个元素必须是排序后的唯一数字，后面的元素可以忽略。
 * 不需要改变数组的实际长度；要求使用 O(1) 的额外空间。
 */
public class RemoveDuplicates {
    public static void main(String[] args) {
        RemoveDuplicates solution = new RemoveDuplicates();

        // 先实现 removeDuplicates，再运行或在方法内设置断点。
        runCase(solution, new int[]{1, 1, 2}, new int[]{1, 2});
        runCase(solution, new int[]{0, 0, 1, 1, 1, 2, 2, 3, 3, 4}, new int[]{0, 1, 2, 3, 4});
        runCase(solution, new int[]{5}, new int[]{5});
        runCase(solution, new int[]{2, 2, 2, 2}, new int[]{2});
        runCase(solution, new int[]{1, 2, 3, 4}, new int[]{1, 2, 3, 4});
        runCase(solution, new int[]{-3, -3, -1, 0, 0, 2}, new int[]{-3, -1, 0, 2});
    }

    public int removeDuplicates(int[] nums) {
        // TODO：原地修改 nums，返回唯一元素个数。
        throw new UnsupportedOperationException("请先实现 removeDuplicates");
    }

    private static void runCase(RemoveDuplicates solution, int[] nums, int[] expected) {
        System.out.println("原始 nums：" + Arrays.toString(nums));
        System.out.println("预期 k：" + expected.length);
        System.out.println("预期前 k 个元素：" + Arrays.toString(expected));
        int k = solution.removeDuplicates(nums);
        System.out.println("实际 k：" + k);
        if (k < 0 || k > nums.length) {
            System.out.println("结果是否正确：false（返回长度超出数组范围）");
        } else {
            // 仅用于展示和验证结果；此处复制不属于解法。
            int[] actual = Arrays.copyOf(nums, k);
            System.out.println("实际前 k 个元素：" + Arrays.toString(actual));
            System.out.println("结果是否正确：" + Arrays.equals(actual, expected));
        }
        System.out.println();
    }
}
