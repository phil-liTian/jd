# Day9：Spring 事务

对应第 9 天，建议 4 小时。运行 `bash run.sh day9`，或启动 Web 后逐条执行 requests.http 的事务用例。源码在 day09 包，金额单位为分，两条账号初始余额都是 10000。

## 九种实验的预期结果

每次实验先重置账号和审计，便于独立观察。以下是账号 1 的最终余额：

| 情景 | 余额 | 原因 |
| --- | --- | --- |
| success | 9900 | 正常转账，账号 2 为 10100 |
| rollback | 10000 | RuntimeException 传播到代理，扣款回滚 |
| self-call | 9900 | this 自调用绕过事务代理，扣款自动提交 |
| fixed | 10000 | 拆分 Bean，经注入的代理调用，成功回滚 |
| checked-default | 9900 | 本工程默认规则不因 IOException 回滚 |
| checked-rollback | 10000 | rollbackFor 指定 IOException |
| caught | 9900 | 方法内部吞掉异常，代理看到正常返回 |
| required | 10000 | 审计加入外层事务，auditCount=0 |
| requires-new | 10000 | 外层回滚，独立审计提交，auditCount=1 |

TransactionLab.run 在事务方法调用返回或抛出之后才捕获异常，代理此时已经提交/回滚，因此这个外层捕获不会影响事务结果。实验方法自身故意没有事务。

## 原理与断点

@Transactional 由代理的事务拦截器读取属性：开启或加入事务 → 执行业务 → 根据结果决定提交/回滚 → 清理线程绑定资源。本工程用数据源事务管理器与同一个 DataSource 关联 MyBatis。

断点放在 SelfInvocationService.broken、annotatedButBypassed、TransferService.transfer 和 AccountMapper.debit。查看调用栈：fixed 会进入代理；broken 中 this 调用直接执行本对象方法。事务实验的集成测试不加 @Transactional，避免测试外层事务掩盖问题。

## 传播机制与隔离级别

REQUIRED 有事务就加入，没有就新建。同一事务里的内层失败可能标记 rollback-only，即使外层捕获，最终提交也可能抛 UnexpectedRollbackException。REQUIRES_NEW 暂停外层并创建独立事务；内外提交回滚相互独立，但需要额外数据库连接，也可能受锁竞争影响。NESTED 依赖保存点能力，并不是独立提交。

TransferService.transfer 显式用 READ_COMMITTED。隔离级别描述并发读取的可见性，与“异常触发回滚”是两个问题：READ_UNCOMMITTED、READ_COMMITTED、REPEATABLE_READ、SERIALIZABLE 从较弱到较强。H2 学习环境的行为不能直接代替 MySQL 的 MVCC/间隙锁实验，MySQL 细节留到第三周。

## 事务失效与误用清单

1. 自调用或手动 new 对象，没有经过 Spring 代理。
2. 方法无法被当前代理拦截：private/final 方法等。Spring 6 的类代理支持部分 protected/package-visible 方法，不能笼统说所有非 public 方法都无效；接口代理依赖公开的接口方法。
3. 受检异常未配置回滚规则，本工程默认只因 RuntimeException/Error 回滚。
4. 方法内部捕获后正常返回，代理没有看到失败；必要时重新抛异常或明确标记 rollback-only。
5. 新线程不自动继承调用线程的事务上下文。
6. 多数据源选择错误事务管理器，或数据库操作没有加入同一事务。
7. readOnly 是提示/优化配置，不能当作跨数据库统一的写保护。

## 练习与验收

给转账增加非法金额、余额不足和不存在的收款账号，观察所有失败都不丢钱。修改受检异常回滚配置并对照余额。解释 why this 调用失效、REQUIRED/REQUIRES_NEW 区别，以及捕获发生在代理内外的区别。

参考 Spring Framework 官方 Declarative Transaction Management，特别是 proxy 模式自调用与 rollback rules；可跟踪 TransactionInterceptor.invoke 和 TransactionAspectSupport.invokeWithinTransaction。
