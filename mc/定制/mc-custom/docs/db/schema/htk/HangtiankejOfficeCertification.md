# HangtiankejOfficeCertification 集合设计

## 集合说明

航天科技办公认证记录，支持按商场/用户查询最新认证状态。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| _id | Long | 主键（自增） |
| MallID | Long | 商场 ID |
| UserID | Long | 用户 ID |
| Mobile | String | 手机号 |
| Status | Integer | 认证状态 |
| ApplyTime | Date | 申请时间 |
| CreateTime | Date | 创建时间 |
| IsDel | Integer | 0=正常, 1=已删除 |

## 索引设计

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_mall_user_del | MallID + UserID + IsDel | 联合 | 覆盖 findLatestOfficeRecord 查询条件 |
| idx_mobile | Mobile | 单字段 | 按手机号查询 |
| idx_status | Status | 单字段 | 按认证状态过滤 |
| idx_apply_time | ApplyTime（降序） | 单字段 | 按申请时间排序 |
| idx_create_time | CreateTime（降序） | 单字段 | 按创建时间排序 |

### 联合索引前缀覆盖

| 索引名 | 可命中的查询前缀 |
|--------|----------------|
| idx_mall_user_del | `MallID` / `MallID + UserID` / `MallID + UserID + IsDel` |

### 创建语句

```javascript
db.HangtiankejOfficeCertification.createIndex({ MallID: 1, UserID: 1, IsDel: 1 })
db.HangtiankejOfficeCertification.createIndex({ Mobile: 1 })
db.HangtiankejOfficeCertification.createIndex({ Status: 1 })
db.HangtiankejOfficeCertification.createIndex({ ApplyTime: -1 })
db.HangtiankejOfficeCertification.createIndex({ CreateTime: -1 })
```

### 查询场景

| 场景 | 条件 | 命中索引 |
|------|------|---------|
| findLatestOfficeRecord | MallID + UserID + IsDel | idx_mall_user_del |
| 按手机号查询认证记录 | Mobile | idx_mobile |
| 按认证状态过滤 | Status | idx_status |
| 按申请时间排序列表 | ApplyTime DESC | idx_apply_time |
| 按创建时间排序列表 | CreateTime DESC | idx_create_time |
