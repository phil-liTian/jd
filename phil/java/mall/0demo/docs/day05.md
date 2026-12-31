# Day5：GC、内存泄漏与 OOM

对应学习计划第 5 天，建议 4 小时。`bash run.sh day5` 运行引用、有限缓存保留与收集器观察。故障实验需要单独选择主题，每种故障都发生在有内存上限的子 JVM，父 JVM 校验预期错误后继续。

## 学习安排

| 时长 | 类 / 命令 | 学习产出 |
| --- | --- | --- |
| 45 分钟 | `ReferenceDemo` / `bash run.sh day5 references` | 强引用、弱引用、引用队列、可达性 |
| 45 分钟 | `CollectorDemo` / `bash run.sh day5 collectors`，结合 Day4 小堆 GC | G1 回收阶段与日志，CMS 的历史定位 |
| 60 分钟 | `MemoryLeakDemo` / `bash run.sh day5 leak-observe` | 导出快照，在 MAT 中找到保留链 |
| 60 分钟 | `OomLab` 的四种显式实验 | 区分 heap、direct、metaspace 与栈溢出 |
| 30 分钟 | 下方排查表与口述验收 | 整理故障定位顺序 |

## 可达性与回收

GC 从根沿引用链分析对象是否仍可达。相互引用的对象如果整体从根不可达，也可以被回收；不能把 GC 简化为引用计数。强引用保留对象，弱引用不阻止符合相应条件的回收。引用清除和入队的时机可以不同。

示例主动请求 System.gc 后打印当前 weak.get 和引用队列状态，但不要求每次结果一致。System.gc 可被忽略、禁用或延后，WeakReference 也不是线程通信机制。软引用通常在内存压力下受特殊处理；幻象引用用于回收通知等生命周期处理，其 get 不提供被引用对象。最终化机制不应作为及时释放资源的手段，资源管理应优先使用 try-with-resources 等显式机制。

G1 把堆划为 Region，涉及年轻代回收、并发标记、混合回收等。部分阶段仍会暂停应用线程；暂停目标不等于绝对不会超过目标。Minor/Full 的通俗分类需要结合具体收集器日志理解，不能把每一次老年代参与的回收都叫 Full GC。CMS 已在 JDK14 移除，JDK17 无法启用，它的并发标记与碎片问题仅作为历史知识学习。

## 内存泄漏与快照

MemoryLeakDemo 将已经结束的请求数据保留在静态 Map 中。对象仍从根可达，GC 不能自动判断“业务已经不需要它”。这里有限保留 8 个 256 KiB 数组，避免让普通运行无限增长；清理引用后对象才变为可回收。

在终端一执行：

```bash
bash run.sh day5 leak-observe
```

在终端二进入 `0demo`，用实际 PID 替换 12345，在 20 秒观察窗口内执行：

```bash
jcmd 12345 GC.heap_dump target/day05-leak.hprof
# 也可以练习传统工具：输出文件使用另一个名字
jmap -dump:live,format=b,file=target/day05-leak-jmap.hprof 12345
```

堆导出可能触发回收和暂停，观察期间仍保留的缓存数据不会被这次回收删除。文件已存在时使用一个新文件名。使用 MAT 打开自己的快照，在 Histogram 中查看 byte[]，通过 Dominator Tree 和 Paths to GC Roots 查找 `MemoryLeakDemo.CACHE -> HashMap -> 节点 -> byte[]` 的保留链，比较 retained heap 与 shallow heap。MAT 是外部工具，本工程没有自动安装，也没有代替你完成交互分析。

原计划提到的 jhat 已在 JDK9 移除；JDK17 使用 jcmd/jmap 生成快照，再用 MAT 等工具分析。对象数量大不一定就是泄漏，应结合业务存活期、增长趋势与保留链判断。内存泄漏可能最终导致 OOM，但 OOM 也可能只是合理数据量超过内存预算。

## 独立故障实验

```bash
bash run.sh day5 heap-oom
bash run.sh day5 direct-oom
bash run.sh day5 metaspace-oom
bash run.sh day5 stack-overflow
```

| 实验 | 子 JVM 关键限制 | 制造方式 / 预期结果 |
| --- | --- | --- |
| heap-oom | `-Xmx32m` | 持有越来越多 byte[]，Java heap space；自动生成堆快照 |
| direct-oom | `-XX:MaxDirectMemorySize=4m` | 持有多个直接缓冲区，direct buffer memory |
| metaspace-oom | `-XX:MaxMetaspaceSize=16m`、堆 64 MiB | 多个加载器重复定义并保留类，Metaspace |
| stack-overflow | `-Xss256k` | 无终止条件递归，StackOverflowError |

父进程限时 25 秒等待，检查错误类型对应的标记和子进程退出码；发生其他错误会使实验失败。heap-oom 的快照路径打印为系统临时目录下的唯一文件名，可用 MAT 自行打开，分析持有链。直接内存和元空间故障不能只靠 Java 堆的 used 判断，必须看对应内存区域和本地内存信息。

OomLab 中捕获 Error 仅为教学核对和子进程退出，不代表业务程序可以靠捕获 OOM 正常恢复。普通递归耗尽线程栈是 StackOverflowError；无法创建新线程也可能因本地资源不足得到 OOM，它与 Java heap space 是不同故障。

## 排查与验收

| 症状 | 先观察 | 常见下一步 |
| --- | --- | --- |
| Java heap space | 堆上限、GC 日志、对象数量与增长 | 快照、保留链、缓存上限、大批量读取 |
| Metaspace | 类数量、加载器数量、元空间上限 | 动态生成类、加载器引用、类卸载 |
| direct buffer memory | 直接缓冲池统计、直接内存上限 | 缓冲区生命周期、IO 框架配置、本地内存 |
| StackOverflowError | 线程栈与重复调用链 | 终止条件、递归深度、迭代替代 |
| GC 频繁但对象数稳定 | 分配速率与回收后使用量 | 短命对象压力、堆大小、收集器配置 |

练习：减少缓存保留的元素并比较快照；把引用清理前后的业务存活期写清；解释为什么只调大 Xmx 无法直接解决元空间或直接内存上限。验收时能区分可达、泄漏、溢出和回收，能自己导出快照并指出具体保留链。

版本参考：[JEP 363：移除 CMS](https://openjdk.org/jeps/363)、[JEP 241：移除 jhat](https://openjdk.org/jeps/241)。
