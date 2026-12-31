# Brainstorm Summary

- Change: config-master-data
- Date: 2026-07-31

## 确认的技术方案

1. **架构分层**：全部落在 mp 模块，沿用现有扁平包结构（controller/service/repository/contract/objmapping/utils），回写修正 directory-structure.md 规范。公共基础放 common（RedisKeyConstant、MODEL_* 错误码、enums.model 子包）+ pojo（7 实体 + RouteField/PlanRoute）。
2. **实体数据模型**：7 个实体继承 BaseEntity，version.capabilityIds 改为 `List<Long>`、fieldCodes 改为 `List<Integer>`（Spec Patch，原 String JSON），capability.fieldCodes 为 `List<Integer>`。嵌入式子文档 RouteField/PlanRoute 不继承 BaseEntity。
3. **Repository 层**：7 个 Repository 继承 BaseRepository，查询以 `generateNormalQuery()` 起点，Update 用 `AuthRepUtil.buildUpdate()`（mp-core 有登录上下文）。version.capabilityIds 改数组后可用原生 MongoDB 查询。
4. **Service 层**：所有方法返回 `BizResult<T>`，Early Return 卫语句。ChangeLogService 异步写（`AsyncUtil.run` + `TryUtil.runQuietly`），CacheInvalidationService 全链路反查清缓存。Service 层不构建 Update/Query，只传 request 给 Repository。状态流转校验（Version/Route/Plan/Subscription）。
5. **DTO/MapStruct/Controller**：Request 放 contract 包（禁 `@Field`），响应用 Vo 后缀放 contract.vo 包，MapStruct Mapper 放 objmapping 包（toVo/toVoList），Controller 只调 Service + `@Validated`。
6. **Redis Key 缓存清理**：RedisKeyConstant 放 common.constant 包，model: 前缀体系 + `Convert.toStr()`。全链路反查 version→route→plan，全部 `TryUtil.runQuietly` 包裹。边界条件：空集合保护、Redis 不可用降级、飞行中请求最终一致性、变更日志异步丢失可接受。
7. **错误码/测试/风险**：CodeEnum 新增 MODEL_* 段 2101-2115（15 个）。集成测试连现有测试库实例（`@SpringBootTest` + application-test.properties，非 mock），测试数据隔离用唯一前缀 + `@AfterEach` 清理。非核心 CRUD 靠编译 + 人工 curl。

## 关键取舍与风险

- **capability_ids/fieldCodes 改数组偏离 README** → 回写 README §10.3 + version spec + design.md 决策2（Spec Patch）。收益：原生 MongoDB `$in`/`.is()` 查询，消除 Java 层 JSON 过滤。
- **mp 包结构偏离 directory-structure.md** → 回写修正规范。收益：不强行迁移现有扁平结构。
- **变更日志异步丢失** → 主操作成功即返回，change_log 异步写；可接受（审计非强一致），verify 阶段可抽样对账。
- **集成测试库依赖外部环境** → 占位符注入，测试不可达时 build 阶段先 `mvn -DskipTests compile`，集成测试在 verify 阶段单独跑。
- **MongoRepository 外部 jar 方法签名未实测** → build 阶段首次编译验证 insert/updateOne/findOneAndUpdate/getPage 等签名，不一致即时调整。
- **缓存与飞行中请求竞态** → 符合 README §14.4 最终一致性，只清缓存不回滚飞行请求。

## 测试策略

集成测试连现有测试库实例（非 mock、非 Testcontainers）：
- 在 `mc-model-engine-mp/src/test/java` 新建测试目录，配 `application-test.properties` 指向测试 MongoDB + Redis 实例
- `@SpringBootTest` + 自定义 profile，连真实测试库
- 覆盖核心约束：每能力域唯一上线模板、默认方案唯一 + 测试方案不可设默认、每商场唯一生效订阅 + 切换、版本状态流转、变更日志写入、缓存 key 清理
- 测试数据隔离：每用例唯一 mallId/code 前缀，`@AfterEach` 清理
- 非核心 CRUD 不逐一写集成测试，靠核心约束测试 + 全量编译 + 人工 curl

## Spec Patch

1. **version spec / design.md 决策2**：version.capabilityIds 改为 `List<Long>`、fieldCodes 改为 `List<Integer>`（原 String JSON）
2. **README §10.3**：version 表结构 capability_ids/field_codes 类型从 String(JSON) 改为数组
3. **directory-structure.md**：mp 模块包结构说明改为"沿用扁平包（controller/service/repository/contract/objmapping/utils），不强制 host/core/contract 三层"
