# version-apiClientType 重构 Subagent-Driven Development Progress

Base commit: badbde5 (HEAD, 未提交，用户要求不提交不切分支)
Plan: docs/superpowers/plans/2026-08-07-version-apiClientType-重构.md
Spec: docs/superpowers/specs/2026-08-07-version-apiClientType-重构-design.md
Branch: feature_20260803_model_engine | build_mode=subagent-driven-development | tdd_mode=direct | review_mode=standard

## Global Constraint (项目级强制)

- **禁止 git 自动提交**：用户明确要求"不要提交不要切分支"。所有 implementer **禁止 git commit / git add / 切分支 / 改 git 状态**。实现+编译验证+自审后直接报告。Review 包改用 `git diff HEAD -- <files>` 生成（非 commit range）。
- 编译验证：根目录 `mvn -T 1C -DskipTests compile`（禁分模块 -pl 反复编译；但单模块 -pl -am 可用于 task 内快速验证）。
- 编译防缓存假 SUCCESS：改源码后先 `touch` 改动文件强制重编再全量编译。
- Service 层禁返回 BizResult/BizResultUtil，失败抛 BizException。
- 手动声明 Logger（禁 @Slf4j）。
- 依赖注入用 @Autowired/@Resource 字段注入。
- pojo 字段必须有 Javadoc，MongoDB 字段用 @Field("snake_case")。

## 批次划分（适应"不提交"约束 + 计划连续切换块）

- Task 1: RoutingField 新字段 — ✅ 已完成（工作区验证：mappingField/valueExtractType + getter/setter 齐全）
- Task 2: ModelInvoker 接口 — ✅ 已完成（工作区验证：接口内容与计划一致）
- Batch A (Task 3-7): OkHttpConfig + 3 Invokers + CodeEnum.MODEL_INVOKER_NOT_FOUND — pending
- Task 8: ResponseParserService extractValue + 单测 (TDD) — pending
- Batch B (Task 9-12): 连续切换块（InferenceStrategy 精简 + 6 策略删覆写 + ModelInvokerService 分发 + InferenceService 编排 + PlanRoutingCacheService 路由链）— pending
- Task 13: 删除 ModelProtocolTypeEnum/OpenApiModelInvoker/OceAgentApi + 全量编译 — pending
- Task 14: 编译防缓存验证 + 残留引用扫描 — pending
- Final: whole-branch code review — pending

## Tasks

### Task 1: RoutingField 新增 mappingField/valueExtractType — complete (工作区已存在，未提交)
### Task 2: ModelInvoker 接口 — complete (工作区已存在，未提交)
### Batch A (Task 3-7): OkHttpConfig + 3 Invokers + CodeEnum.MODEL_INVOKER_NOT_FOUND — complete (review Approved，无 Critical/Important；Minor: MallcooInvoker Base64 解码无显式 null guard 但被 try/catch 兜底)
### Task 8: ResponseParserService extractValue + 单测 — complete (7/7 测试通过；偏离: STRING 分支用 toPlainValue(root) 而非 root.toString()，测试输入改为合法 JSON 字符串 "\"分类名\""，用户确认)
### Batch B (Task 9-12) + Task 13: InferenceStrategy 精简 + 6 策略删覆写 + ModelInvokerService 分发 + InferenceService 编排 + PlanRoutingCacheService 路由链 + 删除 3 废弃文件 — complete (clean compile 全量 BUILD SUCCESS)
#### Batch B 偏离记录（计划未覆盖，需 final review 知悉）:
- **mp 模块 fieldCodes 类型迁移（计划未覆盖）**: ModelEngineVersion.fieldCodes 已从 List<Integer> 改为 List<FieldDTO>（git status 已有改动），导致 mp 的 VersionSaveRequest/VersionVo（仍用 List<Integer>）与 MapStruct VersionMapping 编译失败。用户确认「mp 也改为 List<FieldDTO>」方案，已改 VersionSaveRequest.fieldCodes / VersionVo.fieldCodes 为 List<FieldDTO>，VersionRepository.updateVersion 直接 set List<FieldDTO>（MongoDB 存 FieldDTO 文档数组）。计划 File Structure 未列 mp 改动，此为必要适配。
- **InferenceService infer 编排顺序**: 计划只说改 invoke 调用签名，但删 strategy 变量后 parse 仍需 strategy（applyFallback）。实际把 selectStrategy 移到 parse 之前（第 85-86 行），保留 strategy 局部变量传给 parse。注释更新为 valueExtractType+mappingField 提取。
- **ReceiptRecognitionStrategy SYSTEM_PROMPT_TEXT 转义**: 计划说「完整保留原常量内容」，但原文本块内含 `"""`（Python 三引号），直接写进 Java 文本块会破坏定界符。HEAD 版本用 `""\"` 转义（verbatim 保留）。实现时先恢复 HEAD 再改头（删 buildPrompt/invoke/protocolType），保留转义后的 SYSTEM_PROMPT_TEXT 原样。
### Task 14: 编译防缓存验证 + 残留引用扫描 — complete (clean compile BUILD SUCCESS；残留引用扫描仅余 InferenceService 注释中的旧名，已修正为 ModelInvokerService)
### Final: whole-branch code review — pending
