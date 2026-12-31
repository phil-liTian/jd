# Day10：Spring Boot 自动配置

对应第 10 天，建议 5 小时。启动 `bash run.sh day10`，查询 `/api/learning/config`。重点看 `src/main/java/com/phil/learning/day10/greeting`，自动配置示例已并入当前工程，通过 imports 注册。

## 从依赖到 Bean

当前 pom 引入 Spring Boot 依赖；day10.greeting 保存 GreetingService、GreetingProperties、GreetingAutoConfiguration，资源目录中还有 `META-INF/spring/org.springframework.boot.autoconfigure.AutoConfiguration.imports`。

@SpringBootApplication 组合了 @SpringBootConfiguration、@EnableAutoConfiguration、@ComponentScan。组件扫描发现业务组件；自动配置导入流程根据 classpath 中的 imports 文件找到候选配置，再评估条件。Boot 默认的自动配置排除过滤器防止 @AutoConfiguration 类被普通组件扫描提前注册，GreetingAutoConfiguration 通过 imports 加载，所以配置开关和自定义 Bean 让位仍然有效。

AutoConfiguration.imports 是本工程 Boot 3 的注册方式；不要把老版本 spring.factories 的自动配置注册例子直接当作 Boot 3 的写法。

## 三种条件

- @ConditionalOnClass：指定类在 classpath 上才启用；本例检查 GreetingService。
- @ConditionalOnProperty：learning.greeting.enabled=true，缺省时也启用；设 false 时 Bean 不存在。
- @ConditionalOnMissingBean：调用方已经提供 GreetingService 时，默认 Bean 让位。

GreetingProperties 用 @ConfigurationProperties 绑定 learning.greeting.prefix。应用默认前缀是“欢迎学习 Spring”；这个类自身默认“你好”，只有应用没有配置时才使用。

## 运行配置覆盖实验

从 `0demo` 执行：

```bash
bash run.sh day10 --learning.greeting.prefix=Hello
# 另一次启动：
bash run.sh day10 --learning.greeting.enabled=false
# 需要观察条件匹配报告时：
bash run.sh day10 --debug
```

调用同一个接口观察 beanCreated/message。Controller 用 ObjectProvider 获取可选 Bean，所以关闭 starter 后服务仍能启动。

比较常用配置来源时，命令行参数通常高于 Java 系统属性，再高于操作系统环境变量，再高于配置文件；还有 JSON、测试配置等来源，不应把这份简表当成全部优先级。配置文件中 profile 和外部文件也会覆盖打包配置。相同位置同时有 properties/yml 时 properties 优先，本工程只用一份 application.yml 避免混淆。

## 测试与断点

GreetingAutoConfigurationTest 使用 ApplicationContextRunner 验证默认创建、配置前缀、开关关闭和自定义 Bean 让位。运行 `bash run.sh test`。断点放在 GreetingAutoConfiguration.greetingService，观察 properties 绑定后的值；用 debug 条件报告解释为什么配置匹配或未匹配。

## 练习与验收

增加一个自定义 GreetingService Bean 观察默认 Bean 是否消失；为新配置字段补元数据和上下文测试；在 CLI/environment/yml 设置不同前缀解释最终值。当前把自动配置代码放在同一学习工程中。要发布可复用 starter 时，再将 day10.greeting 与对应 imports 资源提取到独立库，并在 starter 中声明依赖。

参考 Spring Boot 官方 Creating Your Own Auto-configuration 与 Externalized Configuration。
