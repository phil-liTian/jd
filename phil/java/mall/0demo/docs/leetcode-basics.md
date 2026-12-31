# 通识：LeetCode 常用 Java 语法

快速扫一遍即可，做题遇到时再查。示例是语法小片段，具体题目仍在 `src/main/java/leetcode/` 中练习。

```bash
bash run.sh basics
```

在 IDEA 中运行或 Debug `com.phil.learning.basics.LeetCodeSyntaxDemo`，每个方法对应下面一类语法。

## 基本类型和转换

基本类型有 `byte/short/int/long/float/double/char/boolean`，它们本身没有对象方法。做题最常用 int（下标、计数）、long（较大结果）、char（字符）、boolean（条件）。包装类、String、数组和集合都是引用类型。

```java
int count = 3;
long product = (long) 100_000 * 100_000; // 先转 long，避免 int 中间运算溢出
boolean found = count > 0;
int digit = '7' - '0';                  // 已知是 '0'–'9'，得到 7
int number = Integer.parseInt("123");   // 文本转 int
String text = String.valueOf(123);      // 数字转文本
```

集合泛型用 `Integer`，不能写 `List<int>`。引用可为 null，调用方法前需确认非 null；包装类为 null 时拆箱也会抛异常。

## 数组操作

```java
int[] nums = {3, 1, 2};
int[] visited = new int[4];             // 默认全为 0，长度固定
nums[0] = 4;                           // 下标从 0 开始，最后一个是 length - 1
int[][] grid = new int[2][3];           // 2 行 3 列，用 grid[row][column] 访问
```

| 常用写法 | 含义 |
| --- | --- |
| `nums.length` | 数组长度，是属性，没有括号 |
| `Arrays.sort(nums)` | 原地升序排序 |
| `Arrays.fill(nums, -1)` | 每个元素填成 -1 |
| `Arrays.copyOf(nums, nums.length)` | 复制到新数组；引用元素复制的是引用 |
| `Arrays.copyOfRange(nums, 1, 3)` | 复制下标区间 [1, 3)，不含 3 |
| `Arrays.binarySearch(nums, 2)` | 在已排序数组中查找；找到返回下标，否则返回负数 |
| `Arrays.toString(nums)` | 打印一维数组内容 |
| `Arrays.deepToString(grid)` | 打印二维等嵌套数组内容 |

`int[] alias = nums` 只是复制引用，修改 alias 的元素也会影响 nums。数组长度固定，需要动态增删时通常用 ArrayList。

## for、while 和双指针

```java
for (int i = 0; i < nums.length; i++) {  // 初始值 -> 条件 -> 循环体 -> 更新 -> 再判断
    nums[i] *= 2;                      // 普通 for 可以使用下标、修改原数组
}
for (int num : nums) {                  // 增强 for 逐个读取元素
    System.out.println(num);           // 给 num 重新赋值不会替换原数组中的 int 元素
}
int i = 0;
while (i < nums.length) {
    System.out.println(nums[i]);
    i++;                               // 更新变量，使条件最终不成立
}
int left = 0, right = nums.length - 1;
while (left < right) {                  // 两端向中间移动：常见双指针模板
    int temp = nums[left];
    nums[left] = nums[right];
    nums[right] = temp;
    left++;
    right--;
}
```

`break` 结束当前层循环，`continue` 跳过本次剩余代码。二维数组通常用两层 for，内层边界使用 `grid[row].length`。`i++` 先使用旧值再增加，`++i` 先增加再使用；单独作为更新语句时结果相同。while 要保证每轮有进展，避免指针不动导致死循环。

## String 和 char[]

| 常用写法 | 含义 |
| --- | --- |
| `s.length()` / `s.charAt(i)` | 长度 / 下标处字符，char 是一个 UTF-16 代码单元 |
| `s.substring(1, 3)` | 截取 [1, 3)，不含结束位置 |
| `s.equals(other)` | 比较文本内容；两个引用之间的 == 比较引用 |
| `s.contains("ab")` / `s.indexOf("ab")` | 是否包含 / 首次位置，找不到时 indexOf 返回 -1 |
| `s.toCharArray()` / `new String(chars)` | 转为可修改字符数组 / 转回字符串 |
| `builder.append(x)` / `builder.reverse()` / `builder.toString()` | StringBuilder 拼接 / 原地反转 / 得到 String |

String 不可变，方法返回的新字符串需要接收。全是小写英文字母时，常用 `int[26]` 与 `frequency[ch - 'a']++` 统计；其他输入不能直接套这个下标规则。

## List、Map、Set、队列和栈

| 类型 | 做题常用 API / 用途 |
| --- | --- |
| `List<Integer>` | `add(x)`、`get(i)`、`set(i, x)`、`size()`：动态列表 |
| `Map<K, V>` | `put(k, v)`、`get(k)`、`getOrDefault(k, defaultValue)`、`containsKey(k)`：查找、计数 |
| Map 遍历 | `entrySet()` 得到键值对，`getKey()` / `getValue()` 读取；keySet 只有键，values 只有值 |
| `Set<Integer>` | `add(x)`、`contains(x)`、`remove(x)`：去重、判断是否见过；重复 add 返回 false |
| ArrayDeque 作队列 | `offer(x)`、`poll()`、`peek()`：入队、取出队头、查看队头，先进先出 |
| ArrayDeque 作栈 | `push(x)`、`pop()`、`peek()`：压栈、弹出栈顶、查看栈顶，后进先出 |

`List<Integer>.remove(1)` 删除下标 1，`remove(Integer.valueOf(1))` 删除值 1。`List.of(...)` 不可修改，需要增删时用 `new ArrayList<>(List.of(...))`。

HashMap/HashSet 不保证遍历顺序。ArrayDeque 不接受 null；空时 poll/peek 返回 null，pop 会抛异常，常用 `while (!deque.isEmpty())` 遍历取出。

最后记住三种“长度”：数组 `nums.length`、字符串 `s.length()`、集合 `list.size()`。
