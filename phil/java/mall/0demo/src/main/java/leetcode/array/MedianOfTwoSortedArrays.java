package leetcode.array;

import java.util.Arrays;

/**
 * LeetCode 4：寻找两个正序数组的中位数。
 *
 * 给定长度分别为 m 和 n 的两个非递减数组 nums1、nums2，返回它们的中位数。
 * 要求时间复杂度 O(log(m + n))；两个数组不会同时为空。
 * 总元素个数为奇数时，中位数是中间的元素；为偶数时，是中间两个元素的平均值。
 */
public class MedianOfTwoSortedArrays {
    public static void main(String[] args) {
        MedianOfTwoSortedArrays solution = new MedianOfTwoSortedArrays();

        // 在 findMedianSortedArrays 中设置断点，观察每次二分的分割位置。
//        runCase(solution, new int[]{1, 3}, new int[]{2}, 2.0);
        runCase(solution, new int[]{1, 2}, new int[]{3, 4}, 2.5);
        runCase(solution, new int[]{}, new int[]{1}, 1.0);
        runCase(solution, new int[]{2}, new int[]{}, 2.0);
        runCase(solution, new int[]{0, 0}, new int[]{0, 0}, 0.0);
        runCase(solution, new int[]{-5, -3}, new int[]{-2, -1}, -2.5);
        runCase(solution, new int[]{Integer.MAX_VALUE}, new int[]{Integer.MAX_VALUE}, Integer.MAX_VALUE);
        runCase(solution, new int[]{Integer.MIN_VALUE}, new int[]{Integer.MAX_VALUE}, -0.5);
    }

    /**
     * 在较短数组上二分分割位置，不合并数组。
     * 时间复杂度 O(log(min(m, n) + 1))，额外空间复杂度 O(1)。
     * 输入按题目约定已排序；不额外遍历检查排序，避免增加线性时间。
     */
    public double findMedianSortedArrays(int[] nums1, int[] nums2) {
//        确保nums1 更短，
       if(nums1.length > nums2.length ) {
           int[] temp = nums1;
           nums1 = nums2;
           nums2 = temp;
       }

       int m = nums1.length;
       int n = nums2.length;
       long total = (long)n + m;
       if (total == 0) {
           throw new IllegalArgumentException("两个数组不能同时为空");
       }
       int leftSize = (int)(total + 1) / 2;

        int low = 0;
        int high = m;
        while (low <= high) {
            int i = low + (high - low) / 2;
            int j = leftSize - i;


            int left1 = i == 0 ? Integer.MIN_VALUE : nums1[i - 1];
            int right1 = i == m ? Integer.MAX_VALUE : nums1[i];
            int left2 = j == 0 ? Integer.MIN_VALUE : nums2[j - 1];
            int right2 = j == n ? Integer.MAX_VALUE : nums2[j];


            if (left1 <= right2 && left2 <= right1) {
//                符合要求了
                int leftMax = Math.max(left2, left1);
                if ( total % 2 == 1 ) {
//                    奇数
                    return  leftMax;
                }
                int rightMin = Math.min(right2, right1);

                return  (double) (leftMax + rightMin)/2.0;
            }

            if ( left1 > right2 ) {
                high = i - 1;
            } else  {
                low = i + 1;
            }
        }
        throw new IllegalArgumentException("未找到有效分割，请确认输入数组已排序");
    }


//    public double findMedianSortedArrays(int[] nums1, int[] nums2) {
//        // 保证 nums1 更短，只交换局部引用，不修改输入数组。
//        if (nums1.length > nums2.length) {
//            int[] temp = nums1;
//            nums1 = nums2;
//            nums2 = temp;
//        }
//        int m = nums1.length;
//        int n = nums2.length;
//        long total = (long) m + n;
//        if (total == 0) {
//            throw new IllegalArgumentException("两个数组不能同时为空");
//        }
//
//        // 左半部分总共需要的元素数：奇数时左边比右边多一个。
//        int leftSize = (int) ((total + 1) / 2);
//        int low = 0;
//        int high = m;
//        while (low <= high) {
//            int i = low + (high - low) / 2; // nums1 左半部分取 i 个元素
//            int j = leftSize - i;          // nums2 左半部分取 j 个元素
//
//            // 分割处没有元素时，用最小/最大值表示边界，避免数组越界。
//            int left1 = i == 0 ? Integer.MIN_VALUE : nums1[i - 1];
//            int right1 = i == m ? Integer.MAX_VALUE : nums1[i];
//            int left2 = j == 0 ? Integer.MIN_VALUE : nums2[j - 1];
//            int right2 = j == n ? Integer.MAX_VALUE : nums2[j];
//
//            // 断点：观察 i、j 和四个边界值。左边所有元素必须 <= 右边所有元素。
//            if (left1 <= right2 && left2 <= right1) {
//                int leftMax = Math.max(left1, left2);
//                if (total % 2 == 1) {
//                    return leftMax;        // 奇数：左半部分最大的元素就是中位数
//                }
//                int rightMin = Math.min(right1, right2);
//                // 先转换为 long 再相加，避免两个 int 的和溢出；/ 2.0 保留小数。
//                return ((long) leftMax + rightMin) / 2.0;
//            }
//            if (left1 > right2) {
//                high = i - 1;              // nums1 左边取多了，分割位置向左移
//            } else {
//                low = i + 1;               // nums1 左边取少了，分割位置向右移
//            }
//        }
//        throw new IllegalArgumentException("未找到有效分割，请确认输入数组已排序");
//    }

    private static void runCase(MedianOfTwoSortedArrays solution,
                                int[] nums1, int[] nums2, double expected) {
        System.out.println("nums1=" + Arrays.toString(nums1)
                + ", nums2=" + Arrays.toString(nums2));
        System.out.println("预期中位数：" + expected);
        double actual = solution.findMedianSortedArrays(nums1, nums2);
        System.out.println("实际中位数：" + actual);
        System.out.println("结果是否正确：" + (Double.compare(actual, expected) == 0));
        System.out.println();
    }
}
