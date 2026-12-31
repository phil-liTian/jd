# idempotent-deduplication Specification

## Purpose
提供按 orderNo 的幂等去重能力，防宿主消息队列重试、网络超时重发、手动重试导致重复识别，重复请求返回已有识别结果。
## Requirements
### Requirement: 幂等键 SETNX 判重
系统 SHALL 按 orderNo 用 Redis SETNX `model:idempotent:{orderNo}` 判重，TTL 60s；首次请求 SETNX 成功置占位标记 `PENDING:{orderNo}`，识别完成后将**完整 InferenceResponse JSON** 序列化用 SET 覆盖（重设 60s TTL）；重复请求 SETNX 失败则 GET 读值返回。

#### Scenario: 首次请求正常执行
- **WHEN** 首次识别请求进入，SETNX 成功
- **THEN** 置占位标记 `PENDING:{orderNo}`，正常执行识别流程，识别完成后将完整 InferenceResponse JSON 序列化覆盖写入幂等键

#### Scenario: 重复请求返回缓存结果
- **WHEN** 重复识别请求进入，SETNX 失败（键已存在），GET 读值为已完成结果 JSON
- **THEN** 反序列化 InferenceResponse JSON 直接返回，不查 DB、不重复调用模型

### Requirement: 幂等键 TTL 60s
幂等键 SHALL 设置 60s TTL，过期自动删除。

#### Scenario: 键过期自动删除
- **WHEN** 幂等键超过 60s 未访问
- **THEN** 键自动过期删除，后续同 orderNo 请求视为首次

### Requirement: 适用重试场景
幂等去重 SHALL 覆盖宿主消息队列重试、网络超时重发、手动重试场景。

#### Scenario: MQ 重试幂等
- **WHEN** 宿主消息队列重试同一 orderNo 的识别请求（60s 内）
- **THEN** 引擎返回已有结果，不重复识别

### Requirement: 占位期重复请求返回 429
识别进行中（SETNX 成功但未回填结果 JSON）重复请求到达时，GET 读到占位标记 SHALL 返回 BizResult code 429 + Retry-After=3s，不阻塞轮询、不占用请求线程。

#### Scenario: 占位期重复请求
- **WHEN** 识别正在进行（幂等键值为 `PENDING:{orderNo}`），重复请求到达
- **THEN** 返回 BizResult code 429 + Retry-After=3s（"处理中，请稍后重试"），宿主 MQ 重试（通常 >3s）时结果已就绪返回缓存 JSON

### Requirement: 幂等检查在识别流程前置
幂等检查 SHALL 在路由解析与模型调用前执行，重复请求不消耗路由缓存查询与模型调用资源。

#### Scenario: 重复请求不走模型调用
- **WHEN** 重复请求命中幂等
- **THEN** 直接返回已有结果，不发起模型 HTTP 调用

