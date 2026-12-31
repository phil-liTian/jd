import java.util.*;
import java.util.stream.Collectors;

/**
 * 示例7：List / Set / Map 实战场景
 *   - ArrayList 排序、subList、批量操作
 *   - LinkedList 作队列 / 栈
 *   - HashSet 自定义对象去重（hashCode + equals）
 *   - Set 集合运算（交集、并集、差集）
 *   - HashMap 分组统计、按 value 排序、computeIfAbsent 分组
 *   - entrySet 遍历深度示例
 */
public class G_CollectionsUsage {

    // ─── 自定义对象：必须重写 hashCode + equals 才能被 Set/Map 正确识别 ───
    static class Student {
        String name;
        int    age;

        Student(String name, int age) {
            this.name = name;
            this.age  = age;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Student)) return false;
            Student s = (Student) o;
            return age == s.age && Objects.equals(name, s.name);
        }

        @Override
        public int hashCode() {
            return Objects.hash(name, age);   // 与 equals 字段保持一致
        }

        @Override
        public String toString() { return name + "(" + age + ")"; }
    }

    public static void main(String[] args) {
        listUsage();
        linkedListAsQueueAndStack();
        setDeduplication();
        setOperations();
        mapUsage();
        mapGrouping();
    }

    // ─────────────────────────────────────────
    // 1. ArrayList 实战
    // ─────────────────────────────────────────
    static void listUsage() {
        System.out.println("===== ArrayList 实战 =====");

        List<Student> students = new ArrayList<>();
        students.add(new Student("Alice", 22));
        students.add(new Student("Bob",   19));
        students.add(new Student("Carol", 22));
        students.add(new Student("Dave",  19));
        students.add(new Student("Eve",   25));

        // 按年龄升序，年龄相同按姓名升序（Comparator 链）
        students.sort(Comparator.comparingInt((Student s) -> s.age)
                                .thenComparing(s -> s.name));
        System.out.println("排序后: " + students);

        // subList：返回视图（修改会影响原 list）
        List<Student> sub = students.subList(1, 4);
        System.out.println("subList[1,4): " + sub);

        // removeIf：删除年龄 < 22 的
        students.removeIf(s -> s.age < 22);
        System.out.println("removeIf age<22: " + students);

        // contains 依赖 equals（Student 已重写）
        Student target = new Student("Carol", 22);
        System.out.println("contains Carol(22): " + students.contains(target));

        // addAll / retainAll / removeAll
        List<Student> extra = new ArrayList<>(Arrays.asList(
            new Student("Frank", 23),
            new Student("Alice", 22)  // Alice 已存在于 students（equals 相等）
        ));
        students.addAll(extra);
        System.out.println("addAll 后: " + students);

        List<Student> toRemove = Collections.singletonList(new Student("Alice", 22));
        students.removeAll(toRemove);
        System.out.println("removeAll Alice(22): " + students);
    }

    // ─────────────────────────────────────────
    // 2. LinkedList 作队列（FIFO）和栈（LIFO）
    // ─────────────────────────────────────────
    static void linkedListAsQueueAndStack() {
        System.out.println("\n===== LinkedList 作队列 & 栈 =====");

        // 队列（FIFO）：offer 入队，poll 出队
        Queue<String> queue = new LinkedList<>();
        queue.offer("task-1");
        queue.offer("task-2");
        queue.offer("task-3");
        System.out.println("队列 peek（不删）: " + queue.peek());
        while (!queue.isEmpty()) {
            System.out.print("出队: " + queue.poll() + "  ");
        }
        System.out.println();

        // 栈（LIFO）：push 压栈，pop 弹栈
        // 注意：官方推荐用 Deque 接口而非过时的 Stack 类
        Deque<String> stack = new LinkedList<>();
        stack.push("frame-1");
        stack.push("frame-2");
        stack.push("frame-3");
        System.out.println("栈顶 peek: " + stack.peek());
        while (!stack.isEmpty()) {
            System.out.print("弹栈: " + stack.pop() + "  ");
        }
        System.out.println();

        // 双端队列（Deque）：两端都能操作
        Deque<Integer> deque = new LinkedList<>();
        deque.addFirst(1);
        deque.addLast(2);
        deque.addFirst(0);
        System.out.println("Deque: " + deque);           // [0, 1, 2]
        System.out.println("peekFirst: " + deque.peekFirst() + ", peekLast: " + deque.peekLast());
    }

    // ─────────────────────────────────────────
    // 3. HashSet 去重原理（含自定义对象）
    // ─────────────────────────────────────────
    static void setDeduplication() {
        System.out.println("\n===== HashSet 去重原理 =====");

        // --- 基本类型包装类已正确重写 hashCode/equals ---
        Set<Integer> intSet = new HashSet<>(Arrays.asList(1, 2, 3, 2, 1));
        System.out.println("Integer 去重: " + intSet);   // {1, 2, 3}

        // --- 自定义对象：重写了 hashCode + equals ---
        Set<Student> stuSet = new HashSet<>();
        stuSet.add(new Student("Alice", 22));
        stuSet.add(new Student("Bob",   19));
        stuSet.add(new Student("Alice", 22));  // 与第一个 equals() == true，不会加入
        System.out.println("Student 去重: " + stuSet);  // 应只有 2 个

        // --- 模拟去重步骤（手动演示逻辑）---
        // hashCode("Alice",22) == hashCode("Alice",22)  → 哈希桶相同
        // equals() == true                               → 判定为同一元素，拒绝插入
        Student s1 = new Student("Alice", 22);
        Student s2 = new Student("Alice", 22);
        System.out.println("s1.hashCode == s2.hashCode: " + (s1.hashCode() == s2.hashCode()));
        System.out.println("s1.equals(s2): " + s1.equals(s2));

        // --- 未重写 hashCode/equals 的反例（用匿名类模拟）---
        // 两个"内容相同"的对象，hashCode 不同 → 被当作两个不同元素存入
        Object o1 = new Object() { public String toString() { return "dup"; } };
        Object o2 = new Object() { public String toString() { return "dup"; } };
        Set<Object> badSet = new HashSet<>(Arrays.asList(o1, o2));
        System.out.println("未重写 hashCode/equals 的对象数量: " + badSet.size()); // 2，未去重！
    }

    // ─────────────────────────────────────────
    // 4. Set 集合运算
    // ─────────────────────────────────────────
    static void setOperations() {
        System.out.println("\n===== Set 集合运算 =====");

        Set<Integer> A = new HashSet<>(Arrays.asList(1, 2, 3, 4, 5));
        Set<Integer> B = new HashSet<>(Arrays.asList(3, 4, 5, 6, 7));

        // 并集：A ∪ B
        Set<Integer> union = new HashSet<>(A);
        union.addAll(B);
        System.out.println("并集 A∪B: " + union);

        // 交集：A ∩ B
        Set<Integer> inter = new HashSet<>(A);
        inter.retainAll(B);
        System.out.println("交集 A∩B: " + inter);

        // 差集：A - B
        Set<Integer> diff = new HashSet<>(A);
        diff.removeAll(B);
        System.out.println("差集 A-B: " + diff);

        // 判断子集
        Set<Integer> sub = new HashSet<>(Arrays.asList(3, 4));
        System.out.println("sub ⊆ A: " + A.containsAll(sub));
    }

    // ─────────────────────────────────────────
    // 5. HashMap 实战
    // ─────────────────────────────────────────
    static void mapUsage() {
        System.out.println("\n===== HashMap 实战 =====");

        Map<String, Integer> scores = new HashMap<>();

        // put / get / containsKey / size / remove
        scores.put("Alice", 90);
        scores.put("Bob",   85);
        scores.put("Carol", 92);
        scores.put("Dave",  85);
        System.out.println("scores: " + scores);
        System.out.println("Alice 分数: " + scores.get("Alice"));
        System.out.println("Eve 分数(默认0): " + scores.getOrDefault("Eve", 0));
        scores.remove("Dave");
        System.out.println("remove Dave 后: " + scores);

        // entrySet 遍历（推荐，一次拿到 key+value）
        System.out.println("--- entrySet 遍历 ---");
        for (Map.Entry<String, Integer> e : scores.entrySet()) {
            System.out.printf("  %-8s -> %d%n", e.getKey(), e.getValue());
        }

        // 按 value 降序排序 → 转成 List<Entry> 再 sort
        System.out.println("--- 按分数降序 ---");
        List<Map.Entry<String, Integer>> entries = new ArrayList<>(scores.entrySet());
        entries.sort(Map.Entry.<String, Integer>comparingByValue().reversed());
        for (Map.Entry<String, Integer> e : entries) {
            System.out.println("  " + e.getKey() + ": " + e.getValue());
        }

        // 找 value 最大的 key（面试常考）
        String topStudent = Collections.max(
            scores.entrySet(),
            Map.Entry.comparingByValue()
        ).getKey();
        System.out.println("最高分学生: " + topStudent);

        // computeIfAbsent：key 不存在时才计算并插入
        scores.computeIfAbsent("Eve", k -> 78);
        scores.computeIfAbsent("Alice", k -> 0);  // Alice 已存在，不覆盖
        System.out.println("computeIfAbsent 后: " + scores);
    }

    // ─────────────────────────────────────────
    // 6. Map 分组统计（computeIfAbsent 经典用法）
    // ─────────────────────────────────────────
    static void mapGrouping() {
        System.out.println("\n===== Map 分组统计 =====");

        List<Student> list = Arrays.asList(
            new Student("Alice", 22),
            new Student("Bob",   19),
            new Student("Carol", 22),
            new Student("Dave",  19),
            new Student("Eve",   22)
        );

        // 按年龄分组：Map<Integer, List<Student>>
        Map<Integer, List<Student>> byAge = new HashMap<>();
        for (Student s : list) {
            // key 不存在时自动创建新 ArrayList，然后 add
            byAge.computeIfAbsent(s.age, k -> new ArrayList<>()).add(s);
        }
        System.out.println("按年龄分组:");
        byAge.forEach((age, stus) -> System.out.println("  " + age + " 岁: " + stus));

        // 统计每个年龄段人数
        Map<Integer, Long> countByAge = new HashMap<>();
        for (Student s : list) countByAge.merge(s.age, 1L, Long::sum);
        System.out.println("各年龄人数: " + countByAge);

        // 找出人数最多的年龄
        int mostCommonAge = Collections.max(
            countByAge.entrySet(),
            Map.Entry.comparingByValue()
        ).getKey();
        System.out.println("人数最多的年龄: " + mostCommonAge);

        // ── 用 Stream + Collectors.groupingBy 更简洁（Java 8+）──
        Map<Integer, List<Student>> grouped =
            list.stream().collect(Collectors.groupingBy(s -> s.age));
        System.out.println("Stream groupingBy: " + grouped);
    }
}
