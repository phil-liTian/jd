# mc-model-engine 识别网关

模型识别网关：宿主提交图片 + mallId + orderNo，引擎解析路由、调用模型、返回识别字段值。本文档收录网关上下文中含义不同于通用编程概念、需统一用法的领域术语。

## 路由与调用

**识别请求 (Recognition Request)**:
宿主发起的一次识别调用，携带 orderNo（幂等键）、mallId、图片及待识别字段列表。
_Avoid_: inference request, 识别任务

**路由解析 (Route Resolution)**:
按 mallId → planId → planRouting 两级 Redis 缓存，将每个待识别字段映射到其 model_version_id 的过程。顺序两次 GET，不用 Pipeline。**路由解析失败（方案/路由/能力域缺失、字段无版本映射）不走 fail-soft**，抛 BizException（复用 MODEL_PLAN_ROUTING_EMPTY 等码），由 GlobalExceptionHandler 转 BizResult.fail——属"请求未进识别流程"的硬错误，与 fail-soft（已进识别执行层、版本调用失败）语义边界明确。
_Avoid_: 路由查询, 寻址

**同版本字段合并 (Same-Version Field Merging)**:
按 model_version_id 分组字段，同版本字段拼成单次模型调用，响应按各自 out_field 顶层 key 提取。N 字段 → N 版本调用。
_Avoid_: 字段聚合, 批量调用

**多版本部分成功 (Partial Success)**:
一笔请求需多版本时，采用 fail-soft + 并发：所有版本用 AsyncUtil.supply 并发发起，allOfJoin 等全部完成（含失败）后聚合 status（1/2/3）。某版本失败只标记该版本字段 status=3，不中断其他版本，最大化字段覆盖率；限流（令牌桶）做并发天然阀门。宿主拿到成功字段值 + 失败字段标记。详见 ADR-0001。

**整笔 status 聚合规则 (Status Aggregation)**:
按字段 `status`（非 value）三态聚合：全部字段 status=1 → SUCCESS；全部 status=3 → FAILED；混写 → PARTIAL。value=null & status=1（版本成功但模型未返回该字段）算成功，不拉低整笔；仅 status=3（版本调用失败/限流）才算失败字段。
_Avoid_: 尽力识别, 部分返回

**out_field**:
模型响应 JSON 中承载某字段值的顶层 key，等于该字段配置的 out_field；缺失则该字段 value=null，不阻断其他字段。
_Avoid_: 输出字段, response key

**限流失败语义 (Rate-Limited Field)**:
版本限流排队超时（默认 3000ms）时，该版本字段标记 status=3 + errorCode=MODEL_RATE_LIMITED，不中断其他版本（fail-soft）。整笔始终 HTTP 200（§决策 #11），不返回整笔 429；宿主按 errorCode=MODEL_RATE_LIMITED 判断该字段可立即重试。

## 元数据与幂等

**字段结果 (FieldResult)**:
响应中单字段的识别结果，含 `value`（识别值/null）、`status`（RecognitionStatusEnum 码：1=SUCCESS/3=FAILED）、`errorCode`（失败时填）、版本快照。`status=3` 表示版本调用失败（可重试），`value=null & status=1` 表示版本成功但模型未返回该字段（重试无意义）。顶层 InferenceResponse.status 同枚举三态（1/2/3）。详见 ADR-0001。
_Avoid_: 字段响应, field value

**识别元数据 (Recognition Metadata)**:
持久化到 `m_recognition_metadata` 的识别记录，分两层：主记录（orderNo/mallId/status/errorCode）+ 字段级记录（每字段的版本、out_field、值、status、error_code）。部分成功时主记录 status=PARTIAL，字段级记录混写成功（status=1）+失败（status=3）字段，与响应 FieldResult 对称。全失败同样写字段级记录供追溯。详见 ADR-0001。
_Avoid_: 识别结果, metadata 记录

**幂等键 (Idempotency Key)**:
以 orderNo 为键的 Redis SETNX（`model:idempotent:{orderNo}`，TTL 60s）。**仅当整笔 status=SUCCESS 才写幂等键占位**；PARTIAL/FAILED 不写键，宿主可重试，重试产生同 orderNo 多条 metadata 记录，查询时取 status 最优（SUCCESS > PARTIAL > FAILED）的最新一条。SUCCESS 占位后 TTL 内重复请求按 orderNo 查元数据返回已有 SUCCESS 结果。旧 metadata 记录作为审计历史保留，不覆盖。
_Avoid_: 去重键, dedup key

**FAILED 元数据记录 (Failed Metadata Record)**:
识别全失败时写入元数据主表的记录，status=FAILED + error_code；字段级记录同样写入（每字段 status=3 + 各自 error_code）供逐字段追溯。用途：生产故障定位 + 区分幂等重试历史。
_Avoid_: 失败记录, 错误记录
