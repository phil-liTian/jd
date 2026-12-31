# Task 4 Report: 配置读仓储层（service/repository 8 个 Repository）

## 状态
DONE

## 创建的文件清单（8 个 Repository）

| 文件 | 继承 | 方法 |
|------|------|------|
| `repository/ModelEngineCapabilityRepository.java` | BaseRepository<ModelEngineCapability, Long> | getByCode(String) |
| `repository/ModelEnginePlanRepository.java` | BaseRepository<ModelEnginePlan, Long> | getById(Long), getDefaultPlan() |
| `repository/ModelEngineSubscriptionRepository.java` | BaseRepository<ModelEngineSubscription, Long> | getEffectiveByMallId(Long) |
| `repository/ModelEngineRouteRepository.java` | BaseRepository<ModelEngineRoute, Long> | getByIds(List<Long>), getOnlineByIds(List<Long>) |
| `repository/ModelEngineVersionRepository.java` | BaseRepository<ModelEngineVersion, Long> | getByIds(List<Long>), getOnlineByIds(List<Long>) |
| `repository/ModelEngineFieldRepository.java` | BaseRepository<ModelEngineField, Long> | getByCodes(List<Integer>) |
| `repository/MRecognitionMetadataRepository.java` | BaseRepository<MRecognitionMetadata, Long> | （继承 super.insert） |
| `repository/MRecognitionMetadataFieldRepository.java` | BaseRepository<MRecognitionMetadataField, Long> | （继承 super.insertBatch） |

## 依赖前置校验（实施前已逐项验证）

- [x] 6 个 ModelEngine* pojo 实体 + 2 个识别记录实体（Task 2）均存在
- [x] 6 个枚举（CapabilityStatusEnum / PlanStatusEnum / PlanTypeEnum / SubscriptionStatusEnum / RouteStatusEnum / VersionStatusEnum）均存在于 `com.jd.mallcoo.common.enums.model`，且实现 `getCode()`
- [x] service 侧 `BaseRepository` 提供 `generateNormalQuery()`（强制 biz_status=1）+ `protected MongoTemplate mongoTemplate`
- [x] 外部 jar `mc-mongodb-repository:0.1.10` 的 `MongoRepository` 经 javap 实测提供：`get(Query)`、`getList(Query)`、`insert(T)`、`insertBatch(Collection)`（与 mp 侧 `VersionRepository`/`ChangeLogRepository` 实际调用一致）
- [x] 实体字段名核对：`ModelEngineCapability.code`、`ModelEnginePlan.is_default`（Java 字段 defaultFlag，@Field("is_default")）/`type`/`status` 均与 Criteria 查询字段一致

## 编译结果

### 编译 #1（创建后首次编译）

- 命令：`JAVA_HOME=/opt/homebrew/opt/openjdk mvn -pl mc-model-engine-service -am -T 1C -DskipTests compile`
- JDK：homebrew openjdk 25.0.2（root pom source/target=17，本机无 JDK17，用 25 编译 target 17，与 Task 1-3 一致）
- 结果：BUILD SUCCESS
- 源文件数：26（Task 3 的 18 + 本次 8 个 Repository）
- 耗时：1.386s（service 模块）

### 编译 #2（touch 后重编确认非缓存）

- 命令：`touch ModelEngineVersionRepository.java` 后重跑
- 结果：BUILD SUCCESS，`Changes detected - recompiling the module!` + `Compiling 26 source files` 明确触发真实重编

## 自审

- [x] 8 个 Repository 与计划 Task 4 代码一致；唯一调整：批量方法的空集合短路从 `java.util.Collections.emptyList()` 改为 `import java.util.Collections` + `Collections.emptyList()`（更符合项目既有 import 风格）
- [x] 查询一律 `generateNormalQuery()` 起点（biz_status=1 守卫），枚举值用 `.is(Enum.CODE)`
- [x] 纯读仓储，无 Update/写逻辑（写仅由继承的 insert/insertBatch 承担）
- [x] 无 `AuthRepUtil`（service 侧无登录上下文，符合关键约束）
- [x] 包名 `com.jd.mallcoo.service.repository` 与 File Structure 一致

## Commits
无（项目禁止自动提交）

## Concerns
无。依赖前置全部实测通过，两次编译一次成功。
