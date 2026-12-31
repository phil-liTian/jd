# 05 — 幂等去重（前置判重 + 仅 SUCCESS 写键 + 可重试）

**What to build:** 新增 `IdempotencyService`，为识别链路叠加 orderNo 幂等去重——前置判重 + 后置仅 SUCCESS 写键，使 `PARTIAL/FAILED` 可重试而 `SUCCESS` 可去重，两类语义互不干扰。

前置：路由解析前 `SETNX model:idempotent:{orderNo}` 判重（TTL 60s）。SETNX 成功→正常执行识别流程；SETNX 失败（键已存在）→ 按 `order_no` 查 `m_recognition_metadata` 取 `SUCCESS>PARTIAL>FAILED` 最优最新的 SUCCESS 记录返回已有结果，不调模型、不消耗路由缓存。

后置：识别完成后，**仅整笔 `status==SUCCESS` 才写幂等键** `orderNo→metadataId`（TTL 60s）；`PARTIAL/FAILED` 不写键，宿主可用同 orderNo 重试。重试产生同 orderNo 多条元数据记录（追加不覆盖），查询时取最优最新；旧记录作审计历史保留。

幂等时序（来自设计原型）：

```
1. 前置 SETNX(orderNo) → 已存在 → 查 metadata 取最优最新 SUCCESS 返回（不调模型）
2. 路由解析（失败抛 BizException，不进 fail-soft）
3. 并发调用 + 解析 + 聚合 status
4. 元数据落库
5. if 整笔 status == SUCCESS → 写幂等键 orderNo→metadataId（TTL 60s）
   else → 不写键（宿主可重试，同 orderNo 追加新记录）
```

> 本切片依赖 02 的 SUCCESS 端到端路径；PARTIAL/FAILED 不写键的验证可用 mock 编排返回 PARTIAL/FAILED 场景，不强依赖 03/04 真实实现。

**Blocked by:** 02（需 SUCCESS 端到端路径与元数据 status 字段）

**Status:** ready-for-agent

- [ ] 新增 `IdempotencyService`：前置 `SETNX` 判重 + 重复时查 `m_recognition_metadata` 取最优最新 SUCCESS 返回
- [ ] 后置仅 `status==SUCCESS` 写键 `orderNo→metadataId`（TTL 60s）；`PARTIAL/FAILED` 不写键
- [ ] Redis key 走 `RedisKeyConstant`（幂等 key 前缀登记）
- [ ] `InferenceService` 接入幂等前置点（路由解析与模型调用之前）+ 后置写键点
- [ ] 空值防穿透：重复请求查无 SUCCESS 记录时按约定处理（不返回脏数据）
- [ ] 首次 SUCCESS → 写键；60s 内重复同 orderNo → 返回已有结果不调模型
- [ ] PARTIAL/FAILED → 不写键，同 orderNo 可重试产生新元数据记录（追加不覆盖）
- [ ] `InferenceServiceTest` 覆盖：幂等命中返回已有 SUCCESS / PARTIAL 不写键可重试
- [ ] 根目录 `mvn -T 1C -DskipTests compile` 通过
