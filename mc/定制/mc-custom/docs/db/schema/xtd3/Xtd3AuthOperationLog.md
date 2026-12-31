# Xtd3AuthOperationLog 集合设计

## 集合说明

新天地V3 社区身份认证操作日志表，记录认证全流程操作：C端提交申请、MP审核通过/驳回、MP解除认证。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| _id | Long | 主键（自增） |
| MallID | Long | 商场 ID |
| AuthID | Long | 关联认证记录 ID（Xtd3WhiteCollarAuth._id） |
| UserID | Long | C端用户 ID |
| UserName | String | C端用户名 |
| Mobile | String | C端用户手机号 |
| CompanyName | String | 公司名称 |
| AuthType | String | 认证类型 |
| OperationType | Integer | 操作类型：1=提交申请 2=审核通过 3=审核驳回 4=解除认证 |
| OperatorType | Integer | 操作人类型：1=C端用户 2=MP后台用户 |
| OperatorID | Long | 操作人 ID |
| OperatorName | String | 操作人名称 |
| Remark | String | 备注（如驳回原因） |
| OperationTime | DateTime | 操作时间 |
| CreateTime | DateTime | 创建时间 |
| UpdateTime | DateTime | 更新时间 |
| IsDel | Boolean | 软删除 |

## 索引设计

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|--------|
| idx_mallid_authid_isdel | MallID + AuthID + IsDel | 联合 | 按认证记录查操作日志 |
| idx_mallid_isdel | MallID + IsDel | 联合 | 按商场查全部操作日志 |
| idx_mallid_optype_isdel | MallID + OperationType + IsDel | 联合 | 按操作类型筛选 |

### 创建语句

```javascript
db.Xtd3AuthOperationLog.createIndex({ MallID: 1, AuthID: 1, IsDel: 1 })
db.Xtd3AuthOperationLog.createIndex({ MallID: 1, IsDel: 1 })
db.Xtd3AuthOperationLog.createIndex({ MallID: 1, OperationType: 1, IsDel: 1 })
```

### 查询场景

| 场景 | 条件 | 命中索引 |
|------|------|---------|
| 按认证记录查日志 | MallID + AuthID + IsDel | idx_mallid_authid_isdel |
| 按商场查全部日志 | MallID + IsDel | idx_mallid_isdel |
| 按操作类型筛选 | MallID + OperationType + IsDel | idx_mallid_optype_isdel |
