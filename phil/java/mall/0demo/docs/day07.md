# Day7：并发工具与线程池

对应学习计划第 7 天，建议 5 小时。`bash run.sh day7` 运行全部示例。线程池和任务都在结束时清理，实际任务结果有校验；每个类也可独立运行或 Debug。

## 学习安排

| 时长 | 类 / 命令 | 产出 |
| --- | --- | --- |
| 45 分钟 | `CasAndAbaDemo` / `bash run.sh day7 cas` | CAS 循环计数、ABA 与版本戳 |
| 60 分钟 | `CoordinationDemo` / `bash run.sh day7 tools` | Latch、Barrier、Semaphore 的用途和结果 |
| 65 分钟 | `ThreadPoolDemo` / `bash run.sh day7 pool` | 七个参数、100 个任务、执行流程 |
| 45 分钟 | `RejectionPolicyDemo` / `bash run.sh day7 rejections` | 饱和时四种策略实际运行哪些任务 |
| 60 分钟 | `FixedPoolDemo` / `bash run.sh day7 fixed` | 手写池的队列、工作循环、Future、关闭 |
| 25 分钟 | 复盘与修改 | 线程池选型、容量和异常边界 |

## CAS 与 ABA

CAS 比较当前值是否仍为期望旧值，若是则原子地更新，否则返回失败。CAS 循环失败后应重新读取状态并重试，不能一直沿用过期的旧值。在激烈竞争下重试会消耗 CPU；“原子操作”不等于“一定零等待且业务多步操作都是原子的”。

示例四个线程分别累加 1000 次，校验结果为 4000。ABA 演示按固定步骤模拟两个执行者：甲读取 A；乙把 A 改为 B 再改回 A；甲仅比较值仍是 A，无法发现中间变化。AtomicStampedReference 同时比较引用与版本戳，可以拒绝旧版本；示例一次 get 同时取引用和版本，避免两个分开读取形成不一致快照。

AtomicStampedReference 比较对象引用，不调用 equals；本例用同一字符串引用确保比较行为清楚。版本戳也需正确维护，整数版本的回绕等边界要结合实际生命周期考虑。ABA 是否有害取决于业务是否在意中间状态变化，而非所有 CAS 都必须加版本。

## 三种协调工具

| 工具 | 使用目的 | 示例结果 |
| --- | --- | --- |
| CountDownLatch | 一个或多个线程等待计数降到 0；一次性 | 等待三个计算任务，平方和 14 |
| CyclicBarrier | 固定数量参与者多轮到齐后继续 | 三个参与者完成两轮集合 |
| Semaphore | 控制同时获得许可证的数量 | 四个任务最多同时进入两个 |

Latch 没有 reset；Barrier 可以再次使用，但参与者失败可能破坏屏障，需要超时和失败处理；Semaphore 的许可不绑定线程身份，必须设计好每次成功获取后的归还。本例仅在 acquire 成功后 release，验证最终许可数恢复为 2。

CountDownLatch 示例把 countDown 放在 finally，避免任务失败让等待者永远挂住。Latch 归零不代表每个任务业务成功，所以还需读取 Future，传播任务异常。工具自身建立相应同步关系，不能拿用过这些工具后的实验结果来推导“普通共享变量没有同步也安全”。

## ThreadPoolExecutor 的七个参数

| 参数 | 作用 |
| --- | --- |
| corePoolSize | 优先创建的核心线程数，默认空闲时不会自动超时 |
| maximumPoolSize | 队列无法接纳任务时可以扩展到的最大线程数 |
| keepAliveTime | 默认主要影响非核心线程的空闲存活时间 |
| unit | 空闲存活时间单位 |
| workQueue | 暂存任务的队列，类型与容量影响扩容和拒绝 |
| threadFactory | 线程命名、创建和属性设置 |
| handler | 无法接纳任务或已关闭时的拒绝处理 |

`ThreadPoolDemo.runHundredTasks` 使用 core=max=4 和容量 128 的队列，提交 100 个有限任务，校验 0–99 的平方和为 328350。Future.get 检查每个任务结果。生产环境容量应根据资源预算选择，本例队列大小是为了容纳当前有限任务量。

```text
提交任务
  -> 工作线程少于 core：尝试创建核心线程执行
  -> 否则尝试排队（还需要重新检查线程池状态）
  -> 排队失败且线程数少于 max：尝试创建非核心线程
  -> 否则触发拒绝策略
```

`demonstrateExecutionOrder` 用 core=1、max=2、queue=1：A 占核心线程，B 排队，C 占非核心线程，D 被拒绝。A/C 用信号保持不结束，因此饱和场景不依赖偶然调度。这个实验说明线程池通常先尝试排队，再扩大到 max，而非一开始就把 max 个线程创建出来。

阻塞 IO 任务与 CPU 计算任务需要不同的线程数量；应结合 CPU 核数、等待比例、下游容量、时延和压测结果确定。增大线程数并不会自动提高吞吐，可能增加调度与下游压力。`allowCoreThreadTimeOut(true)` 可改变核心空闲线程的行为，但需要符合相应存活时间限制。

## 四种拒绝策略

本例一个线程运行 A、一个队列槽保留 B，再提交 C。实际结果经过断言：

| 策略 | C 的处理 | 实际运行 |
| --- | --- | --- |
| AbortPolicy | 抛出 RejectedExecutionException | A、B |
| CallerRunsPolicy | 正常运行中的池让提交者线程执行 C | C、A、B，C 在调用者线程 |
| DiscardPolicy | 静默丢弃 C | A、B |
| DiscardOldestPolicy | 丢掉队列头 B，再尝试执行 C | A、C |

CallerRuns 可能让请求线程耗时增加，池已关闭时它会丢弃任务；DiscardOldest 的“旧”指队列头，优先级队列中不一定是提交时间最早的任务。静默丢弃可能使 submit 返回的 Future 一直无法完成，因为丢弃不自动设置完成结果。本例使用 execute 观察拒绝，不对丢弃的任务做无限 get。

生产环境应把拒绝纳入业务处理：记录、降级、限流或明确失败。不要在拒绝处理里无界重试，尤其是在下游已经过载时。

## 手写固定线程池

`FixedPoolDemo.SimpleFixedPool` 展示最小工作机制：

1. 有界 BlockingQueue 保存任务；submit 与关闭检查使用同一生命周期锁。
2. 预先创建固定数量的 worker，轮询队列并执行任务。
3. FutureTask 保存返回值或任务异常，单个任务失败不会终止正常 worker。
4. close 停止接纳，等待队列已有任务完成；超时则尝试中断并取消剩余排队 Future。

示例用 3 个 worker 完成 100 个任务，总和 4950，并验证任务异常后还可执行新任务。它用于理解队列和线程循环，不具备 ThreadPoolExecutor 的完整工作线程替换、状态机、监控与取消能力。不能响应中断的长时间任务无法靠 Java 中断强制结束，真实应用应设计任务超时和可取消协议。

## Executors 的使用边界

`Executors.newFixedThreadPool/newSingleThreadExecutor` 默认使用无界队列，提交速率长期高于处理速率时可能耗尽堆；newCachedThreadPool 的线程上限极大，可能耗尽线程和本地资源。定时池也要关注排队数量、周期任务异常与取消清理。某些工程规范禁止直接使用这些快捷工厂，原因是希望显式设置资源边界，而不是整个 Executors 类本身“绝对不能使用”。

Day2 与部分辅助示例仅提交明确有限数量的短任务，并最终关闭，因此保留快捷工厂便于聚焦当前主题；真实服务应根据负载与框架生命周期设计有界池。本日的业务任务池使用显式 ThreadPoolExecutor 配置。

## 修改与验收

1. 改变 core/max/queue，先推导哪些任务排队、哪些扩容、哪些拒绝，再调整实验的信号协调确认。
2. 为 100 个任务加入一个失败任务，通过 Future.get 获取 cause，确保等待不会遗漏异常。
3. 为自己的 IO 场景列出线程预算、队列容量、超时和拒绝方式；用压测验证，而非只背一个公式。
4. 解释手写池中为何需要生命周期锁，去掉该锁可能出现什么提交与关闭竞态。

验收：口述七个参数与执行流程，解释四种拒绝策略的业务影响，说明 CAS/ABA 和版本戳，按场景选择 Latch/Barrier/Semaphore，独立运行并核对 100 个任务的结果。
