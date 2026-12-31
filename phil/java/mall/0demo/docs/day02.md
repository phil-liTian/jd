# Day2：集合框架

对应 `P5_Java开发30天学习计划.csv` 第 2 天。目标是理解常用集合的结构、选择依据和线程安全边界，并完成三个实战任务：HashMap 词频统计、List 增删查改对比、ConcurrentHashMap 多线程计数。示例使用本工程的 Java 17，无需第三方依赖。

## 四小时学习安排

| 时间 | 学习与操作 | 当段产出 |
| --- | --- | --- |
| 0:00–0:50 | 运行 `lists`，阅读 ArrayList 的 add/grow 和 LinkedList 的 node/linkBefore | 写出两种 List 操作复杂度，观察数组扩容与节点链接 |
| 0:50–1:50 | 运行 `words`、`hashmap`，阅读 HashMap 的 putVal/resize/treeifyBin/getNode | 完成词频统计，画出数组、链表、红黑树结构和扩容分流 |
| 1:50–2:20 | 运行 `sets`，阅读 HashSet.add 与 TreeMap.put | 用 Day1 User 去重，完成有序 key 与范围查询 |
| 2:20–3:20 | 运行 `concurrent`，阅读 ConcurrentHashMap 的 putVal/merge/computeIfAbsent | 复现丢失更新，对比两种正确累加方式 |
| 3:20–4:00 | 独立修改练习，脱离源码回答验收问题 | 留下一份自己的集合选型表和口述答案 |

## 运行与断点

在 `0demo` 目录执行：

```bash
bash run.sh day2
bash run.sh day2 lists
bash run.sh day2 words
bash run.sh day2 hashmap
bash run.sh day2 sets
bash run.sh day2 concurrent
```

源码在 `src/main/java/com/phil/learning/day02/`。IDEA 可直接运行各类的 `main`，或在 `Day02Main` 的 Program arguments 填主题名。源码的「断点」注释给出了观察位置。

| 类 | 观察重点 |
| --- | --- |
| `ListComparisonDemo` | `elementData.length`、`size`、LinkedList 的 `first/last`、`modCount` 与迭代器的 `expectedModCount` |
| `WordFrequencyDemo` | `counts.merge` 前后的单词与次数；默认结果 java=3、and=2、redis=2、mysql=1 |
| `HashMapStructureDemo` | `map.table`、`threshold`；冲突示例 `tree.table[1]` 与 `small.table[1]` 的节点类型 |
| `SetAndTreeMapDemo` | `User.hashCode/equals`；比较器返回 0 时 TreeMap 如何覆盖旧值 |
| `ConcurrentCountingDemo` | 两个线程读到同一个旧值；`merge` 和 `LongAdder` 最终各得到 40000 |

调试 HashMap 时，IDEA 的集合视图可能只显示 key/value；切换到原始字段视图查看 `table`。本例无需反射或 `--add-opens`。使用 Step Into 进入 JDK 方法时，若被默认过滤跳过，可使用 Force Step Into；确认 IDEA 已关联本地 JDK 源码。

编译后也可以直接运行并传入自定义英文文本：

```bash
java -Dfile.encoding=UTF-8 -cp target/classes com.phil.learning.day02.WordFrequencyDemo "Java java Redis!"
java -Dfile.encoding=UTF-8 -cp target/classes com.phil.learning.day02.Day02Main concurrent
```

## ArrayList 与 LinkedList

ArrayList 用数组保存引用，`size` 是元素数量，数组长度是容量。Java 17 默认构造时尚未分配常规容量，第一次添加元素通常分配容量 10；满了之后通常增长到原容量的约 1.5 倍，但如果最低所需容量更大，就按需求调整。因此不要将「每次严格乘 1.5」当作完整规则。扩容会分配新数组并复制元素。可以通过初始容量或 `ensureCapacity` 预留空间；删除元素通常不会自动缩小数组，`trimToSize` 才会主动收缩。

LinkedList 是双向链表，节点含 `item/prev/next`。`node(index)` 根据索引位置从头或尾遍历。链表的插入删除只有在已经定位节点或操作两端时才是 O(1)；`add(index, value)`、`remove(index)` 还包含定位成本。每个节点的对象和引用也带来额外内存开销。

| 操作 | ArrayList | LinkedList |
| --- | --- | --- |
| `get(index)` / `set(index, value)` | O(1) | O(n)，先找节点 |
| 尾部 `add(value)` | 均摊 O(1)，扩容那次 O(n) | O(1)，已有尾节点 |
| 头部插入或删除 | O(n)，移动后续元素 | O(1) |
| 按索引在中间插入或删除 | O(n)，移动元素 | O(n)，定位节点后链接修改 O(1) |
| 用已定位的 ListIterator 插入或删除 | 通常 O(n)，移动元素 | O(1)，不含最初定位成本 |
| 用迭代器完整遍历 | O(n) | O(n) |
| 循环 `get(i)` 完整遍历 | O(n) | O(n²) |

日常以查询、顺序遍历、尾部追加为主时，优先考虑 ArrayList。双端队列通常还应考虑 ArrayDeque。选型不能只凭「链表增删快」这句话。

`List<Integer>.remove(1)` 删除索引 1，`remove(Integer.valueOf(1))` 删除值 1。遍历时删除元素使用 `Iterator.remove` 或 `removeIf`。fail-fast 的 ConcurrentModificationException 是尽力检测结构修改的机制，单线程也可能触发；它不提供线程安全保证，不能用是否抛异常判断并发访问是否安全。

示例打印的遍历耗时仅用于直观观察，不是正式基准；没有充分预热和隔离 JIT、GC 等因素，也不应要求每次测量某一种一定更快。判断结构复杂度以操作过程为依据。

## HashMap：结构、冲突、扩容

Java 17 HashMap 的主体是桶数组，每个桶可以为空、包含单个节点、链表或红黑树。节点保存扰动后的 hash、key、value 和 next；树节点额外保存树关系，仍保留遍历链接。

```text
table（长度为 2 的幂）
  [0] -> null
  [1] -> Node(key=A) -> Node(key=B) -> null
  [2] -> TreeNode（红黑树）
  ...

key.hashCode()
  -> h ^ (h >>> 16)
  -> (table.length - 1) & hash
  -> 找桶；检查 hash，再比较引用/equals
```

哈希冲突是不同 key 落入同一个桶，并不意味着 key 相等。`"Aa"` 和 `"BB"` 的 hashCode 相同但 equals 为 false，仍可存储为两个条目。相等 key 再次 put 会覆盖值，size 不增长；参与 equals/hashCode 的字段在插入后应保持稳定。`MutableKey` 示例说明修改 id 会使查找进入不同的桶，即使 Map 中仍保存原对象也可能查不到。

默认负载因子是 0.75。默认构造的 Map 第一次 put 分配长度 16，扩容阈值 12，第 13 个新条目触发扩容为 32，阈值变为 24。容量不是 size，也不是构造参数所代表的可容纳条目数量；`new HashMap<>(64)` 的默认负载因子阈值通常为 48，首次插入才分配表。

容量按 2 倍扩展后，节点用已有的扰动 hash 与旧容量做按位与：`hash & oldCapacity` 为 0 时留在原索引，否则去 `原索引 + oldCapacity`。因此不必重新调用每个 key 的 hashCode。一般 put/get 平均可视为 O(1)，扩容本身 O(n)。

源码中的树化阈值 `TREEIFY_THRESHOLD=8`，最低树化表容量 `MIN_TREEIFY_CAPACITY=64`。在本例逐个 put 新冲突 key 的路径中，向已有 8 个节点的链表加入第 9 个节点时触发树化检查：容量 64 的 Map 转为树；默认容量的 Map 优先扩容到 32，该桶仍为链表。阈值不是「size 超过 8 就全 Map 树化」。

`UNTREEIFY_THRESHOLD=6` 主要用于扩容拆分树桶时判断退化；删除时是否退化还与树形有关，不应简单记成「删除到 6 就一定转链表」。红黑树保持平衡，适合按顺序比较 key 的树桶可以将查找控制在 O(log k)，k 为桶内节点数；全部 hash 相同且 key 缺少可用比较顺序时，树查找可能需要搜索多条分支，不要把任何碰撞情况都承诺为严格 O(log k)。示例 CollisionKey 实现 Comparable，使观察更清楚。

HashMap 允许一个 null key 和 null value，不保证遍历顺序。get 返回 null 可能代表没有 key，也可能代表已存入 null，应结合 containsKey 判断。

## HashSet 与 TreeMap

HashSet 内部用 HashMap 的 key 保存元素，value 使用共享占位对象。去重依赖 hashCode 与 equals，沿用 Day1 按 id 比较的 User：两个不同对象但 id 相同，Set 只保留一个。HashSet 不保证迭代顺序；若需要按插入顺序迭代，可考虑 LinkedHashSet。

TreeMap 用红黑树按 key 的自然顺序或 Comparator 排序，常见 put/get/remove 为 O(log n)，提供 firstKey、lastKey、floorEntry、ceilingEntry 和 subMap 等接口。subMap 是原 Map 的范围视图，修改视图会影响原 Map，写入范围外的 key 会被拒绝。

TreeMap 将比较结果为 0 的 key 视为同一 key。仅按字符串长度比较会让 `Java` 与 `Go!!` 覆盖；增加字典序作为第二比较条件后可以同时保存。比较器应与 equals 保持一致，以符合 Map 的通常约定。默认自然排序不接受 null key；自定义比较器若显式支持 null，则可以支持 null key。

## HashMap 与 ConcurrentHashMap 的线程安全边界

HashMap 没有为并发修改提供同步保障。多个线程同时 put、扩容或执行读改写时，可能丢失更新或产生不一致的可见结果；不能使用它直接做共享计数器。JDK7 扩容的头插迁移曾有并发形成环链的风险，但不要把这一历史机制直接当作 Java 17 的实现解释。Java 17 的迁移方式变化并没有让 HashMap 变成线程安全集合。

学习计划中的版本演进应理解为：**JDK7 使用 Segment 分段锁；JDK8 起主要使用 CAS 与 synchronized，Java 17 延续这一设计。** Java 17 源码虽保留部分 Segment 兼容结构，但实际核心写入路径不再按 JDK7 的分段锁模型运行。

阅读 ConcurrentHashMap 源码时关注：

1. 空桶插入通常通过 CAS 竞争，只有成功者完成插入。
2. 非空桶写入通常通过 synchronized 协调同桶更新；树桶还使用 TreeBin 的内部同步机制。
3. get 通常不获取写锁，通过相应的内存可见性机制读取；这不意味着所有方法或所有场景都完全无锁。
4. 扩容中使用 ForwardingNode 指向新表，写线程可以协作迁移，读路径可以转向新表查找。
5. size 等聚合观察在并发更新中不代表全局原子快照，不能据此保证业务条件。

ConcurrentHashMap 不允许 null key/value。它保证规定的单次操作的线程安全，但 `get -> +1 -> put` 是三步组合，不是原子更新。示例让两个线程都读到 0 后再写入 1，稳定得到 1，说明即便底层 Map 安全，业务计数仍会错误。

`merge(key, 1, Integer::sum)` 将同一 key 的累加放在一次原子操作中；`computeIfAbsent(key, k -> new LongAdder()).increment()` 适合高竞争的频次统计。后一种写法不是整个 Map 级别的事务：示例保证计数期间不删除或替换 LongAdder，并等待所有线程结束后才读取 sum。并发更新中的 sum 不是原子快照，若需要每次递增都取得精确的顺序值，可考虑 AtomicLong。

merge/compute 系列的回调应短小，不在其中做慢 IO 或递归修改相关映射。单线程 HashMap 的 merge 与 ConcurrentHashMap 的原子 merge 不能混为一谈。示例用 Future 等待任务，也传播工作线程中的异常；线程池在结束时关闭。

## 自己修改练习

1. 词频统计换一段含大小写、多个标点和空白的英文文本，先手算结果。加上 Top3 输出；相同次数按字典序排序。当前分词规则只接受英文字母，中文与带撇号单词需另行明确规则。
2. 将 List 元素增加到 10000，预测按索引遍历与迭代遍历的变化。加入头部增删操作，再用代码过程解释定位、移动数组和修改链接的成本，不只比较耗时。
3. 把树化示例的 `new HashMap<>(64)` 改成默认构造，在第 9、10、11 次插入后观察表长度与节点类型；写出为什么会先扩容。
4. 将 CollisionKey.hashCode 改为返回 id，观察桶分布。根据旧容量 16，手算 hash 为 1、17、33、49 的元素扩到 32 后的索引。
5. 在 HashSet 中加入两个 id 不同但昵称相同的 User，说明为什么不会去重。给 TreeMap 增加倒序排序和一个范围查询。
6. 修改计数线程数和每线程次数，让 merge 与 LongAdder 都达到 `线程数 × 次数`。尝试每个线程分别统计 java/redis 两个 key，独立核对每个结果。调试并发反例时暂停所有线程可能触发屏障超时，可临时调大 await 的超时。

## 验收问题

- 能画出 HashMap 的桶数组、冲突链表与树桶，解释扰动 hash 和索引计算吗？
- 默认容量 16、负载因子 0.75，第几个不同 key 触发扩容？已有 key 覆盖是否触发同样的 size 增长？
- 为什么容量使用 2 的幂？扩容后某节点为什么只去原桶或原桶加旧容量？
- 为什么树化还要判断容量？什么时候优先扩容？
- 为什么 LinkedList 按索引插入不一定比 ArrayList 快？为什么不用 get(i) 遍历 LinkedList？
- HashSet 按什么规则去重？TreeMap 又按什么规则判断相同 key？
- HashMap 的线程不安全会影响哪些操作？ConcurrentHashMap 为什么仍可能出现错误的 get + put 计数？
- 能说明 CAS、桶级 synchronized 与协作扩容的作用，以及 LongAdder 的读取边界吗？

三个实战任务可运行、词频可手工核对、并发计数校验通过，并能脱离源码解释以上问题，即完成当天目标。源码阅读以本地 Java 17 的 java.util.ArrayList、LinkedList、HashMap、HashSet、TreeMap，以及 java.util.concurrent.ConcurrentHashMap 为准；实现细节与 API 保证需要区分。
