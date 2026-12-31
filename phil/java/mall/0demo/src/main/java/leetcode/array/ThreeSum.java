package leetcode.array;

import java.lang.reflect.Array;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/**
 * LeetCode 15：三数之和。
 *
 * 给定整数数组 nums，返回所有和为 0 且不重复的三元组。
 * 三个元素的下标必须两两不同，但元素的值可以相同。
 * 答案不能包含重复三元组；三元组内部及结果列表的顺序不限。
 */
public class ThreeSum {
    public static void main(String[] args) {
        ThreeSum solution = new ThreeSum();

        // 先实现 threeSum，再运行或在方法内设置断点。
        runCase(solution, new int[]{-1, 0, 1, 2, -1, -4},
                List.of(List.of(-1, -1, 2), List.of(-1, 0, 1)));
        runCase(solution, new int[]{0, 1, 1}, List.of());
        runCase(solution, new int[]{0, 0, 0}, List.of(List.of(0, 0, 0)));
        runCase(solution, new int[]{0, 0, 0, 0}, List.of(List.of(0, 0, 0)));
        runCase(solution, new int[]{-2, 0, 0, 2, 2}, List.of(List.of(-2, 0, 2)));
        runCase(solution, new int[]{-3, -2, -1}, List.of());
    }

    public List<List<Integer>> threeSum(int[] nums) {
        // TODO：在这里实现你的解法。
        throw new UnsupportedOperationException("请先实现 threeSum");
//        List<Integer[]> list = new ArrayList<>();
//
//        for (int i = 0; i < nums.length; i++) {
//
//            int a = nums[i];
//            for (int j = 0; j < nums.length; j++) {
//                int b = nums[j];
//                for (int k = 0; k < nums.length; k++) {
//                    if( (nums[k] + b + a) == 0 ) {
////                        int[] arr = {i,j,k};
//                        list.add(Arrays.asList(i,j,k));
//                    }
//                }
//            }
//        }
//
//        return list;
    }

    private static void runCase(ThreeSum solution, int[] nums, List<List<Integer>> expected) {
        System.out.println("nums=" + Arrays.toString(nums));
        System.out.println("预期三元组（顺序不限）：" + expected);
        List<List<Integer>> actual = solution.threeSum(nums);
        System.out.println("实际三元组：" + actual);
        System.out.println();
    }
}
