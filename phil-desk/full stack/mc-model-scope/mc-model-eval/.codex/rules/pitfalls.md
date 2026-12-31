# 踩坑记录
<!-- auto-learn: rules -->
- **[MongoDB 查询枚举值必须用 .getCode()]** Repository 中 `Criteria.where(...).is(SomeEnum.VALUE)` 会传入枚举对象，MongoDB 无法匹配存储的整数，必须用 `.is(SomeEnum.VALUE.getCode())`。（来源：2026-06-26）
- **[Logger 声明规范]** 禁止使用 `@Slf4j` 注解，必须手动声明：`private static final Logger logger = LoggerFactory.getLogger(XxxService.class);`，变量名用 `logger`。（来源：2026-06-13）

- **[Repository Update 规范]** mp-core 的 Repository 中构建 Update 对象必须用 `AuthRepUtil.buildUpdate()`，禁止直接 `new Update()`，它会自动填充 updator_id/updator/update_time。（来源：2026-05-29）
- **[task-core Update 例外]** task-core 的自动续期服务（RuleConfigAutoRenewService）直接用 `new Update()`——task-core 无登录上下文，AuthRepUtil 约束只适用于 mp-core。（来源：2026-06-12）
- **[Java 11 语法限制]** 项目 Maven 编译 source/target 为 11，禁止在 mp 等模块使用 switch 表达式、箭头 case、`Stream.toList()` 等 Java 14+ 语法，否则编译报错 "Switch Expressions are supported from Java 14 onwards only"。（来源：2026-07-17）
- **[Redis 空值防穿透]** 白名单类 Redis 缓存：MongoDB 查询返回空集合时也必须写入缓存（空 Set），TTL 与正常命中相同，防止高频穿透。（来源：2026-06-12）
- **[Comet worktree CWD]** worktree 中执行 comet-state 命令时，需从包含 `openspec/` 目录的主仓库根路径运行，worktree 子目录（mc-photobonus/）找不到 .comet.yaml。（来源：2026-06-12）
- **[Redis key 规范]** 新增 Redis key 必须用 `PHOTOBONUS_KEY_PREFIX` 体系下的分类前缀常量（如 `ABNORMAL_AMOUNT_KEY_PREFIX`），禁止硬编码字符串前缀；用 `Convert.toStr()` + 模板替换构建动态 key。（来源：2026-06-12）
- **[DTO 转换必须用 MapStruct]** 所有 Entity → DTO 的转换必须使用 MapStruct（在对应模块的 `objmapping/` 包下创建 `@Mapper` 接口），禁止在 Service 中手写 getter/setter 逐字段转换。包括但不限于 mp-core、task-core 等所有模块的 DTO 转换场景。（来源：2026-06-26，更新并泛化了 2026-06-17 的 ExportService 规则）
- **[导出接口独立权限]** 导出接口不能复用列表查询的权限常量，必须在 Permission.java 中新增独立的 EXPORT 权限常量（如 MC_RISK_ENTITY_SNAPSHOT_LIST_EXPORT）。（来源：2026-06-17）
- **[Service 层禁止构建 Update/Query等]** Service 层禁止出现 `Update` 构建语句（`AuthRepUtil.buildUpdate()`/`new Update()`），数据更新逻辑必须封装在 Repository 方法内，Service 只传 request 参数。（来源：2026-06-17）
- **[DTO/Request 禁用 @Field]** mp-contract 下的 DTO 和 Request 类不是 MongoDB 实体，禁止 import 或使用 `@Field` 注解，该注解仅用于 pojo 实体类。（来源：2026-06-17）
- **[禁止 MongoDB upsert]** Repository 中禁止使用 `mongoTemplate.upsert()`，因为 upsert 在文档不存在时生成 ObjectId，而项目主键为 Long 类型。正确做法：`super.get()` 查询，不存在则 `AuthRepUtil.initializeCreate` + `super.insert`，存在则 `super.updateOne`。（来源：2026-06-18）
- **[Long 数值比较用 BaseNumberUtil]** 两个 Long 对象比较大小/相等必须用 `BaseNumberUtil.eq(a, b)`，禁止 `.equals()` 或 `==`，防止自动拆箱异常或对象引用陷阱。（来源：2026-06-18）
- **[Repository 查询起点必须是 generateNormalQuery()]** 所有 Repository 查询必须以 `generateNormalQuery()` 为起点，禁止 `new Query(...)` 绕过 `biz_status` 过滤，否则会命中软删除记录。（来源：2026-06-18）
- **[新增后立即查询用 primaryPreferred]** insert 之后若需立即读取该记录，查询方法必须传 `ReadPreference.primaryPreferred()`，防止从从节点读到尚未同步的数据（写后读一致性）。（来源：2026-06-18）
- **[filter+toList 用 toFilterList]** `stream().filter(pred).collect(Collectors.toList())` 改用 `BaseEntityUtil.toFilterList(col, pred)`，与现有 Collectors 禁用规则一致。（来源：2026-07-01）
- **[状态机单一终态]** 异常路径的兜底回退与 failTask 不能叠加调用，task_status 终态只能由单一服务（fallback）决定，否则状态被覆盖、语义混乱。（来源：2026-07-01）
- **[全量编译验证]** 编译验证必须 `mvn compile`（不带 `-pl` 选模块）全量编译整个多模块项目；用 `-pl` 只编部分模块会漏掉跨模块依赖的编译失败，导致反复"发现错误→修→再编"循环。（来源：2026-07-01）
- **[AbnormalBehaviorRecord 双字段语义]** `intercept_type`（1-用户异常/2-商户异常/3-单日单商场/4-单日单商户）与 `disposal_type`（DisposalTypeEnum：1-平台人工/2-商场人工/3-拦截）是两个独立维度，`createInterceptRecord` 的 disposalType 参数必须传 `DisposalTypeEnum` 处置码，禁止误传 `INTERCEPT_TYPE_*`。（来源：2026-07-01）
- **[checkAndStartCycle 双调用点防重复计数]** `BehaviorRiskControlUtils.checkAndStartCycle(orderNo)` 在 submit 和 confirm 两处都被调用，且单商户表单 submit 时 `userMarkRes` 已置 true；把 confirm 维度计数移进该方法会与 submit 块重复计数，confirm 计数须保留为外部独立调用。（来源：2026-07-01）
- **[新通用工具类放 common]** 新增通用工具（如 RedisUtils）应放 `mc-photobonus-common`，禁止在 service-core/task-core 各建一份；`BehaviorRiskControlUtils` 两份是历史包袱需手工同步，勿再制造新重复。（来源：2026-07-01）
- **[Future 超时 cancel]** `future.get(timeout, unit)` 捕获超时/异常后必须追加 `future.cancel(true)`，否则后台线程仍在等待 IO 响应，浪费线程资源。（来源：2026-06-27）
- **[SDK 图片下载]** task-core 的图片下载直接使用 SDK `ImageClientService.getImageBytes()`，该 SDK 已内置 OSS/MC 双通道降级，无需自己封装重试。（来源：2026-06-27）
- **[批量插入用 super.insertBatch]** Repository 批量插入禁止 `mongoTemplate.insertAll`/upsert，必须用 `super.insertBatch(Collection)`（`MongoRepository` 基类方法，内部反射处理 `@AutoIncKey` 自增主键），单条用 `super.insert`。（来源：2026-07-02）
- **[凯德商场识别]** `contract_mall` 集合中 `contract_id=1` 才是凯德商场（非全部合约商场）；用 `ContractMallRepository.getByContractIds(Set.of(1L))` 取凯德 mallId；`Mall_SPMall` 无凯德标识字段。（来源：2026-07-02）
- **[Doris 查询排除用 SQL NOT IN]** 需排除特定 mallId（如凯德）的批量订单查询，必须在 SQL 层用 `wrapper.notIn(Order::getMallId, ids)` 过滤，禁止先全量查出再 Java 层 `removeIf`（避免无效数据加载 + filter 清空 batch 导致分页 lastId 越界/死循环）。（来源：2026-07-02）
- **[IP 黑名单限制等级枚举]** `BlackIpLevelEnum`：FORBID(1 禁止提交)/RETRY(2 允许重试进人工)/MANUAL(3 允许首次进人工)/NORMAL(4 正常逻辑)；`BlackIpRuleConfig.restrictionLevel` 存 code。（来源：2026-07-02）
- **[IP 黑名单生效依赖 Redis]** 写 `black_ip_rule_config` 后必须同步写 Redis `RedisKeyConstant.buildBlackIpKey(ip)=restrictionLevel`（带 TTL），否则拉黑不生效；task-core 参考 `RuleConfigAutoRenewService.renewBlackIp`，用 `RedisUtils.set(key, level, ttlSeconds)`。（来源：2026-07-02）
- **[upsert 必须走 get+insert/update]** Repository 写"存在则更新、不存在则插入"逻辑时禁止 `mongoTemplate.upsert`（主键 Long，upsert 生成 ObjectId），即使 `setOnInsert("_id", snowflakeId)` 也属违规；用 `super.get()` 查 + `super.insert`/`super.updateOne`。（来源：2026-07-07）
- **[CollUtil.defaultIfEmpty 回退单值当心 [null]]** `CollUtil.defaultIfEmpty(list, CollUtil.newArrayList(x))` 在 x 为 null 时得到 `[null]`；回退单元素前必须判 `x != null`，或用 `CollUtil.isNotEmpty(list) ? list : (x!=null?List.of(x):List.of())`。（来源：2026-07-07）
- **[recognize→submit 两段式流程的 coreSubmit 时序]** recognize 末尾若无条件 `coreSubmit` 会把 `order.submit` 置 true，导致后续 submit 命中"当前订单已提交"守卫。配置了"用户录入字段"时 recognize 不得提前 coreSubmit，需返回 orderNo 让前端走录入页→submit 携带 simpleOtherInfo。（来源：2026-07-07）
- **[编译验证防 IDE 缓存假 SUCCESS]** 新增/改源码后 `mvn compile` 秒回 BUILD SUCCESS 且耗时极短（如全 reactor 仅 1.5s），多半命中 IDE 已编好的 target/classes 旧缓存，掩盖真实编译错误。必须先 `touch` 改动的源文件强制重编再全量编译确认，勿信 IDE 缓存。（来源：2026-07-17）
- **[CommonEnum.getEnum 单参会抛异常]** `CommonEnum.getEnum(code, clazz)` 内部 `orElseThrow()`，遇枚举未覆盖的历史/脏数据 code 直接抛异常；需容错降级时用三参重载 `getEnum(code, clazz, defaultValue)`（内部 `orElse(default)`）。（来源：2026-07-17）
- **[Controller/Service 类名全局唯一]** Spring 默认按简单类名生成 bean 名，不同包下同名类（如 `controller.mc.OrderDetailController` 与 `controller.check.OrderDetailController`）会 `ConflictingBeanDefinitionException` 启动失败；新建 Controller/Service 前须确保简单类名全局唯一，命名与其 Service 对齐（如 `OrderDetailAggregateController` 配 `OrderDetailAggregateService`）。（来源：2026-07-17）
<!-- /auto-learn: rules -->

## Learned Decisions
<!-- auto-learn: decisions -->
- **[多模型部分失败策略]** 多模型并行调用仅当全部模型失败才失败任务；部分成功时继续一致性判断/影子落库，失败模型计入 failed_models/timed_out_models，避免丢失观测样本。（来源：2026-07-01）
- **[多模型并发限流保留 count 方案]** `MultiModelRunTaskRepository.dequeue` 采用 `countExecuting + findOneAndUpdate` 两段式限流，存在竞态超发窗口；2026-07-01 评审识别 Redis+Lua 信号量方案后用户选择回滚保留现状，勿重复提议。（来源：2026-07-01）
<!-- /auto-learn: decisions -->

## Learned Preferences
<!-- auto-learn: preferences -->
<!-- /auto-learn: preferences -->
