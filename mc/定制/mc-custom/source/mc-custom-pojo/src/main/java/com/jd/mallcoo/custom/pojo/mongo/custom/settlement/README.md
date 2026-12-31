# 券核销结算功能 MongoDB 数据模型设计说明

## 概述

本文档描述了券核销结算功能的MongoDB数据模型设计，包括两个核心实体类的设计思路、索引策略和查询优化方案。

## 实体类设计

### 1. XDGSettlement（结算单实体）

#### 设计思路
- **继承关系**：继承 `BaseMallIdEntity`，自动获得商城ID、基础审计字段等
- **职责**：管理结算单的基本配置信息，如时间范围、券模板列表、统计信息等
- **状态管理**：结算单本身不包含确认状态，状态管理在记录级别

#### 核心字段
- `settlementNo`: 结算单编号（唯一索引）
- `settlementName`: 结算单名称
- `queryStartTime/queryEndTime`: 券核销查询时间范围
- `confirmDeadline`: 确认截止时间
- `couponTemplateNos`: 需要结算的券模板编号列表
- `merchantCount/couponTemplateCount`: 统计字段
- `totalVerificationCount/totalCouponCost/totalCouponSubsidy`: 汇总统计

#### 业务规则
- **6000条限制验证**：`merchantCount * couponTemplateCount <= 6000`
- **自动统计**：券模板数量根据列表长度自动计算

### 2. XDGCouponSettlementRecord（券核销记录实体）

#### 设计思路
- **记录维度**：`SettlementId + ShopId + CouponTemplateNo` 三维主键
- **状态管理**：每条记录包含商户对该结算单的确认状态
- **批量操作**：商户确认时，批量更新该商户在该结算单下的所有券模板记录

#### 核心字段
- **关联字段**：`settlementId`, `settlementNo`, `shopId`, `shopName`
- **券信息**：`couponTemplateNo`, `couponName`
- **统计数据**：`verificationCount`, `couponCostSum`, `couponSubsidySum`
- **计算字段**：`singleCouponCost`, `singleCouponSubsidy`（自动计算）
- **状态字段**：`status`, `confirmTime`, `confirmerId`, `confirmerName`
- **备注字段**：`merchantRemark`（商户级别备注）

#### 状态说明
- **1**: 待确认
- **2**: 已确认  
- **3**: 已作废
- **4**: 已完成

## 索引设计策略

### XDGSettlement 索引
```javascript
// 1. 唯一索引：结算单编号
db.XDGSettlement.createIndex({"SettlementNo": 1}, {unique: true})

// 2. 商城索引：按商城查询结算单
db.XDGSettlement.createIndex({"mallid": 1})

// 3. 时间范围索引：按时间范围查询
db.XDGSettlement.createIndex({"QueryStartTime": 1, "QueryEndTime": 1})
```

### XDGCouponSettlementRecord 索引
```javascript
// 1. 唯一复合索引：业务主键
db.XDGCouponSettlementRecord.createIndex({
    "SettlementId": 1, 
    "ShopId": 1, 
    "CouponTemplateNo": 1
}, {unique: true})

// 2. 结算单+商户索引：商户确认操作
db.XDGCouponSettlementRecord.createIndex({
    "SettlementId": 1, 
    "ShopId": 1
})

// 3. 结算单+券模板索引：券模板维度查询
db.XDGCouponSettlementRecord.createIndex({
    "SettlementId": 1, 
    "CouponTemplateNo": 1
})

// 4. 商户+结算单索引：商户维度查询
db.XDGCouponSettlementRecord.createIndex({
    "ShopId": 1, 
    "SettlementId": 1
})

// 5. 结算单+状态索引：状态筛选
db.XDGCouponSettlementRecord.createIndex({
    "SettlementId": 1, 
    "Status": 1
})

// 6. 商城索引：多租户隔离
db.XDGCouponSettlementRecord.createIndex({"mallid": 1})
```

## 查询场景优化

### 1. 根据shop_id查询商户参与的结算单信息
```javascript
// 查询某商户参与的所有结算单
db.XDGCouponSettlementRecord.find({
    "ShopId": shopId,
    "mallid": mallId
}).distinct("SettlementId")

// 然后根据结算单ID批量查询结算单详情
db.XDGSettlement.find({
    "_id": {$in: settlementIds},
    "mallid": mallId
})
```

**索引支持**：`{"ShopId": 1, "SettlementId": 1}` + `{"_id": 1}` + `{"mallid": 1}`

### 2. 根据shop_id和结算单编号查询单商户结算详情
```javascript
// 查询某商户在某结算单下的所有券核销记录
db.XDGCouponSettlementRecord.find({
    "SettlementNo": settlementNo,
    "ShopId": shopId,
    "mallid": mallId
})

// 同时查询结算单基本信息
db.XDGSettlement.findOne({
    "SettlementNo": settlementNo,
    "mallid": mallId
})
```

**索引支持**：`{"SettlementId": 1, "ShopId": 1}` + `{"SettlementNo": 1}`

### 3. 根据结算单编号查询所有商户券核销记录
```javascript
// 分页查询结算单下的所有记录
db.XDGCouponSettlementRecord.find({
    "SettlementNo": settlementNo,
    "mallid": mallId
}).sort({"ShopId": 1, "CouponTemplateNo": 1})
.skip(offset).limit(pageSize)

// 按商户分组统计
db.XDGCouponSettlementRecord.aggregate([
    {$match: {"SettlementNo": settlementNo, "mallid": mallId}},
    {$group: {
        _id: "$ShopId",
        shopName: {$first: "$ShopName"},
        totalCount: {$sum: "$VerificationCount"},
        totalCost: {$sum: "$CouponCostSum"},
        totalSubsidy: {$sum: "$CouponSubsidySum"},
        status: {$first: "$Status"}
    }}
])
```

**索引支持**：`{"SettlementNo": 1}` + `{"SettlementId": 1, "Status": 1}`

## 业务操作设计

### 1. 商户确认操作
```javascript
// 批量更新某商户在某结算单下的所有记录
db.XDGCouponSettlementRecord.updateMany({
    "SettlementId": settlementId,
    "ShopId": shopId,
    "Status": 1  // 只更新待确认状态的记录
}, {
    $set: {
        "Status": 2,
        "ConfirmTime": new Date(),
        "ConfirmerId": confirmerId,
        "ConfirmerName": confirmerName,
        "MerchantRemark": remark
    }
})
```

### 2. 结算单统计更新
```javascript
// 聚合计算结算单统计信息
db.XDGCouponSettlementRecord.aggregate([
    {$match: {"SettlementId": settlementId}},
    {$group: {
        _id: null,
        merchantCount: {$addToSet: "$ShopId"},
        totalVerificationCount: {$sum: "$VerificationCount"},
        totalCouponCost: {$sum: "$CouponCostSum"},
        totalCouponSubsidy: {$sum: "$CouponSubsidySum"}
    }},
    {$project: {
        merchantCount: {$size: "$merchantCount"},
        totalVerificationCount: 1,
        totalCouponCost: 1,
        totalCouponSubsidy: 1
    }}
])
```

## 性能优化建议

### 1. 分片策略
- **XDGSettlement**：按 `mallid` 分片，支持多租户隔离
- **XDGCouponSettlementRecord**：按 `mallid` + `SettlementId` 复合分片键

### 2. 读写分离
- 写操作：主要集中在记录确认和统计更新
- 读操作：查询频率高，可考虑读写分离

### 3. 缓存策略
- 结算单基本信息：Redis缓存，TTL 1小时
- 商户确认状态：Redis缓存商户维度的确认状态汇总

### 4. 批量操作优化
- 批量插入记录：使用 `insertMany` 批量插入
- 批量确认：使用 `updateMany` 批量更新状态
- 分页查询：合理设置页面大小，避免深度分页

## 扩展性考虑

### 1. 历史数据归档
- 定期归档已完成的结算单数据
- 保留最近6个月的热数据

### 2. 审计日志
- 可扩展添加操作日志表记录关键操作
- 记录状态变更、确认操作等关键业务操作

### 3. 数据一致性
- 使用MongoDB事务确保结算单和记录的一致性
- 定期数据校验和修复机制

## 数据模型关系图

```
XDGSettlement (结算单)
├── settlementNo (唯一)
├── mallId (商城ID)
├── couponTemplateNos (券模板列表)
└── 统计信息

XDGCouponSettlementRecord (券核销记录)
├── settlementId → XDGSettlement.id
├── shopId (商户ID)
├── couponTemplateNo (券模板编号)
├── 核销统计数据
└── 确认状态信息

关系：一对多
- 一个结算单 → 多条核销记录
- 记录维度：结算单 × 商户 × 券模板
```

## 总结

本数据模型设计充分考虑了业务需求、查询性能和扩展性：

1. **业务完整性**：支持6000条限制校验、批量确认操作、多维度查询
2. **性能优化**：合理的索引设计、分片策略、缓存机制
3. **扩展性**：支持多租户、历史归档、审计日志等扩展需求
4. **一致性**：通过唯一索引和事务保证数据一致性

设计遵循了项目现有的命名规范和架构模式，可以无缝集成到现有系统中。