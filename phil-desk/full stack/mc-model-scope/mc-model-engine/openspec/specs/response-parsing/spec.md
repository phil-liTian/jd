# response-parsing Specification

## Purpose
提供按 out_field 从模型 chat response content 提取字段值的能力，含响应校验与 null 字段容错，是识别网关从模型响应到结构化结果的转换核心。
## Requirements
### Requirement: 按 out_field 提取字段值
系统 SHALL 按 model_engine_field.out_field 从 chat response content（JSON）提取各字段值，以 out_field 为 key 组织接口输出。model_engine_version 对接的模型接口为标准 OpenAI 兼容 chat completions，content 为标准 JSON，out_field 为 content JSON 的**顶层 key**，直接取值，不做嵌套路径提取。

#### Scenario: 提取文本字段
- **WHEN** 模型响应 content 含 {"shop":"泡泡玛特","orderNbr":"PM001"}
- **THEN** 按 out_field shop/orderNbr 提取值，组装为 fields.shop.value="泡泡玛特"、fields.orderNbr.value="PM001"

#### Scenario: 提取分数字段
- **WHEN** 模型响应含 {"tamperTp":0.12}
- **THEN** 按 out_field tamperTp 提取，fields.tamperTp.value=0.12（SCORE 类型存原始分数）

#### Scenario: 提取数组字段
- **WHEN** 模型响应含 {"embedding":[0.1,0.2,...]}
- **THEN** 按 out_field embedding 提取数组值

### Requirement: null 字段不阻断
某字段 out_field 提取为 null 时 SHALL 不阻断其他字段提取，该字段 value 置 null。

#### Scenario: 模型未返回某字段
- **WHEN** 模型响应未含某 out_field（如未返回 payment）
- **THEN** 该字段 value=null，其他字段（shop/orderNbr 等）正常返回

### Requirement: 模型响应校验
HTTP 调用返回后 SHALL 校验响应质量：HTTP 状态码非 200 返回 MODEL_RESPONSE_ERROR；响应体非合法 JSON 返回 MODEL_RESPONSE_PARSE_ERROR。

#### Scenario: HTTP 非 200
- **WHEN** 模型 HTTP 响应状态码非 200
- **THEN** 记为失败，返回错误码 MODEL_RESPONSE_ERROR

#### Scenario: 响应非 JSON
- **WHEN** 模型响应体非合法 JSON
- **THEN** 记为失败，返回错误码 MODEL_RESPONSE_PARSE_ERROR

#### Scenario: 响应 JSON 缺字段不阻断
- **WHEN** 响应 JSON 合法但缺某 out_field
- **THEN** 不判定整体失败，该字段 value=null，其他字段正常提取（见 null 字段不阻断）

