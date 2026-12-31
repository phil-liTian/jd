# Java 学习调试工程

对应同目录 `P5_Java开发30天学习计划.csv`，已补充 Day1–Day30 的学习示例与笔记。所有内容都在同一个 Java 17 Maven 工程中，按天组织；Day14 复用第二周综合入口。Day03、week1、Spring 与 Day15–Day30 入口通过 Maven 运行；其他第一周示例和算法题可只用 JDK 运行。每个主题提供调试入口和中文笔记。

第一周各天的学习入口：

| 天数 | 内容 | 运行全部常规示例 | 笔记 |
| --- | --- | --- | --- |
| 通识 | LeetCode 常用类型、数组、字符串与循环 | `bash run.sh basics` | [Java 语法速览](docs/leetcode-basics.md) |
| Day1 | 语言基础、面向对象、异常 | `bash run.sh day1` | 本文下方 |
| Day2 | 集合框架 | `bash run.sh day2` | [集合框架](docs/day02.md) |
| Day3 | 泛型、反射、注解、SPI | `bash run.sh day3` | [泛型与运行期机制](docs/day03.md) |
| Day4 | JVM 内存、类加载、对象创建 | `bash run.sh day4` | [JVM 基础](docs/day04.md) |
| Day5 | 引用、GC、内存泄漏、OOM | `bash run.sh day5` | [GC 与故障实验](docs/day05.md) |
| Day6 | 线程、synchronized、Lock、volatile | `bash run.sh day6` | [并发基础与锁](docs/day06.md) |
| Day7 | CAS、协调工具、线程池 | `bash run.sh day7` | [并发工具与线程池](docs/day07.md) |

使用 `bash run.sh week1` 一次运行第一周全部常规示例。下文的语言基础笔记对应 Day1，各天笔记含学习安排、断点、练习与验收问题。

刷题语法不熟时，可先扫一遍通识章节：`for/while`、数组排序与复制、字符串和字符数组、List/Map/Set、队列与栈，每项只配短例子。`bash run.sh basics` 可单独运行这些例子。

## 第二周：Spring 生态

在 IDEA 中重新加载当前 `pom.xml`，Project SDK 与 Maven Runner JRE 选择 JDK 17。Day08–Day13 与原来的包并列，综合入口为 `com.phil.learning.Week02Application`。完整启动与接口说明见 [Spring 调试说明](docs/spring-guide.md)，HTTP 用例见 [requests.http](requests.http)。

| 天数 | 内容 | 运行入口 | 笔记 |
| --- | --- | --- | --- |
| Day8 | IOC/DI、生命周期、作用域、代理与切面、循环依赖 | `bash run.sh day8` | [Spring 核心](docs/day08.md) |
| Day9 | 转账、自调用失效、回滚规则、事务传播 | `bash run.sh day9` | [Spring 事务](docs/day09.md) |
| Day10 | 自定义 starter、条件装配、配置覆盖 | `bash run.sh day10` | [自动配置](docs/day10.md) |
| Day11 | 用户 CRUD、校验、异常、认证拦截器、Swagger | `bash run.sh day11` | [Web 规范](docs/day11.md) |
| Day12 | XML、分页插件、角色关联、逻辑删除 | `bash run.sh day12` | [MyBatis](docs/day12.md) |
| Day13 | JUnit5、Mockito、MockMvc、traceId、异步日志 | `bash run.sh test` | [测试与日志](docs/day13.md) |
| Day14 | 用户模块综合请求链路与验收 | `bash run.sh day14` | [综合复盘](docs/day14.md) |

`bash run.sh web` 启动综合 Web，默认地址 `http://127.0.0.1:8081`，文档路径 `/swagger-ui/index.html`。Day10–Day14 共用这个服务，按笔记逐项学习。H2 自动建表与填充数据，无需安装 MySQL；首次 Maven 构建需要下载依赖。

## Day15–Day30：数据库、缓存与微服务

源码直接位于原包下面的 `day15` 至 `day30`。默认使用有限本地实验；真实中间件用 `live` 参数，启动方式见 [后半程指南](docs/remaining-guide.md)。

| 天数 | 内容 | 笔记 |
| --- | --- | --- |
| Day15 | 订单表、联查、聚合、游标分页 | [SQL](docs/day15.md) |
| Day16 | 联合索引、覆盖与回表 | [索引](docs/day16.md) |
| Day17 | 五组 EXPLAIN 与 SQL 改写 | [优化](docs/day17.md) |
| Day18 | 两连接 RC/RR、回滚、MySQL 锁实验 | [事务与 MVCC](docs/day18.md) |
| Day19 | Redis 五种结构、TTL | [Redis](docs/day19.md) |
| Day20 | 空值缓存、互斥回源、随机 TTL、写后失效 | [Cache-Aside](docs/day20.md) |
| Day21 | token 边界、Redisson 看门狗与幂等 | [分布式锁](docs/day21.md) |
| Day22 | outbox、消费去重、Kafka 确认与位点 | [MQ](docs/day22.md) |
| Day23 | 雪花 ID、时钟回拨、并发幂等下单 | [分布式基础](docs/day23.md) |
| Day24 | RefreshScope、Nacos 配置监听与发现 | [Nacos](docs/day24.md) |
| Day25 | OpenFeign、Spring Cloud 轮询负载均衡 | [Feign](docs/day25.md) |
| Day26 | Sentinel 限流/熔断、Gateway 鉴权转发 | [网关](docs/day26.md) |
| Day27 | 跨服务 traceId、ES mapping/DSL | [观测与搜索](docs/day27.md) |
| Day28 | Dockerfile、Compose、K8s 三服务配置 | [部署](docs/day28.md) |
| Day29 | CPU 热点、锁阻塞、排查与 Git 手册 | [排查](docs/day29.md) |
| Day30 | 网关→订单→用户→事务/outbox→异步通知 | [综合项目](docs/day30.md) |

```bash
bash run.sh day20
bash run.sh day30
bash run.sh remaining       # 运行 Day15–Day30 全部有限本地示例
```

`Day30Main` 本地验证真实 HTTP/Feign/Gateway 与 H2 事务，默认消息是本地执行器。`day30 live` 接 Nacos/MySQL/Redis/Kafka。[requests-mini.http](requests-mini.http) 用于三个独立进程或 Compose mini；[复盘清单](docs/review-checklist.md) 用于自测。

## 先运行起来

在终端进入本目录：

```bash
cd /Users/litian.phil/phil/java/mall/0demo
export LC_ALL=en_US.UTF-8
java -version
javac -version
bash run.sh
```

`run.sh` 设置 UTF-8 终端环境，用 `javac --release 17 -encoding UTF-8 -g` 编译，再运行总入口。`-g` 保留源码行号和局部变量信息，方便断点调试；编译产物在 `target/classes`。重复执行会重新编译源码。

脚本同时复制 `src/main/resources` 中的 SPI 配置。仅编译使用 `bash run.sh compile`；编译后可用 `java -cp target/classes` 直接运行任意类。IDEA 中以 `0demo` 为 Maven 工程导入，资源目录会自动加入 classpath。

只运行一个主题：

```bash
bash run.sh types
bash run.sh wrappers
bash run.sh strings
bash run.sh user
bash run.sh oop
bash run.sh exceptions
```

运行第二天全部内容或单个主题：

```bash
bash run.sh day2
bash run.sh day2 lists
bash run.sh day2 words
bash run.sh day2 hashmap
bash run.sh day2 sets
bash run.sh day2 concurrent
```

不传参数仍运行 Day1；也可以显式执行 `bash run.sh day1`。Day2 在 IDEA 中打开 `com.phil.learning.day02.Day02Main` 运行或 Debug，参数留空运行全部，填入 `hashmap` 等可选择主题。

Day3–Day7 的单个主题也使用相同格式，例如：

```bash
bash run.sh day3 reflection
bash run.sh day4 loaders
bash run.sh day5 references
bash run.sh day6 alternate
bash run.sh day7 rejections
```

Day4 的 `observe`、Day5 的 `leak-observe` 保持进程存活 20 秒，用于在另一终端执行诊断命令。Day5 的 `heap-oom`、`direct-oom`、`metaspace-oom`、`stack-overflow` 会在有内存上限的独立子 JVM 中制造预期错误，由父进程核对结果；堆 OOM 的快照写入系统临时目录，并打印绝对路径。

也可以使用 Maven：

```bash
mvn compile
java -Dfile.encoding=UTF-8 -cp target/classes com.phil.learning.day01.Day01Main
# 或单独运行某个类
java -Dfile.encoding=UTF-8 -cp target/classes com.phil.learning.day01.WrapperDemo

mvn package
java -Dfile.encoding=UTF-8 -jar target/java-learning-demo-1.0-SNAPSHOT.jar strings
```

Maven 首次构建会下载依赖和构建插件。Day03、week1、第二周与 Day15–Day30 入口使用 Maven；其他第一周示例及算法题使用 JDK 编译分支。带依赖 JAR 是 `target/java-learning-demo-1.0-SNAPSHOT-spring.jar`，默认 Web 入口可使用 `java -jar` 运行；普通 JAR 仍以 Day1 为入口。

## 在 IDEA 中调试

1. 用 **File → Open** 打开 `0demo` 文件夹或其中的 `pom.xml`，作为 Maven 工程导入。
2. 在 **Project Structure → Project SDK** 选择 JDK 17；语言级别选择 17。确认源码编码为 UTF-8。
3. 打开下面表格中的任一类，点击 `main` 左侧图标运行；需要调试时选择 **Debug**。
4. 点击源码行号旁边设置断点。源码里的「断点」注释给出了适合观察的位置。
5. 调试时用 **Step Over** 逐行执行，用 **Step Into** 进入方法；观察 Variables，必要时添加 Watches。快捷键通常是 F8/F7，macOS 可能需要按 Fn，具体以 IDEA 菜单为准。
6. 如果调试 `Day01Main`，在运行配置的 **Program arguments** 填入 `wrappers` 等主题名；留空会运行全部。

异常示例会捕获预期异常并继续运行。如果 IDEA 在抛出异常时提前暂停，检查 Java Exception Breakpoint 是否勾选了 caught exceptions。想观察异常发生的位置，也可以主动启用这个选项。

## 推荐学习顺序

源码统一在 `src/main/java/com/phil/learning/day01/`。

| 顺序 | 类 / 主题参数 | 学习内容 | 建议观察 |
| --- | --- | --- | --- |
| 1 | `PrimitiveTypesDemo` / `types` | 八种基本类型、引用、默认值、转换、溢出、整数除法、浮点精度 | `wrapped`、`overflow`、`original` 和 `alias` |
| 2 | `WrapperDemo` / `wrappers` | 八种包装类、自动装箱/拆箱、Integer 缓存、parseInt、null | `smallA == smallB`、`largeA.equals(largeB)`、拆箱行 |
| 3 | `StringPoolDemo` / `strings` | 常量池、编译期拼接、运行期拼接、intern、不可变性 | `literal == runtime`、`literal == interned` |
| 4 | `User` + `UserEqualityDemo` / `user` | equals/hashCode/toString、相等约定、HashSet 去重、哈希碰撞 | 在 `User.equals` 和 `User.hashCode` 内设置断点 |
| 5 | `OopDemo` / `oop` | 封装、接口、抽象类、继承、多态、重写和重载 | Step Into `payment.pay(100)`，看实际进入哪个实现 |
| 6 | `ExceptionDemo` / `exceptions` | checked/unchecked、throw/throws、catch/finally、自动关闭、suppressed | `close()` 调用顺序和 `e.getSuppressed()` |

## 对照笔记

### 基本类型与包装类

| 基本类型 | 包装类 | 值域 / 特点 |
| --- | --- | --- |
| `byte` | `Byte` | 8 位有符号整数，-128 到 127 |
| `short` | `Short` | 16 位有符号整数 |
| `int` | `Integer` | 32 位有符号整数 |
| `long` | `Long` | 64 位有符号整数，字面量常加 `L` |
| `float` | `Float` | 32 位浮点数，字面量加 `F` |
| `double` | `Double` | 64 位浮点数，存在二进制表示误差 |
| `char` | `Character` | 16 位无符号 UTF-16 代码单元 |
| `boolean` | `Boolean` | `true` 或 `false` |

`String`、数组和 `User` 都是引用类型。包装类可以为 `null`，基本类型不可以；泛型使用包装类。赋值时基本类型复制值，引用类型复制引用。Java 方法参数始终按值传递，传对象时复制的也是引用值。

成员和数组元素有默认值；局部变量使用前必须初始化。`final` 表示变量只能赋值一次；若它引用可变对象，对象内容仍然可能改变。只有满足常量表达式规则的 `final` 变量才是编译期常量。

### `==`、`equals` 和 `hashCode`

- 两边都是基本类型时，`==` 比较值；两个引用之间，`==` 比较是否引用同一对象。包装类和基本类型进行数值比较时可能先拆箱。
- `Object.equals` 默认比较引用；`String` 按文本内容比较；这里的 `User` 按非空 `id` 比较，同 id 即相等，昵称不参与比较。
- `equals` 应满足自反性、对称性、传递性、一致性，与 `null` 比较为 false。
- 相等对象必须有相同 `hashCode`；相同 `hashCode` 的对象可以不相等。重写 `equals` 时也要重写 `hashCode`。
- `HashSet` 先根据哈希查找候选，再检查相等性。用于比较的字段在加入集合后应保持稳定；本例 `User.id` 为 `final`。
- `Integer.valueOf` 至少缓存 -128 到 127；128 在本机默认设置下比较引用为 false，但缓存上限可以配置。业务比较应使用 `equals` 或 `Objects.equals`。
- 字符串字面量和编译期常量拼接使用常量池；运行期拼接得到新的字符串对象；`intern()` 获取常量池中的规范引用。比较文本内容使用 `equals`。

### 异常分层

```text
Throwable
├── Error                         例如 OutOfMemoryError，不在本工程故意触发
└── Exception
    ├── RuntimeException          unchecked，编译器不要求显式捕获
    │   ├── NullPointerException
    │   └── IllegalArgumentException
    │       └── NumberFormatException
    ├── IOException               checked，必须 catch 或 throws
    └── InvalidNameException      本例自定义 checked 异常
```

`Error` 也是 unchecked。`throw` 抛出异常对象，`throws` 声明方法可能抛出的异常。具体异常的 catch 写在父类异常之前。

正常控制流、return 和异常传播时通常都会执行 finally，但 JVM 退出或进程被终止等场景不能保证执行。避免在 finally 里 return 或再次抛异常覆盖原始结果。

try-with-resources 管理实现 `AutoCloseable` 的资源，按声明的反序关闭。业务处理和关闭同时抛异常时，业务异常是主异常，关闭异常进入 `getSuppressed()`；关闭 B 失败后仍会尝试关闭 A。包装异常时通过构造参数保留原始 `cause`。

## 调试后自己改一改

1. 将包装类示例中的 127 换成 128、-128、-129，先预测 `==` 和 `equals`，再运行。不要依赖缓存上限之外的引用比较。
2. 把 `StringPoolDemo` 的 `prefix` 改成 `final String`，观察运行期拼接那一行的比较结果为何变化。
3. 尝试让 `User` 同时按 `id` 和 `name` 比较，配套修改 `hashCode`，观察 HashSet 大小如何变化。
4. 新增一个 `CashPayment` 支付类，放进 `payments` 数组；在接口调用处单步进入。
5. 把 `Integer.parseInt` 的输入改成 `"123"`，观察成功路径仍然执行 finally。
6. 去掉资源示例中的业务 `throw`，观察 B 关闭失败成为主异常，A 仍然关闭。

完成后，尝试脱离源码解释：`==` 与 `equals` 的区别、为什么要同时重写 `hashCode`、包装类为什么会空指针、接口和抽象类的用途、checked 与 unchecked 的区别。

## LeetCode 练习

算法练习统一放在模块源码根目录下的 `leetcode` 包，按题型组织：

```text
src/main/java/leetcode/
├── array/
│   ├── Solution.java                  两数之和
│   ├── MedianOfTwoSortedArrays.java    两个正序数组的中位数（二分查找）
│   ├── ContainerWithMostWater.java    盛最多水的容器（双重循环 / 双指针）
│   ├── ThreeSum.java                  三数之和（待实现）
│   └── RemoveDuplicates.java          删除有序数组中的重复项（待实现）
├── string/
│   └── LongestCommonPrefix.java       最长公共前缀（逐列比较）
└── tree/
    └── package-info.java   预留树相关题目
```

当前在 `leetcode.array.Solution` 中填写数组题的方法和本地用例。后续可以在 `array` 中增加 `TwoSum`、`RemoveDuplicates` 等独立类，在 `tree` 中添加树题。IDEA 可以直接点击各类 `main` 左侧图标运行或 Debug，也可以在本工程目录执行：

```bash
mvn compile
java -cp target/classes leetcode.array.Solution
java -cp target/classes leetcode.array.MedianOfTwoSortedArrays
java -cp target/classes leetcode.array.ContainerWithMostWater
java -cp target/classes leetcode.array.ThreeSum
java -cp target/classes leetcode.array.RemoveDuplicates
java -cp target/classes leetcode.string.LongestCommonPrefix
```

中位数题目使用二分查找，时间复杂度为 `O(log(min(m, n) + 1))`，额外空间为 `O(1)`。在较短数组中调整分割位置，使左半部分所有元素不大于右半部分所有元素。奇数长度取左侧最大值，偶数长度取左侧最大值和右侧最小值的平均值。`main` 提供八组调试用例，包括空数组、重复值、负数和整数边界。

盛水题目提供两种解法：`maxArea` 用双重循环枚举所有线对，时间 `O(n²)`；`maxArea2` 用双指针，每次向内移动较矮的线，时间 `O(n)`。两者额外空间均为 `O(1)`。`main` 对照打印六组用例的结果。大数组建议只运行双指针版本。

最长公共前缀题目位于 `leetcode.string` 包，使用逐列比较：以第一个字符串为参考，检查其他字符串同一位置的字符，遇到不同字符或字符串结束就返回之前匹配的前缀。时间 `O(n * L)`，其中 n 为字符串个数，L 为首个字符串长度；除返回字符串外，额外空间为 `O(1)`。可取消 `main` 中用例的注释来调试其他输入。

三数之和题目提供题目说明、`threeSum` 方法签名和六组调试用例，解法待实现。结果中的三元组不能重复，三元组内部及结果列表的顺序不限。未实现时运行会抛出提示异常。

删除有序数组中的重复项提供题目说明、`removeDuplicates` 方法签名和六组调试用例，解法待实现。需要原地修改数组并返回长度 k，调试入口会检查前 k 个元素，后面的元素忽略。未实现时运行会抛出提示异常。

提交到 LeetCode 时删除 `package` 声明，将类名改为题目要求的 `Solution`，保留题目方法；本地的 `main` 可以删除。
