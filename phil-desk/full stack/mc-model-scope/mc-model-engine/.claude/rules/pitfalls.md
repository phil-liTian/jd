# 踩坑记录
<!-- auto-learn: rules -->
<!-- 仅记"非显而易见的踩坑 + 原因 + 来源日期"；规范复述请写进对应 *-guidelines.md，勿在此堆积 -->
- **[MongoDB 查询枚举值必须用 .getCode()]** `Criteria.where(...).is(SomeEnum.VALUE)` 会把枚举对象塞进查询，MongoDB 无法匹配存储的整数，必须 `.is(SomeEnum.VALUE.getCode())`。（来源：2026-06-26）
- **[DTO/Request 禁用 @Field]** mp 的 `contract/` 下 DTO 和 Request 类不是 MongoDB 实体，禁止 `@Field`——它仅用于 pojo 实体类，误用会让序列化行为错乱。（来源：2026-06-17）
- **[禁止 MongoDB upsert]** `mongoTemplate.upsert()` 在文档不存在时生成 `ObjectId`，而项目主键是 `Long`（即便 `setOnInsert("_id", snowflakeId)` 也属违规）。正确做法：`super.get()` 查 → 不存在 `AuthRepUtil.initializeCreate` + `super.insert`，存在则 `super.updateOne`。（来源：2026-06-18，合并 2026-07-07）
- **[Long 数值比较用 BaseNumberUtil]** 两个 `Long` 比较必须 `BaseNumberUtil.eq(a, b)`，禁止 `.equals()`/`==`——自动拆箱遇 `null` 抛 NPE，缓存范围外的对象引用不相等。（来源：2026-06-18）
- **[新增后立即查询用 primaryPreferred]** insert 之后若需立即读该记录，查询必须传 `ReadPreference.primaryPreferred()`，否则可能从从节点读到尚未同步的数据（写后读一致性）。（来源：2026-06-18）
- **[Future 超时必须 cancel]** `future.get(timeout, unit)` 捕获超时/异常后必须追加 `future.cancel(true)`，否则后台线程仍在等 IO 响应，浪费线程资源。（来源：2026-06-27）
- **[批量插入用 super.insertBatch]** Repository 批量插入禁止 `mongoTemplate.insertAll`/upsert，必须 `super.insertBatch(Collection)`（基类内部反射处理 `@AutoIncKey` 自增主键），单条用 `super.insert`。（来源：2026-07-02）
- **[CollUtil.defaultIfEmpty 回退单值当心 [null]]** `CollUtil.defaultIfEmpty(list, CollUtil.newArrayList(x))` 在 x 为 null 时得到 `[null]`；回退单元素前须判 `x != null`。（来源：2026-07-07）
- **[编译验证防 IDE 缓存假 SUCCESS]** 改源码后 `mvn compile` 秒回 BUILD SUCCESS 且耗时极短（如全 reactor 仅 1.5s），多半命中 `target/classes` 旧缓存掩盖真实错误。须先 `touch` 改动源文件强制重编再全量编译。（来源：2026-07-17）
- **[Service catch 兜底须放行 BizException]** Service 内若需 `try/catch(Exception)` 把意外异常重打包为特定码（如 `MODEL_METADATA_PERSIST_ERROR`），必须前置 `catch (BizException e) { throw e; }`，否则业务异常的精确错误码（如 `MODEL_PLAN_ROUTING_EMPTY`）会被吞成兜底通用码。能不 catch 就不 catch——让异常冒泡到 `GlobalExceptionHandler` 更简洁。参考 `MetadataPersistenceService.save`。（来源：2026-08-01）
- **[Vo 继承 BaseDTO 时 @NotNull 审计字段可能为 null]** `BaseDTO` 的 `creatorId/creator/updatorId/updator` 带 `@NotNull`，对于非 mp 模块写入的数据（如 service 模块 `MetadataPersistenceService` 不用 `AuthRepUtil`），这些字段为 null，Swagger 文档会误标为必填。`@NotNull` 在响应 VO 上不触发校验，仅影响文档准确性；若业务上确实无审计值，可考虑独立建 Vo 不继承 BaseDTO。（来源：2026-08-06）
<!-- /auto-learn: rules -->

## Learned Decisions
<!-- auto-learn: decisions -->
- **[多模型部分失败策略]** 多模型并行调用仅当全部模型失败才失败任务；部分成功时继续一致性判断/影子落库，失败模型计入 failed_models/timed_out_models，避免丢失观测样本。（来源：2026-07-01）
- **[多模型并发限流保留 count 方案]** `MultiModelRunTaskRepository.dequeue` 采用 `countExecuting + findOneAndUpdate` 两段式限流，存在竞态超发窗口；2026-07-01 评审识别 Redis+Lua 信号量方案后用户选择回滚保留现状，勿重复提议。（来源：2026-07-01）
<!-- /auto-learn: decisions -->

## Learned Preferences
<!-- auto-learn: preferences -->
<!-- /auto-learn: preferences -->
