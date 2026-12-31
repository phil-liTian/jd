package leetcode.array;

import java.util.Arrays;

/**
 * LeetCode 11：盛最多水的容器。
 *
 * 给定长度为 n 的整数数组 height，第 i 条垂线的端点为 (i, 0) 和 (i, height[i])。
 * 找出两条线，使它们与 x 轴构成的容器可以容纳最多的水，返回最大水量。
 * 容器不能倾斜。
 *
 * 输入约束：2 <= n <= 100000，0 <= height[i] <= 10000。
 */
public class ContainerWithMostWater {
    public static void main(String[] args) {
        ContainerWithMostWater solution = new ContainerWithMostWater();

        // 在两个方法内设置断点，对照观察枚举过程和指针移动过程。
        runCase(solution, new int[]{1, 8, 6, 2, 5, 4, 8, 3, 7}, 49);
        runCase(solution, new int[]{1, 1}, 1);
        runCase(solution, new int[]{0, 0}, 0);
        runCase(solution, new int[]{4, 4, 4, 4}, 12);
        runCase(solution, new int[]{1, 2, 3, 4, 5}, 6);
        runCase(solution, new int[]{5, 4, 3, 2, 1}, 6);
    }

    /** 双重循环：枚举每一对线，时间 O(n²)，额外空间 O(1)。 */
    public int maxArea(int[] height) {
        int max = 0;
        for (int i = 0; i < height.length; i++) {
            for (int j = i + 1; j < height.length; j++) {
                int width = j - i;
                int waterHeight = Math.min(height[i], height[j]);
                int area = width * waterHeight;
                // 断点：观察 i、j、area 和 max，每一对线都需要计算。
                max = Math.max(max, area);
            }
        }
        return max;
    }

    /** 双指针：每次移动较矮的线，时间 O(n)，额外空间 O(1)。 */
    public int maxArea2(int[] height) {
        int left = 0;
        int right = height.length - 1;
        int max = 0;
        while (left < right) {
            int width = right - left;
            int waterHeight = Math.min(height[left], height[right]);
            int area = width * waterHeight;
            max = Math.max(max, area);

            // 断点：保留较矮线、移动另一端时，宽度变小且水位不会提高。
            // 因此排除较矮线，向内寻找可能更高的线；等高时移动任意一端即可。
            if (height[left] <= height[right]) {
                left++;
            } else {
                right--;
            }
        }
        return max;
    }

    private static void runCase(ContainerWithMostWater solution, int[] height, int expected) {
        System.out.println("height=" + Arrays.toString(height));
        System.out.println("预期最大水量：" + expected);
        int bruteForce = solution.maxArea(height);
        int twoPointers = solution.maxArea2(height);
        System.out.println("双重循环最大水量：" + bruteForce);
        System.out.println("双指针最大水量：" + twoPointers);
        System.out.println("两种解法是否正确：" + (bruteForce == expected && twoPointers == expected));
        System.out.println();
    }
}
