# inference-api Specification

## Purpose
提供 6 个识别 HTTP 接口，每接口对应一个能力域，宿主传图片+商场ID，引擎返回识别结果+路由信息，是识别网关对外的统一入口。
## Requirements
### Requirement: 6 个识别接口
系统 SHALL 提供 6 个识别接口，每接口对应一个预置能力域：POST `/api/v1/inference/receipt`（票据识别，字段 101-104/201-207）、`/category`（分类识别，301）、`/check`（核查识别，401-406）、`/scanner`（扫描仪识别，501）、`/similarity`（相似度识别，601）、`/embedding`（embedding 识别，701）。

#### Scenario: 票据识别接口
- **WHEN** POST /api/v1/inference/receipt，传入 mallId + 图片 + orderNo
- **THEN** 按能力域 code（receipt_recognition）查 model_engine_capability 取 capability_id，路由解析票据能力域，调用模型，返回 101-104/201-207 字段的识别结果+路由信息

#### Scenario: 核查识别接口
- **WHEN** POST /api/v1/inference/check
- **THEN** 按能力域 code（check_recognition）查 model_engine_capability 取 capability_id，返回 401-406 原始篡改分数

### Requirement: 统一请求响应结构
所有识别接口 SHALL 接受 InferenceRequest（mallId/imageByteData/imageUrl/compareImageByteData/compareImageUrl/orderNo），返回 InferenceResponse（fields: Map<out_field, {value, planVersion, routeVersion, modelVersion}>）。

#### Scenario: 请求结构
- **WHEN** 调用任一识别接口
- **THEN** 请求体含 mallId（Long）、imageByteData 或 imageUrl（二选一）、可选 compareImageByteData/compareImageUrl、orderNo

#### Scenario: 响应结构
- **WHEN** 识别成功
- **THEN** 响应 fields 以 out_field 为 key，每字段含 value/planVersion/routeVersion/modelVersion

### Requirement: 图片二选一
imageByteData 与 imageUrl SHALL 二选一传入，都不传返回 400。

#### Scenario: 主图二选一
- **WHEN** 请求同时缺 imageByteData 和 imageUrl
- **THEN** 返回 400 参数错误

### Requirement: 路由信息随响应返回
响应每个字段 SHALL 携带该字段的路由信息（planVersion/routeVersion/modelVersion），便于宿主感知路由落点。

#### Scenario: 字段级路由信息
- **WHEN** 响应含 shop 与 orderNbr 两个字段，分别走不同模型版本
- **THEN** fields.shop.modelVersion 与 fields.orderNbr.modelVersion 可不同，各自反映字段级路由落点

