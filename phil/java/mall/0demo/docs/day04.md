# Day4：JVM 基础

对应学习计划第 4 天，建议 4 小时。先运行 `bash run.sh day4`。常规示例有限分配并立即退出；`observe` 模式保持存活 20 秒，方便另开终端诊断。

## 学习顺序与入口

| 时长 | 类 / 命令 | 断点或产出 |
| --- | --- | --- |
| 50 分钟 | `JvmMemoryDemo` / `bash run.sh day4 memory` | inspect 的调用栈、局部变量和堆/非堆指标 |
| 60 分钟 | `ClassLoadingDemo` / `bash run.sh day4 loaders` | loadClass、defineClass、LoadedType 静态初始化块 |
| 40 分钟 | `ObjectCreationDemo` / `bash run.sh day4 objects` | 父类构造方法、子类字段初始化、子类构造方法体 |
| 50 分钟 | `GcAllocationDemo` / `bash run.sh day4 gc` | 配合小堆与 GC 日志观察回收 |
| 40 分钟 | `DiagnosticsDemo` / `bash run.sh day4 observe` | 用 jps/jstat/jcmd 查看真实进程 |

## 内存与对象

| 区域 | 主要用途 | 共享范围 |
| --- | --- | --- |
| 堆 | 对象和数组的主要分配区域 | 线程共享 |
| 虚拟机栈 | 方法栈帧、局部变量、操作数栈等 | 每线程 |
| 程序计数器 | 当前线程执行位置的逻辑记录 | 每线程 |
| 本地方法栈 | 支持本地方法调用 | 每线程 |
| 方法区 | 类结构、常量、方法等运行期信息的规范概念 | 线程共享 |

HotSpot17 的类元数据主要位于本地内存中的元空间。方法区是规范概念，元空间是实现机制；非堆管理指标也不等同于所有本地内存。字符串对象和通常的静态字段值不能简单画成“全部在元空间”。引用变量、被引用对象与类元数据应区分。

可先用“栈帧里的引用指向堆对象”理解源码，但 JIT 可能内联调用、进行逃逸分析或消除分配，这个入门图景不是每个对象最终都真实占据某块堆空间的保证。MemoryMXBean 给出的是运行时指标，不是精确对象布局。

对象创建示例展示：对象字段先取得默认值，然后执行父类构造及相应初始化，再执行子类字段初始化器和子类构造方法体。字段默认值中的 quantity 为 0、name 为 null；执行子类初始化器后 quantity 为 1。父类构造方法里的强制转换只是为了观察这个过程，业务代码应避免暴露未完成构造的 this 或调用可重写方法。

对象物理布局可概括为对象头、实例字段、对齐填充。对象头布局、压缩指针和对齐取决于具体 JVM 与启动参数；这里没有使用第三方布局工具，因此不声称已经测量出精确字节数。identityHashCode 也不是内存地址。

## 类加载、链接与初始化

```text
请求加载类
  -> 正常 loadClass：已加载检查 -> 父加载器委派 -> 必要时本加载器 findClass
  -> defineClass 建立类定义
  -> 链接：验证、准备、解析（部分解析可延后）
  -> 初始化：执行相应静态初始化逻辑
  -> 创建实例并执行构造链
```

应用类加载器的父加载器通常是平台类加载器，之后是启动加载器。启动加载器没有普通 Java ClassLoader 实例，所以 String.class.getClassLoader() 返回 null。不能据此认为 String “没有被加载”。

`Class.forName(name, false, loader)` 加载类但不主动要求初始化；`true` 要求初始化。静态初始化通常只针对同一个定义加载器中的同一个类执行一次，再运行同一 JVM 中的示例可能不会再次打印。类的完整类型身份由类名和定义加载器共同决定。

`TargetFirstLoader` 对一个目标类使用子加载器优先策略，其余类型仍走正常父委派。相同名字与字节被两个加载器定义后，Class 不同，父加载器定义的 LoadedType 不能直接接收子加载器定义的对象。插件隔离、容器和 JDBC SPI 使用上下文类加载器等场景可帮助理解加载边界；“双亲委派”是常见策略，不是每个自定义加载器不可改变的硬性实现。

## 小堆观察年轻代回收

先编译，再用明确的小堆启动：

```bash
bash run.sh compile
java -Dfile.encoding=UTF-8 -Xms32m -Xmx32m -XX:+UseG1GC -Xlog:gc \
  -cp target/classes com.phil.learning.day04.GcAllocationDemo
```

示例循环累计分配约 100 MiB，但轮转数组只保留约 2 MiB。旧数组变为不可达后可被回收。小堆更容易触发 G1 的年轻代回收；根据实际日志观察，不把 System.gc 当作必然触发某种回收的操作。GC 的发生时机与具体收集器、堆配置相关。

## 诊断练习

终端一执行 `bash run.sh day4 observe`，记录打印的 PID。终端二用实际 PID 替换下方的 12345：

```bash
jps -l
jstat -gcutil 12345 1000 5
jcmd 12345 VM.flags
jcmd 12345 GC.heap_info
jcmd 12345 Thread.print
```

命令需要针对仍在运行、当前用户可访问的 JVM；20 秒结束后旧 PID 就失效。JDK 自带工具在不同版本下的选项可用 `jcmd 12345 help` 查看。学习时可以在 IDEA 暂停普通示例并观察调用栈；不要把一条诊断命令的瞬时输出当作长期趋势。

验收：自己画出线程私有与共享区域，解释 Class.forName 的 initialize 参数，说明类名相同为何可能不能转换，画出对象初始化顺序；区分递归耗尽栈的 StackOverflowError 和无法满足内存分配的 OutOfMemoryError。Day5 提供两者的独立故障实验。
