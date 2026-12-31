# Day14：第二周综合复盘

对应第 14 天，建议 4 小时。本周用一个用户模块把接口、校验、业务、事务、Mapper、数据库、日志与测试串起来；第一周的类型、集合、异常和并发知识帮助理解这些代码。

## 一次创建用户请求

```text
POST /api/users
  → TraceIdFilter：建立 traceId
  → DispatcherServlet：匹配 Controller
  → LoginInterceptor：检查学习 token
  → 请求 JSON 转换为 UserRequest，执行参数校验
  → UserController：调用注入的 UserService
  → Spring AOP：事务与 @Log 耗时切面
  → UserService：构造用户，调用 Mapper
  → MyBatis：参数绑定，执行 INSERT，回填 id
  → 数据库事务提交
  → afterCommit：模拟欢迎通知
  → ApiResponse 序列化为 JSON
  → Filter 记录状态、清理 MDC
```

事务切面和日志切面的相对嵌套顺序在未显式指定 Order 时不应当作固定业务保证；观察调用栈即可。通知只在提交之后执行，但当前模拟通知是日志，没有实际网络可靠性承诺。

## 四小时建议

| 时间 | 内容 | 验收 |
| --- | --- | --- |
| 45 分钟 | 运行 Day8/Day9 | 生命周期、两种代理、九种事务结果 |
| 60 分钟 | requests.http 的 CRUD 和校验 | 201/400/401/404/409、统一结构 |
| 45 分钟 | 两种分页、用户角色、逻辑删除 | count、records、roles 与 deleted 一致 |
| 45 分钟 | 执行测试，Debug 一个失败用例 | 解释 Mock 与真实数据库的区别 |
| 45 分钟 | 不看源码复述链路并写笔记 | 每一步的职责与异常传播 |

## 完整验收

从 `0demo` 执行：

```bash
bash run.sh day8
bash run.sh day9
bash run.sh test
bash run.sh web
```

服务启动后，按 requests.http 顺序查询、创建、修改、删除用户。确认未登录 401，非法入参 400，不存在 404，重复邮箱 409，创建成功 201。再执行 self-call/fixed，解释余额差异；执行 required/requires-new，解释审计数量差异。

检查响应中的 traceId 与同次请求日志一致。通过 /v3/api-docs 查看接口文档。修改 starter 前缀和开关重启，对照 Bean 是否存在。H2 的数据在重启后恢复，不应把它当持久数据库。

## 复盘问题

1. 为什么 Controller 无需自己创建 Service，Mapper 为什么是代理？
2. 构造、初始化和代理生成分别发生在什么时候？
3. this 调用为什么绕过事务？受检异常与运行时异常有什么区别？
4. REQUIRED 与 REQUIRES_NEW 的审计为什么得到不同结果？
5. starter 如何在组件扫描范围之外创建 Bean？
6. Filter、Interceptor、ControllerAdvice 分别在哪一层？
7. 分页总数为什么必须和列表用同一过滤条件？
8. 参数绑定能防 SQL 注入，为什么 LIKE 通配符仍然生效？
9. 逻辑删除后邮箱唯一约束为什么仍会阻止重复注册？
10. 哪些测试需要容器和数据库，哪些只需要 Mock？

## 后续扩展

第三周再接真实 MySQL/Redis，把 H2 上的事务知识与数据库隔离、索引、锁、MVCC 区分开；学习缓存时为用户查询添加 Cache-Aside。实际通知的可靠性在 MQ/outbox 章节扩展。本周先确保能自己讲清并调试完整单体请求链路。
