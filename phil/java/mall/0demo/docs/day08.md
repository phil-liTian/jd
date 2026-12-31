# Day8：Spring 核心

对应计划第 8 天，建议 4 小时。先运行 `bash run.sh day8`，再在 IDEA 中 Debug `Day08Main`。源码位于 `src/main/java/com/phil/learning/day08`。

## 学习安排

| 时间 | 示例 | 观察结果 |
| --- | --- | --- |
| 45 分钟 | Week02Application、UserService 构造方法 | 容器管理对象，构造方法注入依赖 |
| 45 分钟 | LifecycleBean、CoreConfiguration | 构造、初始化、业务调用、关闭销毁 |
| 35 分钟 | singletonSample、prototypeSample | 两次取 Bean 是否是同一对象 |
| 50 分钟 | TimingAspect、Day08Main | 注解切面与 JDK/CGLIB 代理 |
| 45 分钟 | CircularDependencyDemo | setter 循环与构造器循环的区别 |
| 20 分钟 | 复盘 | 能从入口找到实际业务对象 |

## IOC 与 DI

IOC 把对象的创建与生命周期交给容器；DI 是容器把依赖对象传给需要它的对象。UserController 构造方法接收 UserService，UserService 接收 UserMapper 和 WelcomeNotifier。你不需要在 Controller 里 new Service。构造器注入明确必需依赖，也方便单元测试。

组件扫描发现 @Component/@Service/@RestController/@Configuration；@Bean 方法显式注册对象；MyBatis 的 @Mapper 由 starter 注册代理。Spring 管理的是 Bean，不是项目里的所有 Java 类。

## 生命周期与作用域

LifecycleBean 的日志可以观察构造方法、@PostConstruct、正常调用与 @PreDestroy。完整常见流程是实例化 → 注入属性 → Aware 回调 → BeanPostProcessor 初始化前处理 → 初始化回调 → 初始化后处理（可能返回代理）→ 使用 → 容器关闭时销毁。PostConstruct 本身通过对应后处理器触发。

断点放在 LifecycleBean 的构造、init、touch、destroy。touch 带 @Log，实际调用会穿过 TimingAspect。不要把初始化阶段的自调用当成已经经过代理的业务调用。

singleton 是每个容器每个 Bean 定义一份实例；prototype 每次向容器取对象都会创建新实例。prototype 的销毁不由容器自动完整管理。把 prototype 直接注入 singleton 只会在注入时取一次；想每次获取新对象可用 ObjectProvider。Web 还有 request/session 作用域，本例重点运行 singleton/prototype。

## AOP 与代理

TimingAspect 在 @Around 中调用 proceed，然后在 finally 中记录耗时。它适合统计耗时，即使业务抛异常也能记录，但这里不吞掉业务异常。断点放在 measure、proceed 和带 @Log 的 Service 方法。

Day08Main 显式生成 JDK 和 CGLIB 两种代理。JDK 代理实现接口，调用方通过接口访问；CGLIB 通过子类代理类，不能覆写 final/private 方法。Boot 的本工程默认使用类代理；这和“Spring Framework 有接口时通常可使用 JDK 代理”是两个层次的配置。

普通代理模式下 this.method() 不穿过代理，所以内部自调用不会触发切面。Day9 用真实事务展示这一点。

## 循环依赖与三级缓存

CircularDependencyDemo 使用独立的容器，依次演示：禁止循环引用的 setter 依赖创建失败；显式允许后 setter 依赖创建成功；构造器循环即使允许也失败。综合应用保持 Boot 默认禁止循环引用。

三级缓存常见名称：singletonObjects 保存完整单例，earlySingletonObjects 保存已取得的提前引用，singletonFactories 保存创建提前引用的工厂。A 已实例化但还没注入 B 时，可以登记提前引用工厂；创建 B 又需要 A，就获取 A 的提前引用，随后完成 B 和 A 的装配。工厂也给提前代理创建提供机会。

它不能解决所有循环：构造器依赖中 A 尚未实例化就需要 B，没有可暴露的 A；prototype 也不使用同一套单例缓存处理。实际代码优先拆分职责，避免循环依赖。

## 练习与验收

新增一个带 @Log 的 Service 方法，对照 Controller 调用与 Service 内部自调用；用 ObjectProvider 取两次 prototype；给 setter 循环示例打断点观察引用。解释 IOC/DI、生命周期、两种代理和三级缓存的作用。

参考 Spring Framework 官方文档：Bean scopes、Bean lifecycle、Proxying Mechanisms。源码断点可追到 DefaultSingletonBeanRegistry.getSingleton、AbstractAutowireCapableBeanFactory.doCreateBean。
