---
date: 2026-08-01
feature: inference-fail-soft
status: ready-for-agent
revises: openspec/changes/rate-limit-and-idempotent (model-rate-limiting, idempotent-deduplication)
supersedes-clauses: rate-limit 整笔 429 + 归还令牌；idempotent 识别完成后写键
adr: docs/adr/0001-partial-success.md
glossary: CONTEXT.md
---

# 识别网关 fail-soft 部分成功（inference-fail-soft）

## Problem Statement

识别网关（inference-gateway）已实现路由解析、模型调用、响应解析、两层元数据落库，但调用层是**全有或全无**：一次识别需多个模型版本时（各管不同字段），`ModelInvokerService` 顺序调用各版本，**首个版本失败即整体 `MODEL_RESPONSE_ERROR` 返回，中断剩余版本**。这导致：

- 单个模型版本瞬态抖动（HTTP 超时/非 200/解析失败）拖垮整笔识别，宿主拿不到本可识别成功的字段。
- 宿主重试需为已成功的字段再次付费调用模型，重复成本高。
- 响应体只区分"全成功"或"整笔失败"，宿主无法判断哪些字段可补、哪些字段可重试。

同时，进行中的 `rate-limit-and-idempotent` 变更当前设计为**限流超时整笔 429 + 归还令牌**、**幂等键识别完成后无条件写入**——与"尽量返回成功字段"的目标矛盾：一次限流就让整笔 429，宿主拿不到任何字段；部分成功也写幂等键则宿主无法用同 orderNo 重试补失败字段。

从宿主视角：我希望一次识别中能拿到的字段尽量都拿到，失败字段清晰标记可重试，限流不整笔拒绝，重试能补失败字段而不重复已成功字段。

## Solution

将识别调用层从 fail-fast 重构为 **fail-soft 部分成功**：

- **字段级 fail-soft**：多版本调用并发发起（`AsyncUtil.supply` + `allOfJoin` 等全部完成含失败），某版本失败只标记该版本承载的字段 `status=FAILED` + `errorCode`，**不中断其他版本**，最大化字段覆盖率。
- **整笔 status 三态聚合**：按字段 `status` 聚合顶层 `status`——全成功→`SUCCESS`；全失败→`FAILED`；混写→`PARTIAL`。`value=null & status=SUCCESS`（版本成功但模型未返回该字段）算成功，不拉低整笔。
- **始终 HTTP 200**：整笔永远 `HTTP 200 + BizResult{code:1, data:InferenceResponse}`；限流超时不再整笔 429，改为该版本字段 `status=FAILED + errorCode=MODEL_RATE_LIMITED`（fail-soft），宿主按 errorCode 判断该字段可立即重试。
- **幂等只锁 SUCCESS**：仅整笔 `status=SUCCESS` 才写幂等键占位（TTL 60s）；`PARTIAL/FAILED` 不写键，宿主可用同 orderNo 重试，重试产生同 orderNo 多条元数据记录（审计历史，查询取 `SUCCESS>PARTIAL>FAILED` 最优最新）。
- **路由解析失败是硬错误**：方案/路由/能力域缺失、字段无版本映射等"无法路由"场景不走 fail-soft，抛 `BizException`（`MODEL_PLAN_ROUTING_EMPTY` 等），由 `GlobalExceptionHandler` 转 `BizResult.fail`——属"请求未进识别执行层"，与 fail-soft（已进识别执行层、版本调用失败）语义边界明确。
- **元数据混写落库**：主记录写聚合 `status`，字段级记录成功（`status=1`）+失败（`status=3`+`error_code`）字段均落，与响应 `FieldResult` 对称，供生产故障逐字段追溯。

详见 `docs/adr/0001-partial-success.md` 与 `CONTEXT.md` 域术语表。

## User Stories

1. 作为宿主，我希望某模型版本失败时仍拿到其他版本识别成功的字段，以便先用能用的字段推进业务。
2. 作为宿主，我希望每个字段携带成功/失败状态与 errorCode，以便逐字段决定是否重试。
3. 作为宿主，我希望整笔响应始终是 HTTP 200 + 聚合 status，以便不把传输成功与识别成功混为一谈。
4. 作为宿主，我希望限流的字段标记 FAILED + MODEL_RATE_LIMITED 而非整笔 429，以便立即重试该字段而非整笔。
5. 作为宿主，我希望限流不中断其他版本调用，以便最大化字段覆盖率。
6. 作为宿主，我希望 status=PARTIAL/FAILED 时可用相同 orderNo 重试，以便从瞬态失败中恢复。
7. 作为宿主，我希望 status=SUCCESS 后 TTL 内重复请求原样返回已有结果，以便 MQ/网络重试不产生重复识别成本。
8. 作为宿主，我希望重试产生新识别而非复用历史值，以便拿到最新模型结果（旧记录仅作审计）。
9. 作为宿主，我希望 value=null 但版本调用成功的字段算成功，以便模型偶发漏返字段不被误报为失败。
10. 作为运维，我希望主元数据记录带 SUCCESS/PARTIAL/FAILED status，以便监控识别成功率与部分成功率。
11. 作为运维，我希望字段级元数据记录失败字段的 error_code，以便逐字段定位生产故障。
12. 作为运维，我希望成功+失败字段都落元数据，以便完整追溯一笔识别的逐字段结果。
13. 作为运维，我希望同 orderNo 多次重试的元数据记录都保留（追加不覆盖），以便审计重试历史。
14. 作为运维，我希望路由解析失败（方案/路由/能力域缺失）作为独立硬错误上报，以便及时发现配置缺口。
15. 作为配置负责人，我希望字段无版本映射时抛配置错误而非降级为 fail-soft，以便不掩盖不完整路由配置。
16. 作为引擎，我希望多版本调用并发执行，以便整笔延迟取决于最慢版本而非各版本之和。
17. 作为引擎，我希望某版本失败不中断剩余版本，以便字段覆盖率最大化。
18. 作为引擎，我希望限流（令牌桶）作为并发天然阀门，以便无需额外的并发数控制。
19. 作为引擎，我希望路由解析在 fail-soft 范围之外，以便"无法路由"与"版本调用失败"两类失败语义清晰分离。
20. 作为引擎，我希望幂等检查在路由解析与模型调用之前，以便重复请求不消耗路由缓存与模型调用资源。
21. 作为引擎，我希望聚合规则按字段 status（非 value）判定，以便模型漏返字段（value=null & status=SUCCESS）不污染整笔状态。
22. 作为引擎，我希望仅 SUCCESS 写幂等键，以便 PARTIAL/FAILED 可重试而 SUCCESS 可去重，两类语义互不干扰。

## Implementation Decisions

### 模块与接口

- **common 新增 `RecognitionStatusEnum`**（`common/enums/model/`）：三态码 `SUCCESS=1 / PARTIAL=2 / FAILED=3`。字段级只用 `SUCCESS(1)/FAILED(3)`，`PARTIAL` 仅出现在整笔聚合层。
- **common `CodeEnum`**：复用已有 `MODEL_RATE_LIMITED`、`MODEL_RESPONSE_ERROR`、`MODEL_RESPONSE_PARSE_ERROR`、`MODEL_PLAN_ROUTING_EMPTY`、`MODEL_METADATA_PERSIST_ERROR`；无新增错误码（缺则补）。
- **service contract `FieldResult` 扩展**：新增 `status:Integer`（1/3）、`errorCode:String`（失败时填 CodeEnum code），保留 `value/planVersion/routeVersion/modelVersion`。
- **service contract `InferenceResponse` 扩展**：新增顶层 `status:Integer`（1/2/3 聚合）；`fields` 结构不变（key=out_field）。
- **service `InferenceService`（编排）**：主流程改为——校验 → capabilityId → 幂等前置检查 → 路由解析（失败抛 BizException）→ 并发调用 → 解析（逐字段 status）→ 聚合整笔 status → 元数据落库 → **仅 SUCCESS 写幂等键** → 组装返回。
- **service `ModelInvokerService`（fail-soft 改造）**：由顺序 fail-fast 改为按 `model_version_id` 分组后并发（`AsyncUtil.supply` 包裹每版本调用，`allOfJoin` 等全部完成）；每版本独立成败，失败版本返回其错误码，不中断其他版本。返回结构由"成败二分 BizResult"改为"每版本结果（content 或 error）"。
- **service `ResponseParserService`**：逐字段赋 status——版本成功且 out_field 存在→`SUCCESS`；版本成功但 out_field 缺失→`SUCCESS` + value=null；版本调用失败→`FAILED` + 对应 errorCode。
- **service `MetadataPersistenceService`**：主记录写聚合 status（+FAILED 时的代表性 errorCode）；字段表每字段写 `status` + `error_code`；成功+失败字段均 insertBatch；追加语义不变。
- **service `inference/idempotent/`（新增 IdempotencyService）**：前置 `SETNX model:idempotent:{orderNo}` 判重（重复→查 m_recognition_metadata 取最优最新 SUCCESS 返回）；后置仅 `status==SUCCESS` 写键 `orderNo→metadataId`（TTL 60s）；`PARTIAL/FAILED` 不写键。
- **service `inference/ratelimiter/`（rate-limit-and-idempotent 变更承接）**：双层令牌桶（Redisson + Guava 兜底）；限流超时改为返回"该版本限流失败"信号（非整笔 429），由 ModelInvokerService 翻译为字段 `FAILED + MODEL_RATE_LIMITED`。
- **pojo `MRecognitionMetadata` 扩展**：新增 `status:Integer`、`errorCode:String`。
- **pojo `MRecognitionMetadataField` 扩展**：新增 `status:Integer`、`errorCode:String`（落 `error_code`）。

### 对进行中变更的修订（revises rate-limit-and-idempotent）

- **model-rate-limiting**：删除"排队超时整笔 429 + 归还令牌"与 `X-RateLimit-*`/`Retry-After` 429 响应头契约；改为限流超时→该版本字段 `FAILED + MODEL_RATE_LIMITED`（fail-soft），不归还令牌整体失败、不返回 429。整笔始终 HTTP 200。
- **idempotent-deduplication**：幂等键写入条件由"识别完成后写入"改为"仅整笔 status=SUCCESS 写入"；`PARTIAL/FAILED` 不写键，允许同 orderNo 重试；重试产生新元数据记录（追加），查询取 `SUCCESS>PARTIAL>FAILED` 最优最新。

### 决策密集片段（来自设计原型）

**status 聚合状态机**（纯函数，按字段 status 判定，不看 value）：

```
输入：fields[].status ∈ {SUCCESS=1, FAILED=3}
failed = count(status == FAILED)
success = count(status == SUCCESS)   # value=null & status=SUCCESS 仍计入 success
if failed == 0            → 整笔 SUCCESS
else if success == 0      → 整笔 FAILED
else                      → 整笔 PARTIAL
```

**FieldResult / InferenceResponse 类型形**（字段级只有 SUCCESS/FAILED，PARTIAL 仅整笔）：

```
FieldResult   { value:Object|null, status:1|3, errorCode:String|null,
                planVersion, routeVersion, modelVersion:String }
InferenceResponse { status:1|2|3, fields:Map<out_field, FieldResult> }
```

**幂等时序**（仅 SUCCESS 写键）：

```
1. 前置 SETNX(orderNo) → 已存在 → 查 metadata 取最优最新 SUCCESS 返回（不调模型）
2. 路由解析（失败抛 BizException，不进 fail-soft）
3. 并发调用 + 解析 + 聚合 status
4. 元数据落库（主表 status + 字段表 status/error_code，成功失败混写）
5. if 整笔 status == SUCCESS → 写幂等键 orderNo→metadataId（TTL 60s）
   else → 不写键（宿主可重试，同 orderNo 追加新记录）
```

### 架构决策

- **fail-soft 范围=识别执行层**：路由解析失败属"未进识别流程"硬错误，抛 BizException；fail-soft 只覆盖"已进入执行层、版本调用层失败"。两层语义边界明确（决策 #17）。
- **并发模型=AsyncUtil.supply + allOfJoin**：禁 `new Thread()`/`CompletableFuture.runAsync()`（默认 ForkJoinPool）；限流令牌桶作并发天然阀门（决策 #14）。
- **聚合看 status 不看 value**：模型漏返字段（value=null & status=SUCCESS）不污染整笔（决策 #16）。
- **始终 HTTP 200**：硬错误（校验/路由）→ `BizResult.fail`；识别已执行→ `BizResult{code:1, InferenceResponse}`；永不 429（决策 #11）。
- **错误处理遵循项目规约**：Service 返回原始对象/void、失败抛 `BizException`、禁 Service 层 `BizResult`；Controller 仅 `BizResultUtil.success` 包裹，异常交 `GlobalExceptionHandler`。
- **Service 层 catch 兜底须放行 BizException**：若某 Service 需 `try/catch(Exception)` 重打包（如 `MetadataPersistenceService.save`），必须前置 `catch (BizException e){throw e;}`，保留精确错误码（项目踩坑记录）。

## Testing Decisions

### 何为好测试

- 只断言外部可观测行为（响应字段值/status/errorCode、幂等键是否写入、路由失败是否抛异常），不断言私有实现细节。
- 外部边界（模型 HTTP API、Redis、MongoDB）允许 mock；核心 fail-soft/聚合/幂等逻辑不靠 mock 而靠真实或内存断言。
- 遵循项目 `karpathy-skills`：真实优于 mock——能打真实依赖就不 mock；模型 API 是唯一允许 mock 的外部边界。

### 测试缝（5 缝，复用 4 现有 + 新增 1 最高缝）

| 缝 | 类型 | 断言要点 |
|----|------|----------|
| `InferenceValidationServiceTest` | 现有·内存 | 输入校验（fail-soft 不涉及，原样复用） |
| `ModelInvokerServiceTest` | 现有·mock 外部模型 API | **改写原 fail-fast 断言**：一版本抛异常→该版本字段 `FAILED+MODEL_RESPONSE_ERROR`，**其余版本仍被调用且成功**；并发分组正确 |
| `ResponseParserServiceTest` | 现有·内存 | 逐字段 status：成功+out_field 存在→SUCCESS；成功+out_field 缺失→SUCCESS/null；版本失败→FAILED+errorCode |
| `MetadataPersistenceServiceTest` | 现有·mock DB | 主记录聚合 status + 字段表 status/error_code 混写落库；成功+失败字段均写；追加不覆盖 |
| **`InferenceService.infer()`** | **新增·最高编排缝** | fail-soft 编排契约：路由失败→BizException；一版本失败→PARTIAL；全失败→FAILED；全成功→SUCCESS；仅 SUCCESS 写幂等键；幂等命中返回已有 SUCCESS |

- **最高缝 `InferenceService.infer()`** 是 fail-soft 契约的唯一权威断言点（部分成功聚合 + 幂等只锁 SUCCESS + 路由失败硬错误是编排级行为，无单个子服务能独自断言）。注入子服务协作者（mock 外部边界），断言外部可观测的 `InferenceResponse` 与幂等副作用。
- 子服务缝覆盖各自单元，与最高缝互补；不重复断言聚合逻辑。

### 编译验证

根目录 `mvn -T 1C -DskipTests compile` 必须通过；改公共源码后先 `touch` 强制重编防 IDE 缓存假 SUCCESS（项目踩坑记录）。

## Out of Scope

- **限流配额变更联动**（`rate-limit-config-sync`）：版本 `rate_limit` 变更删 Redis key + 重建 Guava 桶 + 变更日志，属 rate-limit-and-idempotent 变更既有范围，本 spec 不重复定义。
- **X-RateLimit-* 响应头**：整笔 429 路径取消后，配额头不再有 429 载体；如需在 200 响应附带配额信息，另行决定（本期不实现）。
- **嵌套 out_field / JSON Path 提取**：本期仅支持顶层 key 直取，嵌套字段归 `MODEL_RESPONSE_PARSE_ERROR`（inference-gateway 既有约束）。
- **幂等重试只补失败字段**：本期重试为整笔重跑（同 orderNo 重新执行全流程），不补失败字段、不复用历史值；"只补失败字段"另见未来 ADR-0002（ADR-0001 已标注）。
- **限流多版本协调归还令牌**：fail-soft 下限流超时不再整体失败，"任一超时归还已获令牌"契约废止；单版本令牌获取/释放语义由 rate-limit-and-idempotent 承接，本 spec 不重定义。
- **6 个识别接口的接口路由/入参契约**：inference-gateway 已定义，本 spec 只改调用/聚合/幂等/落库行为，不动接口签名。

## Further Notes

- 本 spec 由一轮 17 决策设计对话综合而成（决策 #9 fail-soft 字段级 / #11 始终 200 / #12 仅 SUCCESS 写键 / #13 元数据混写 / #14 并发模型 / #15 限流失败语义 / #16 status 聚合 / #17 路由失败硬错误 等），决策上下文见会话记录与 `CONTEXT.md`。
- 与 `inference-gateway`（已归档实现）的关系：本 spec 改造其 fail-fast 调用层与响应/元数据契约（加 status/errorCode），不改路由解析与模型调用构造逻辑。
- 与 `rate-limit-and-idempotent`（进行中）的关系：本 spec **修订**其 model-rate-limiting（去 429、改字段级 FAILED）与 idempotent-deduplication（仅 SUCCESS 写键）两份 spec，落地时需同步改写对应 openspec spec 文件。
- `RecognitionStatusEnum` 与 `MODEL_RATE_LIMITED` 等错误码需在编码前核对存在性（grep 已确认 `MODEL_RATE_LIMITED` 在 CodeEnum；`RecognitionStatusEnum` 尚不存在，需新建）。
- 落地顺序建议：先扩契约（enum/FieldResult/InferenceResponse/pojo 字段）→ ModelInvokerService fail-soft → ResponseParserService 逐字段 status → 聚合 + InferenceService 编排 → IdempotencyService → MetadataPersistenceService status 落库 → rate-limit 接入翻译为字段 FAILED。
