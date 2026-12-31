import java.util.*;

/**
 * 示例6：集合框架 —— List / Set / Map / Collections
 */
public class F_Collections {
    public static void main(String[] args) {
        listDemo();
        setDemo();
        mapDemo();
        collectionsDemo();
    }

    // ─────────────────────────────────────────
    // 1. List：有序、可重复
    // ─────────────────────────────────────────
    static void listDemo() {
        System.out.println("===== List =====");

        // ArrayList：底层数组，随机访问 O(1)，中间插/删 O(n)
        List<String> arr = new ArrayList<>(Arrays.asList("banana", "apple", "cherry", "apple"));
        arr.add("date");
        arr.add(1, "avocado");   // 指定位置插入
        arr.remove("apple");     // 删除第一个匹配项
        arr.remove(0);           // 按索引删除
        System.out.println("ArrayList: " + arr);
        System.out.println("get(0): " + arr.get(0));
        System.out.println("size: " + arr.size());
        System.out.println("contains 'cherry': " + arr.contains("cherry"));
        System.out.println("indexOf 'cherry': " + arr.indexOf("cherry"));

        // LinkedList：底层双向链表，首尾操作 O(1)，随机访问 O(n)
        // 同时实现 Deque，可用作栈/队列
        LinkedList<String> ll = new LinkedList<>(arr);
        ll.addFirst("first");
        ll.addLast("last");
        System.out.println("LinkedList peek: " + ll.peekFirst());
        ll.pollFirst();          // 取出并删除头部
        System.out.println("LinkedList after poll: " + ll);

        // 遍历方式
        System.out.println("--- 遍历 ---");
        // 1) 普通 for（只适合有索引的 List）
        for (int i = 0; i < arr.size(); i++) System.out.print(arr.get(i) + " ");
        System.out.println();
        // 2) 增强 for（任何 Iterable）
        for (String item : arr) System.out.print(item + " ");
        System.out.println();
        // 3) Iterator（遍历中需要删除时必须用 iterator.remove()）
        Iterator<String> it = arr.iterator();
        while (it.hasNext()) {
            String item = it.next();
            if (item.equals("cherry")) it.remove(); // 安全删除
        }
        System.out.println("iterator remove 'cherry': " + arr);
        // 4) forEach + lambda
        arr.forEach(item -> System.out.print(item + " "));
        System.out.println();
    }

    // ─────────────────────────────────────────
    // 2. Set：无序、不重复
    // ─────────────────────────────────────────
    static void setDemo() {
        System.out.println("\n===== Set =====");

        // HashSet：底层 HashMap，O(1) 增删查，无序
        // 去重原理：先比 hashCode()，相同再比 equals()
        // 自定义对象必须同时重写这两个方法，否则无法正确去重
        Set<String> hs = new HashSet<>();
        hs.add("apple");
        hs.add("banana");
        hs.add("apple");  // 重复，不会加入
        hs.add(null);     // HashSet 允许一个 null
        System.out.println("HashSet: " + hs);
        System.out.println("size: " + hs.size());  // 3，去掉重复的 apple
        System.out.println("contains 'banana': " + hs.contains("banana"));

        // LinkedHashSet：保留插入顺序
        Set<String> lhs = new LinkedHashSet<>(Arrays.asList("c", "a", "b", "a"));
        System.out.println("LinkedHashSet (有序): " + lhs);

        // TreeSet：按自然序（或 Comparator）排序，O(log n)
        Set<Integer> ts = new TreeSet<>(Arrays.asList(5, 3, 8, 1, 3));
        System.out.println("TreeSet (排序): " + ts);

        // 用 Set 对 List 去重
        List<Integer> withDups = Arrays.asList(1, 2, 2, 3, 1, 4);
        List<Integer> deduped = new ArrayList<>(new LinkedHashSet<>(withDups));
        System.out.println("去重后(保序): " + deduped);
    }

    // ─────────────────────────────────────────
    // 3. Map：键值对，键唯一
    // ─────────────────────────────────────────
    static void mapDemo() {
        System.out.println("\n===== Map =====");

        // HashMap：底层数组+链表+红黑树（Java8+），O(1) 均摊，无序，允许 null 键/值
        Map<String, Integer> map = new HashMap<>();
        map.put("apple", 3);
        map.put("banana", 5);
        map.put("cherry", 2);
        map.put("apple", 10);  // 键已存在，覆盖旧值
        System.out.println("HashMap: " + map);

        // get / getOrDefault / containsKey / containsValue
        System.out.println("get 'banana': " + map.get("banana"));
        System.out.println("getOrDefault 'grape': " + map.getOrDefault("grape", 0));
        System.out.println("containsKey 'cherry': " + map.containsKey("cherry"));

        // putIfAbsent / merge / computeIfAbsent（常用于计数/分组）
        map.putIfAbsent("apple", 99);  // 已存在，不覆盖
        map.merge("banana", 1, Integer::sum); // banana = 5+1 = 6
        System.out.println("merge 后: " + map);

        // 词频统计惯用法
        String[] words = {"a", "b", "a", "c", "b", "a"};
        Map<String, Integer> freq = new HashMap<>();
        for (String w : words) freq.merge(w, 1, Integer::sum);
        System.out.println("词频: " + freq);

        // 遍历方式（entrySet 是主流，性能最好）
        System.out.println("--- Map 遍历 ---");
        // 1) entrySet（同时拿 key 和 value，推荐）
        for (Map.Entry<String, Integer> entry : map.entrySet()) {
            System.out.println("  " + entry.getKey() + " -> " + entry.getValue());
        }
        // 2) keySet（需要再 get，有额外开销）
        for (String key : map.keySet()) System.out.print(key + " ");
        System.out.println();
        // 3) values
        for (int v : map.values()) System.out.print(v + " ");
        System.out.println();
        // 4) forEach lambda
        map.forEach((k, v) -> System.out.print(k + "=" + v + " "));
        System.out.println();

        // LinkedHashMap：保留插入顺序
        Map<String, Integer> lhm = new LinkedHashMap<>();
        lhm.put("z", 1); lhm.put("a", 2); lhm.put("m", 3);
        System.out.println("LinkedHashMap: " + lhm);

        // TreeMap：按 key 自然排序，O(log n)
        Map<String, Integer> tm = new TreeMap<>(map);
        System.out.println("TreeMap (key排序): " + tm);
    }

    // ─────────────────────────────────────────
    // 4. Collections 工具类
    // ─────────────────────────────────────────
    static void collectionsDemo() {
        System.out.println("\n===== Collections 工具类 =====");

        List<Integer> nums = new ArrayList<>(Arrays.asList(3, 1, 4, 1, 5, 9, 2, 6));

        // sort（自然序 / Comparator）
        Collections.sort(nums);
        System.out.println("sort: " + nums);
        Collections.sort(nums, Comparator.reverseOrder());
        System.out.println("sort 降序: " + nums);

        // max / min
        System.out.println("max: " + Collections.max(nums));
        System.out.println("min: " + Collections.min(nums));

        // reverse / shuffle
        Collections.reverse(nums);
        System.out.println("reverse: " + nums);
        Collections.shuffle(nums, new Random(42)); // 固定种子便于演示
        System.out.println("shuffle: " + nums);

        // frequency / disjoint
        List<Integer> list2 = Arrays.asList(1, 2, 3);
        System.out.println("frequency(1): " + Collections.frequency(nums, 1));
        System.out.println("disjoint: " + Collections.disjoint(nums, list2)); // 是否无交集

        // fill / nCopies / swap
        List<String> filled = new ArrayList<>(Collections.nCopies(5, "x"));
        Collections.fill(filled, "o");
        System.out.println("fill: " + filled);
        Collections.swap(filled, 0, 4);
        System.out.println("swap(0,4): " + filled);

        // unmodifiableList —— 返回只读视图
        List<Integer> readOnly = Collections.unmodifiableList(nums);
        System.out.println("unmodifiableList: " + readOnly);
        // readOnly.add(99); // 运行时抛 UnsupportedOperationException

        // synchronizedList —— 线程安全包装（粗粒度锁，高并发推荐 CopyOnWriteArrayList）
        List<Integer> synced = Collections.synchronizedList(new ArrayList<>());
        System.out.println("synchronizedList created: " + synced.getClass().getSimpleName());

        // emptyList / singleton
        List<String> empty = Collections.emptyList();
        List<String> single = Collections.singletonList("only");
        System.out.println("emptyList: " + empty + ", singleton: " + single);
    }
}
