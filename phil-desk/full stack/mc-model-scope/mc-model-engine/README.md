# 识别模型能力引擎 — 架构设计文档

> 日期：2026-08-13
> 状态：架构文档

## 1. 系统定位与业务目标

引擎是**独立微服务级的识别模型能力引擎**，以识别网关模式承担全链路（路由决策 → 模型 HTTP 调用 → 响应解析 → 元数据写入）。它有自己的 MongoDB + Redis + HTTP API，宿主系统通过 API 调用引擎，不共享进程/存储。引擎服务于评估中心——后者通过持续对比新旧模型在真实票据上的结果，量化评估模型能力演进，并以方案/路由模板上下线 + 灰度作为评估结论的落地手段。

引擎支持：

- **配置主数据**：字段元数据、能力域、模型版本、字段路由模板、识别方案、商场订阅的可配置化管理
- **字段级路由**：同一能力域下不同字段可路由到不同模型版本
- **方案订阅**：商场订阅识别方案，方案组合各能力域的路由模板；无订阅商场走默认方案兜底
- **识别网关**：引擎提供按能力域划分的识别接口，内置模型 HTTP 调用和响应解析，宿主系统无需关心路由和调用细节
- **识别记录两层落库**：每次识别按 主表(订单级，含能力域快照) → 字段表(字段级版本落点) 追加写入
- **变更日志全记录**：统一的 `model_engine_change_log` 覆盖全实体变更
- **灰度发布**：方案级灰度，删除独立灰度表，商场直接切换订阅方案即切流/扩量/回滚
- **安全防护**：图片大小硬校验、payload 限制（日志脱敏/内网安全边界一期暂缓）
- **健壮性保障**：双层超时 + 幂等键去重 + 模型响应校验
- **高性能优化**：同版本字段合并调用、两层元数据批量写入（HTTP 连接池一期暂缓）

---

## 2. 配置主数据与组合关系

配置域由 **5 张主数据集合** + 订阅 + 变更日志组成。利用 MongoDB 嵌套文档，将三对 1:N 关联表合并为嵌入式数组（`model_engine_capability.field_codes`、`model_engine_route.fields`、`model_engine_plan.routes`）。核心字段 `out_field`（输出字段名称）精简为 `code/name/data_type/out_field/description` 五字段。

| 层次   | 实体                              | 职责                                                     |
| ---- | ------------------------------- | ------------------------------------------------------ |
| 字段   | **`model_engine_field`**        | code/name/out_field/data_type                        |
| 分组   | **`model_engine_capability`**   | code/name/field_codes(嵌入式数组，替代关联表)                    |
| 版本   | **`model_engine_version`**      | api_url/api_key/version/capability_ids/field_codes(均为原生数组，支持 MongoDB 原生查询) |
| 路由模板 | **`model_engine_route`**        | 按能力域切，内嵌 fields 路由明细数组                                 |
| 方案   | **`model_engine_plan`**         | 组合各能力域路由模板，内嵌 routes 数组；含 type(1正式/2测试)                |
| 订阅   | **`model_engine_subscription`** | mall_id ↔ plan_id                                    |
| 变更日志 | **`model_engine_change_log`**   | 全实体变更审计                                                |

**组合关系：**

```
model_engine_field ──N:M──> model_engine_capability        (via capability.field_codes 嵌入式数组)
model_engine_version ──产出──> model_engine_field           (version.field_codes)
model_engine_route ──归属──> model_engine_capability
model_engine_route.fields[] ──> model_engine_version  (字段级路由落点，嵌入式数组)
model_engine_plan.routes[] ──> model_engine_route   (方案↔路由模板，嵌入式数组)
model_engine_subscription ──N:1──> model_engine_plan      (商场订阅方案，每商场1生效)
```

---

## 3. 识别网关架构

引擎提供识别 API，宿主传图片+商场ID，引擎返回识别结果+路由信息。

**引擎识别接口（动态路由，每能力域一个 endpoint）：**

Controller 统一挂载 `@RequestMapping("/inference")` + `@PostMapping("/{endpoint}")`，`{endpoint}` 经 `CapabilityEnum.byEndpoint()` 解析为能力域 code。无 context-path，无 `/api/v1` 前缀。

| 接口          | 路径                            | capability code            | 说明                        |
| ----------- | ----------------------------- | -------------------------- | ------------------------- |
| 票据识别        | POST `/inference/receipt`     | `ai_recognition`           | 商户+交易字段（101-104, 201-207） |
| 分类识别        | POST `/inference/category`    | `category_recognition`     | 票据类型（301）                 |
| 核查识别        | POST `/inference/check`       | `image_forensics`          | 篡改检测（401-406）             |
| 扫描仪识别       | POST `/inference/scanner`     | `scanner_recognition`      | 全文本（501）                  |
| 相似度识别       | POST `/inference/similarity`  | `image_retrieval`          | 票样伪造（601）                 |
| embedding识别 | POST `/inference/embedding`   | `embeddings`               | 票据向量（701）                 |
| 旋转识别        | POST `/inference/rotation`    | `rotation`                 | 票据旋转角度（801）               |
| AI生成检测      | POST `/inference/detection`   | `ai_generated_detection`   | AI生成检测（901）               |

**请求/响应结构：**

```json
// Request
{
  "mallId": 1001,
  "imageByteData": "<base64 encoded bytes>",
  "imageUrl": "https://i1.mallcoo.cn/sp_photobonus/89cd084f-d4e5-46d1-99a5-f63d85d16c85.jpg",
  "compareByteData": "<base64 encoded bytes>",
  "compareImageUrl": "https://i1.mallcoo.cn/sp_photobonus/89cd084f-d4e5-46d1-99a5-f63d85d16c86.jpg",
  "orderNo": "ORD20260701001",
  "modelVersionId": 1001,    // 可选，模型测试/评估场景 bypass 路由直接指定版本
  "sourceType": 1            // 1-photobonus 2-评估 3-模型测试
}

// Response
{
  "status": 1,               // 整笔状态 1=SUCCESS / 2=PARTIAL / 3=FAILED
  "fields": {
    "shop": {
      "value": "泡泡玛特",
      "cleanValue": "泡泡玛特",    // 清洗后的值（strategy 转换后）
      "planVersion": "v1.0",
      "routeVersion": "A-v1.0",
      "modelVersion": "v4.0",
      "status": 1,             // 字段状态 1=SUCCESS / 3=FAILED
      "errorCode": null        // 失败时填错误码
    },
    "orderNbr": {
      "value": "PM20260701001",
      "cleanValue": "PM20260701001",
      "planVersion": "v1.0",
      "routeVersion": "A-v1.0",
      "modelVersion": "v2.0",
      "status": 1,
      "errorCode": null
    },
    "tamperTp": {
      "value": 0.12,
      "cleanValue": 0.12,
      "planVersion": "v1.0",
      "routeVersion": "C-v1.0",
      "modelVersion": "v3.0",
      "status": 1,
      "errorCode": null
    }
  }
}
```

**引擎内部识别流程（统一流转）：**

1. **输入校验**：`InferenceValidationService` 校验图片大小 ≤10MB、payload ≤20MB、`mallId`/`orderNo` 格式（§13.1）
2. **幂等检查**：`IdempotentService` 按 `orderNo`+`capabilityCode` Redis SETNX 判重，重复请求返回已有结果（§14.2）
3. **路由解析（两种模式）**：
   - **正常模式**（sourceType=1 photobonus）：`RouteResolutionService` 查 Redis `model:mall_plan:{mall_id}` 取生效方案（无订阅走默认方案兜底）→ 查 `model:plan_routing:{plan_id}` 取全量路由 → 按该能力域路由模板取字段→版本映射
   - **bypass 模式**（sourceType=2 评估 / 3 模型测试）：跳过路由解析链，直接按请求中的 `modelVersionId` 构造单版本路由（`SourceTypeEnum.BYPASS_ROUTING_SOURCE_TYPES`）
4. 按该能力域的路由模板取字段→版本映射，**按 model_version_id 分组**（同版本字段合并为一次调用，§15.1）
5. **限流检查**：`ModelVersionRateLimiter` 按 model_version_id 逐版本检查令牌桶（§12），有令牌继续，无令牌排队等待（超时该版本字段标 FAILED + MODEL_RATE_LIMITED，不中断其他版本，fail-soft）
6. **模型调用（多 Invoker 分发）**：按 `model_engine_version.api_client_type`（`ApiClientTypeEnum`）选择 Invoker 实现——`OpenAiCompletionsInvoker`(1)、`OpenAiEmbeddingInvoker`(2)、`MallcooApiClientInvoker`(3)、`PaddleOcrApiClientInvoker`(4)，`ModelInvokerService` 并发分发各版本调用，按 `invoke_config` 的超时/采样参数执行
7. **响应解析**：`ResponseParserService` 按 `value_extract_type`（1=JSON path / 2=STRING）从响应体提取字段值，提取锚点为 `out_field` 或 `mapping_field`
8. **字段转换（strategy）**：`FieldConverters` 按能力域对特定字段做后处理转换（如 CHECK 的核查分数、DETECTION 的 AI 生成检测判定）
9. **响应校验（fail-soft）**：某版本调用失败/响应解析失败只标记该版本字段失败，**不中断剩余版本调用**（§14.3、ADR-0001）。全部版本成功 → 主记录 SUCCESS；部分成功 → PARTIAL；全版本失败 → FAILED
10. **输出过滤**：`OutputFieldFilter` 剔除 `save_only=true` 的字段（落库但不返回调用方）
11. 写两层识别元数据（主表含能力域快照 → 字段表批量 insertBatch，§15.2），`IdempotentService` 写幂等键完成
12. 返回识别结果+路由信息给宿主

**模型调用方式（多 Invoker 分发 + invoke_config 配置）：**

引擎按 `model_engine_version.api_client_type` 选择对应的 `ModelInvoker` 实现发起调用，4 种 Invoker 覆盖不同模型接口协议：

| api_client_type | Invoker                        | 适用场景                          |
| --------------- | ------------------------------ | ----------------------------- |
| 1               | `OpenAiCompletionsInvoker`     | OpenAI 兼容 chat completions 接口（OCR 多模态） |
| 2               | `OpenAiEmbeddingInvoker`       | OpenAI 兼容 embeddings 接口（向量识别） |
| 3               | `MallcoApiClientInvoker`       | mallcoo 自定义 API 接口            |
| 4               | `PaddleOcrApiClientInvoker`    | PaddleOCR 接口                  |

每个 `model_engine_version` 运行时动态构造调用参数，来源为版本实体 + `invoke_config` 嵌套子文档（§10.3）：

- `base-url` / `api-key` / `model`（对外版本号）从 `model_engine_version` 顶级字段取
- 连接/读取/写入超时、QPS 限流、LLM 采样参数（topP/temperature/maxTokens/topK/enableThinking/streamUsage）、重试次数、stop sequences 从 `invoke_config` 取
- 图片以多模态用户消息传入（Spring AI `Media` 承载 base64 image 或 image url）
- 响应按 `value_extract_type`（JSON/STRING）解析，以 `out_field`/`mapping_field` 为锚点提取字段值

> 技术栈与 Invoker 对接细节见 §22。

**方案切换与灰度：** 灰度即"商场切换订阅方案"——`SubscriptionService.subscribe/unsubscribe` 即切流动作，无需独立灰度表。详见 §14。

**降级策略：** 引擎路由解析失败或版本不可用时返回错误码，宿主决定降级策略。引擎不承载宿主特定的降级逻辑。

---

## 4. 预置能力域（8 类）

| # | 能力域         | code                     | endpoint     | 字段数 | 字段 code          |
| - | ----------- | ------------------------ | ------------ | --- | ---------------- |
| 1 | 票据识别        | `ai_recognition`         | `receipt`    | 11  | 101-104, 201-207 |
| 2 | 分类识别        | `category_recognition`   | `category`   | 1   | 301              |
| 3 | 核查识别        | `image_forensics`        | `check`      | 6   | 401-406          |
| 4 | 扫描仪识别       | `scanner_recognition`    | `scanner`    | 1   | 501              |
| 5 | 相似度识别       | `image_retrieval`         | `similarity` | 1   | 601              |
| 6 | embedding识别 | `embeddings`             | `embedding`  | 1   | 701              |
| 7 | 旋转识别        | `rotation`               | `rotation`   | 1   | 801              |
| 8 | AI生成检测      | `ai_generated_detection` | `detection`  | 1   | 901              |

---

## 5. 预置字段元数据（23 个）

| code | name   | data\_type | out\_field    | mapping\_field | save\_only |
| ---- | ------ | ---------- | ------------- | -------------- | ---------- |
| 101  | 商户名称   | TEXT       | shop          |                |            |
| 102  | 商场名称   | TEXT       | mall          |                |            |
| 103  | 订单号    | TEXT       | orderNbr      |                |            |
| 104  | 支付方式   | TEXT       | payment       |                |            |
| 201  | 应付金额   | TEXT       | dueAmount     |                |            |
| 202  | 实付金额   | TEXT       | tradeAmount   |                |            |
| 203  | 发票金额   | TEXT       | invoiceAmount |                |            |
| 204  | 交易日期片段 | TEXT       | tradeDateOnly |                |            |
| 205  | 交易时间片段 | TEXT       | tradeTimeOnly |                |            |
| 206  | 打印日期片段 | TEXT       | printDateOnly |                |            |
| 207  | 打印时间片段 | TEXT       | printTimeOnly |                |            |
| 301  | 票据类型   | TEXT       | type          |                |            |
| 401  | 电子篡改   | SCORE      | tamperTp      |                |            |
| 402  | 翻拍屏幕   | SCORE      | tamperSc      |                |            |
| 403  | 手写篡改   | SCORE      | tamperHw      |                |            |
| 404  | 打印伪造   | SCORE      | tamperPf      |                |            |
| 405  | 拼接小票   | SCORE      | tamperSplice  |                |            |
| 406  | 遮挡小票   | SCORE      | tamperOb      |                |            |
| 501  | 全文本    | TEXT       | scannerText   |                |            |
| 601  | 票样伪造   | SCORE      | tamperSample  |                |            |
| 701  | 票据向量   | ARRAY      | embedding     |                |            |
| 801  | 旋转角度   | TEXT       | rotation      |                |            |
| 901  | AI生成检测 | SCORE      | isFake        |                |            |

> **交易时间拼接说明**：去除完整交易时间字段，接口仅返回原始的**交易日期片段**（204）与**交易时间片段**（205），由宿主业务侧自行拼接为完整交易时间。

> `out_field`（输出字段名称）是引擎按其从模型响应 JSON 提取字段值的锚点，并以其为 key 组织接口输出。

---

## 6. ModelFieldEnum

保留为**编译期 code 常量与映射锚点**，与 `model_engine_field` 表 code 一一对应。编码方案按百位分段（101-199 商户，201-299 交易...）。引擎预置 23 字段，宿主可注册新字段（8xx/9xx 段）。

```java
public enum ModelFieldEnum {
    SHOP_NAME(101), SHOP_BRANCH(102), ORDER_NBR(103), PAYMENT(104),
    DUE_AMOUNT(201), AMOUNT(202), INVOICE_AMOUNT(203),
    TRADE_DATE_ONLY(204), TRADE_TIME_ONLY(205), PRINT_DATE_ONLY(206), PRINT_TIME_ONLY(207),
    BILL_TYPE(301),
    ELECTRONIC_TAMPER(401), SCREEN_RECAPTURE(402), HANDWRITTEN_TAMPER(403),
    PRINT_FORGERY(404), RECEIPT_SPLICING(405), RECEIPT_OCCLUSION(406),
    FULL_TEXT(501),
    SAMPLE_FORGERY(601),
    RECEIPT_VECTOR(701),
    ROTATION(801),
    AI_GENERATED_DETECTION(901);
}
```

---

## 7. 核查字段输出

核查子字段（401-406、601）为检测类字段，模型返回篡改/伪造分数。引擎**只输出原始分数值**（存入 `value`），**不做 strict/loose 阈值判定**——阈值配置与真伪判定由宿主业务侧自行完成（如依据 `BillTruthModeEnum` STRICT/LOOSE 选择阈值后与 `value` 比对）。

引擎因此不持有阈值主数据：`model_engine_version` 无 `thresholds` 字段，识别记录（`model_engine_recognition_metadata_field`）与识别接口响应均不返回 `threshold_strict/threshold_loose`。

---

## 8. 字段级路由示例

```
能力域: ai_recognition (capability_id=1)
路由模板: A-v1.0 (_id=2001, status=1 上线)
路由明细 (template.fields 嵌入式数组):
  101 商户名称 → model_engine_version 1001 (Donut v4.0)  api_url=.../api/receipt
  102 商场名称 → model_engine_version 1001 (Donut v4.0)
  103 订单号   → model_engine_version 1003 (Galaxy v2.0) api_url=.../galaxy/receipt
  104 支付方式 → model_engine_version 1001 (Donut v4.0)
```

---

## 9. 配置实体状态流转

**`model_engine_version`：** 草稿(0) → 上线(1) → 停用(2) → 删除(3)；上线↔停用可互切

**`model_engine_route`：** 草稿(0) → 上线(1) → 停用(2) → 删除(3)；每能力域仅一个上线模板

**`model_engine_plan`：** 草稿(0) → 上线(1) → 停用(2)；至多一个 `is_default=true` 且 `status=1`

**`model_engine_subscription`：** 生效(1) ⇄ 失效(0)；每商场仅 1 生效订阅

### 识别路由示例（商场 → 方案 → 路由模板 → 字段级版本）

以下为一次完整识别请求的端到端路由解析与元数据落库示例。

**① 商场 1001 订阅方案：**

```
mall_id=1001 → 查 model:mall_plan:1001 → plan_id=3002（旗舰v1.0）
```

**② 路由解析：`plan_routing:3002` 展开：**

```
plan_routing:3002 解析：
  票据识别(capability_id=1) → 路由模板 A-v1.0(2001)
      101 商户名称 → model_engine_version 1001(Donut v4.0) → api_url .../api/receipt, api_key=sk-donut-xxx
      103 订单号   → model_engine_version 1003(Galaxy v2.0) → api_url .../galaxy/receipt, api_key=sk-galaxy-xxx
  核查识别(capability_id=3) → 路由模板 C-v1.0(2004)
      401 电子篡改 → model_engine_version 1005(异常伪造检测 v1.0) → api_url .../api/tamper, api_key=sk-tamper-xxx
```

> 101/103 同属票据识别能力域但路由到不同模型版本——体现**字段级路由**。同一次识别中按 `model_version_id` 分组：1001 合并调用 1 次（101），1003 独立调用 1 次（103），1005 独立调用 1 次（401）。

**③ 识别执行 → 两层元数据落库：**

```
model_engine_recognition_metadata(_id=6001, plan_id=3002, plan_version="旗舰v1.0",
  capability_snapshots=[{capability_id:1, route_id:2001, route_version:"A-v1.0"},
                        {capability_id:3, route_id:2004, route_version:"C-v1.0"}])
  ├ model_engine_recognition_metadata_field(metadata_id=6001, plan_id=3002, route_id=2001,
  │     field_code=101, model_version_id=1001, value="泡泡马特")
  ├ model_engine_recognition_metadata_field(metadata_id=6001, plan_id=3002, route_id=2001,
  │     field_code=103, model_version_id=1003, value="PM20260701001")
  └ model_engine_recognition_metadata_field(metadata_id=6001, plan_id=3002, route_id=2004,
        field_code=401, model_version_id=1005, value="0.001")
```

> 101 和 103 同属票据识别能力域，但落入了不同模型版本——**字段级版本落点**。401 为检测字段，`value` 存原始篡改分数，阈值判定由业务侧完成。

---

## 10. 表结构（引擎域，共 9 个集合）

> **存储**：MongoDB。**前缀约定**：配置主数据 `model_engine_`、识别记录 `model_engine_recognition_`。
> **嵌入式合并说明**：利用 MongoDB 嵌套文档，将三对 1:N 关联表合并为嵌入式数组——`model_engine_capability_field` → `model_engine_capability.field_codes`、`model_engine_route_field` → `model_engine_route.fields`、`model_engine_plan_route` → `model_engine_plan.routes`。
> **通用审计列**：所有配置集合（`model_engine_*`）含 `create_time` / `update_time` / `creator_id` / `creator` / `updator_id` / `updator`；`biz_status`（1 正常 / 0 软删除）。下文配置表省略审计列。识别记录集合（`model_engine_recognition_*`）仅含 `create_time`/`update_time`。

### 10.1 `model_engine_field` — 字段元数据

| 字段            | 类型      | 说明                                  |
| ------------- | ------- | ----------------------------------- |
| \_id          | Long    | 主键                                  |
| code          | Integer | 字段 code（百位分段，编译期锚点 ModelFieldEnum）  |
| name          | String  | 显示名                                 |
| data\_type    | String  | TEXT 文本 / SCORE 分数 / ARRAY 数组       |
| mapping\_field | String  | 映射字段名（响应 JSON 提取锚点，可选，未填则用 out\_field） |
| out\_field    | String  | 输出字段名称（响应 JSON 字段名，如 shop、tamperTp） |
| save\_only    | Boolean | 是否只保存不输出（true=落库不返回调用方，null/false=正常输出） |
| description   | String  | 描述                                  |

索引：`{code:1} unique` · `{data_type:1}` · `{out_field:1}`

**示例数据：**

```json
{ "_id": 1, "code": 101, "name": "商户名称", "data_type": "TEXT", "mapping_field": null, "out_field": "shop", "save_only": false, "description": "票据上商户名称字段" }
{ "_id": 2, "code": 401, "name": "电子篡改", "data_type": "SCORE", "mapping_field": null, "out_field": "tamperTp", "save_only": false, "description": "电子篡改检测分数" }
```

### 10.2 `model_engine_capability` — 能力域（含嵌入式 field\_codes 数组）

> 字段归属直接用 `field_codes` 嵌入式数组表达（已有冗余加速字段，直接替代关联表）。

| 字段           | 类型             | 说明                      |
| ------------ | -------------- | ----------------------- |
| \_id         | Long           | 主键                      |
| code         | String         | 能力域编码                   |
| name         | String         | 名称                      |
| description  | String         | 描述                      |
| field\_codes | Array(Integer) | 所属字段 code 数组（嵌入式，替代关联表） |
| status       | Integer        | 1 启用 / 0 停用             |

索引：`{code:1} unique` · `{status:1}`

**示例数据：**

```json
{ "_id": 1, "code": "ai_recognition", "name": "票据识别", "description": "商户+交易识别", "field_codes": [101,102,103,104,201,202,203,204,205,206,207], "status": 1 }
{ "_id": 3, "code": "image_forensics", "name": "核查识别", "description": "票据篡改核查", "field_codes": [401,402,403,404,405,406], "status": 1 }
```

### 10.3 `model_engine_version` — 模型版本

| 字段                  | 类型             | 说明                                         |
| ------------------- | -------------- | ------------------------------------------ |
| \_id                | Long           | 主键                                         |
| capability\_ids     | Array(Long)    | 服务能力域 ID 数组（MongoDB 原生数组，支持 `$in` 查询）       |
| field\_codes        | Array(Object)  | 输出字段配置数组（`List<FieldDTO>`，每元素含 code/mapping_field/out_field/save_only） |
| version             | String         | 版本号                                        |
| external\_version   | String         | 对外版本号（映射到 model 参数）                        |
| model\_name         | String         | 模型名称                                       |
| model\_key          | String         | 模型 key（业务标识）                               |
| api\_url            | String         | 完整 HTTP 地址                                 |
| api\_key            | String         | API Token                                  |
| user\_message       | String         | 用户消息模板（LLM 调用 prompt）                      |
| system\_message     | String         | 系统消息模板（LLM 调用 system prompt）               |
| api\_client\_type   | Integer        | 调用客户端类型（`ApiClientTypeEnum`：1 OpenAI Chat / 2 OpenAI Embedding / 3 Mallcoo API / 4 PaddleOCR） |
| value\_extract\_type | Integer        | 响应值提取方式（`ValueExtractTypeEnum`：1 JSON path / 2 STRING） |
| invoke\_config      | Object         | 调用配置子文档（`InvokeConfig`，含超时/限流/采样参数，见 §10.3a） |
| description         | String         | 描述                                         |
| status              | Integer        | 0 草稿 / 1 上线 / 2 停用 / 3 删除                  |

索引：`{status:1}` · `{capability_ids:1}` · `{model_name:1, version:1}`

**示例数据：**

```json
// Donut v4.0：票据识别+分类识别双能力域
{ "_id": 1001, "capability_ids": [1,2], "field_codes": [
    {"code": 101, "mapping_field": null, "out_field": "shop", "save_only": false},
    {"code": 102, "mapping_field": null, "out_field": "mall", "save_only": false}
  ], "version": "v4.0", "external_version": "4.0-release", "model_name": "Donut商户识别", "model_key": "donut-receipt",
  "api_url": "https://model.internal/api/receipt", "api_key": "sk-donut-xxx",
  "user_message": "...", "system_message": "...",
  "api_client_type": 1, "value_extract_type": 1,
  "invoke_config": {"connect_timeout": 3000, "read_timeout": 30000, "write_timeout": 60000, "rate_limit": 100, "top_p": 1.0, "temperature": 0.0, "max_tokens": 2000, "top_k": 1, "enable_thinking": false, "stream_usage": false, "retry_attempts": 1, "stop_sequences": null},
  "description": "Donut 票据识别主模型", "status": 1 }
```

> `capability_ids`（`List<Long>`）声明"服务哪些能力域"（管理后台筛选和路由校验用），`field_codes`（`List<FieldDTO>`）声明"产出哪些字段"及每个字段的提取/输出配置，两者互补。`invoke_config` 将超时/限流/LLM 采样参数收敛为单一嵌套子文档。

### 10.3a `InvokeConfig` — 调用配置子文档（嵌入于 `model_engine_version.invoke_config`）

| 字段                 | 类型        | 默认值   | 说明                                         |
| ------------------ | --------- | ----- | ------------------------------------------ |
| connect\_timeout   | Integer   | 3000  | HTTP 连接超时(ms)                              |
| read\_timeout      | Integer   | 30000 | HTTP 读取超时(ms)                              |
| write\_timeout     | Integer   | 60000 | HTTP 写入超时(ms)                              |
| rate\_limit        | Integer   | null  | QPS 配额（令牌桶每秒填充速率），null 不限流（§12）           |
| top\_p             | Double    | 1.0   | LLM 核采样概率                                  |
| temperature        | Double    | 0.0   | LLM 温度参数                                   |
| max\_tokens        | Integer   | 2000  | LLM 最大生成 token 数                           |
| top\_k             | Integer   | 1     | LLM top_k（VLM 贪心解码需 top_k=1 快速路径）          |
| enable\_thinking   | Boolean   | false | 是否启用思考模式                                   |
| stream\_usage      | Boolean   | false | 是否流式返回 usage                               |
| retry\_attempts    | Integer   | 1     | 调用失败重试次数                                   |
| stop\_sequences    | List(String) | null  | 停止序列，null 表示不设置                            |

> `mergeDefaults()` 方法将 null 字段填充为默认值（`rate_limit` 和 `stop_sequences` 保持 null 透传）。

### 10.4 `model_engine_route` — 字段路由模板（含嵌入式 fields 路由明细）

> 路由明细嵌入为 `fields` 数组，每元素含 `field_code` + `model_version_id`。

| 字段             | 类型            | 说明                                                         |
| -------------- | ------------- | ---------------------------------------------------------- |
| \_id           | Long          | 主键                                                         |
| capability\_id | Long          | 所属能力域                                                      |
| name           | String        | 模板名称                                                       |
| version        | String        | 模板版本号                                                      |
| description    | String        | 描述                                                         |
| fields         | Array(Object) | 路由明细数组，每元素：`{field_code: Integer, model_version_id: Long}` |
| status         | Integer       | 0 草稿 / 1 上线 / 2 停用                                         |

索引：`{capability_id:1, status:1}` · `{capability_id:1, version:1} unique`

**示例数据：**

```json
// 路由模板 2001：101/102/104 走 Donut(1001)，103 起入 Galaxy(1003)
{ "_id": 2001, "capability_id": 1, "name": "A-v1.0", "version": "A-v1.0", "description": "票据识别路由模板v1.0",
  "fields": [
    {"field_code": 101, "model_version_id": 1001},
    {"field_code": 102, "model_version_id": 1001},
    {"field_code": 103, "model_version_id": 1003},
    {"field_code": 104, "model_version_id": 1001}
  ], "status": 1 }
// 路由模板 2002：全字段走 Donut(1001)，简单场景备用
{ "_id": 2002, "capability_id": 1, "name": "B-v1.0", "version": "B-v1.0", "description": "票据识别路由模板v1.0全Donut版",
  "fields": [
    {"field_code": 101, "model_version_id": 1001},
    {"field_code": 102, "model_version_id": 1001},
    {"field_code": 103, "model_version_id": 1001},
    {"field_code": 104, "model_version_id": 1001}
  ], "status": 0 }
```

### 10.5 `model_engine_plan` — 识别方案（含嵌入式 routes 数组）

> 方案↔路由模板嵌入为 `routes` 数组，每元素含 `capability_id` + `route_id`。

| 字段          | 类型            | 说明                                                      |
| ----------- | ------------- | ------------------------------------------------------- |
| \_id        | Long          | 主键                                                      |
| name        | String        | 方案名称                                                    |
| version     | String        | 方案版本号                                                   |
| description | String        | 描述                                                      |
| routes      | Array(Object) | 方案↔路由模板数组，每元素：`{capability_id: Long, route_id: Long}`   |
| is\_default | Boolean       | 默认方案唯一标记                                                |
| type        | Integer       | 方案类型：1 正式 / 2 测试。测试方案不可设 `is_default=true`，不可被无订阅商场兜底命中 |
| status      | Integer       | 0 草稿 / 1 上线 / 2 停用                                      |

索引：`{status:1}` · `{is_default:1}` · `{type:1}`

**示例数据：**

```json
{ "_id": 3002, "name": "旗舰方案", "version": "v1.0", "description": "全能力域旗舰路由",
  "routes": [
    {"capability_id": 1, "route_id": 2001},
    {"capability_id": 2, "route_id": 2002},
    {"capability_id": 3, "route_id": 2003},
    {"capability_id": 4, "route_id": 2004},
    {"capability_id": 5, "route_id": 2005},
    {"capability_id": 6, "route_id": 2006}
  ],
  "is_default": true, "type": 1, "status": 1 }
// 经济方案：仅票据识别+核查识别
{ "_id": 3003, "name": "经济方案", "version": "v1.0", "description": "仅含票据识别+核查识别",
  "routes": [
    {"capability_id": 1, "route_id": 2001},
    {"capability_id": 3, "route_id": 2004}
  ],
  "is_default": false, "type": 1, "status": 1 }
// 测试方案：Galaxy 订单号灰度验证用，不可设默认、不可被兜底命中
{ "_id": 3004, "name": "Galaxy灰度测试方案", "version": "v1.0-beta", "description": "Galaxy订单号灰度验证",
  "routes": [
    {"capability_id": 1, "route_id": 2003}
  ],
  "is_default": false, "type": 2, "status": 1 }
```

### 10.6 `model_engine_subscription` — 商场订阅

| 字段              | 类型            | 说明            |
| --------------- | ------------- | ------------- |
| \_id            | Long          | 主键            |
| mall\_id        | Long          | 商场 ID         |
| mall\_name      | String        | 商场名称（冗余，便于展示） |
| plan\_id        | Long          | 订阅方案 ID       |
| description     | String        | 描述            |
| effective\_time | LocalDateTime | 生效时间          |
| status          | Integer       | 1 生效 / 0 失效   |

索引：`{mall_id:1, status:1}` · `{plan_id:1}`

**示例数据：**

```json
{ "_id": 4001, "mall_id": 1001, "mall_name": "北京朝阳大悦城", "plan_id": 3002, "description": "商场1001订阅旗舰方案", "effective_time": "2026-07-01T00:00:00", "status": 1 }
{ "_id": 4002, "mall_id": 1002, "mall_name": "上海五角场合生汇", "plan_id": 3003, "description": "商场1002订阅经济方案", "effective_time": "2026-07-15T00:00:00", "status": 1 }
```

### 10.7 `model_engine_change_log` — 统一变更日志

| 字段               | 类型            | 说明                                                                           |
| ---------------- | ------------- | ---------------------------------------------------------------------------- |
| \_id             | Long          | 主键                                                                           |
| entity\_type     | String        | FIELD / CAPABILITY / VERSION / ROUTE / PLAN / SUBSCRIPTION                   |
| entity\_id       | Long          | 实体 ID                                                                        |
| change\_type     | String        | CREATE / UPDATE / ONLINE / OFFLINE / DELETE / SUBSCRIBE / UNSUBSCRIBE / TEST |
| before\_snapshot | String(JSON)  | 变更前快照                                                                        |
| after\_snapshot  | String(JSON)  | 变更后快照                                                                        |
| changed\_fields  | String        | 变更字段（逗号分隔）                                                                   |
| operator         | String        | 操作人                                                                          |
| create\_time     | LocalDateTime | 操作时间                                                                         |

索引：`{entity_type:1, entity_id:1}` · `{create_time:-1}`

**示例数据：**

```json
{ "_id": 5001, "entity_type": "VERSION", "entity_id": 1001, "change_type": "ONLINE", "before_snapshot": "{\"status\":0}", "after_snapshot": "{\"status\":1}", "changed_fields": "status", "operator": "admin", "create_time": "2026-07-01T10:00:00" }
{ "_id": 5002, "entity_type": "SUBSCRIPTION", "entity_id": 4001, "change_type": "SUBSCRIBE", "before_snapshot": null, "after_snapshot": "{\"mall_id\":1001,\"plan_id\":3002}", "changed_fields": "mall_id,plan_id", "operator": "admin", "create_time": "2026-07-01T11:00:00" }
```

### 10.8 `model_engine_recognition_metadata` — 识别元数据主表

| 字段                    | 类型                  | 说明                                           |
| --------------------- | ------------------- | -------------------------------------------- |
| \_id                  | Long                | 主键                                           |
| order\_no             | String              | 订单号（宿主传入）                                    |
| mall\_id              | Long                | 识别商场                                         |
| source\_type          | Integer             | 订单来源类型（`SourceTypeEnum`：1 photobonus / 2 评估 / 3 模型测试） |
| image\_url            | String              | 原始小票图地址                                      |
| plan\_id              | Long                | 当时生效方案 ID（快照）                                |
| plan\_version         | String              | 方案版本快照                                       |
| capability\_snapshots | Array(Object)       | `List<CapabilitySnapshot>`（`[{capability_id, route_id, route_version}]`） |
| status                | Integer             | 整笔识别状态（`RecognitionStatusEnum`：1 SUCCESS / 2 PARTIAL / 3 FAILED） |
| error\_code           | String              | 失败错误码（FAILED 时填代表性 errorCode）               |
| create\_time          | LocalDateTime       |                                              |

索引：`{order_no:1}` · `{mall_id:1, create_time:-1}` · `{plan_id:1}`

> 写入策略：**追加写入**。订单只识别一次，追加更安全；评估任务需按历史 model\_version\_id 回溯线上结果分组比对。

**示例数据：**

```json
{ "_id": 6001, "order_no": "ORD20260701001", "mall_id": 1001, "source_type": 1, "image_url": "https://oss.internal/receipt/001.jpg", "plan_id": 3002, "plan_version": "v1.0", "capability_snapshots": [{"capability_id":1,"route_id":2001,"route_version":"A-v1.0"}], "status": 1, "error_code": null, "create_time": "2026-07-01T14:30:00" }
{ "_id": 6002, "order_no": "ORD20260701002", "mall_id": 1002, "source_type": 1, "image_url": "https://oss.internal/receipt/002.jpg", "plan_id": 3003, "plan_version": "v1.0", "capability_snapshots": [{"capability_id":1,"route_id":2001,"route_version":"A-v1.0"},{"capability_id":3,"route_id":2004,"route_version":"C-v1.0"}], "status": 2, "error_code": "MODEL_RESPONSE_ERROR", "create_time": "2026-07-01T14:35:00" }
```

### 10.9 `model_engine_recognition_metadata_field` — 字段表（字段级，直接关联主表）

> 取消能力域子表中间层，`route_id`/`route_version` 下沉到字段表，`metadata_id` 直接关联主表。主表 `capability_snapshots` 数组仍提供能力域级快照。

| 字段                | 类型            | 说明                                          |
| ----------------- | ------------- | ------------------------------------------- |
| \_id              | Long          | 主键                                          |
| metadata\_id      | Long          | 主表 ID（直接关联主表，原 detail\_id 去掉）               |
| order\_no         | String        | 订单号（冗余）                                     |
| plan\_id          | Long          | 当时生效方案 ID（快照，下沉自主表）                          |
| route\_id         | Long          | 路由模板 ID（快照，只存 id 不存版本号）                      |
| model\_version\_id | Long          | 产出该字段的模型版本 ID（字段级路由落点，只存 id）                |
| field\_code       | Integer       | 字段 code                                      |
| value             | String        | 识别值（模型原始输出，核查字段存原始分数）                        |
| clean\_value      | String        | 清洗后的值（strategy 转换后，value 保留模型原始输出原样落库）       |
| status            | Integer       | 字段识别状态（`RecognitionStatusEnum`：1 SUCCESS / 3 FAILED） |
| error\_code       | String        | 失败错误码（status=FAILED 时填，对应 `CodeEnum` code）  |
| create\_time      | LocalDateTime |                                             |

索引：`{metadata_id:1}` · `{order_no:1}` · `{model_version_id:1}` · `{route_id:1, field_code:1}`

**示例数据：**

```json
// 订单 6001：票据识别能力域，2 个字段（101 走 Donut、401 走核查模型），同 route_id=2001
{ "_id": 6201, "metadata_id": 6001, "order_no": "ORD20260701001", "plan_id": 3002, "route_id": 2001, "model_version_id": 1001, "field_code": 101, "value": "泡泡玛特", "clean_value": "泡泡玛特", "status": 1, "error_code": null, "create_time": "2026-07-01T14:30:00" }
{ "_id": 6202, "metadata_id": 6001, "order_no": "ORD20260701001", "plan_id": 3002, "route_id": 2001, "model_version_id": 1002, "field_code": 401, "value": "0.12", "clean_value": "0.12", "status": 1, "error_code": null, "create_time": "2026-07-01T14:30:00" }
// 订单 6002：核查识别能力域，1 个字段，route_id=2004
{ "_id": 6203, "metadata_id": 6002, "order_no": "ORD20260701002", "plan_id": 3003, "route_id": 2004, "model_version_id": 1002, "field_code": 401, "value": "0.08", "clean_value": "0.08", "status": 1, "error_code": null, "create_time": "2026-07-01T14:35:00" }
```

---

## 11. 接口清单

### 11.1 识别接口（service 模块）

| 接口          | 方法                            | Request            | Response            | 说明      |
| ----------- | ----------------------------- | ------------------ | ------------------- | ------- |
| 票据识别        | POST `/inference/receipt`     | `InferenceRequest` | `InferenceResponse` | 商户+交易字段 |
| 分类识别        | POST `/inference/category`    | `InferenceRequest` | `InferenceResponse` | 票据类型    |
| 核查识别        | POST `/inference/check`       | `InferenceRequest` | `InferenceResponse` | 篡改检测    |
| 扫描仪识别       | POST `/inference/scanner`     | `InferenceRequest` | `InferenceResponse` | 全文本     |
| 相似度识别       | POST `/inference/similarity`  | `InferenceRequest` | `InferenceResponse` | 票样伪造    |
| embedding识别 | POST `/inference/embedding`   | `InferenceRequest` | `InferenceResponse` | 票据向量    |
| 旋转识别        | POST `/inference/rotation`    | `InferenceRequest` | `InferenceResponse` | 票据旋转角度  |
| AI生成检测      | POST `/inference/detection`   | `InferenceRequest` | `InferenceResponse` | AI生成检测  |

**`InferenceRequest`：**

```json
{
  "mallId": Long,            // 商场 ID
  "imageByteData": String,   // 主图 Base64（与 imageUrl 二选一）
  "imageUrl": String,         // 主图 URL（用于评估任务回溯，与 imageByteData 二选一）
  "compareByteData": String,  // 可选，对比图 Base64（相似度识别用，比较两张图）
  "compareImageUrl": String,  // 可选，对比图 URL
  "orderNo": String,          // 宿主订单号（幂等键 + 识别元数据关联）
  "modelVersionId": Long,     // 可选，模型测试/评估场景 bypass 路由直接指定版本
  "sourceType": Integer       // 1-photobonus 2-评估 3-模型测试（默认 1）
}
```

**`InferenceResponse`：**

```json
{
  "status": Integer,          // 整笔状态 1=SUCCESS / 2=PARTIAL / 3=FAILED
  "fields": Map<out_field, {
    "value": String|Number,    // 模型原始输出（TEXT/ARRAY 为 String，SCORE 为 Number 原始分数）
    "cleanValue": String|Number, // 清洗后的值（strategy 转换后）
    "planVersion": String,
    "routeVersion": String,
    "modelVersion": String,
    "status": Integer,         // 字段状态 1=SUCCESS / 3=FAILED
    "errorCode": String        // 失败时填错误码
  }>
}
```

### 11.2 配置管理接口（mp 模块）

| 分组     | 接口                                            | 说明       |
| ------ | --------------------------------------------- | -------- |
| 字段管理   | POST `model/field/pageList`                  | 字段分页列表   |
|        | POST `model/field/save`                      | 字段保存     |
| 能力域管理  | POST `model/capability/pageList`             | 能力域分页列表  |
|        | POST `model/capability/save`                 | 能力域保存    |
|        | POST `model/capability/disable`             | 能力域停用    |
|        | POST `model/capability/delete`               | 能力域删除    |
| 版本管理   | POST `model/version/pageList`                | 版本分页列表   |
|        | POST `model/version/save`                    | 版本保存     |
|        | POST `model/version/online`                  | 版本上线     |
|        | POST `model/version/disable`                 | 版本停用     |
|        | POST `model/version/delete`                  | 版本删除     |
|        | POST `model/version/test`                    | 版本测试     |
| 路由模板管理 | POST `model/route/pageList`                  | 路由模板分页列表 |
|        | POST `model/route/save`                      | 路由模板保存   |
|        | POST `model/route/online`                    | 路由模板上线   |
|        | POST `model/route/disable`                   | 路由模板停用   |
|        | POST `model/route/delete`                    | 路由模板删除   |
| 方案管理   | POST `model/plan/pageList`                   | 方案分页列表   |
|        | POST `model/plan/save`                       | 方案保存     |
|        | POST `model/plan/online`                     | 方案上线     |
|        | POST `model/plan/disable`                    | 方案停用     |
|        | POST `model/plan/setDefault`                 | 设为默认方案   |
|        | POST `model/plan/delete`                     | 方案删除     |
| 订阅管理   | POST `model/subscription/pageList`           | 订阅分页列表   |
|        | POST `model/subscription/subscribe`          | 商场订阅方案   |
|        | POST `model/subscription/unsubscribe`       | 取消订阅     |
|        | POST `model/subscription/switch`             | 切换订阅方案   |
|        | POST `model/subscription/delete`             | 删除订阅     |
| 变更日志   | POST `model/change-log/pageList`             | 变更日志分页列表 |
| 识别元数据  | POST `model/metadata/pageList`               | 元数据分页    |
|        | POST `model/metadata/fieldDetail`             | 字段明细查询   |
| 看板统计   | POST `model/dashboard/config-overview`        | 配置总览     |
|        | POST `model/dashboard/recognition-stat`     | 识别统计     |
|        | POST `model/dashboard/model-stat`            | 模型统计     |
|        | POST `model/dashboard/change-timeline`       | 变更时间线    |
|        | POST `model/dashboard/mall-coverage`         | 商场覆盖     |
|        | POST `model/dashboard/recent-calls`          | 近期调用     |
| 模型范围授权  | POST `model-scope/auth/current`             | 当前授权     |
|        | POST `model-scope/auth/pageList`            | 授权分页列表   |
|        | POST `model-scope/auth/save`               | 授权保存     |
|        | POST `model-scope/auth/delete`              | 授权删除     |
|        | POST `model-scope/auth/changeLogPageList`    | 授权变更日志   |
| 公共接口   | POST `model/public/mall/simpleList`          | 商场简表     |

---

## 12. 模型版本调用限流

### 12.1 限流目标

按 `model_version_id` 粒度限流，防突发流量打满外部模型服务。配额配置在 `model_engine_version.invoke_config.rate_limit`（QPS，null 不限流）。识别流程步骤⑤执行限流检查（§3）。`RateLimitConfigSyncService` 负责在版本配置变更时同步限流配额到运行时限流器实例。

### 12.2 双层令牌桶架构

```
请求进入 → ModelVersionRateLimiter.acquire(version_id, rate_limit, timeout)
  ├─ ① Redisson RRateLimiter（主）
  │    key: model:rate_limit:{version_id}
  │    trySetRate(rate_limit, 1, RateType.OVERALL)  // 全局共享
  │    tryAcquire(timeout, MILLISECONDS)             // 排队等待
  │    Redis 不可用(连接超时100ms) → 降级到②
  │
  └─ ② 本地 Guava RateLimiter（兜底）
       per version_id 实例，按 rate_limit 配额独立限流
       无跨实例协调，但防单节点打满
       Redis 恢复后自动切回①
```

**Redisson RRateLimiter**：内置 Lua 令牌桶脚本，`trySetRate` 设速率，`tryAcquire(timeout)` 排队等待令牌。`RateType.OVERALL` 保证多实例共享同一配额。

**本地兜底**：Redis 连接异常/超时(100ms)时降级到 Guava `RateLimiter.create(rate_limit)`，日志 WARN。Redis 恢复后自动切回 Redisson。

### 12.3 同步排队+超时

无令牌时不立即拒绝，排队等待：

- 默认最大等待时间：3000ms（固定值，不通过接口暴露）
- 实现：`RRateLimiter.tryAcquire(timeout, MILLISECONDS)` / `Guava RateLimiter.tryAcquire(timeout, MILLISECONDS)`
- 超时未获得令牌 → 该版本字段标记 `status=3` + `errorCode=MODEL_RATE_LIMITED`，**不中断其他版本**（fail-soft，§决策 #15）

**多版本识别**：多版本并发调用（§决策 #14），各版本独立获取令牌。限流超时的版本字段标 FAILED，其他有令牌的版本继续执行并返回成功值；已获得的令牌在版本调用完成后由 `RRateLimiter.release()` 归还。整笔 status 走 fail-soft 聚合（有成功则 PARTIAL，全限流则 FAILED），始终 HTTP 200（§决策 #11），不返回整笔 429。

### 12.4 限流响应

限流超时**不再产生独立 429 响应**（始终 HTTP 200 + BizResult code=1，§决策 #11），限流结果体现在 `InferenceResponse` 内：

- 限流超时的版本字段：`fields[].status=3` + `fields[].errorCode=MODEL_RATE_LIMITED` + `value=null`
- 整笔聚合：有成功字段则 `status=PARTIAL`，全部版本限流超时则 `status=FAILED`
- 宿主按 `errorCode=MODEL_RATE_LIMITED` 判断该字段可立即重试（令牌会补充）

**响应头**（无论是否触发限流均返回，便于宿主监控）：

| Header                      | 说明                 |
| --------------------------- | ------------------ |
| `X-RateLimit-Limit`         | 该版本 QPS 配额         |
| `X-RateLimit-Remaining`     | 当前剩余令牌（近似值）        |
| `X-RateLimit-Queue-Time-Ms` | 本次排队等待毫秒数          |

### 12.5 限流配置变更

`model_engine_version.invoke_config.rate_limit` 变更时：

1. 更新 MongoDB `model_engine_version` 记录
2. 删除 Redis `model:rate_limit:{version_id}` key（下次访问时 `trySetRate` 重建）
3. 本地 Guava RateLimiter 实例按新配额重建
4. 写 `model_engine_change_log`

---

## 13. 安全性

### 13.1 输入校验

**图片大小硬限制：**

| 校验项                                    | 限制                                        | 响应                                                 |
| -------------------------------------- | ----------------------------------------- | -------------------------------------------------- |
| `imageByteData`/`imageUrl` 大小          | ≤ 10MB                                    | 超限返回 400 `{"code":400, "message":"图片大小超限，最大10MB"}` |
| `compareByteData`/`compareImageUrl` 大小 | ≤ 10MB                                    | 同上                                                 |
| Payload 总大小                            | ≤ 20MB（含 imageByteData + compareByteData） | 超限返回 400                                           |

**参数格式校验：**

| 校验项       | 规则                  |
| --------- | ------------------- |
| `mallId`  | Long 正数，null 返回 400 |
| `orderNo` | String，长度 ≤ 64      |

引擎不修改宿主传入的图片（不做压缩/缩放/格式转换），超限直接拒绝。

### 13.2 API Key 存储

明文存储于 MongoDB（内网安全）。引擎部署于内网，网络隔离已提供安全边界；日志脱敏仅打印前4位+\*\*\*\*。

### 13.3 调用方认证

无认证（内网部署）。宿主与引擎同内网，网络隔离足够；后续可按需加 API Key 认证。

---

## 14. 健壮性

### 14.1 三层超时（连接 + 读取 + 写入，可配）

`model_engine_version` 的 `invoke_config` 子文档含超时字段（§10.3a），HTTP 客户端按版本动态设置：

| 超时类型 | 字段                          | 默认值     | 说明                |
| ---- | --------------------------- | ------- | ----------------- |
| 连接超时 | `invoke_config.connect_timeout` | 3000ms  | TCP 握手超时，null 用默认 |
| 读取超时 | `invoke_config.read_timeout`    | 30000ms | 等待响应数据超时，null 用默认 |
| 写入超时 | `invoke_config.write_timeout`  | 60000ms | 发送请求数据超时，null 用默认 |

不同模型服务响应时间差异大，可配超时避免慢请求占连接。

### 14.2 幂等键去重

按 `orderNo` + `capabilityCode` 防重复识别（每能力域独立幂等，fail-soft 下仅锁定最终成功结果）：

1. 识别完成后，**仅当整笔 `status=SUCCESS`** 才 Redis `SETNX model:idempotent:{orderNo}:{capabilityCode} {metadata_id}` TTL 60s
2. **SUCCESS 占位后**：重复请求 SETNX 失败 → 按 `order_no` 查 `model_engine_recognition_metadata` 已有 SUCCESS 记录返回，不重复执行
3. **PARTIAL/FAILED 不写幂等键**：宿主可重试，重试产生同 `orderNo` 多条记录；查询时取 `status` 最优（SUCCESS > PARTIAL > FAILED）的最新一条

**适用场景**：宿主消息队列重试、网络超时重发、手动重试、部分失败字段重试。

> Why：fail-soft 下 PARTIAL 的成功字段元数据已落库（幂等副作用），重试重新调全部版本不会产生重复副作用；真正要防的是 SUCCESS 结果被重复请求覆盖。限流（§12）在重试时同样生效，天然兜底模型调用量放大风险。

### 14.3 模型响应校验（fail-soft 部分成功）

多版本调用采用 fail-soft：某版本失败不中断剩余版本调用，整笔按字段聚合结果判定 SUCCESS / PARTIAL / FAILED（ADR-0001）。单版本内的响应校验如下：

| 场景                              | 处理                                   |
| ------------------------------- | ------------------------------------ |
| HTTP 状态码非 200                   | 该版本字段标记失败（`MODEL_RESPONSE_ERROR`），继续调下一版本 |
| 响应体非合法 JSON                     | 该版本字段标记失败（`MODEL_RESPONSE_PARSE_ERROR`），继续调下一版本 |
| JSON 解析成功但 `out_field` 提取为 null | 该字段 `value=null`，不阻断同版本其他字段（模型可能不返回该字段） |
| 版本调用异常（超时/连接失败）               | 该版本字段标记失败，继续调下一版本（fail-soft） |

整笔状态聚合：全部字段成功 = SUCCESS；部分成功 = PARTIAL；全部版本失败 = FAILED。

### 14.4 版本状态变更竞态

版本上线/停用与正在飞行中的识别请求可能竞态：

- 路由缓存 5min TTL 已提供缓冲：变更后主动清 Redis，但飞行中请求使用已查到的路由快照
- 策略：**允许飞行中请求完成**（最终一致性），不回滚。变更日志记录变更时间点，便于审计
- 版本停用后新请求路由解析时查不到该版本 → 返回错误码

---

## 15. 高性能

### 15.1 同版本字段合并调用（核心优化）

识别流程中按 `model_version_id` 分组字段，同版本只发一次 HTTP 调用：

```
路由解析结果（字段→版本映射）：
  101 商户名称 → model_engine_version 1001 (Donut v4.0)
  102 商场名称 → model_engine_version 1001 (Donut v4.0)   ← 合并
  103 订单号   → model_engine_version 1003 (Galaxy v2.0)
  104 支付方式 → model_engine_version 1001 (Donut v4.0)   ← 合并

合并后 HTTP 调用：
  第1次：POST Donut api_url，按 101/102/104 的 out_field 从响应提取各字段值
  第2次：POST Galaxy api_url，按 103 的 out_field 提取

调用次数：N字段 → N版本（典型 4字段 → 2次）
```

**实现要点**：

- 路由解析后按 `model_version_id` 分组
- 同组字段的 `out_field` 列表传给 HTTP 调用器
- 一次响应中按各字段的 `out_field` 分别提取值
- 各字段独立写 `model_engine_recognition_metadata_field`

### 15.2 两层元数据批量写入

识别完成后**异步**写入元数据（`MetadataPersistenceService`，由 `lightweightExecutor` 承载，不阻塞响应），取消能力域子表中间层，**成功/失败字段均落库**（fail-soft 可观测，与响应 FieldResult 对称）。

#### 一订单一主表：find-or-create + 竞态兜底

主表采用 **find-or-create** 模式（`findOrCreateMain`），保证同一 `order_no` + `source_type` 只有一条主记录：

```
GET (order_no + source_type) → 命中 → 返回已有 metadataId（后到能力域追加路径）
                            → 未命中 → INSERT → 撞 DuplicateKeyException → 再 GET 退化为追加
```

> **唯一索引依赖**：竞态兜底 catch `DuplicateKeyException`，**依赖 MongoDB 上存在 `(order_no, source_type)` 唯一索引**。该索引需由 DBA 手动创建（代码未声明 `@CompoundIndex`）：
> ```javascript
> db.model_engine_recognition_metadata.createIndex(
>   { order_no: 1, source_type: 1, biz_status: 1 },
>   { unique: true, name: "uk_order_no_source_type" }
> )
> ```

#### 两层写入流程

1. **主表 `model_engine_recognition_metadata`**：find-or-create 1 条（含 `capability_snapshots` 能力域级快照、`status`、`error_code`、`source_type`），首到能力域创建，后到能力域命中已有
2. **字段表 `model_engine_recognition_metadata_field`**：N 条 `insertBatch`（携带 `route_id`/`plan_id`、`status`、`error_code`、`value`/`clean_value`，直接关联 `metadata_id`）

字段表写全部字段记录（成功字段 status=1 + value；失败字段 status=3 + error_code + value=null），使用 `insertBatch` 一次写入减少 MongoDB 网络往返。

#### 字段表 delete-then-insert（重试安全）

每能力域写入时先 `deleteByMetadataIdAndRouteId(metadataId, routeId)` 删本 route_id 旧字段，再 `insertBatch`。**只删本能力域 route_id，不碰其他能力域**，重试安全：

```
$addToSet capability_snapshots   ← 追加本能力域快照（幂等）
delete (metadata_id + route_id)  ← 清本能力域旧字段
insertBatch(fields)              ← 写本能力域新字段
recomputeAndApplyStatus          ← 读全量字段重算整笔 status
```

> **字段表唯一索引建议**：为防止异步任务并发导致同 `metadata_id` + `route_id` + `field_code` 重复行，建议 DBA 创建：
> ```javascript
> db.model_engine_recognition_metadata_field.createIndex(
>   { metadata_id: 1, route_id: 1, field_code: 1, biz_status: 1 },
>   { unique: true, name: "uk_metadata_route_field" }
> )
> ```

#### 整笔状态重算（最终一致）

`recomputeAndApplyStatus` 读全量字段（`primaryPreferred` 读主节点），按 `StatusAggregatorUtil` 聚合 SUCCESS/PARTIAL/FAILED 后 `$set` 回主表。多能力域并发写入时各自重算，**最后写入者看到最全字段集**——最终一致，无锁。

#### 写后读一致性

`getByOrderNoAndSourceType` 和 `getByMetadataId` 均使用 `ReadPreference.primaryPreferred()`，确保异步写入后跨线程读主节点，避免副本延迟导致 find-or-create 误判未命中。

### 15.3 Redis 顺序 GET（不做 Pipeline）

路由解析为顺序两次 GET（`mall_plan` → `plan_routing`），各自判空短路，不合并为 Pipeline：

```
// 顺序两次 GET（可各自判空、短路回源）
GET model:mall_plan:{mall_id}      // 第1次：商场→方案
GET model:plan_routing:{plan_id}   // 第2次：方案→全量路由
```

内网同实例两次 GET 延迟可忽略；Pipeline 在此收益微小，却引入"部分失败时半成品路由"的复杂边界，故不采用。

> HTTP 连接池一期暂缓。

---

## 16. 模块结构

```
mc-model-engine/                           # 独立微服务项目根（Maven 多模块，扁平结构，无 contract/core/host 子模块拆分）
├── mc-model-engine-common/                # 共享工具/异常/注解/枚举/常量
│   ├── annotation/                        #   @IgnoreResponseBodyAdvice
│   ├── config/                            #   异步线程池/Jackson/Retrofit 配置
│   ├── constant/                          #   RedisKeyConstant / SystemConstant
│   ├── enums/model/                       #   业务枚举（CapabilityEnum / ApiClientTypeEnum / ValueExtractTypeEnum /
│   │                                      #     SourceTypeEnum / VersionStatusEnum / RecognitionStatusEnum 等）
│   ├── exception/                         #   BizException
│   └── utils/                             #   JsonUtil / ImageUtil / MultipartUtil / AsyncUtil 等
│
├── mc-model-engine-pojo/                  # 实体定义（MongoDB + MySQL）
│   └── mongo/
│       ├── model/                         #   引擎域实体：ModelEngineField/Capability/Version/Route/Plan/Subscription/
│       │                                  #     ChangeLog + MRecognitionMetadata/Field + FieldDTO/RouteField/InvokeConfig 等
│       ├── auth/                          #   ModelScopeAuth 实体
│       ├── biz/                           #   MallConfig
│       └── base/                          #   BaseEntity
│
├── mc-model-engine-service/               # service 模块（识别核心链路，独立 Spring Boot 应用）
│   ├── contract/                          #   InferenceRequest/Response, FieldResult
│   ├── controller/                        #   InferenceController（/inference/{endpoint}）
│   ├── service/inference/                 #   识别核心
│   │   ├── InferenceService               #     识别编排（validate→idempotent→route→invoke→parse→convert→aggregate→persist）
│   │   ├── InferenceWarmupService         #     预热
│   │   ├── validation/                    #     InferenceValidationService（输入校验）
│   │   ├── idempotent/                    #     IdempotentService（orderNo+capabilityCode 幂等）
│   │   ├── router/                        #     RouteResolutionService / PlanRoutingCacheService（路由解析，Redis缓存+回源）
│   │   ├── ratelimiter/                   #     ModelVersionRateLimiter（Redisson RRateLimiter + Guava兜底）/ RateLimitConfigSyncService
│   │   ├── invoker/                       #     ModelInvoker 接口 + 4 实现（OpenAiCompletions/OpenAiEmbedding/MallcooApi/PaddleOcr）
│   │   │                                  #     + ModelInvokerService（并发分发+fail-soft+限流acquire）
│   │   ├── parser/                        #     ResponseParserService（valueExtractType 提取）/ OutputFieldFilter（saveOnly 过滤）
│   │   ├── strategy/                      #     FieldConverters + Check/Detection Strategy（字段后处理转换）
│   │   └── metadata/                      #     MetadataPersistenceService（批量 insertBatch 两层元数据）
│   ├── service/capability/                #   CapabilityIdResolver（code→id，Redis 缓存）
│   ├── repository/                        #   各实体 Repository（含识别元数据 Repository）
│   ├── config/                            #   Redis/Mongo/OkHttp/Executor/Swagger 配置
│   ├── advice/                            #   GlobalExceptionHandler
│   └── utils/                             #   StatusAggregatorUtil
│
├── mc-model-engine-mp/                    # mp 模块（管理后台，独立 Spring Boot 应用）
│   ├── contract/                          #   配置管理 Request/Response
│   │   ├── base/                          #     BaseDTO / BasePageRequest
│   │   ├── dto/                           #     FieldResult / InferenceResponse
│   │   └── vo/                            #     各实体 VO + dashboard/ 看板 VO
│   ├── controller/                        #   12 个 Controller（field/capability/version/route/plan/subscription/
│   │                                      #     change-log/metadata/dashboard/model-scope-auth/public）
│   ├── service/                           #   13 个 Service（含 CacheInvalidationService / DashboardService 等）
│   ├── repository/                        #   13 个 Repository（含 DashboardRepository）
│   ├── objmapping/                        #   11 个 MapStruct Mapper
│   ├── client/                            #   InferenceApi（Feign 调用 service 模块）
│   ├── config/                            #   Redis/Mongo/Swagger 配置
│   └── advice/                            #   GlobalExceptionHandler
│
└── mc-model-engine-task/                  # task 模块（异步任务，骨架，待实现）
    ├── controller/                        #   TestController
    ├── repository/                        #   MallConfigRepository
    ├── config/                            #   Redis/Mongo 配置
    └── advice/                            #   GlobalExceptionHandler
```

> 说明：service/mp/task 各为独立 Spring Boot 应用（各有 `@SpringBootApplication`），common/pojo 为共享库。灰度落地由 mp 的 `SubscriptionService.subscribe/unsubscribe/switch` 承担。

---

## 17. 权限

| 权限码                         | 说明                  |
| --------------------------- | ------------------- |
| `MODEL_FIELD_LIST`          | 字段定义列表              |
| `MODEL_FIELD_EDIT`          | 字段定义新建/编辑           |
| `MODEL_CAPABILITY_LIST`     | 能力域列表               |
| `MODEL_CAPABILITY_EDIT`     | 能力域新建/编辑            |
| `MODEL_VERSION_LIST`        | 模型版本列表/变更日志         |
| `MODEL_VERSION_EDIT`        | 模型版本新建/编辑/上线/停用/删除  |
| `MODEL_ROUTE_LIST`          | 字段路由模板列表            |
| `MODEL_ROUTE_EDIT`          | 路由模板新建/编辑/上线/停用     |
| `MODEL_PLAN_LIST`           | 识别方案列表              |
| `MODEL_PLAN_EDIT`           | 识别方案新建/编辑/上线/停用/设默认 |
| `MODEL_SUBSCRIPTION_MANAGE` | 商场订阅/取消订阅           |
| `MODEL_METADATA_LIST`       | 识别元数据列表/明细/字段表      |

> 评估相关权限码见评估中心架构文档。

---

## 18. Redis Key

| Key                             | 值                           | TTL   | 清理时机                 |
| ------------------------------- | --------------------------- | ----- | -------------------- |
| `model:mall_plan:{mall_id}`     | 商场生效 plan\_id（无订阅走默认方案兜底）   | 5 min | 订阅变更                 |
| `model:plan_routing:{plan_id}`  | 解析后全量路由                     | 5 min | 方案/路由模板/版本变更         |
| `model:rate_limit:{version_id}` | Redisson RRateLimiter 令牌桶状态 | —     | 版本 rate\_limit 变更时重建 |
| `model:idempotent:{orderNo}:{capabilityCode}` | 幂等键 → metadata\_id 映射       | 60s   | 过期自动删除               |

**路由解析结果结构（`plan_routing` value）：**

```json
{
  "plan_id": 3002, "plan_version": "旗舰v1.0",
  "domains": [
    {
      "capability_id": 1, "route_id": 2001, "route_version": "A-v1.0",
      "fields": [
        {"field_code": 101, "model_version_id": 1001, "model_version": "v4.0", "api_url": ".../api/receipt", "api_key": "ak-xxx", "invoke_config": {"connect_timeout": 3000, "read_timeout": 30000, "rate_limit": 100}}
      ]
    }
  ]
}
```

---

## 19. 方案切换与灰度落地

### 19.1 灰度落地方式

删除独立的灰度发布表与灰度状态机。灰度即"商场切换订阅方案"——`model_engine_subscription` 表本身就承载了"哪些商场走哪个方案"。切流、扩量、回滚全部通过订阅变更完成：

| 动作   | 实现                                                                         |
| ---- | -------------------------------------------------------------------------- |
| 灰度切入 | `SubscriptionService.subscribe(mall_id, test_plan_id)` —— 商场订阅测试方案(type=2) |
| 扩量   | 逐个/批量调用 subscribe，更多商场订阅测试方案                                               |
| 全量   | 测试方案改 `type=1` 正式，设为 `is_default=true`，旧默认方案停用                             |
| 回滚   | `SubscriptionService.unsubscribe(mall_id)` 或改订阅回 baseline 方案               |

### 19.2 方案类型(type)约束

- `type=2`(测试) 方案：不可设 `is_default=true`，不可被无订阅商场兜底命中（兜底只查 `type=1` 的默认方案）
- 验证通过后改 `type=1` 即转为正式方案，可设默认

### 19.3 灰度观测

无独立灰度观测服务。如需观测灰度商场（即订阅测试方案的商场）识别质量，通过评估中心创建评估任务（绑测试方案对应的新模型版本，数据源取灰度商场时间段），由评估报告给出 `IMPROVED/DEGRADED` 结论辅助人工决策是否全量。**详见评估中心架构文档**。

---

## 20. 能力边界

| 维度                          | 灵活度    | 说明                                                                      |
| --------------------------- | ------ | ----------------------------------------------------------------------- |
| URL / Token / version 参数上下线 | ✅ 完全灵活 | `model_engine_version` 配置 + Redis 缓存，运行时切换                              |
| 字段级路由                       | ✅ 灵活   | `model_engine_route.fields` 后台配置                                        |
| 路由模板切换                      | ✅ 灵活   | 运行时切流                                                                   |
| 方案切换（商场换方案）                 | ✅ 灵活   | `model_engine_subscription` 切换，即灰度切流                                    |
| 阈值判定                        | ❌ 不承载  | 引擎只输出核查字段原始分数（`value`），strict/loose 阈值与真伪判定由宿主业务侧完成                     |
| 字段元数据                       | ✅ 灵活   | `model_engine_field` 表后台维护                                              |
| 灰度切流/扩量/回滚                  | ✅ 灵活   | 订阅变更即灰度动作，无独立灰度表                                                        |
| 输出字段名称（out\_field）          | ✅ 灵活   | 后台可改                                                                    |
| **新增一个 OCR 字段（新 code）**     | ❌ 不灵活  | `model_engine_field` 表可建记录，但 `ModelFieldEnum` code 常量 + 评估指标算法适配仍需改代码发版 |
| **新增能力域（新识别接口）**            | ❌ 不灵活  | 预置 6 能力域对应 6 个识别接口；新增能力域需引擎发版新增接口                                       |

---

## 21. 宿主系统集成指南

### 21.1 集成步骤

1. **部署引擎微服务**：独立 MongoDB + Redis + Java 进程
2. **初始化配置数据**：通过引擎 API 创建版本/路由模板/方案/订阅
3. **改造识别流程**：宿主识别代码改为调用引擎识别接口，替代直接调模型
4. **对接管理后台**：宿主管理后台对接引擎的配置管理 API
5. **对接真值回流**：宿主自行查询业务真值，通过引擎真值回流 API 写入标注数据集（真值回流接口见评估中心架构文档）

### 21.2 mc-photobonus 集成示例

1. 识别流程改造：`OcrReceiptService.getAiIdentifyContent()` 改为调用引擎 `/inference/receipt`
2. 降级策略：引擎识别失败时，回退到现有 donut/old/galaxy 硬编码逻辑
3. 业务真值回流与标注复核：见评估中心架构文档

---

## 22. 技术栈

### 22.1 技术选型

| 层     | 技术          | 版本  | 用途                              |
| ----- | ----------- | --- | ------------------------------- |
| 运行时   | JDK         | 17  | 基础运行时                           |
| 框架    | Spring Boot | 3.2 | 微服务框架、自动配置、Web                  |
| AI 对接 | Spring AI   | 1.1 | OpenAI Chat 多模态调用 OCR 模型        |
| 主存储   | MongoDB     | —   | 配置主数据 + 识别记录 + 评估数据             |
| 分析存储  | Doris       | —   | 评估任务大数据聚合（按版本分组 6 万+明细）         |
| 缓存    | Redis       | —   | 路由缓存 + 限流令牌桶 + 幂等键              |
| 限流    | Redisson    | —   | RRateLimiter 令牌桶（§12）           |
| 对象映射  | MapStruct   | —   | Entity → DTO                    |
| 依赖注入  | Spring      | —   | `@Autowired` / `@Resource` 字段注入 |

### 22.2 多 Invoker 模型对接

引擎按 `model_engine_version.api_client_type`（`ApiClientTypeEnum`）选择对应的 `ModelInvoker` 实现发起调用，4 种 Invoker 覆盖不同模型接口协议：

| api_client_type | Invoker                    | 协议                        | 典型场景               |
| --------------- | -------------------------- | ------------------------- | ------------------ |
| 1               | `OpenAiCompletionsInvoker` | OpenAI Chat Completions   | OCR 多模态识别（图片+文本）   |
| 2               | `OpenAiEmbeddingInvoker`   | OpenAI Embeddings         | 票据向量识别             |
| 3               | `MallcooApiClientInvoker`  | mallcoo 自定义 HTTP API     | 内部模型服务             |
| 4               | `PaddleOcrApiClientInvoker`| PaddleOCR HTTP API        | 扫描仪全文本识别           |

**`model_engine_version` + `invoke_config` 与运行时调用参数的映射：**

| 来源字段                              | 映射到                                            |
| ---------------------------------- | ---------------------------------------------- |
| `api_url`                          | HTTP base-url / `OpenAiApi` baseUrl            |
| `api_key`                          | HTTP Authorization / `spring.ai.openai.api-key` |
| `external_version`                 | `OpenAiChatOptions.model`                      |
| `invoke_config.connect_timeout`    | TCP 连接超时                                       |
| `invoke_config.read_timeout`       | HTTP 读取超时                                      |
| `invoke_config.write_timeout`      | HTTP 写入超时                                      |
| `invoke_config.rate_limit`         | 限流令牌桶 QPS（§12）                                 |
| `invoke_config.top_p` / `temperature` / `max_tokens` / `top_k` | LLM 采样参数（对应 Spring AI / OpenAI 参数） |
| `invoke_config.enable_thinking` / `stream_usage` | 思考模式 / 流式 usage 开关             |
| `invoke_config.retry_attempts`     | 调用失败重试次数                                       |
| `invoke_config.stop_sequences`     | LLM stop sequences                             |

**响应解析（`value_extract_type`）：**

| value_extract_type | 解析方式                                 |
| ------------------ | ------------------------------------ |
| 1 (JSON)           | 从响应 JSON 中按 `out_field`/`mapping_field` 提取字段值 |
| 2 (STRING)         | 响应体作为纯文本直接赋值                         |

**关键 API（Spring AI 1.1）：**

- `ChatClient chatClient = ChatClient.create(chatModel);`
- 多模态：`Media` 承载图片（base64 或 image url），并入 User Message
- 运行时构造：`OpenAiChatModel(openAiApi, OpenAiChatOptions.builder().model(externalVersion).build())`
- VLM 贪心解码需 `invoke_config.top_k=1` 快速路径（详见 §10.3a）

> 多版本动态调用不走全局自动配置（`spring.ai.openai.*` 是单实例默认），按 `model_engine_version` 运行时构造，每个版本独立 base-url/api-key/model/invoke_config。Spring AI 1.1 OpenAI Chat 文档：<https://docs.spring.io/spring-ai/reference/1.1-SNAPSHOT/api/chat/openai-chat.html>

### 22.3 存储职责

| 存储      | 职责                                                                                                             |
| ------- | -------------------------------------------------------------------------------------------------------------- |
| MongoDB | 配置主数据（`model_engine_*`）、识别记录（`model_engine_recognition_*`）、评估数据（`m_evaluation_*` / `m_annotation_dataset_detail`） |
| Doris   | 评估报告生成时按 `online_model_version_id` + `field_code` 分组聚合 6 万+明细（见评估中心架构文档）；线上历史识别数据同步至 Doris 供跨任务大规模聚合分析         |
| Redis   | 路由解析缓存（`mall_plan` / `plan_routing`，§18）、限流令牌桶（`rate_limit`，§12）、幂等键（`orderNo`，§14.2）                          |

### 22.4 模块依赖

service / mp / task 三模块均依赖 `mc-model-engine-pojo`（实体）和 `mc-model-engine-common`（枚举/工具/常量）。`mc-model-engine-service` 依赖 `spring-ai-openai`（识别调用）与 Redisson（限流）；`mc-model-engine-task` 计划依赖 Doris JDBC（评估聚合，待实现）。`mc-model-engine-mp` 通过 Feign client 调用 service 模块识别接口。
