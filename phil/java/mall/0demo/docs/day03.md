# Day3：泛型、反射、注解、SPI

对应学习计划第 3 天，建议 3 小时。先运行 `bash run.sh day3`，再按主题设置断点。所有类位于 `com.phil.learning.day03`。

## 学习顺序与入口

| 时长 | 类 / 命令 | 观察重点 |
| --- | --- | --- |
| 45 分钟 | `GenericsDemo` / `bash run.sh day3 generics` | 泛型类型检查、extends/super 通配符、擦除后的 Class 和方法类型 |
| 45 分钟 | `ReflectionDemo` / `bash run.sh day3 reflection` | 通过 Class 获取 private 构造方法、字段、方法；调用失败的 cause |
| 35 分钟 | `PrintOnCall`、`AnnotationDemo` / `bash run.sh day3 annotations` | 自定义注解、Spring Bean、@Before 切面与自动代理 |
| 35 分钟 | `SpiDemo`、`spi` 包 / `bash run.sh day3 spi` | ServiceLoader 迭代、提供者类、服务描述文件 |
| 20 分钟 | 独立修改与口述 | 完成下方练习和验收 |

## 泛型与擦除

`Box<T>` 表示由使用者选择元素类型。`Box<String>` 只能通过该类型的 API 写入 String；泛型参数不能直接使用基本类型，可以使用包装类。`List<Integer>` 不是 `List<Number>` 的子类型，否则就可能向整数列表写入 Double。

`? extends Number` 接受 Integer、Double 等 Number 子类型的列表，读取可以当作 Number，但不能随意写入数字：实际列表可能只接受某一种子类型。`? super Integer` 接受 Integer 或其父类型的列表，可以写入 Integer，但读取只能一般地保证 Object。这就是常见的 PECS：生产数据使用 extends，消费写入使用 super；它是接口设计提示，不是所有场景机械套用的规定。

类型擦除使不同类型参数的 ArrayList 在运行期具有相同 Class。无界 T 擦除为 Object，有上界的 T 擦除到相应上界；编译器会按需要添加类型转换或桥接方法。擦除不代表所有泛型信息都完全消失，字段或方法签名中的泛型元数据仍可能通过反射读取。不能直接写 `new T()`，也不能用 `instanceof List<String>` 检查具体元素类型。

## 反射与私有访问

`getDeclaredMethod/getDeclaredField/getDeclaredConstructor` 获取当前类自己声明的成员，含 private；它们不自动递归查找父类成员。`getMethod` 查找 public 方法，包含继承来的 public 方法。构造方法通过 `newInstance` 创建对象，方法通过 `invoke` 调用，字段通过 `get/set` 读取或修改。

`ReflectionDemo.invokePrivate` 是一个可复用的私有方法调用工具，参数类型数组用于区分重载；如需要 int 参数，应传 `int.class`，不要混成 `Integer.class`。`trySetAccessible` 成功后才能突破该成员原有的访问检查；Java 模块边界仍可能拒绝访问，本例只操作本工程的类。被调用方法抛出的异常通常包装在 InvocationTargetException 中，应查看 `getCause()`。

断点设在 `method.invoke` 与 `Profile.greet`，同时观察目标对象、参数数组、修改前后的 name。反射增加运行时耦合和出错可能，已知类型的普通调用通常更清晰。

## 自定义注解

`@Target(METHOD)` 限制使用位置，`@Retention(RUNTIME)` 允许运行期反射读取，`@Documented` 让注解出现在相应的 API 文档中。RetentionPolicy.SOURCE 只保留到源码处理阶段，CLASS 保留在 class 文件中但不提供普通运行期反射读取。

`PrintOnCall.java` 定义注解，`AnnotationDemo` 使用 Spring AOP 处理它。`@EnableAspectJAutoProxy(proxyTargetClass = true)` 开启类代理，`@Bean` 将业务对象和切面注册到 Spring 容器。`@Aspect` 声明切面，`@Before("@annotation(com.phil.learning.day03.PrintOnCall)")` 匹配带有注解的方法，在业务执行前打印“我被调用了”。

从容器获取 `OrderService` 后，直接调用 `service.payOrder(...)` 即可。连续调用两次会打印两次提示；没有注解的 `queryOrder` 不打印。可在 `printBeforeCall` 和 `payOrder` 上设断点，观察先切面、后业务的执行顺序。注解本身只是元数据，打印动作由切面完成。自行 `new OrderService()`、业务对象内部通过 `this` 调用，以及类代理中的 final/private 方法不会被此切面拦截。

在 IDEA 中直接运行 `AnnotationDemo.main`，或执行 `bash run.sh day3 annotations`。Day03 和 `week1` 的脚本入口现在使用 Maven 加载 Spring 依赖；这个例子只启动独立容器，不启动 Web 服务。

## SPI 与 JDBC 阅读路线

服务接口为 `GreetingService`，提供者为 `ChineseGreeting`、`EnglishGreeting`。classpath 模式的描述文件位置为：

```text
src/main/resources/META-INF/services/
  com.phil.learning.day03.spi.GreetingService
```

文件名是服务接口的完整类名，每行是一个提供者完整类名。本例提供者均有 public 无参构造方法。`ServiceLoader.load` 使用相应类加载器发现配置，迭代时按需加载并创建实例，重复迭代可复用已缓存的实例，reload 可清理缓存。不要将当前观察到的发现顺序当作业务优先级；需要优先级时自己定义规则并排序。

直接使用 javac 不会自动复制资源，run.sh 已把资源复制到 target/classes，Maven 也会自动处理资源目录。如果提示“应发现两个提供者”，检查资源是否出现在 classpath 和是否使用了正确的类加载器。

在本地 JDK17 源码中阅读 `java.sql.DriverManager.ensureDriversInitialized`，观察它用 `ServiceLoader.load(Driver.class)` 触发 JDBC 驱动发现，并结合实际驱动的注册行为理解流程。SPI 提供者发现与 DriverManager 的驱动注册不是同一张列表。驱动数量取决于运行时类路径：仅使用 JDK 时显示 0；通过 Day03 脚本或 Maven/IDEA 加载项目依赖后可发现第二周示例使用的 H2 驱动。本示例只发现驱动，不连接数据库。

## 练习与验收

1. 为 Box 新增一个有界泛型方法，接收两个 Number 并返回 double 和。解释为什么 T 擦除后不一定是 Object。
2. 给 Profile 加一个 private 重载方法，用参数类型数组调用它。让业务方法抛异常并检查 cause。
3. 给 `queryOrder` 添加 `@PrintOnCall`，确认调用时也打印；再自行 new 一个 OrderService 调用，观察与 Spring Bean 的差别。
4. 新增一个 GreetingService 提供者并修改配置，运行确认被发现；说明为什么不必修改调用者循环。

完成后能口述：泛型不变性、extends/super 的读写边界、反射查找与调用、Retention.RUNTIME 的作用、注解与处理器的区别、SPI 配置和类加载器的关系。
