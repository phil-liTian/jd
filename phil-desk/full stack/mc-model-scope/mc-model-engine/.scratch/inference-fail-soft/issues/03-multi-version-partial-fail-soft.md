# 03 — 多版本部分成功 fail-soft（核心行为）

**What to build:** 识别调用层从 fail-fast 重构为 fail-soft 核心——多版本并发调用，某版本失败只标记该版本字段 `FAILED`+`errorCode`，不中断其他版本，最大化字段覆盖率；整笔按字段 `status` 聚合为 `PARTIAL`。

`ModelInvokerService` 由顺序 fail-fast 改为按 `model_version_id` 分组后并发（`AsyncUtil.supply` 包裹每版本调用，`allOfJoin` 等全部完成含失败）；每版本独立成败，失败版本返回其错误码。`ResponseParserService` 逐字段赋 status——版本成功→`SUCCESS`，版本调用失败→`FAILED`+对应 errorCode（`MODEL_RESPONSE_ERROR`/`MODEL_RESPONSE_PARSE_ERROR`）。聚合状态机按字段 status 判定（不看 value）：

```
failed = count(status == FAILED)
success = count(status == SUCCESS)   # value=null & status=SUCCESS 仍计入 success
if failed == 0            → 整笔 SUCCESS
else if success == 0      → 整笔 FAILED
else                      → 整笔 PARTIAL
```

`MetadataPersistenceService` 主记录写聚合 `status=PARTIAL`；字段级记录成功（`status=1`）+失败（`status=3`+`error_code`）字段均 insertBatch，与响应 `FieldResult` 对称。

> 限流导致的版本失败由 06 承接，本切片聚焦 HTTP/解析类版本失败的不中断语义。

**Blocked by:** 02（端到端地基与聚合框架需先就位）

**Status:** ready-for-agent

- [ ] `ModelInvokerService` 并发改造：`AsyncUtil.supply` 包裹每版本 + `allOfJoin` 等全部完成，单版本异常不冒泡中断其他版本
- [ ] 版本失败信号传递：失败版本返回错误码而非整体 `BizResult.fail`
- [ ] `ResponseParserService` 版本失败字段赋 `status=FAILED`+errorCode
- [ ] 聚合状态机：混写（成功+失败）→ `InferenceResponse.status=PARTIAL`
- [ ] `MetadataPersistenceService` 字段表成功+失败字段均落库（status+error_code 混写），主表 `status=PARTIAL`
- [ ] `ModelInvokerServiceTest` 改写原 fail-fast 断言：一版本抛异常 → 该版本字段 `FAILED+MODEL_RESPONSE_ERROR`，**其余版本仍被调用且成功**
- [ ] 两版本一成一败端到端 → `status=PARTIAL`，失败字段 `status=3+errorCode`，成功字段 `status=1`
- [ ] 元数据字段表断言成功+失败记录混写落库
- [ ] 根目录 `mvn -T 1C -DskipTests compile` 通过
