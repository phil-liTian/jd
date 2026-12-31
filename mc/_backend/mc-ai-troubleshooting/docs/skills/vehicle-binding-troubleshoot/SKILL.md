---
name: vehicle-binding-troubleshoot
description: 查询用户绑车信息并分析绑车现状；当用户需要查看车辆绑定状态、排查绑车失败问题或处理重复绑定等绑车相关问题时使用
dependency:
  python:
    - requests>=2.28.0
---

# 车辆绑定问题排查

## 任务目标
- 本 Skill 用于：查询用户绑车信息，分析绑车现状，识别绑车问题
- 能力包含：绑车信息查询、状态分析、问题识别、解决方案建议
- 触发条件：用户需要查询绑车状态、排查绑车失败、处理重复绑定或查看车辆绑定信息时

## 前置准备
- 依赖说明：
  ```
  requests>=2.28.0
  ```
- 准备查询信息：
  - **必需参数**：MallID（项目ID）、UID（用户ID）或 Mobile（用户手机号，二选一）、mp_session（会话标识，从系统提示词中获取）
  - **API 配置**：绑车信息查询 API 端点地址（默认已配置）

## 操作步骤

### 标准流程

#### 步骤 1：获取绑车信息
- 收集��要参数：
  - MallID：项目 ID（必需）
  - UID 或 Mobile：用户 ID 或手机号（二选一）
  - mp_session：会话标识（通过 cookie 传递）
- 调用 `scripts/get_vehicle_binding.py` 获取绑车信息
  ```bash
  python /workspace/projects/vehicle-binding-troubleshoot/scripts/get_vehicle_binding.py \
    --mall_id 10008 \
    --uid 1777569
  ```
- 智能体解析绑车信息，提取关键数据

#### 步骤 2：分析绑车现状
- 统计绑车信息：
  - 已绑定车辆数量（BindCarCount）
  - 绑定数量限制（NumberLimited）
  - 剩余可绑定次数（SurplusTimesOfMonth）
  - 支持的认证渠道（AuthChannels）
- 识别绑车状态：
  - 遍历 BindCarInfo 列表，提取每个车辆信息
  - 检查车牌号、授权渠道等信息
  - 识别异常状态（如有）

#### 步骤 3：识别绑车问题
- 检查常见问题：
  - 绑定失败：检查错误信息和失败原因
  - 重复绑定：同一车牌绑定到多个账号
  - 信息不一致：车牌号、����型等信息异常
  - 超时未处理：长时间未完成的绑车请求
- 生成问题清单

#### 步骤 4：生成绑车报告
- 输出绑车现状报告：
  - 用户基本信息
  - 绑车统计信息
  - 车辆列表及状态
  - 发现的问题
  - 建议的解决方案

### 可选分支
- **当绑车信息为空**：检查 UID/Mobile 是否正确，确认用户是否已绑车
- **当发现绑定失败**：查看错误代码和描述，参考常见问题文档
- **当存在重复绑定**：分析绑定历史，识别需要解绑的记录
- **当 API 调用失败**：检查网络连接、API 地址和凭证配置
- **当需要联动查询链路日志**：参考"联动链路日志查询"章节

## 资源索引
- 必要脚本：
  - [scripts/get_vehicle_binding.py](scripts/get_vehicle_binding.py) - 获取绑车信息（用途：调用绑车信息 API，返回用户绑车记录）
  - [scripts/query_link_log.py](scripts/query_link_log.py) - 查询链路日志（用途：追踪绑车操作的���用链路）
- 领域参考：
  - [references/binding-status.md](references/binding-status.md) - 绑车状态说明（何时读取：识别到异常绑车状态时需要了解状态含义和解决方案）
  - [references/search-req-config.md](references/search-req-config.md) - SearchReq 拼接配置（何时读取：需要联动查询链路日志时参考）
- 输出资产：
  - [assets/search-req-config.json](assets/search-req-config.json) - SearchReq 拼接配置模板（用途：定义链路日志查询的动态拼接规则）

## 注意事项
- **参数规则**：
  - MallID 为必需参数
  - UID 和 Mobile 必须提供其中之一
- **API 配置**：API 地址已内置默认值（https://m.mallcoo.cn/api/park/UserQuery/GetUserBindCarInfo）
- **鉴权方式**：当提供 mp_session参数时，会在 request header 中添加 Cookie
- **绑车限制**：API 返回 BindCarSetting 信息，包含绑定数量限制和剩余次数
- **隐私保护**：绑车信息包含用户敏感数据，注意保��用���������

## 使用示例

### 示例 1：查询用户绑车信息
- 功能说明：查看用户当前绑定的所有车辆
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mall_id=10008
  uid=1777569
  ```
- 预期输出：
  ```
  ✓ 查询成功
  用户已绑定车辆数：3
  绑定数量限制：7
  剩余可绑定次数：7
  
  车辆列表：
  1. 苏B28835 - 授权渠道：0
  2. 苏A28835 - 授权渠道：0
  3. 晋A55TD9 - 授权渠道：0
  ```

### 示例 2：使用手机号查询
- 功能说明：通过手机号查询绑车信息
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mall_id=10008
  mobile="13800138000"
  ```
- 处理流程：脚本调用 API → 智能体分析绑车信息 → 生成绑车现状报告

### 示例 3：带会话标识查询
- 功能说明：使用 mp_session进行鉴权查询
- 执行方式：脚本调用
- 关键参数：
  ```bash
  mall_id=10008
  uid=1777569
  mp_session="your_mpsession_value"
  ```

## API 文档��考

### 绑车信息查询 API（UserQuery/GetUserBindCarInfo）
- **端点**：`https://m.mallcoo.cn/api/park/UserQuery/GetUserBindCarInfo`
- **方法**：POST
- **必需参数**：
  - `MallID`（int）：项目 ID
  - `UID` 或 `Mobile`（string）：用户 ID 或手机号（二选一）
  - `mp_session`（string）：会话标识，通过 header 的 cookie 传递
- **鉴权方式**：
  - 当提供 `mp_session` 参数时，会在 request header 中添加 `Cookie: mp_session={value}`
- **响应格式**：
  ```json
  {
    "m": 1,
    "d": {
      "BindCarInfo": [
        {
          "PlateNo": "苏B28835",
          "AuthChannel": 0,
          "AuthChannelList": null,
          "CarInputType": 0,
          "Mobile": null,
          "Tel": null,
          "LimitType": 0,
          "DayCountLimited": 0,
          "SurplusTimesOfMonth": 0
        }
      ],
      "BindCarNumber": 5,
      "BindCarSetting": {
        "BindCarNumber": 5,
        "NumberLimited": 7,
        "BindCarCount": 3,
        "LimitType": 0,
        "DayCountLimited": 30,
        "CountLimited": 0,
        "SurplusTimesOfMonth": 7
      },
      "IsSupportNoPwdPay": true,
      "IsSupportRightsPay": true,
      "AuthChannels": [1, 2, 7],
      "UID": 1777569
    },
    "e": null
  }
  ```
- **关键字段说明**：
  - `m`：状态码（1=成功，其他=失败）
  - `d.BindCarInfo`：绑车信息列表
    - `PlateNo`：车牌号
    - `AuthChannel`：授权渠道
  - `d.BindCarSetting`：绑车设置
    - `BindCarCount`：已绑定车辆数
    - `NumberLimited`：绑定数量限制
    - `SurplusTimesOfMonth`：本月剩余可绑定次数
  - `d.AuthChannels`：支持的认证渠道
  - `d.IsSupportNoPwdPay`：是否支持无密码支付
  - `d.IsSupportRightsPay`：是否支持权益支付

## 绑车状态说明

常见绑车状态：
- **active**：正常绑定
- **pending**：待审核
- **failed**：绑定失败
- **inactive**：已解绑
- **expired**：绑定过期

详细说明请参考 [references/binding-status.md](references/binding-status.md)

## 联动链路日志查询

### 功能说明
本 Skill 支持联动查询链路日志功能，在查询绑车信息的同时，可以调用链路日志查询脚本，追踪绑车操作的调用链路。

### 使用场景
- 排查绑车失败时，需要查看调用链路定位问题
- 分析绑车操作的性能，识别慢查询
- 追踪绑车操作的完整调用过程

### 操作流程

#### 步骤 1：查询绑车信息
调用 `get_vehicle_binding.py` 获取绑车信息：
```bash
python scripts/get_vehicle_binding.py --mall_id 10008 --uid 1777569
```

#### 步骤 2：提取绑车信息
从返回结果中提取关键字段：
- PlateNo：车牌号
- UID：用户 ID
- Mobile：用户手机号

#### 步骤 3：生成 SearchReq
根据 `assets/search-req-config.json` 配置文件，动态拼接 SearchReq：
- 读取配置文件的 `search_req_template` 模板
- 使用绑车信息中的车牌号替换模板中的占位符
- 生成最终的 SearchReq 字符串��车牌号本身）

示例：
```python
# 配置模板
search_req_template = "{PlateNo}"

# 绑车信息中的车牌号
plate_no = "京A12345"

# 拼接结果
search_req = "京A12345"  # 直接使用车牌号
```

#### 步骤 4：查询链路日志
使用生成的 SearchReq 调用 Skill 内的链路日志查询脚本：
```bash
python scripts/query_link_log.py \
  --mall_id 10008 \
  --search_req "京A12345" \
  --url "/BindCar/BindCar" \
  --system_id "m.mallcoo.cn/api/park" \
  --search_req "京A12345" \
  --api_url "https://m.mallcoo.cn/api/park/UserQuery/GetTraceLogs"
```

**参数说明：**
- `--mall_id`: 项目 ID（必需）
- `--uid`: 用户 ID（与 plate_no 至少提供一个）
- `--plate_no`: 车牌号（与 uid 至少提供一个）
- `--search_req`: 搜索请求内容（基于配置文件生成，通常包含车牌号）
- `--start_time`: 查询开始时间（可选）
- `--end_time`: 查询结束时间（可选）
- `--api_url`: 链路日志查询 API 地址（可选，默认https://m.mallcoo.cn/api/park/UserQuery/GetTraceLogs）
- `--url`: 可选，筛选特定接口（如绑车接口）
- `--system_id`: 可选，筛选特定系统
- `--mp_session`: 会话标识（必需）

### 配置文件说明

配置文件 `assets/search-req-config.json` 定义了：
- `url`：链路日志查询的接口 URL 筛��（默认：`/BindCar/BindCar`）
- `system_id`：系统 ID 筛选（默认：`park.api.mallcoo.cn`）
- `search_req_template`：SearchReq 拼接模板（默认：`{PlateNo}`，直接使用车牌号）
- `field_mappings`：字段映射定义（车牌号 → SearchReq）

详细说明请参考 [references/search-req-config.md](references/search-req-config.md)

### 完整示例

#### 示例：排查绑车失败时的调用链路

```bash
# 步骤 1：查询绑车信息
python scripts/get_vehicle_binding.py --mall_id 10008 --uid 1777569

# 返回结果（假设）
# {
#   "bind_car_list": [
#     {"PlateNo": "京A12345", "AuthChannel": 0}
#   ]
# }

# 步骤 2：生成 SearchReq（���能体根据配置文件自动生成）
# 模板："{PlateNo}"
# 输入：{"PlateNo": "京A12345"}
# 输出：SearchReq = "京A12345"

# 步骤 3：查询链路日志
python scripts/query_link_log.py \
  --mall_id 10008 \
  --url "/BindCar/BindCar" \
  --system_id "park.api.mallcoo.cn" \
  --search_req "京A12345" \
  --api_url "https://m.mallcoo.cn/api/park/UserQuery/GetTraceLogs"

# 步骤 4：分析调用链路
# 智能体分析链路日志，识别绑车操作的调用链路、异常调用和性能问题
```

### 注意事项
- SearchReq 的拼接规则可以通过修改 `assets/search-req-config.json` 自定义
- 查询链路日志时需要提供链路日志 API 的端点地址
- 建议先查询绑车信息，再根据绑车信息生成 SearchReq 进行链路日志查询
- 查询链路日志时注意时间范围，建议查询时间不超过 24 小时
