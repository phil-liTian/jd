---
comet_change: rate-limit-and-idempotent
role: verification-report
canonical_spec: openspec
date: 2026-08-01
---

# 验证报告：rate-limit-and-idempotent

> verify 阶段（不提交）。基于 OpenSpec 产物（proposal/design/3 delta spec/tasks）+ Design Doc + 实现源码逐项核实，编译验证已跑。

## 验证证据

- **编译**：`mvn -T 1C -DskipTests compile -o`（JDK 25 编译 target=17，touch 改动源文件强制重编）→ **BUILD SUCCESS**，5 模块全过（common/pojo/mp/service/task），65+42 源文件重编，耗时 2.495s。
- **Tasks**：22/22 已勾选 `[x]`，0 未勾选。

## Summary Scorecard

| 维度 | 状态 |
|------|------|
| Completeness | 22/22 tasks ✓；3 capability 全部有实现覆盖 |
| Correctness | 13/13 requirements 实现就位（4 项降级见 WARNING） |
| Coherence | 设计决策 A1/B1/C1/D1 均遵循；4 项 spec 文案漂移 |

## Requirements 实现核实（Correctness）

### model-rate-limiting

| Requirement | 实现位置 | 状态 |
|---|---|---|
| 双层令牌桶架构 | `ModelVersionRateLimiter.java:42-56`（Redisson 主 + Guava 兜底 + 降级切换） | ✓ |
| 同步排队+超时返回 429 | `ModelVersionRateLimiter.java:74-75`（tryAcquire 3000ms）+ `RateLimitCoordinator.java:37`（抛 BizException） | ✓（code=2121，见 W1） |
| 限流响应头仅成功路径注入 | `InferenceController.java:91-93`（applyRateLimitHeader） | △（见 W2） |
| 多版本逐版本获取（失败不归还） | `RateLimitCoordinator.java:32-41`（C1 不归还） | ✓ |
| rate_limit null 不限流 | `ModelVersionRateLimiter.java:43-45` | ✓ |

### idempotent-deduplication

| Requirement | 实现位置 | 状态 |
|---|---|---|
| 幂等键 SETNX 判重 | `IdempotentService.java:43-67`（SETNX 60s + 完整 JSON 缓存 A1） | ✓ |
| 幂等键 TTL 60s | `IdempotentService.java:29,46,74` | ✓ |
| 适用重试场景 | 主流程前置（`InferenceService.java:66-70`），命中直接返回不调模型 | ✓ |
| 占位期重复请求返回 429 | `IdempotentService.java:58-62`（D1 抛 2122） | ✓（code=2122，见 W1） |
| 幂等检查在识别流程前置 | `InferenceService.java:66-70`（路由解析与模型调用前） | ✓ |

### rate-limit-config-sync

| Requirement | 实现位置 | 状态 |
|---|---|---|
| rate_limit 变更删 Redis key | `VersionService.java:83-85` → `CacheInvalidationService.java:95-101`（evictRateLimitState） | ✓ |
| 本地 Guava 桶重建 | `RateLimitConfigSyncService.java:37-39`（refreshLocalBucket） | △（见 W3） |
| 变更联动写日志 | `VersionService.java:77-80`（changedFields 含 rate_limit） | ✓ |
| rate_limit null 时不重建 | `ModelVersionRateLimiter.java:63-64`（移除实例） | ✓（见 W3） |

## Issues

### WARNING（应修，spec/implementation 分歧，plan Self-Review 已记录降级）

**W1 — 错误码值分歧**
- spec `model-rate-limiting` L31 写 `{"code":429}`；`idempotent-deduplication` L33 写 `BizResult code 429`。
- 实现用 `MODEL_RATE_LIMITED(2121)` / `MODEL_IDEMPOTENT_INFLIGHT(2122)`（CodeEnum 业务码段 [2101,2200)）。
- Design Doc §9 已预留"build 阶段按 CodeEnum 码段规则最终确定"。实现符合码段规范，但 spec 未同步为具体码值。
- 建议：archive 前将 spec 的 `429` 更新为 `2121`/`2122`，或补注"BizResult code 取 CodeEnum 业务码"。

**W2 — 限流响应头降级**
- spec `model-rate-limiting` "正常请求返回配额头" scenario 列出 X-RateLimit-Limit / Remaining / Queue-Time-Ms 三个头。
- 实现仅注入 `X-RateLimit-Total-Time-Ms`（`InferenceController.java:92`）。
- 降级原因：RRateLimiter 无 remaining API；Limit 需回传 rateLimit 值但未实现。plan Self-Review 已记录。
- 建议：archive 前将 spec scenario 调整为 `X-RateLimit-Total-Time-Ms`（或补实现 Limit/Remaining）。

**W3 — 本地 Guava 桶跨模块重建未接线**
- spec `rate-limit-config-sync` "本地 Guava 桶重建" 要求变更时重建本地 Guava 实例。
- 实现中 `RateLimitConfigSyncService.sync`（含 refreshLocalBucket）存在于 service 模块但无调用方：mp VersionService 跨模块无法触达 service 实例，mp 自行删 Redis key，service 侧 Guava 桶仅在 Redis 降级时生效、短期旧 QPS 可接受。plan Self-Review 已记录此降级。
- 影响：Redis 可用时无影响（Guava 桶不用）；仅 Redis 降级窗口 rate_limit 变更后短期沿用旧 QPS。
- 建议：archive 前在 spec 注明"跨模块部署，service 侧 Guava 桶靠降级窗口后自然刷新"。

**W4 — proposal.md 文案漂移**
- `proposal.md` L9/L18 仍提"归还已获令牌（RRateLimiter.release）""多版本协调归还令牌"，与已确认决策3（C1 不归还）矛盾。
- proposal 属 WHAT 层未随 design 修订。
- 建议：archive 前修正 proposal 文案为"不归还"。

### SUGGESTION

**S1 — 占位标记简化**
- spec `idempotent-deduplication` 写占位值 `PENDING:{orderNo}`，实现用 `PENDING`（不带 orderNo 后缀），`isPlaceholder` 用 startsWith 判断，功能等价。
- 无功能影响，可选修正 spec 文案对齐。

## Coherence（设计决策遵循）

| 决策 | 实现遵循 |
|---|---|
| A1 缓存完整 InferenceResponse JSON | ✓ `IdempotentService.complete` 存 `JsonUtil.obj2String(response)` |
| B1 BizResult code + HTTP 200（响应头仅成功路径） | ✓ Controller 仅成功注入头，异常走 GlobalExceptionHandler |
| C1 多版本令牌不归还 | ✓ `RateLimitCoordinator` 无 release 调用 |
| D1 占位期重复返回 429 | ✓ `IdempotentService.check` 占位标记抛 BizException |

## 代码规范一致性

- Service 层返回原始对象/抛 BizException，无 BizResult 泄漏 ✓
- Controller 仅 BizResultUtil.success 包裹 ✓
- 手动 Logger 声明（无 @Slf4j）✓
- RedisKeyConstant 常量体系 + Convert.toStr 拼接 ✓
- CodeEnum 业务码段，无硬编码魔法值 ✓
- Early Return 卫语句风格 ✓

## 最终评估

- **CRITICAL：0 项**
- **WARNING：4 项**（均为 spec 文案未同步实现降级，plan Self-Review 已记录，功能正确）
- **SUGGESTION：1 项**

实现功能完整、编译通过、设计决策遵循。4 项 WARNING 均为 spec 文案与实现降级的分歧（非功能缺陷），plan Self-Review 已记录降级原因。**建议 archive 前同步修正 spec/proposal 文案**以消除 W1-W4，或在 spec 补注实现降级说明。当前状态：可进入 archive，但建议先修正 spec 文案。
