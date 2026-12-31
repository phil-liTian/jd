# Xtd3WhiteCollarAuth 集合设计

## 集合说明

新天地V3 社区身份认证主表，存储用户提交的认证申请信息及审核状态。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| _id | Long | 主键（自增） |
| UserID | Long | 用户 ID |
| MallID | Long | 商场 ID |
| AuthType | String | 认证类型：ruianOwner=瑞安业主, ruianOffice=瑞安办公, nearbyOffice=周边办公（遗留字段，仍用于打标签） |
| UserName | String | 用户名（从 Token 自动获取） |
| Mobile | String | 手机号（从 Token 自动获取） |
| CompanyName | String | 公司名称 |
| OfficeBuilding | String | 办公楼宇 |
| CardImage | String | 名片图片 URL |
| Status | Integer | 认证状态：0=未认证 1=审核中 2=已认证 3=已驳回 4=已解除 |
| RejectReason | String | 驳回原因（Status=3 时有值） |
| ApplyTime | DateTime | 申请时间 |
| AuditTime | DateTime | 审核时间 |
| RevokeTime | DateTime | 解除时间（Status=4 时有值） |
| CreateTime | DateTime | 创建时间 |
| UpdateTime | DateTime | 更新时间 |
| IsDel | Boolean | 软删除 |

## 索引设计

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_mallid_userid_isdel | MallID + UserID + IsDel | 联合 | C端：查询用户名下认证记录 |
| idx_mallid_isdel | MallID + IsDel | 联合 | B端：审核列表分页查询 |
| idx_mallid_status_isdel | MallID + Status + IsDel | 联合 | B端：按状态筛选 |

### 联合索引前缀覆盖

| 索引名 | 可命中的查询前缀 |
|--------|----------------|
| idx_mallid_userid_isdel | `MallID` / `MallID + UserID` / `MallID + UserID + IsDel` |
| idx_mallid_isdel | `MallID` / `MallID + IsDel` |
| idx_mallid_status_isdel | `MallID` / `MallID + Status` / `MallID + Status + IsDel` |

### 创建语句

```javascript
db.Xtd3WhiteCollarAuth.createIndex({ MallID: 1, UserID: 1, IsDel: 1 })
db.Xtd3WhiteCollarAuth.createIndex({ MallID: 1, IsDel: 1 })
db.Xtd3WhiteCollarAuth.createIndex({ MallID: 1, Status: 1, IsDel: 1 })
```

### 查询场景

| 场景 | 条件 | 命中索引 |
|------|------|---------|
| C端 GetStatusList/GetStatus | MallID + UserID + IsDel | idx_mallid_userid_isdel |
| B端 QueryPage（无状态筛选） | MallID + IsDel | idx_mallid_isdel |
| B端 QueryPage（按状态筛选） | MallID + Status + IsDel | idx_mallid_status_isdel |
| B端 Audit/Revoke/GetDetail | _id | 主键 |
