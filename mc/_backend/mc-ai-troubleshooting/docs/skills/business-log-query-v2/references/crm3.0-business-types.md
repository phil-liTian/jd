# Crm3.0 业务配置说明

## 概览
本文档提供 Crm3.0（客户关系管理系统 3.0）中各类业务配置的表名和功能说明，用于通过 tableName 查询日志。

## 核心内容

### Crm3.0 业务类型映射

| 表名 | 中文名称 | bz_type_id | 功能说明 |
|------|---------|-----------|---------|
| bonus_clear_rule | 积分清零规则 | 43 | 定义会员积分的清零策略和规则 |
| ActiveBonusRule | 线上活跃积分规则 | 43 | 定义线上活跃行为获取积分的规则 |
| member_pool_config | 升降级执行开关 | 43 | 控制会员升降级功能的开关配置 |
| MemberTag | 会员标签配置 | 43 | 定义会员标签体系和标签规则 |
| bonus_rule | 消费积分规则 | 43 | 定义消费行为获取积分的规则 |
| bonus_activity_rule | 消费积分活动规则 | 43 | 定义积分活动中的积分获取规则 |
| grade_change_rule | 会员卡升降级规则 | 43 | 定义会员卡升降级的条件和规则 |

## 业务类型详情

### 1. 积分清零规则（bonus_clear_rule）

**功能说明**：定义会员积分的清零策略和规则，包括清零条件、清零周期等。

**典型场景**：
- 修改积分清零周期
- 调整积分清零条件
- 设置积分保留策略

**查询参数**：
- table_name: bonus_clear_rule
- bz_type_id: 43（通过 getBasicDataList 接口获取，对应业务名称 "CRM3.0"）

### 2. 线上活跃积分规则（ActiveBonusRule）

**功能说明**：定义线上活跃行为（如签到、浏览、分享等）获取积分的规则。

**典型场景**：
- 修改签到积分奖励
- 调整浏览页面积分
- 设置分享积分规则

**查询参数**：
- table_name: ActiveBonusRule
- bz_type_id: 43

### 3. 升降级执行开关（member_pool_config）

**功能说明**：控制会员升降级功能的开关配置，决定是否自动执行升降级。

**典型场景**：
- 开启/关闭自动升降级
- 调整升降级执行时间
- 设置升降级触发条件

**查询参数**：
- table_name: member_pool_config
- bz_type_id: 43

### 4. 会员标签配置（MemberTag）

**功能说明**：定义会员标签体系和标签规则，用于会员分群和精准营销。

**典型场景**：
- 新增会员标签
- 修改标签规则
- 调整标签分组

**查询参数**：
- table_name: MemberTag
- bz_type_id: 43

### 5. 消费积分规则（bonus_rule）

**功能说明**：定义消费行为获取积分的规则，包括积分比例、积分上限等。

**典型场景**：
- 调整消费积分比例
- 设置积分获取上限
- 修改积分倍数规则

**查询参数**：
- table_name: bonus_rule
- bz_type_id: 43

### 6. 消费积分活动规则（bonus_activity_rule）

**功能说明**：定义积分活动中的积分获取规则，包括活动期间、活动条件等。

**典型场景**：
- 新增积分活动规则
- 修改活动积分倍数
- 调整活动时间范围

**查询参数**：
- table_name: bonus_activity_rule
- bz_type_id: 43

### 7. 会员卡升降级规则（grade_change_rule）

**功能说明**：定义会员卡升降级的条件和规则，包括升级条件、降级条件等。

**典型场景**：
- 修改升级门槛
- 调整降级规则
- 设置升降级有效期

**查询参数**：
- table_name: grade_change_rule
- bz_type_id: 43

## 使用说明

### 业务类型 ID
所有 Crm3.0 业务的 bz_type_id 均为 **43**。

### 查询方式
使用 tableName 参数进行查询，替代常规业务的 bzRefID。

### 使用示例

#### 示例 1：查询积分清零规则修改
```bash
python scripts/get_log_record.py \
  --mp_session "your_mp_session" \
  --mall_id 10008 \
  --bz_type_id 43 \
  --table_name "bonus_clear_rule" \
  --env prod
```

#### 示例 2：查询消费积分规则修改
```bash
python scripts/get_log_record.py \
  --mp_session "your_mp_session" \
  --mall_id 10008 \
  --bz_type_id 43 \
  --table_name "bonus_rule" \
  --env prod
```

#### 示例 3：查询会员升降级规则修改
```bash
python scripts/get_log_record.py \
  --mp_session "your_mp_session" \
  --mall_id 10008 \
  --bz_type_id 43 \
  --table_name "grade_change_rule" \
  --env prod
```

## 注意事项
- 所有 Crm3.0 业务的 bz_type_id 均为 43（通过 getBasicDataList 接口获取，对应业务名称 "CRM3.0"）
- tableName 参数区分大小写，必须使用英文表名
- tableName 和 bzRefID 参数二选一，不能同时使用
- 智能体会根据用户输入的业务名称自动匹配对应的 tableName
- 新增的 Crm3.0 业务类型请及时更新本文档
- 获取完整业务类型列表的方法：
  ```bash
  python scripts/get_basic_data_list.py --mp_session "your_mp_session"
  ```

## 字段映射参考

Crm3.0 业务的具体字段映射请参考 [field-mapping.md](field-mapping.md)，其中包含了各业务类型的字段名和中文描述对照表。
