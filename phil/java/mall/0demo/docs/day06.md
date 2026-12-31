# Day6：并发基础与锁

对应学习计划第 6 天，建议 5 小时。`bash run.sh day6` 运行全部常规示例。每个主题可独立 Debug；示例有等待超时，长时间暂停所有线程可能触发超时，调试时可临时调大相关数值。

## 学习顺序

| 时长 | 类 / 主题参数 | 重点 |
| --- | --- | --- |
| 35 分钟 | `ThreadBasicsDemo` / `threads` | Thread、Runnable、Callable、start/run、Future |
| 50 分钟 | `ThreadStateDemo` / `states` | 六种状态、sleep/wait、notify 后重新竞争锁 |
| 60 分钟 | `AlternatingPrintDemo` / `alternate` | 两个线程交替打印 1–100，while 检查共享条件 |
| 45 分钟 | `ReentrantLockDemo` / `locks` | 可重入、公平配置、tryLock、finally 解锁 |
| 对比实验 | `CounterRaceDemo` / `counter` | 丢失更新、同一把锁保护完整读改写 |
| 60 分钟 | `ProducerConsumerDemo` / `producer` | 有界缓冲区、两个 Condition、FIFO |
| 35 分钟 | `VolatileDemo` / `volatile` | 可见性与原子性区别 |
| 15 分钟 | 修改与验收 | 独立解释代码为什么不会漏通知或超容量 |

运行格式例如 `bash run.sh day6 producer`。源码包为 `com.phil.learning.day06`。

## 线程与状态

Thread 是运行任务的线程载体，Runnable 描述没有直接返回值的任务，Callable 可以返回结果并声明异常。调用 start 才启动新线程；直接调用 run 是当前线程执行普通方法。一个 Thread 对象只能启动一次。Future.get 等待结果，也能把工作任务的异常通过 ExecutionException 传给等待者。

| 状态 | 本例中的触发方式 |
| --- | --- |
| NEW | 创建 Thread，尚未 start |
| RUNNABLE | volatile/原子读取控制的自旋循环 |
| BLOCKED | 等待取得 synchronized 的监视器锁 |
| WAITING | 无超时的 Object.wait |
| TIMED_WAITING | Thread.sleep；也包括带超时的等待操作 |
| TERMINATED | run 已结束 |

RUNNABLE 不等于时刻都在 CPU 上执行，它也包括等待系统调度的情况。BLOCKED 是 Java 监视器锁竞争状态，不是“所有等待”的总称；ReentrantLock 的竞争等待通常通过线程停放表现为 WAITING/TIMED_WAITING。状态查询是瞬时结果，本例使用独立信号控制步骤，不靠轮询状态来驱动业务逻辑。

sleep 不释放已持有的监视器锁。wait 必须在持有该对象监视器时调用，会释放该对象的监视器锁，返回前必须重新取得它。notify/notifyAll 也要求持有同一个监视器，通知后不会立即释放锁。若持有其他锁，wait 不会顺便释放所有锁。

ThreadStateDemo 先让 waiter 进入 WAITING，再在主线程持锁时 notifyAll，观察它变为 BLOCKED；释放主线程的锁后 waiter 才能继续。sleep 示例用中断提前结束长 sleep，正常运行无需等待 30 秒。

## synchronized 与交替打印

synchronized 在进入时获取相应监视器，退出时自动释放；它也可重入。实例同步方法使用当前对象作为锁，静态同步方法使用相应 Class 对象作为锁；同名字段或相同代码不会自动让不同对象共用同一把锁。

AlternatingPrintDemo 用一个 monitor 保护 next 和输出列表。奇数线程只在 next 为奇数时输出，偶数线程只在 next 为偶数时输出。条件不满足用 while 等待，防止虚假唤醒或别的线程先改变条件。读取条件、修改 next 和通知都在同一把锁内，避免“检查后尚未等待时通知已经丢失”的错误结构。最后一次输出后仍通知所有等待者，使另一线程能看到 next 已超过 100 并退出。

通过源码断点观察共享变量，每次只允许一个线程进入临界区；暂停线程时不要依据偶然输出先后来推断锁的公平性。锁对象应有稳定身份，不要随意锁字符串常量、包装类缓存对象或可被替换的字段。

传统面试资料常讲偏向锁、轻量级锁、重量级锁。HotSpot 的这些策略是版本相关的实现细节，不是 synchronized 的语言语义。偏向锁自 JDK15 默认关闭并被弃用，本工程 JDK17 不应把“新对象一定先偏向”当作实际默认流程。示例验证互斥、重入和等待机制，没有读取 Mark Word，也不声称观测到了具体锁升级过程。

## 共享计数器：不加锁与加锁的对比

运行 `bash run.sh day6 counter`，或直接 Debug `CounterRaceDemo.main`。

第一组把 `count++` 展开为“读取旧值 → 加一 → 写回”，用屏障安排两个线程先读到 0，再分别写回 1。两次累加的结果是 1，另一次更新被覆盖。屏障用于稳定展示一种可能的执行交错；普通不加锁的程序并非每次运行都会得到错误结果，这个实验也不用于证明可见性问题。

第二组使用 `synchronized (lock)` 包住完整的读取、计算和写回。所有线程共享同一个 `LockedCounter` 和同一把锁，一次只允许一个线程执行更新。先取得锁的线程把 0 改成 1，后取得锁的线程把 1 改成 2；编号不决定取得锁的先后。读取方法也使用同一把锁。第三组验证四个线程各加 10000 次，最终结果为 40000。

断点可设在无锁部分的 `int previous = counter.count`，以及加锁部分的 `int previous = count`。调试建议只暂停当前线程，避免所有线程同时暂停后触发等待超时。不要把第一组的屏障移入同步块：一个线程持锁等待另一个到达屏障，另一个却无法取得锁，就无法继续。

锁必须覆盖整个读改写；只锁写回仍可能使用过期的旧值。每次调用临时 `new Object()` 当锁也无法让线程互斥。`volatile` 能提供可见性，但不能把 `count++` 变成原子操作。

## ReentrantLock 与 Condition

| 能力 | synchronized | ReentrantLock |
| --- | --- | --- |
| 自动释放 | 离开同步块自动释放 | 必须在 finally 中 unlock |
| 可重入 | 支持 | 支持，可观察 holdCount |
| 公平配置 | 无显式公平参数 | 可指定 fair，仍受实际调度影响 |
| 获取锁的限时/中断 | 进入监视器无同等 API | tryLock(timeout)、lockInterruptibly |
| 条件等待 | 对象的 wait/notifyAll | 可以为同一把锁创建多个 Condition |

公平锁通常优先考虑等待较久的获取者，但不是全局线程调度的严格先来先服务承诺；不带超时的 tryLock 还可能插队。只在成功取得锁后调用 unlock，一次成功重入对应一次解锁。

ProducerConsumerDemo 用容量为 3 的 ArrayDeque 保存数据。notFull 等待有空位，notEmpty 等待有数据；awaitNanos 暂时释放 lock，返回前重新取得锁，signalAll 只是通知继续检查条件。消费 20 个元素后校验从 1 到 20 的 FIFO 次序和最大缓冲大小。有限任务使示例有明确结束条件；真实生产者消费者还需要明确关闭、取消或结束标记的协议。

## volatile 的边界

volatile 写与后续符合内存模型关系的 volatile 读提供可见性和相关有序性，适合停止标记或某些安全发布模式。它不能替代所有互斥，更不能让一组字段的业务更新变为事务。所谓“禁止重排序”有具体内存模型边界，不等于所有指令都禁止调整。

VolatileDemo 的 worker 读取 stop，主线程写 true 后退出。普通非 volatile 字段没有同等同步保证，但数据竞争不意味着每次运行必定挂住；本例不会用一个可能永不退出的无同步循环作为默认实验。

计数部分把 count++ 展开为读取、计算、写入，再让两个线程先读取相同的 0，之后都写 1，稳定证明即便每次读写有 volatile 语义，组合累加仍非原子。屏障自身具有同步语义，这个反例用于证明原子性缺失，不能用来证明普通字段的可见性。计数可改用 AtomicInteger、锁或 Day2 的原子 merge 模式。

## 修改与验收

1. 将交替打印范围改为 1–20，先预测退出时如何唤醒最后一个等待者。若把 while 换为 if，解释为什么会引入错误。
2. 将缓冲容量改成 1 或 5，核对顺序和最大元素数；为缓冲区设计生产结束的显式关闭协议。
3. 把限时 tryLock 改为 lockInterruptibly，用中断取消等待，确保每次成功取锁都正确释放。
4. 将 volatile 计数改为 AtomicInteger.incrementAndGet，核对两次累加结果；说明 stop 标记和计数器为何需要不同机制。

验收：能画六种状态的典型转换，解释 wait 与 sleep、通知与释放锁的区别，说明 synchronized 与 Lock 的使用边界，讲清 volatile 不保证原子性。

版本参考：[JEP 374：默认关闭并弃用偏向锁](https://openjdk.org/jeps/374)。
