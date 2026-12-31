# 业务类型列表

## 目录
- [概览](#概览)
- [业务类型映射](#业务类型映射)
- [常见业务类型](#常见业务类型)
- [使用示例](#使用示例)

## 概览
本文档列出了 Mallcoo 系统中的所有业务类型及其对应的 bzTypeID，用于在查询日志时正确匹配业务类型。

## 业务类型映射

通过调用 `getBasicDataList` 接口（code=3）获取的业务类型列表：

| bzTypeID | 业务名称 | 说明 |
|----------|---------|------|
| 1 | 商场 | 商场基本信息 |
| 4 | 活动优惠 | 活动和优惠配置 |
| 5 | 团购 | 团购券配置 |
| 10 | 卡券 | 优惠券/卡券配置 |
| 43 | CRM3.0 | 客户关系管理系统 3.0 |

## 常见业务类型

### 商场（bzTypeID=1）
- **用途**：查询商场基本信息、营业时间、地址等配置变更
- **典型场景**：商场信息修改、营业时间调整

### 活动优惠（bzTypeID=4）
- **用途**：查询营销活动、促销优惠配置变更
- **典型场景**：活动规则修改、优惠金额调整

### 团购（bzTypeID=5）
- **用途**：查询团购券配置变更
- **典型场景**：团购价格调整、库存修改、有效期变更

### 卡券（bzTypeID=10）
- **用途**：查询优惠券/卡券配置变更
- **典型场景**：卡券金额调整、使用规则修改、数量变更

### CRM3.0（bzTypeID=43）
- **用途**：查询客户关系管理系统 3.0 的配置变更
- **典型场景**：积分规则修改、会员升降级规则修改、会员标签配置修改
- **注意**：CRM3.0 业务需要使用 tableName 参数查询，参考 [crm3.0-business-types.md](crm3.0-business-types.md)

## 使用示例

### 示例 1：查询团购日志
```bash
# 获取业务类型列表
python scripts/get_basic_data_list.py --mp_session "your_mp_session"

# 匹配：团购 → bzTypeID=5

# 查询日志
python scripts/get_log_record.py \
  --mp_session "your_mp_session" \
  --mall_id 10008 \
  --bz_type_id 5 \
  --bz_ref_id 1212887
```

### 示例 2：查询卡券日志
```bash
# 匹配：卡券 → bzTypeID=10

# 查询日志
python scripts/get_log_record.py \
  --mp_session "your_mp_session" \
  --mall_id 10008 \
  --bz_type_id 10 \
  --bz_ref_id 1212887
```

## 注意事项
- 业务类型列表通过 API 实时获取，本文档仅供参考
- 模糊匹配时，优先匹配完整名称
- 如果业务名称不匹配，请先调用 getBasicDataList 获取完整列表
- 新业务类型会动态添加，建议定期更新映射表
