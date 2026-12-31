# Day13：单元测试与日志

对应第 13 天，建议 3 小时。执行 `bash run.sh test`，然后启动 Web 并带 X-Trace-Id 请求接口，观察整个请求的日志。

## 测试层次

| 测试 | 范围 | 目的 |
| --- | --- | --- |
| GreetingAutoConfigurationTest | 独立小容器 | 条件装配、配置开关、自定义 Bean |
| UserServiceTest | Mockito，无 Spring/数据库 | 缺失用户、分页计算、提交后通知 |
| CoreIntegrationTest | Spring 容器 | Bean 作用域、真实代理、循环依赖 |
| TransactionIntegrationTest | Spring + H2 | 真实提交/回滚、传播与资金变化 |
| UserApiIntegrationTest | MockMvc + MyBatis + H2 | HTTP 校验、认证、CRUD、SQL 绑定、分页 |

JUnit5 的 @Test 声明用例，@BeforeEach 重置状态。Mockito 的 @Mock 替代 Mapper/外部通知，@InjectMocks 创建待测 Service，when/doAnswer 配置返回，verify 检查重要的调用契约。不要为了调用次数而写没有业务意义的测试。

普通 new Service 的单元测试不会创建事务代理，不能证明 @Transactional 是否生效。事务集成测试故意不在测试方法上添加 @Transactional，从数据库验证真实结果，避免测试自身的事务掩盖自调用失败。

UserService.create 在事务提交后触发通知。纯单元测试手动建立同步回调环境，先验证没有通知，再触发 afterCommit；真实 API 测试验证插入与唯一约束。真实外部通知还需要 outbox/重试等机制，afterCommit 不保证网络通知一定送达。

## traceId 与日志级别

TraceIdFilter 接收符合长度/字符规则的 X-Trace-Id，否则生成 UUID，存入 MDC，并写入响应头；ApiResponse 同样读取 MDC。finally 清理，避免同一线程下次处理请求时残留。

请求日志、@Log 耗时与通知日志共用 traceId。SLF4J 使用占位符，不通过拼接生成昂贵日志文本；日志避免完整 token、邮箱、请求体等敏感内容。

INFO 用于正常请求摘要与业务节点；WARN 用于可预期的拒绝和非法输入；ERROR 用于未预期异常并保留堆栈。MyBatis 参数日志可用于本地排查，但开启前注意它会输出真实数据。

## 异步日志

logback-spring.xml 用 AsyncAppender 包装控制台输出，队列容量 256，关闭最多等待 5 秒刷新。本例 discardingThreshold=0，尽量保留低级别日志，但队列满时默认可能阻塞生产线程；异步并不意味着日志永不丢失或业务绝不阻塞。MDC 在日志事件创建时随事件传递，不能等后台线程再去读取请求线程的 ThreadLocal。

## 练习与验收

新增一个更新失败的 Mockito 用例；给一次请求设置 study-trace，核对响应与切面日志；故意删除清理代码观察 ThreadLocal 泄漏的风险后恢复。解释单测与集成测试分工、什么时候使用 warn/error，以及 afterCommit 的实用边界。
