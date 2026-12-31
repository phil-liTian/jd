---
name: business-log-query-v2
description: 查询业务配置变更记录；当用户询问券配置修改、活动操作日志、团购修改等业务配置变更时使用
dependency:
  python:
    - requests>=2.28.0
---

# 业务日志查询

## 任务目标
- 本 Skill 用于：查询业务配置的操作日志，对比配置变更情况
- 能力包含：业务类型查询、日志记录查询、配置变更对比、变更内容分析
- 触发条件：用户需要查询券配置修改、活动操作日志、团购最近修改情况等业务配置变更时

## 前置准备
- 依赖说明：
  ```
  requests>=2.28.0
  ```
- 准备查询信息：
  - **必需参数**：
    - mp_session：会话标识（从系统提示词中获取对应的值）
    - mall_id：项目 ID
  - **查询方式二选一**：
    - 方式1（bzRefID）：bz_ref_id（业务引用 ID）+ biz_name（业务名称，用于匹配 bzTypeID）
    - 方式2（tableName）：table_name（表名，用于 Crm3.0 业务）+ biz_name（业务名称，用于匹配 bzTypeID）
  - **业务类型**：
    - 常规业务：团购、卡券、活动优惠、商场等（通过 bzRefID 查询）
    - Crm3.0 业务：积分清零规则、线上活跃积分规则、升降级执行开关等（通过 tableName 查询）

## 操作步骤

### 标准流程

#### 步骤 1：获取业务类型列表
- 调用 `scripts/get_basic_data_list.py` 查询基础业务配置
  ```bash
  python scripts/get_basic_data_list.py \
    --mp_session "your_mp_session"
  ```
- 智能体解析返回的业务类型列表，获取所有业务的 bzTypeID 和 name

#### 步骤 2：匹配业务类型
- 根据用户提供的 biz_name 匹配对应的 bzTypeID
- 常规业务示例：biz_name="团购" → bzTypeID="5"
- Crm3.0 业务示例：biz_name="积分清零规则" → bzTypeID="43"

#### 步骤 3：查询操作日志
- **方式1：通过 bzRefID 查询（常规业务）**
  ```bash
  python scripts/get_log_record.py \
    --mp_session "your_mp_session" \
    --mall_id 10008 \
    --bz_type_id 5 \
    --bz_ref_id "1212887"
  ```
- **方式2：通过 tableName 查询（Crm3.0 业务）**
  ```bash
  python scripts/get_log_record.py \
    --mp_session "your_mp_session" \
    --mall_id 10008 \
    --bz_type_id 43 \
    --table_name "bonus_clear_rule"
  ```
- 返回最新的操作记录（latestRecord）和相邻记录（adjacentRecord）
- **注意**：bzRefID 和 tableName 二选一即可

#### 步骤 4：对比配置变更
- 智能体对比两个记录的 jsonDoc 字段
- 识别发生变更的字段
- 参考 [references/field-mapping.md](references/field-mapping.md) 将字段名翻译成中文
- 生成变更对比报告

#### 步骤 5：生成变更报告
- 输出变更对比报告：
  - 变更时间
  - 操作人
  - 变更字段列表
  - 字段变更详情（旧值 → 新值）
  - 变更影响分析

### 可选分支
- **当找不到匹配的业务类型**：提示用户提供正确的业务名称
- **当只有一条记录**：说明这是首次���建，无���史�����
- **当无变更字段**：提示配置未发生实质性变化
- **当 API 调用失败**：检查网络连接和鉴权信息

## 资源索引
- 必要脚本：
  - [scripts/get_basic_data_list.py](scripts/get_basic_data_list.py) - 获取业务类型列表（用途：查询所有业务类型的 bzTypeID 和 name）
  - [scripts/get_log_record.py](scripts/get_log_record.py) - 获取操作日志（用途：查询最新和相邻的日志记录）
- 领域参考：
  - [references/field-mapping.md](references/field-mapping.md) - 字段映射（何时读取：需要将字段名翻译成中文时参考）
  - [references/business-types.md](references/business-types.md) - 业务类型列表（何时读取：需要了解业务类型映射时参考）
  - [references/crm3.0-business-types.md](references/crm3.0-business-types.md) - Crm3.0 业务配置（何时读取：查询 Crm3.0 业务时参考）
- 输出资产：无（变更报告通过对话直接输出）

## 注意事项
- **参数��则**：
  - mp_session、mall_id、bz_type_id 为必需参数
  - biz_name 为必需参数，用于匹配 bzTypeID
  - **bz_ref_id 参数说明**：
    - 参数类型：string
    - 支持两种输入格式：
      - 业务ID（如 "1009253"、"1212887"）
      - 业务名称（如 "Jimmy Choo"、"BVLGARI"）
    - 智能体应直接传入用户提供的信息，无需预先转换
  - bz_ref_id 和 table_name 二选一：
    - 常规业务使用 bz_ref_id（团购、卡券、活动优惠、商家等）
    - Crm3.0 业务使用 table_name（积分清零规则、消费积分规则等）
- **环境配置**：
  - 本 Skill 仅使用：https://mp.mallcoo.cn
  - 无需指定环境参数
- **鉴权方式**：mp_session 通过 header 的 Cookie 传递
- **API 方法**：POST 请求
- **业务匹配**：业务名称匹配支持模糊匹配，建议提供完整名称
- **变更对比**：jsonDoc 字段是 JSON 字符串，需要解析后对比

## 使用示例

### 示例 1：查询团购配置修改
- 功能说明：���询团购的配置修改记录
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mp_session="your_mp_session"
  mall_id=10008
  bz_ref_id="1212887"
  biz_name="团购"
  ```
- 预期输出：
  ```
  ✓ 查询成功
  业务类型：团购 (bzTypeID=5)
  最新修改时间：2026-04-01 18:02:24
  操作人：mc_xjy610266

  变更字段：
  1. InsteadMoney（抵扣金额）：2.0 → 21.0
  2. UpdateName（更新人）：mc_zzw90008986 → mc_xjy610266
  3. UpdateTime（更新时间）：2026-03-31 21:46:07 → 2026-04-01 18:02:24
  ```

### 示例 2：查询卡券配置修改
- 功能说明：查询卡券的配置修改记录
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mp_session="your_mp_session"
  mall_id=10008
  bz_ref_id="1212887"
  biz_name="卡券"
  ```
- 处理流程：获取业务类型 → 匹配 bzTypeID=10 → 查询日志 → 对比配置

### 示例 3：查询活动优惠配置修改
- 功能说明：查询活动������的���置修改记录
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mp_session="your_mp_session"
  mall_id=10008
  bz_ref_id="123456"
  biz_name="活动优惠"
  ```

### 示例 4：查询商家配置修改（通过商户名称）
- 功能说明：查询商家的配置修改记录
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mp_session="your_mp_session"
  mall_id=10008
  bz_ref_id="Jimmy Choo"  # 直接使用商户名称，无需转换
  biz_name="商家"
  ```
- 预期输出：
  ```
  ✓ 查询成功
  业务类型：商家 (bzTypeID=2)
  业务引用ID: 1009247
  最新修改时间：2026-04-07 16:18:05
  操作人：mc_wlf610246

  变更字段：
  1. ConerColor（角标颜色）：空 → #be3f3f
  2. UpdateTime（更新时间）：2026-04-07 16:17:53 → 2026-04-07 16:18:05
  ```

### 示例 5：查询商家配置修改（通过商户ID）
- 功能说明：查询商家的配置修改记录
- 执行方式：脚本 + 智能体分析
- 关键参�����
  ```bash
  mp_session="your_mp_session"
  mall_id=10008
  bz_ref_id="1009253"  # 使用商户ID
  biz_name="商家"
  ```
- 预期输出：
  ```
  ✓ 查询成功
  业务类型：商家 (bzTypeID=2)
  业务引用ID: 1009253
  最新修改时间：2026-04-03 11:16:14
  操作人：mc_xjy610266
  ...
  ```

### 示例 6：查询 Crm3.0 业务配置修改
- 功能说明：查询 Crm3.0 相关业务配置修改记录
- 执行方式：脚本 + 智能体分析
- 关键参数：
  ```bash
  mp_session="your_mp_session"
  mall_id=10008
  table_name="bonus_clear_rule"
  biz_name="积分清零规则"
  ```
- 处理流程：匹配 Crm3.0 业务名称 → 使用 tableName 查询 → 对比配置
- 支持 Crm3.0 业务类型：
  - bonus_clear_rule：积分清零规则
  - ActiveBonusRule：线上活跃积分规则
  - member_pool_config：升降级执行开关
  - MemberTag：会员标签配置
  - bonus_rule：消费积分规则
  - bonus_activity_rule：消费积分活动规则
  - grade_change_rule：会员�������升降级规则

## API ��档参考

### 获取业务类型列表（getBasicDataList）

- **端点**：`/api/bizlog/bizlog/getBasicDataList`
- **方法**：POST
- **鉴权**：mp_session 通过 Cookie 传递
- **环境**：（https://mp.mallcoo.cn）
- **请求参数**：
  ```json
  {
    "code": 3
  }
  ```
- **响应格式**：
  ```json
  {
    "m": 1,
    "e": "",
    "d": {
      "bizCode": 1,
      "msg": "",
      "data": [
        {
          "bzTypeID": "1",
          "name": "商场"
        },
        {
          "bzTypeID": "4",
          "name": "活动优惠"
        },
        {
          "bzTypeID": "5",
          "name": "团购"
        },
        {
          "bzTypeID": "10",
          "name": "卡券"
        }
      ]
    }
  }
  ```

### 获取操作日志（getLatestAndAdjacentLogRecord）

- **端点**：`/api/bizlog/bizlog/getLatestAndAdjacentLogRecord`
- **方法**：POST
- **鉴权**：mp_session 通过 Cookie 传递
- **环境**：（https://mp.mallcoo.cn）
- **请求参数**：
  ```json
  // 方式1：通过 bzRefID 查询
  {
    "bzRefID": "1212887",
    "bzTypeId": 10,
    "mallId": 10008
  }

  // 方式2：通过 tableName 查询（Crm3.0 业务）
  {
    "tableName": "bonus_clear_rule",
    "bzTypeId": 43,
    "mallId": 10008
  }
  ```
- **参数说明**：
  - bzRefID：业务引用 ID（与 tableName 二选一）
    - 支持格式：业务ID字符串（如 "1009253"）或业务名称（如 "Jimmy Choo"）
  - tableName：表名（用于 Crm3.0 业务查询，与 bzRefID 二选一）
  - bzTypeId：业务类型 ID（必需）
  - mallId：项目 ID（必需）
- **响应格式**：
  ```json
  {
    "m": 1,
    "e": "",
    "d": {
      "bizCode": 1,
      "msg": "",
      "data": {
        "latestRecord": {
          "id": "xxx",
          "bzRefID": "1212887",
          "bzTypeName": "卡券",
          "operator": "mc_xjy610266",
          "operateTime": "2026-04-01 18:02:24",
          "jsonDoc": "{...}"
        },
        "adjacentRecord": {
          "id": "xxx",
          "bzRefID": "1212887",
          "bzTypeName": "卡券",
          "operator": "mc_zzw90008986",
          "operateTime": "2026-03-31 21:46:07",
          "jsonDoc": "{...}"
        },
        "timeInterval": 72977
      }
    }
  }
  ```
