package leetcode.string;

import java.util.Arrays;

/**
 * LeetCode 14：最长公共前缀。
 *
 * 编写一个函数来查找字符串数组中的最长公共前缀。
 * 如果不存在公共前缀，返回空字符串 ""。
 * 前缀必须从字符串的第一个字符开始，并在所有字符串中相同。
 * 输入数组至少有一个字符串，字符串可以为空，非空字符串由小写英文字母组成。
 */
public class LongestCommonPrefix {
    public static void main(String[] args) {
        LongestCommonPrefix solution = new LongestCommonPrefix();

        // 在 longestCommonPrefix 中设置断点，逐列观察字符比较。
        runCase(solution, new String[]{"flower", "flow", "flight"}, "fl");
//        runCase(solution, new String[]{"dog", "racecar", "car"}, "");
//        runCase(solution, new String[]{"java"}, "java");
//        runCase(solution, new String[]{"", "abc"}, "");
//        runCase(solution, new String[]{"same", "same", "same"}, "same");
//        runCase(solution, new String[]{"ab", "abc", "abcd"}, "ab");
    }

    /** 逐列比较：n 为字符串个数，L 为首个字符串长度，时间 O(n * L)。 */
//    public String longestCommonPrefix(String[] strs) {
//        if (strs.length == 0) {
//            return "";
//        }
//        String first = strs[0];
//        for (int column = 0; column < first.length(); column++) {
//            char expected = first.charAt(column);
//            for (int row = 1; row < strs.length; row++) {
//                // 先检查长度，避免 charAt 越界；|| 左边成立时不会执行右边。
//                // 断点：观察 column、row 和各字符串同一位置的字符。
//                if (column >= strs[row].length() || strs[row].charAt(column) != expected) {
//                    // 当前列不能包含在前缀中，返回之前匹配的部分（不包含 column）。
//                    return first.substring(0, column);
//                }
//            }
//        }
//        // 首个字符串的全部字符都匹配，也包括首个字符串为空的情况。
//        return first;
//    }


    public String longestCommonPrefix(String[] strs) {
        if( strs.length == 0 ) {
            return "";
        }

        String first = strs[0];
        for (int i = 0; i < first.length(); i++) {
            char expected = first.charAt(i);
            for (int j = 1; j < strs.length; j++) {
                if ( i >= strs[j].length() || strs[j].charAt(i) != expected ) {
                    return  first.substring(0,i);
                }
            }
        }

        return  first;
    }

    private static void runCase(LongestCommonPrefix solution, String[] strs, String expected) {
        System.out.println("strs=" + Arrays.toString(strs));
        System.out.println("预期公共前缀：\"" + expected + "\"");
        String actual = solution.longestCommonPrefix(strs);
        System.out.println("实际公共前缀：\"" + actual + "\"");
        System.out.println("结果是否正确：" + expected.equals(actual));
        System.out.println();
    }
}
