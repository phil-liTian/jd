# 01 — Prefactor: 扩展契约与实体承载 status/errorCode

**What to build:** 为 fail-soft 改造铺地基——在契约层与持久化层引入 status/errorCode 字段，但不改变任何现有行为（expand 阶段，旧代码继续工作）。

新增 `RecognitionStatusEnum`（三态码 `SUCCESS=1 / PARTIAL=2 / FAILED=3`，字段级只用 1/3，PARTIAL 仅整笔聚合层）。`FieldResult` 扩展 `status:Integer` + `errorCode:String`。`InferenceResponse` 扩展顶层 `status:Integer`。识别元数据实体 `MRecognitionMetadata` 扩展 `status:Integer` + `errorCode:String`；`MRecognitionMetadataField` 扩展 `status:Integer` + `errorCode:String`（落 `error_code`）。所有新字段默认值不破坏现有 fail-fast 路径。

**Blocked by:** 无 — 可立即开始

**Status:** ready-for-agent

- [ ] `RecognitionStatusEnum` 落 `common/enums/model/`，码值 1/2/3，含 javadoc
- [ ] `FieldResult` 加 `status`/`errorCode`（getter/setter + Schema 注解）
- [ ] `InferenceResponse` 加顶层 `status`
- [ ] `MRecognitionMetadata` 加 `status`/`errorCode`（`@Field` snake_case）
- [ ] `MRecognitionMetadataField` 加 `status`/`error_code`
- [ ] 根目录 `mvn -T 1C -DskipTests compile` 通过
- [ ] 现有 4 个单元测试仍绿（新字段默认值不影响 fail-fast 现状）
