package com.phil.learning.basics;

import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;

/** LeetCode 常用语法速览：小例子可直接运行，具体算法仍放在 leetcode 包中练习。 */
public class LeetCodeSyntaxDemo {
    public static void main(String[] args) {
        numbers();
        arrays();
        loops();
        strings();
        collections();
        queuesAndStacks();
    }

    private static void numbers() {
        System.out.println("\n=== 通识：基本类型与转换 ===");
        int count = 3; // 基本类型直接参与运算，本身没有 length()/equals() 等对象方法。
        boolean found = count > 0;
        char digit = '7';
        int value = digit - '0'; // 已知是 '0'–'9' 时，得到数字 7。
        long product = (long) 100_000 * 100_000; // 先转 long 再乘，避免 int 中间结果溢出。
        System.out.println("count=" + count + "，found=" + found + "，字符转数字=" + value);
        System.out.println("字符串转数字=" + Integer.parseInt("123"));
        System.out.println("数字转字符串=" + String.valueOf(123) + "，大数乘积=" + product);
    }

    private static void arrays() {
        System.out.println("\n=== 通识：数组操作 ===");
        int[] nums = {3, 1, 2};
        nums[0] = 4; // 下标从 0 开始，可直接读写；合法范围是 0 到 length - 1。
        System.out.println("长度=" + nums.length + "，首元素=" + nums[0]);
        int[] sorted = Arrays.copyOf(nums, nums.length); // 新数组；int 元素复制，不影响原数组。
        Arrays.sort(sorted); // 原地排序 sorted，不是返回一个新数组。
        System.out.println("原数组=" + Arrays.toString(nums) + "，排序副本=" + Arrays.toString(sorted));
        System.out.println("有序数组中查找 2 的下标=" + Arrays.binarySearch(sorted, 2));
        System.out.println("截取 [1, 3)=" + Arrays.toString(Arrays.copyOfRange(nums, 1, 3)));
        int[] visited = new int[4]; // int 数组默认全为 0。
        Arrays.fill(visited, -1); // 把每个元素设置为同一个值。
        System.out.println("填充=" + Arrays.toString(visited));
        int[][] grid = new int[2][3]; // 2 行、3 列；二维数组其实是数组的数组。
        grid[1][2] = 9;
        System.out.println("矩阵=" + Arrays.deepToString(grid));
    }

    private static void loops() {
        System.out.println("\n=== 通识：for / while / 双指针 ===");
        int[] nums = {1, 2, 3, 4};
        for (int i = 0; i < nums.length; i++) { // 初始化一次 -> 判断 -> 执行循环体 -> i++ -> 再判断。
            nums[i] *= 2; // 需要下标或原地修改时用普通 for。
        }
        int sum = 0;
        for (int num : nums) sum += num; // 增强 for 逐个读取元素，不提供下标。
        System.out.println("for 原地乘 2=" + Arrays.toString(nums) + "，增强 for 求和=" + sum);

        int index = 0;
        while (index < nums.length) {
            System.out.print(nums[index++] + " "); // 后置 ++：先取当前下标，再让 index 加 1。
        }
        System.out.println();

        int left = 0, right = nums.length - 1;
        while (left < right) { // 双指针常用循环：两端向中间移动，本例原地反转数组。
            int temporary = nums[left];
            nums[left] = nums[right];
            nums[right] = temporary;
            left++;
            right--; // 更新指针，让循环最终结束。
        }
        System.out.println("while 双指针反转=" + Arrays.toString(nums));

        for (int num : nums) {
            if (num == 6) continue; // 跳过本次循环剩余代码，继续下一个元素。
            if (num == 2) break; // 结束当前这一层循环。
            System.out.print(num + " ");
        }
        System.out.println("（跳过 6，遇到 2 结束）");

        int[][] grid = {{1, 2}, {3, 4}};
        for (int row = 0; row < grid.length; row++) {
            for (int column = 0; column < grid[row].length; column++) {
                System.out.print(grid[row][column] + " "); // 嵌套循环：每一行中再遍历每一列。
            }
        }
        System.out.println();
    }

    private static void strings() {
        System.out.println("\n=== 通识：字符串和字符数组 ===");
        String text = "leetcode";
        System.out.println("长度=" + text.length() + "，首字符=" + text.charAt(0));
        System.out.println("substring [0, 4)=" + text.substring(0, 4));
        System.out.println("contains code=" + text.contains("code") + "，indexOf code=" + text.indexOf("code"));
        System.out.println("按内容比较=" + text.equals("leetcode")); // 引用间的 == 不是内容比较。
        char[] letters = text.toCharArray();
        letters[0] = 'L'; // String 不可变，需要修改字符时可以转为 char[]。
        System.out.println("字符数组转字符串=" + new String(letters) + "，原字符串=" + text);
        int[] frequency = new int[26];
        for (char letter : text.toCharArray()) frequency[letter - 'a']++; // 仅适用已知全是 a–z 的输入。
        System.out.println("字母 e 的次数=" + frequency['e' - 'a']);
        StringBuilder builder = new StringBuilder(); // 需要反复拼接或修改时使用可变的构建器。
        builder.append("abc").append(123);
        System.out.println("StringBuilder 拼接并反转=" + builder.reverse().toString());
    }

    private static void collections() {
        System.out.println("\n=== 通识：List / Map / Set ===");
        List<Integer> list = new ArrayList<>(List.of(3, 1, 2)); // 泛型用 Integer；ArrayList 可增删。
        list.add(4);
        list.set(0, 5);
        list.remove(Integer.valueOf(1)); // 删除值 1；若写 remove(1)，则删除下标 1。
        System.out.println("List=" + list + "，size=" + list.size() + "，get(0)=" + list.get(0));

        Map<Integer, Integer> counts = new HashMap<>();
        for (int num : new int[]{2, 2, 3}) counts.put(num, counts.getOrDefault(num, 0) + 1);
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            System.out.println("数字 " + entry.getKey() + " 出现 " + entry.getValue() + " 次");
        }
        System.out.println("Map 包含 key 2=" + counts.containsKey(2));
        Set<Integer> seen = new HashSet<>();
        for (int num : new int[]{2, 2, 3}) {
            if (!seen.add(num)) System.out.println("发现重复数字=" + num); // 重复添加返回 false。
        }
        System.out.println("Set 去重数量=" + seen.size() + "，包含 3=" + seen.contains(3));
    }

    private static void queuesAndStacks() {
        System.out.println("\n=== 通识：队列和栈 ===");
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        queue.offer(10);
        queue.offer(20); // 从尾部加入，poll 从头部取出：先进先出，常用于 BFS。
        System.out.println("队头=" + queue.peek()); // 查看，不移除。
        while (!queue.isEmpty()) System.out.println("队列取出=" + queue.poll());

        ArrayDeque<Integer> stack = new ArrayDeque<>();
        stack.push(10);
        stack.push(20); // push/pop 都操作头部：后进先出，常用于括号和单调栈题。
        System.out.println("栈顶=" + stack.peek());
        while (!stack.isEmpty()) System.out.println("栈弹出=" + stack.pop());
    }
}
