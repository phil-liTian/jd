# 04 — 全失败 FAILED + 元数据 FAILED 落库

**What to build:** fail-soft 的退化边界——所有版本调用均失败时，整笔聚合为 `FAILED`，所有字段 `FAILED`+各自 errorCode，元数据主表写 `status=FAILED`+代表性 errorCode，字段表全 `status=3`+error_code。全失败记录用于生产故障定位与区分幂等重试历史。

聚合状态机（03 已实现）：`success == 0` → 整笔 `FAILED`。本切片聚焦全失败场景的元数据落库语义与代表性 errorCode 选取（多版本失败时主表 errorCode 取首个或按约定），并验证全失败不写幂等键（05 承接幂等判定，本切片验证元数据侧）。

> 本切片是 03 聚合逻辑的 FAILED 分支落地，主要工作量在元数据 FAILED 落库语义与测试覆盖。

**Blocked by:** 03（fail-soft 并发+聚合框架需先就位）

**Status:** ready-for-agent

- [ ] 全版本失败聚合：`success == 0` → `InferenceResponse.status=FAILED`
- [ ] 所有字段 `status=FAILED` + 各自 errorCode（HTTP 失败→`MODEL_RESPONSE_ERROR`，解析失败→`MODEL_RESPONSE_PARSE_ERROR`）
- [ ] `MetadataPersistenceService` 主表 `status=FAILED` + 代表性 errorCode；字段表全 `status=3`+error_code
- [ ] 全失败端到端 → `status=FAILED`，字段全 `status=3`，元数据主表+字段表 FAILED
- [ ] 全失败场景元数据落库不抛异常（非核心链路失败不阻塞），失败字段仍写入供追溯
- [ ] `InferenceServiceTest` 覆盖全失败 FAILED 路径
- [ ] 根目录 `mvn -T 1C -DskipTests compile` 通过
