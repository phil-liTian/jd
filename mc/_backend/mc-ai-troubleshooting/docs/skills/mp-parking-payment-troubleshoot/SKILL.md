---
name: mp-parking-payment-troubleshoot
description: 通过 API 获取车场业务日志和 tracing 日志，自动识别缴费失败原因并定位问题；当用户需要排查车场缴费失败、分析错误原因或追踪交易链路时使用
dependency:
  python:
    - requests>=2.28.0
---

# 车场缴费问题排查

## 任务目标
- 本 Skill 用于：排查车场缴费系统故障，定位交易失败原因
- 能力包含：业务日志获取、失败识别、tracing 日志分析、错误 code 定位、问题报告生成
- 触发条件：用户需要排查缴费失败、分析错误原因、追踪交易链路或诊断支付问题时

## 前置准备
- 依赖说明：
  ```
  requests>=2.28.0
  ```
- 准备查询信息：
  - **必需参数**：MallID（项目 ID）、PlateNo（车牌号）、mp_session（会话标识，从系统提示词中获取 mp_session）;
  - **二选一参数**：UID（用户 ID）或 Mobile（用户手机号）
  - **����选参数**：StartTime、EndTime（查询时间范围）、SystemId（系统 ID）、Url（回调地址）

## 操作步骤

### 标准流程

#### 步骤 0：参数收集与时间处理
- 收集必要参数：
  - MallID：项目 ID（必需）
  - PlateNo：车牌号（必需）
  - UID 或 Mobile：用户 ID 或手机号（二选一）
  - mp_session：会话标识（必需，通过 cookie 传递，用于身份验证）
  
- **时间参数处理规则**：
  - **用户未提供时间**：
    - 调用脚本时**不传入** `--start_time` 和 `--end_time` 参数
    - 让接口查询全部历史记录
  
  - **用户提供时间**：
    - 智能体需要解析时间并转换为标准格式：`YYYY-MM-DD HH:MM:SS`
    - 格式示例：`2026-04-22 10:54:56`
    - **必须同时赋值** start_time 和 end_time 两个参数
    - 常见时间解析规则：
      | 用户输入 | start_time | end_time |
      |---------|------------|----------|
      | "今天" | 2026-04-22 00:00:00 | 2026-04-22 23:59:59 |
      | "昨天" | 2026-04-21 00:00:00 | 2026-04-21 23:59:59 |
      | "10 分钟前" | 2026-04-22 10:44:56 | 2026-04-22 10:54:56 |
      | "下午 1 点" | 2026-04-22 13:00:00 | 2026-04-22 13:59:59 |
      | "1 点左右" | 2026-04-22 12:30:00 | 2026-04-22 13:30:00 |
      | "2024-01-15" | 2024-01-15 00:00:00 | 2024-01-15 23:59:59 |
      | "1 月 15 日" | 2026-01-15 00:00:00 | 2026-01-15 23:59:59 |
      | "10:00 到 11:00" | 2026-04-22 10:00:00 | 2026-04-22 11:00:00 |

#### 步骤 1：获取业务日志（用户订单记录）
- 调用 `scripts/get_business_log.py` 获取业务日志
  
  **用户未提供时间**（不传时间参数）：
  ```bash
  python /workspace/projects/parking-payment-troubleshoot/scripts/get_business_log.py \
    --mall_id 10008 \
    --plate_no "京222222" \
    --uid 1777569
  ```
  
  **用户提供时间**（传入时间参数，格式：YYYY-MM-DD HH:MM:SS）：
  ```bash
  python /workspace/projects/parking-payment-troubleshoot/scripts/get_business_log.py \
    --mall_id 10008 \
    --plate_no "京222222" \
    --uid 1777569 \
    --start_time "2026-04-22 00:00:00" \
    --end_time "2026-04-22 23:59:59"
  ```
  
- 智能体分析业务日志内容，识别关键词：失败、error、异常、支付失败等

#### 步骤 2：判断业务状态
- 如果业务日志中**有缴费记录且未发现失败关键词**：
  - 输出："✓ 缴费流程正常，未发现失败记录"
  - 展示业务日志摘要
  - 结束排查流程
  
- 如果业务日志中**发现失败关键词**：
  - 记录失败的业务日志内容
  - 进入步骤 3 深度排查
  
- 如果业务日志**返回为空/无记录**：
  - 说明：查不到订单记录本身也可能是问题（如数据同步延迟、特殊订单类型、查询条件不匹配等）
  - 进入步骤 3 深度排查，通过 tracing 日志确认系统调用是否正常

#### 步骤 3：获取 tracing 日志（分步查询���

##### 步骤 3.1.1：基础 tracing 日志查询（默认条件）
- 根据业务日志的�����（失败记录或无记录情况），提取关键�����识�������如 transaction_id、order_id、record_id）
- 调用 `scripts/get_tracing_log.py`，**不传 SystemId 和 Url**，先拉取全量 tracing 日志
  
  **用户未提供时间**（不传时间参数）：
  ```bash
  python /workspace/projects/parking-payment-troubleshoot/scripts/get_tracing_log.py \
    --mall_id 10008 \
    --plate_no "京222222" \
    --uid 1777569
  ```
  
  **用户提供时间**（传入时间参数，格式：YYYY-MM-DD HH:MM:SS）：
  ```bash
  python /workspace/projects/parking-payment-troubleshoot/scripts/get_tracing_log.py \
    --mall_id 10008 \
    --plate_no "京222222" \
    --uid 1777569 \
    --start_time "2026-04-22 00:00:00" \
    --end_time "2026-04-22 23:59:59"
  ```
  
- 智能体初步解析 tracing 日志，提取 TraceId、Code、SystemName 等信息
- **判断逻辑**：
  - 如果步��� 3.1.1 **查出了任务信息**（total_traces > 0），进入步骤 3.2
  - 如����骤 3.1.1 **未查出任何任务信息**（total_traces = 0 ���返回为空）���进���步��� 3.1.2 通过指定系统/接口再次查询

##### 步骤 3.1.2：指定系统/接口 tracing 日志查询（降级兜底）
- **触发条件**：仅在步骤 3.1.1 未查出任何任务信息时调用
- 使用固定的过滤参数 `--system_id "park.service.mallcoo.cn"` 和 `--url "/ParkOpen/PayOrder"` 再次查询
- 调用 `scripts/get_tracing_log.py`
- 这一步如果所有code都等于1，需要关注一下最终返回d中的IsFixed为0，才是真实成功。
  
  **用户未提供时间**（不传时间参数）：
  ```bash
  python /workspace/projects/parking-payment-troubleshoot/scripts/get_tracing_log.py \
    --mall_id 10008 \
    --plate_no "京222222" \
    --uid 1777569 \
    --system_id "park.service.mallcoo.cn" \
    --url "/ParkOpen/PayOrder"
  ```
  
  **用户提供时间**（传入时间参数，格式：YYYY-MM-DD HH:MM:SS）：
  ```bash
  python /workspace/projects/parking-payment-troubleshoot/scripts/get_tracing_log.py \
    --mall_id 10008 \
    --plate_no "京222222" \
    --uid 1777569 \
    --system_id "park.service.mallcoo.cn" \
    --url "/ParkOpen/PayOrder" \
    --start_time "2026-04-22 10:00:00" \
    --end_time "2026-04-22 11:00:00"
  ```
  
- 智能体解析查询结果，提取 TraceId、Code、SystemName 等信息
- **判断逻辑**：
  - 如果步骤 3.1.2 **查出了任务信息**（total_traces > 0），进入步骤 3.2
  - 如果步骤 3.1.2 **未查出任何任务信息**（total_traces = 0 或返回为空），进入步骤 3.1.3 通过指定系统/接口再次查询

##### 步骤 3.1.3：指定系统/接口 tracing 日志查询（二次降级兜底）
- **触发条件**：仅在步骤 3.1.2 未查出任何任务信息时调用
- 使用固定的过滤参数 `--system_id "m.mallcoo.cn/api/park"` 和 `--url "/ParkFee/TDPayFeeEnV31En"` 再次查询
- 调用 `scripts/get_tracing_log.py`
  
  **用户未提供时间**（不传时间参数）��
  ```bash
  python /workspace/projects/parking-payment-troubleshoot/scripts/get_tracing_log.py \
    --mall_id 10008 \
    --plate_no "京222222" \
    --uid 1777569 \
    --system_id "m.mallcoo.cn/api/park" \
    --url "/ParkFee/TDPayFeeEnV31En"
  ```
  
  **用户提供时间**（传入时间参数，格式：YYYY-MM-DD HH:MM:SS）：
  ```bash
  python /workspace/projects/parking-payment-troubleshoot/scripts/get_tracing_log.py \
    --mall_id 10008 \
    --plate_no "京222222" \
    --uid 1777569 \
    --system_id "m.mallcoo.cn/api/park" \
    --url "/ParkFee/TDPayFeeEnV31En" \
    --start_time "2026-04-22 10:00:00" \
    --end_time "2026-04-22 11:00:00"
  ```
  
- 智能体解析查询结果，提取 TraceId、Code、SystemName 等信息
- **判断逻辑**：无论是否查出任务信息，均进入步骤 3.2

##### 步骤 3.2：指定 SystemId 和 Url 精确查询（独立步骤，每次必调）
- 本步骤与 3.1.1/3.1.2/3.1.3 ���依赖关系，每次排查均需独立调用
- 使用固定的���滤参��� `--system_id "m.mallcoo.cn/api/discount"` 和 `--url "/DiscountCore/Query"` 进行查询
- `SystemId`：目标系统 ID，用于过滤特定系统的调用链路
- `Url`：目标回调地址，用于过滤特定接口的调用记录
- 调用 `scripts/get_tracing_log.py`
  
  **用户未提供时间**（不传时间参数）：
  ```bash
  python /workspace/projects/parking-payment-troubleshoot/scripts/get_tracing_log.py \
    --mall_id 10008 \
    --plate_no "京222222" \
    --uid 1777569 \
    --system_id "m.mallcoo.cn/api/discount" \
    --url "/DiscountCore/Query"
  ```
  
  **用户提供时间**（传入时间参数，格式：YYYY-MM-DD HH:MM:SS）：
  ```bash
  python /workspace/projects/parking-payment-troubleshoot/scripts/get_tracing_log.py \
    --mall_id 10008 \
    --plate_no "京222222" \
    --uid 1777569 \
    --system_id "m.mallcoo.cn/api/discount" \
    --url "/DiscountCore/Query" \
    --start_time "2026-04-22 10:00:00" \
    --end_time "2026-04-22 11:00:00"
  ```
  
- ��能体解析��确��的 tracing 日志，获取更聚焦的调用链路

#### 步骤 4：定位失败原因
- 综合分析步骤 3.1.1、3.1.2（如有执行）、3.1.3（如有执行）和步骤 3.2 返回的所有 tracing ���志中的���息：
  - 提取 TraceId（追踪 ID）、Code（状态码）、Result（结果）等
  - 解析 TracingLogList 中的每个调用的详细信息
  - 识别失败节点：查找 Code 不等于 "1" 或 IsSuccess 为 false 的调用
  - 参考 `references/error-codes.md` 中的错误码定义
  - 识别失败的模块：支付网关、数据库、接口调用、业务逻辑等
- 生成详细的问题报告：
  - 失败时间
  - 失败 TraceId
  - 失败 Code 和错误信息
  - 失败模块和调用链路
  - 可能原因分析
  - 建议解决方案

### 可选分支
- **当日志为空**：检查 MallID、PlateNo、UID/Mobile 是否正确，并通过 tracing 日志确认系统调用情况
- **当����提供时间范围**：接口查询全部历���记录，如结���过多���议用户提供时间范围以提高查��效率
- **�� API 调用失败**：检查网络连接、API 地址配置
- **当无法识别 code**：展示原始 tracing 日志，建议人工介入分析

## 资源索引
- 必要脚本：
  - [scripts/get_business_log.py](scripts/get_business_log.py) - 获取业务日志（用途：调用业务日志 API，返回用户订单记录）
  - [scripts/get_tracing_log.py](scripts/get_tracing_log.py) - 获取 tracing 日志（用途：调用 tracing 日志 API，返回包含 code 的详细日志，支持 SystemId 和 Url 精确过滤）
- 领域参考：
  - [references/error-codes.md](references/error-codes.md) - 错误代码参考表（何时读取：识别到失败 code 后需要解释其含义时）
- 输出资产：无（问题报告通过对话直接输出）

## 注意事项
- **参数规则**：
  - MallID 和 PlateNo 为必需参数
  - UID 和 Mobile 必须提供其中之一
  - StartTime 和 EndTime 要么都不���（查全部），要���都传（指���范围）
  - SystemId 和 Url 为可选参数���有实���值才传，默认空串
- **时间参数处理**：
  - 用户未提供时间时，调用脚本时**不传入** `--start_time` 和 `--end_time` 参数
  - 用户提��时间时，必��**同时赋值** start_time 和 end_time 两个参数
  - **时间格式**：统一使用 `YYYY-MM-DD HH:MM:SS` 格式
  - **格式示例**：`2026-04-22 10:54:56`
  - 智能体需要解析用户的时间描述（如"今天"、"10 分钟前"等）并转换为标准格式
- **API 配置**：业务日志 API 和 tracing 日志 API 的基础地址已内置到脚本中（BASE_URL = https://park.mp.mallcoo.cn/），如需更换环境只改脚本顶部即可
- **日志分析**：智能体主要关注"失败"、"error"、"异常"、"支付失败"等关键词
- **tracing 信息**：如果 tracing 日志包含多个 code，优先分析最内层（底层）的失败 code
- **空记���处理**：业务日志返回为空时，不要���接下结论，需���过 tracing 日志进一步确认系统调用是否正常
- **分步查询����略**：
  1. 先执行步骤 3.1.1 基础查询了解全貌
  2. 如果 3.1.1 未查出任务信息，执行步骤 3.1.2 降级兜底查询（指定 park.service.mallcoo.cn /ParkOpen/PayOrder）
  3. 如果 3.1.2 未查出任务信息，执行步骤 3.1.3 二次降级兜底查询（指定 m.mallcoo.cn/api/park /ParkFee/TDPayFeeEnV31En）
  4. 步骤 3.2 为独立步骤，每次必调（固定参数 m.mallcoo.cn/api/discount /DiscountCore/Query）
  5. 综合所有 tracing 日志进入步骤 4 定位失败原因

## 使用示例

### 示例 1：使用 UID 查询正常缴费（指定时间）
- 功能说明：验证某用户的缴费流程无异常
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mall_id=10008
  plate_no="京222222"
  uid=1777569
  start_time="2026-04-22 00:00:00"
  end_time="2026-04-22 23:59:59"
  ```
- 预期输�����
  ```
  ✓ 缴费流程正常��未发现失败记录
  ��务日志摘要：查询到 3 笔订单，全部成功
  ```

### 示例 2：使用手机���查询缴���失败（指定时间）
- 功能说明：定位支付失败原因
- 执行方式：脚本 + 智能体深度分析
- 关键参数：
  ```bash
  mall_id=10008
  plate_no="京333333"
  mobile="13800138000"
  start_time="2026-04-22 10:00:00"
  end_time="2026-04-22 11:00:00"
  ```
- 预期输出：
  ```
  ⚠ 检测到缴费失败
  失败时间：2026-04-22 10:30:45
  失败 Code：PAYMENT_TIMEOUT
  失败模块：支付网关
  可能原因：第三方支付接口响应超时
  建议方案：
  1. 检查支付网关配置
  2. 增加超时时间设置
  3. 联系支付服务商确认服务状态
  ```

### 示例 3：不指定时间范围查询（查全部）
- 功能说明：查询用户所有历史订单
- 执行方式：智能体遍历分析 + 脚本按需调用
- 关键参数：
  ```bash
  mall_id=10008
  plate_no="京444444"
  uid=1777570
  # 不传 start_time 和 end_time，接口查询全部历史记录
  ```
- 处理流程：智能体识别到多笔失败 → 逐笔获��� tracing 日志 → 生���汇总报告

### 示例 4：业务日志为空的情况
- 功能说明：查不到订单记录时，通过 tracing 日志确认系统调用情况
- 执行��式：脚本 + 智能体���度分析
- 关键参数：
  ```bash
  mall_id=11944
  plate_no="京ACR0631"
  uid=127282498
  # 不传时间参数
  ```
- 处理流程：业务日志返回空 → 继续查询 tracing 日志 → 分析系统调用链路
- 预期输出：
  ```
  ⚠ 业务日志未查询到记录，通过 tracing 日志进一步分析
  发现缴费记录：TraceId: xxxxx
  缴费状态：成功（全额抵扣）
  说明：该订单通过会员权益全额抵扣，可能未生成传统缴费记录
  ```

### 示例 5：时间参数解析示例（格式：YYYY-MM-DD HH:MM:SS）
- 功能说明：用户提供时间描述，智能体解析并赋��为标准格式
- 场景 A - "���天"：
  ```
  用户：京 A12345 今天缴费失败了
  智能体解析（假设今天 2026-04-22）：
    start_time = "2026-04-22 00:00:00"
    end_time = "2026-04-22 23:59:59"
  ```
- 场景 B - "10 分钟前"：
  ```
  用户：京 A12345 10 分钟前缴费失败了
  智能体解析（假设当前 2026-04-22 10:54:56）：
    start_time = "2026-04-22 10:44:56"
    end_time = "2026-04-22 10:54:56"
  ```
- 场景 C - "下午 1 点"：
  ```
  用户：京 A12345 下午 1 点缴费失败了
  智能体解析（假设今天 2026-04-22）：
    start_time = "2026-04-22 13:00:00"
    end_time = "2026-04-22 13:59:59"
  ```
- 场景 D - 具体时间范围：
  ```
  用户：京 A12345 10:00 到 11:00 缴费失败了
  智能体解析（假设今天 2026-04-22）：
    start_time = "2026-04-22 10:00:00"
    end_time = "2026-04-22 11:00:00"
  ```

### 示例 6：指定 SystemId 和 Url 精确查询 tracing 日志
- 功能说明：通过固定 SystemId 和 Url 查询 tracing 日志
- 执行方式：智���体执��步骤 3.2，使用固定参数查询
- 关键参数（步骤 3.2）：
  ```bash
  mall_id=10008
  plate_no="��555555"
  uid=1777571
  system_id="m.mallcoo.cn/api/discount"
  url="/DiscountCore/Query"
  start_time="2026-04-22 10:00:00"
  end_time="2026-04-22 11:00:00"
  ```
- 处理流程：
  1. 执行���骤 3.2 独立查询
  2. 获���聚焦后的调用链路，定位到失败节点

## API 文档参考

### 业务日志 API（UserQuery/GetUserParkingRecord）
- **端点**：`https://park.mp.mallcoo.cn/UserQuery/GetUserParkingRecord`
- **方法**：POST
- **必需参数**：
  - `MallID`（int）：项目 ID
  - `PlateNo`（string）：车牌号
  - `UID` 或 `Mobile`（string）：用户 ID 或手机号（二选一）
  - `mp_session`（string）：会话标识，通过 header 的 cookie 传递
- **可选参数**：
  - `StartTime`（string）：查询开始时间，格式：YYYY-MM-DD HH:MM:SS
  - `EndTime`（string）：查��结束时间��格式：YYYY-MM-DD HH:MM:SS
- **鉴权方式**：
  - 通过 Cookie 传递 `mp_session` 进行身份验证
- **请求示例**：
  ```json
  {
    "MallID": 10008,
    "UID": 1777569,
    "Mobile": "",
    "PlateNo": "京222222",
    "StartTime": "2026-04-22 00:00:00",
    "EndTime": "2026-04-22 23:59:59"
  }
  ```

### Tracing 日志 API（UserQuery/GetTraceLogs）
- **端点**：`https://park.mp.mallcoo.cn/UserQuery/GetTraceLogs`
- **方法**：POST
- **必需参数**：
  - `MallID`（int）：项目 ID
  - `PlateNo`（string）：车牌号
  - `UID` 或 `Mobile`（string）：用户 ID 或手机号（二选一）
  - `mp_session`（string）：会话标识，通过 header 的 cookie 传递
- **可选参数**：
  - `StartTime`（string）：查询开始时间，格式：YYYY-MM-DD HH:MM:SS
  - `EndTime`（string）：查询结束时间，格式：YYYY-MM-DD HH:MM:SS
  - `SystemId`（string）：系统 ID，用于过滤特定系统的调用链路（默认空串）
  - `Url`（string）���回调地址��用于过滤特定接口���调用记录（默认空串���
- **鉴权方式**：
  - 通过 Cookie 传递 `mp_session` 进行身份验证`
- **响应格式**：
  ```json
  {
    "result": "{\"TracingLogBoxList\":[{\"TraceId\":\"...\",\"TotalTimeLength\":510.221,\"IsException\":false,\"TracingLogList\":[...]}]}"
  }
  ```
- **关键字段说明**：
  - `TraceId`：追踪 ID，用于标识完整的调用��路
  - `Code`：调用状态码（"1" 表示成功，"0" 或 "2" 表示失败）
  - `IsSuccess`：是否成功（true/false）
  - `IsException`：是否异常（true/false）
  - `InvokeID`：调用的接口 ID
  - `SystemName`：调用的系统名称
  - `Extensions.Params`：请求参数
  - `Extensions.Result`：响应结果
- **请求示例（基础查询）**：
  ```json
  {
    "MallID": 10008,
    "UID": 1777569,
    "Mobile": "",
    "PlateNo": "京222222",
    "StartTime": "2026-04-22 00:00:00",
    "EndTime": "2026-04-22 23:59:59",
    "SystemId": "",
    "Url": ""
  }
  ```
- **请求示��（指定 SystemId 和 Url 精确查询）**：
  ```json
  {
    "MallID": 10008,
    "UID": 1777569,
    "Mobile": "",
    "PlateNo": "京222222",
    "StartTime": "2026-04-22 10:00:00",
    "EndTime": "2026-04-22 11:00:00",
    "SystemId": "m.mallcoo.cn/api/discount",
    "Url": "/DiscountCore/Query"
  }
  ```
