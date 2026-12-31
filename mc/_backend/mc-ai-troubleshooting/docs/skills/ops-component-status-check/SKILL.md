---
name: ops-component-status-check
description: 查询运维组件状态；当用户需要查看服务器状态、检查组件运行状态或排查机器异常时使用
dependency:
  python:
    - requests>=2.28.0
---

# 运维组件状态查询

## 任务目标
- 本 Skill 用于：查询运维组件的运行状态，检查服务器和组件是否正常
- 能力包含：组件状态查询、异常检测、状态报告生成
- 触发条件：用户需要查看服务器状态、组件状态、机器是否有异常等运维相关信息时

## 前置准备
- 依赖说明：
  ```
  requests>=2.28.0
  ```
- 准备查询信息：
  - **必需参数**：mpsession（会话标识，通过 header 的 Cookie 传递）
  - **环境选择**：env（prod/test，默认 prod）

## 操作步骤

### 标准流程

#### 步骤 1：准备查询参数
- 收集必要参数：
  - mpsession：会话标识（必需，用于鉴权）
  - env：环境选择（可选，默认 prod，可指定 test）

#### 步骤 2：调用组件��态查询 API
- 调用 `scripts/check_component_status.py` 获取组件状态
  ```bash
  python scripts/check_component_status.py \
    --mpsession "your_mpsession" \
    --env prod
  ```
- 智能体解析返回结果，提取状态信息

#### 步骤 3：分析状态信息
- 提取关键字段：
  - msg：状态描述信息
  - 组件列表及其状态
  - 异常组件（如有）

#### 步骤 4：生成状态报告
- 输出运维状态报告：
  - 整体状态概览
  - 组件状态详情
  - 异常组件列表
  - 建议的处理措施

### 可选分支
- **当指定 test 环境**：通过 `--env test` 参数切换到测试环境 API
- **当 API 调用失败**：检查网络连接和 mpsession 是否正确
- **当检测到异常组件**：重点标记异常组件并提供排查建议

## 资源索引
- 必要脚本：
  - [scripts/check_component_status.py](scripts/check_component_status.py) - 查询组件状态（用途：调用运维组件状态查询 API，返回状态信息）
- 领域参考：无���状态分析直接通过智能体完成）
- 输出资产：无（状态报告通过对话直接输出）

## 注意事项
- **参数规则**：
  - mpsession 为必需参数
  - env 默认为 prod，可选值：prod（正式环境）、test（测试环境）
- **API 配置**：
  - 正式环境：https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck
  - 测试环境：https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck
- **鉴权方式**：mp_session 通过 header 的 Cookie 传递
- **请求方法**：GET 请求
- **返回格式**：返回 JSON 格式的状态信息，重点提取 msg 字段

## 使用示例

### 示例 1：查询正式环境组件状态
- 功能说明：查询正式环境的所有组件状态
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mpsession="your_mpsession"
  env="prod"
  ```

**说明**：参数名使用 `--mpsession`，但实际通过 Cookie 传递时使用 `mp_session` 键名。
- 预期输出：
  ```
  ✓ 查询成功
  整体状态：正常
  消息：所有组件运行正常
  ```

### 示例 2：查询测试环境组件状态
- 功能说明：查询测试环境的组件状态
- 执行方式：脚本调用
- 关键参数：
  ```bash
  mpsession="your_mpsession"
  env="test"
  ```
- 处理流程：脚本调用测试环境 API → 智能体解析状态 → 生成状态报告

### 示例 3：检测异常组件
- 功能说明：识别并报告异常组件
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mpsession="your_mpsession"
  env="prod"
  ```
- 预期输出：
  ```
  ✓ 查询成功
  整体状态：异常
  消息：检测到 2 个组件异常
  异常组件：
  1. 组件A - 异常描述
  2. 组件B - 异常描述
  ```

## API 文档参考

### 组件状态查询 API（querySaasCheck）

#### 正式环境
- **端点**：`https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck`
- **方法**：GET
- **鉴权参数**：
  - `mp_session`（string）：会话标识，通过 header 的 Cookie 传递
- **鉴权方式**：
  - ��� request header 中添加 `Cookie: mp_session={value}`
- **请求示例**：
  ```bash
  curl -X GET "https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck" \
    -H "Cookie: mp_session=your_mpsession"
  ```

#### 测试环境
- **端点**：`https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck`
- **方法**：GET
- **鉴权参数**：
  - `mp_session`（string）：会话标识，通过 header 的 Cookie 传递
- **鉴权方式**：
  - 在 request header 中添加 `Cookie: mp_session={value}`
- **请求示例**：
  ```bash
  curl -X GET "https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck" \
    -H "Cookie: mp_session=your_mpsession"
  ```

#### 响应格式
```json
{
  "m": 1,
  "d": {
    "msg": "所有组件运行正常"
  },
  "e": null
}
```

#### 关键字段说明
- `m`：状态码（1=成功，其他=失败）
- `d.msg`：状态描述信息（主要返回内容）
- `e`：错误信息（如果存在）

## 环境切换说明

本 Skill 支持通过 `--env` 参数切换查询环境：

| 参��值 | 环境 | API 地址 |
|--------|------|----------|
| prod（默认） | 正式环境 | https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck |
| test | 测试环境 | https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck |

使用方法：
```bash
# 正式环境（默认）
python scripts/check_component_status.py --mpsession "xxx"

# 测试环境
python scripts/check_component_status.py --mpsession "xxx" --env test
```
