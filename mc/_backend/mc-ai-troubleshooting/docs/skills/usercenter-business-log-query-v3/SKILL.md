---
name: usercenter-business-log-query-v3
description: 查询用户中心业务日志，支持时间范围筛选；当询问用户消费积分、会员注册开卡、会员升降级等相关问题时触发
dependency:
  python:
    - requests>=2.28.0
---

# 用户中心业务日志查询（测试环境）

## 任务目标
- 本 Skill 用于：查询用户中心的业务操作日志，分析消费积分、会员注册开卡、会员升降级等问题，支持时间范围筛选
- 能力包含：消费积分日志查询、会员注册开卡日志查询、会员升降级日志查询、日志时间排序、时间范围筛选、异常分析总结
- 触发条件：用户需要查询消费积分失败原因、会员注册开卡问题、会员升降级问题、用户行为记录时，支持按时间范围筛选

## 前置准备
- 依赖说明：
  ```
  requests>=2.28.0
  ```
- 准备查询信息：
  - **必需参数**：
    - mp_session：会话标识（通过 Cookie 传递）
    - mall_id：项目 ID（必填）
    - uid：用户 ID（与 mobile 至少提供一个）
    - mobile：手机号（与 uid 至少提供一个）
    - biz_name：业务名称（消费积分*/注册开卡/会员升降级）
  - **可选参数**：
    - create_time_start：查询开始时间（默认最近一个月）
    - create_time_end：查询结束时间（默认最近一个月）

## 操作步骤

### 标准流程

#### 步骤 1：参数验证
- 验证必需参数：
  - mall_id 必须提供
  - uid 或 mobile 至少提供一个
  - biz_name 必须是"消费积分*"或"注册开卡"或"会员升降级"
- 验证时间参数：
  - 如果提供了 create_time_start 和 create_time_end，验证时间格式
  - 如果未提供时间，默认最近一个月

#### 步骤 2：时间范围处理
- 智能体解析用户的时间表达：
  - **明确指定**：如 "2026-04-07" → 转换为完整时间范围
  - **今天**：当天 00:00:00 到 23:59:59
  - **昨天**：前一天 00:00:00 到 23:59:59
  - **最近一个月**：计算开始���结束时间
  - **未指定**：默认最近一个月
- 时间格式：YYYY-MM-DD HH:mm:ss

#### 步骤 3：查询日志
- 调用 `scripts/query_usercenter_log.py` 查询用户中心日志
  ```bash
  # 无时间范围（默认最近一个月）
  python scripts/query_usercenter_log.py \
    --mp_session "your_mp_session" \
    --mall_id 12376 \
    --uid 4482000 \
    --biz_name "消费积分*"

  # 指定时间范围
  python scripts/query_usercenter_log.py \
    --mp_session "your_mp_session" \
    --mall_id 12376 \
    --uid 4482000 \
    --biz_name "消费积分*" \
    --create_time_start "2026-04-01 00:00:00" \
    --create_time_end "2026-04-07 23:59:59"
  ```
- 返回包含日志列表的数据

#### 步骤 4：数据排序
- 根据 `entity.body.createTime` 进行时间倒序排序
- 脚本自动完成排序逻辑

#### 步骤 5：日志分析
- 智能体解析 `entity.body.desc` 描述信息
- 识别错误类型和失败原因
- 生成分析总结报告

### 可选分支
- **当��用 mobile 查询**：通过手机号而非 UID 进行查询
- **当查询注册开卡**：biz_name="注册开卡"，查询会员注册开卡日志
- **当查询会员升降级**：biz_name="会员升降级"，查询会员升降级日志
- **当指定时间范围**：使用 create_time_start 和 create_time_end 筛选日志
- **当无日志数据**：提示无相关日志记录
- **当 API 调用失败**：检查网络连接和鉴权信息

## 资源索引
- 必要脚本：
  - [scripts/query_usercenter_log.py](scripts/query_usercenter_log.py) - 查询用户中心日志（用途：查询消费积分、会员注册开卡、会员升降级等业务日志，支持时间范围筛选）
- 领域参考：
  - [references/error-codes.md](references/error-codes.md) - 错误码说明（何时读取：需要理解 desc 中的错误信息时参考）
  - [references/time-formats.md](references/time-formats.md) - 时间格式说明（何时读取：需要解析时间表达时参考）
- 输出资产：无（分析报告通过对话直接输出）

## 注意事项
- **参数规则**：
  - mall_id 必填
  - uid 或 mobile 至少提供一个
  - biz_name 必须是"消费积分*"或"注册开卡"或"会员升降级"
  - create_time_start 和 create_time_end 可选，默认最近一个月
- **时间范围规则**：
  - 格式：YYYY-MM-DD HH:mm:ss
  - 用户表达"今天"自动转换为当天 00:00:00 到 23:59:59
  - 用户表达"最近一个月"自动计算时间范围
  - 未指定时间默认查询最近一个月
- **环境配置**：
  - 本 Skill 环境：https://mp.mallcoo.cn
  - 无需指定环境参数
- **index 配置**：
  - 测试环境：prod-biz-log-*crm*
- **鉴权方式**：mp_session 通过 header 的 Cookie 传递
- **API 方法**：POST 请求
- **数据排序**：按 createTime 倒序排列（最新的在前）
- **业务匹配**：bizName 支持"消费积分*"、"注册开卡"、"会员升降级"

## 使用示例

### 示例 1：查询消费积分日志（默认最近一个月）
- 功��说明����询用户最近一个月的消费积分日志
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mp_session="your_mp_session"
  mall_id=12376
  uid=4482000
  biz_name="消费积分*"
  ```
- 预期输出：
  ```
  ✓ 查询成功
  时间范围：2026-03-07 00:00:00 ~ 2026-04-07 23:59:59（最近一个月）
  找到 3 条消费积分日志
  按时间倒序排列：

  1. [2026-03-31 19:52:27]
     描述：消费积分失败：消费时间超出 30 天限制
     详情：TradeTime=03/01/2024 18:40:00, SubmitTime=03/31/2026 19:52:27
  ```

### 示例 2：查询今天的消费积分日志
- 功能说明：查询用户今天的消费积分日志
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mp_session="your_mp_session"
  mall_id=12376
  uid=4482000
  biz_name="消费积分*"
  create_time_start="2026-04-07 00:00:00"
  create_time_end="2026-04-07 23:59:59"
  ```

### 示例 3：查询指定时间范围的日志
- 功能说明：查询指定时间范围内的消费积分日志
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mp_session="your_mp_session"
  mall_id=12376
  uid=4482000
  biz_name="消费积分*"
  create_time_start="2026-04-01 00:00:00"
  create_time_end="2026-04-07 23:59:59"
  ```

### 示例 4：查询消费积分日志（手机号）
- 功能说明：通过手机号查询消费积分日志
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mp_session="your_mp_session"
  mall_id=12376
  mobile=13800138000
  biz_name="消费积分*"
  ```

### 示例 5：查询注册开卡日志
- 功能说明：查询会员注册开卡日志
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mp_session="your_mp_session"
  mall_id=12376
  uid=4482000
  biz_name="注册开卡"
  ```

### 示例 6：查询会员升降级日志
- 功能说明：查询会员升降级日志
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mp_session="your_mp_session"
  mall_id=12376
  mobile=13800138000
  biz_name="会员升降级"
  ```

## API 文档参考

### 查询用户中心日志（queryAll/list）

- **端点**：`/api/mkassist/queryAll/list`
- **方法**：POST
- **鉴权**：mp_session 通过 Cookie 传递,从系统提示词里获取
- **环境**：（https://mp.mallcoo.cn）
- **请求参数**：
  ```json
  {
    "bizName": "消费积分*",
    "mallId": "12376",
    "noPaging": true,
    "paging": {
      "availCnt": 0,
      "availPage": 0,
      "index": 0,
      "size": 10
    },
    "plateNo": "",
    "tracingId": "",
    "uid": "4482000",
    "index": "prod-biz-log-*crm*",
    "createTimeStart": "2026-04-01 00:00:00",
    "createTimeEnd": "2026-04-07 23:59:59"
  }
  ```
- **时间参数说明**：
  - createTimeStart：查询开始时间（格式：YYYY-MM-DD HH:mm:ss）
  - createTimeEnd：查询结束时间（格式：YYYY-MM-DD HH:mm:ss）
  - 不指定时默认查询最近一个月
- **响应格式**：
  ```json
  {
    "m": 1,
    "e": "",
    "d": {
      "paging": {
        "size": 10,
        "index": 1,
        "availCnt": 0,
        "availPage": 0
      },
      "data": [
        {
          "entity": {
            "body": {
              "desc": "消费积分失败：消费时间超出 30 天限制，TradeTime=03/01/2024 18:40:00, SubmitTime=03/31/2026 19:52:27",
              "createTime": "2026-03-31T19:52:27.1876696+08:00"
            },
            "header": {
              "mallID": 12376,
              "uid": 4482000,
              "crmuid": 0,
              "mobile": "",
              "bizName": "消费积分",
              "plateNo": null,
              "tracingId": "69cbb57bd3f908500010002f"
            }
          },
          "createTime": "2026-03-31T19:52:27.187+08:00"
        }
      ],
      "total": 0
    }
  }
  ```

## 时间表达解析

智能体会自动解析用户的时间表达：

| 用户表达 | 解析结果 | 说明 |
|---------|---------|------|
| 今天 | 今天 00:00:00 ~ 今天 23:59:59 | 当天 0 点到 24 点 |
| 昨天 | 昨天 00:00:00 ~ 昨天 23:59:59 | ��一天 0 点到 24 点 |
| 最近一周 | 7 天前 00:00:00 ~ 今天 23:59:59 | 最近 7 天 |
| 最近一个月 | 30 天前 00:00:00 ~ 今天 23:59:59 | 最近 30 天（默认） |
| 本周 | 本周一 00:00:00 ~ 本周日 23:59:59 | 本周完整周期 |
| 本月 | 本月 1 日 00:00:00 ~ 本月最后一天 23:59:59 | 本月完整周期 |
| 2026-04-07 | 2026-04-07 00:00:00 ~ 2026-04-07 23:59:59 | 指定日期全天 |
| 2026-04-01 ~ 2026-04-07 | 2026-04-01 00:00:00 ~ 2026-04-07 23:59:59 | 指定日期范围 |
| 不指定 | 最近一个月 | 默认最近 30 天 |

## 业务类型说明

### 消费积分*
- **业务说明**：用户消费后获得积分的业务场景
- **典型问题**：积分未到账、积分消费失败、积分超时
- **查询字段**：uid 或 mobile

### 注册开卡
- **业务说明**：用户注册会员或开卡的业务场景
- **典型问题**：注册失败、开卡失败、卡信息错误
- **查询字段**：uid 或 mobile

### 会员升降级
- **业务说明**：会员等级变更的业务场景
- **典型问题**：升级失败、降级、规则未命中
- **查询字段**：uid 或 mobile
