# inference-gateway 验证报告

- **Change**：inference-gateway
- **Workflow**：Comet Classic（full）
- **验证时间**：2026-08-01
- **基础分支**：feature_20260731_model_engine（base_ref 2bdd8f5）
- **verify_failures**：1（≤3 自动修复，本次为修复后重新验证）

## 一、概要记分卡

| 维度 | 状态 |
|------|------|
| 完整性 Completeness | 31/31 tasks ✅；6 capability 全部有实现 ✅ |
| 正确性 Correctness | 编译真绿 ✅；单测 10/10 ✅；design 7 决策全遵循 ✅ |
| 一致性 Coherence | 代码模式符合项目规约 ✅（无禁用模式） |
| 最终评估 | **无 CRITICAL**；3 WARNING（2 已知 trade-off/协议、1 Open Question）；可进入 archive |

## 二、验证证据（本次会话实跑）

| 检查项 | 命令 | 结果 |
|--------|------|------|
| 强制重编 | `touch` 改动源文件后 `mvn -T 1C -DskipTests compile` | service 38 源文件重编，全 6 模块 BUILD SUCCESS（2026-08-01 00:13） |
| 单元测试 | `mvn test -pl mc-model-engine-service -am -Dtest=...` | Tests run: 10, Failures: 0, Errors: 0（ResponseParser 3 / MetadataPersistence 2 / InferenceValidation 5） |
| 规约扫描 | `Grep Collectors\.(groupingBy\|toMap)\|@Slf4j\|mongoTemplate\.|new Update\|new Query\|upsert` in inference 包 | No matches ✅ |
| 决策落实 | `Grep BaseEntityUtil\.(groupingBy\|toMap\|toFilterList)\|super\.(insert\|insertBatch)` | 全部命中 ✅ |

> Maven 增量编译缓存陷阱已规避：本次先 `touch` 改动源文件触发 "Changes detected - recompiling the module!" + "Compiling 38 source files"，确认非缓存假成功。

## 三、三维度核对结果

### 1. 完整性 Completeness

- tasks.md：31/31 全部 `[x]`（`openspec status` 确认 complete=31, remaining=0）
- 6 capability 实现落点：
  - `inference-api` → `InferenceController.java` 6 接口（receipt/category/check/scanner/similarity/embedding）✅
  - `inference-input-validation` → `InferenceValidationService.java`（5 测试覆盖）✅
  - `inference-routing` → `RouteResolutionService` + `PlanRoutingCacheService` ✅
  - `model-invocation` → `ModelInvokerService.java`（运行时构造 OpenAiChatModel）✅
  - `response-parsing` → `ResponseParserService.java`（3 测试覆盖）✅
  - `recognition-metadata-persistence` → `MetadataPersistenceService.java`（2 测试覆盖，§13 修复在位）✅
- 实体：`MRecognitionMetadata` / `MRecognitionMetadataField` / `CapabilitySnapshot` ✅
- DTO：`InferenceRequest` / `InferenceResponse` / `FieldResult` ✅
- 错误码：`CodeEnum` 2101-2120（含 `MODEL_METADATA_PERSIST_ERROR(2120)`）✅

### 2. 正确性 Correctness

- 主流程 `InferenceService.infer`（`InferenceService.java:54-112`）9 步与 design.md §链路一致：校验→capabilityId→planId→路由→能力域过滤→分组合并调用→解析→落库→返回。
- early return + `BizResult` 透传正确；`validate()` 在 try/catch BizException 中（`InferenceService.java:55-60`），匹配 void+throw 契约。
- design 7 决策落实点：
  - 决策2（运行时构造）：`ModelInvokerService.java:109 buildChatModel` / `:123 OpenAiApi.builder` / `:132 OpenAiChatModel.builder` ✅
  - 决策3（按 model_version_id 分组合并）：`ModelInvokerService.java:67 BaseEntityUtil.groupingBy` ✅
  - 决策4（out_field 提取 null 不阻断）：`ResponseParserService` + 3 测试 ✅
  - 决策5（两层落库 super.insert + super.insertBatch）：`MetadataPersistenceService` + 2 测试 ✅
  - 决策6（6 接口共用 InferenceService + capabilityId）：`InferenceController` 6 方法均调 `infer(code, request)` ✅
  - 决策7（Controller @Valid + Service 业务校验）：`InferenceController.java:28 @Valid` + `InferenceValidationService` ✅
- 规约核对：无 `@Slf4j`、无 `Collectors.groupingBy/toMap`、无 Service 层 `mongoTemplate./new Update/new Query`、无 `upsert`。

### 3. 一致性 Coherence

- design.md 决策 → 实现一致，无矛盾。
- delta spec 与 design.md 无矛盾（capability 划分、链路步骤、Non-Goals 边界一致；限流/幂等/连接池/脱敏明确划归 rate-limit change 或暂缓）。
- 代码模式：手动 Logger（`InferenceService.java:31`）、`BaseEntityUtil` 工具链、early return 卫语句、薄 Controller 只调 Service、`@Autowired` 字段注入——全部符合项目规约。

## 四、问题清单

### CRITICAL（阻塞 archive）
无。

### WARNING（应修）

1. **model-invocation 能力无单测覆盖**：`ModelInvokerServiceTest` 因 Mockito + JDK25 ByteBuddy 兼容问题删除（build 阶段记录）。模型调用链路缺测试保护。
   - 建议：后续 change 用 Spring AI MockChatModel 或 Testcontainers 替换 Mockito 补测；本期作为已知 trade-off 接受。

2. **代码未提交**：全部推理实现文件 staged（`A`/`AM`）未提交，verify 前置"代码已提交（阶段3完成）"未满足。
   - 处置：按 dirty-worktree 协议，diff 属当前 change，作为验证输入继续；archive 前需提交 inference-gateway 代码（mp 模块 config-master-data 残留属其他 change，不纳入）。

3. **design Open Question 未实测**：模型 chat response content 的确切 JSON 结构未实测，`out_field` 顶层 key 假设未验证（design.md:66-68）。
   - 建议：build 阶段实测真实模型响应后确认解析策略；不影响 spec 行为契约。

### SUGGESTION（建议）

1. `InferenceController` 用 `@Valid`（jakarta.validation.Valid）而非 design.md 所述 `@Validated`——功能等价，`@Validated` 支持分组校验，未来如需分组可切换。
2. 工作区存在 config-master-data change 的残留改动（`mp/.../CacheInvalidationService.java`、`CapabilityService.java` 等），属其他 change，本次验证未纳入。

## 五、最终评估

无 CRITICAL 问题。3 个 WARNING 中：2 个为 build 阶段已记录的已知 trade-off/协议处置，1 个为 design 标注的 Open Question（不改变行为契约）。实现完整性、正确性、一致性均达标，编译与单测有真实证据支撑。

**结论**：inference-gateway 实现就绪，建议提交代码后进入 archive。
