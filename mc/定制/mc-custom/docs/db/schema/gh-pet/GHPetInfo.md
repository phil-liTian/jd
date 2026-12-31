# GHPetInfo 集合设计

## 集合说明

光环集团宠物认证主表，存储会员宠物信息。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| _id | Long | 主键（自增） |
| MallID | Long | 商场 ID |
| UserId | Long | 用户 ID |
| UserName | String | 会员姓名 |
| NickName | String | 会员昵称 |
| Phone | String | 会员手机 |
| CardNo | String | 会员卡号 |
| Name | String | 宠物名称 |
| BreedId | Long | 品种 ID |
| BreedName | String | 品种名称 |
| Type | String | 类型：dog/cat/other |
| Gender | String | 性别 |
| Birthday | String | 生日 |
| Weight | Double | 体重（kg） |
| Tags | Array | 标签名称列表 |
| Avatar | String | 头像 |
| Status | Integer | 状态：1启用 0禁用 |
| CreateTime | DateTime | 创建时间 |
| UpdateTime | DateTime | 更新时间 |
| IsDel | Boolean | 软删除 |

## 索引设计

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_mallid_isdel | MallID + IsDel | 联合 | 按商场过滤有效记录 |
| idx_mallid_userid_isdel | MallID + UserId + IsDel | 联合 | C端：查用户名下有效宠物 |
| idx_phone | Phone | 单字段 | MP端：按手机号搜索 |
| idx_cardno | CardNo | 单字段 | MP端：按卡号搜索 |
| idx_name | Name | 单字段 | MP端：按宠物名搜索 |

### 联合索引前缀覆盖

| 索引名 | 可命中的查询前缀 |
|--------|----------------|
| idx_mallid_isdel | `MallID` / `MallID + IsDel` |
| idx_mallid_userid_isdel | `MallID` / `MallID + UserId` / `MallID + UserId + IsDel` |

### 创建语句

```javascript
db.GHPetInfo.createIndex({ MallID: 1, IsDel: 1 })
db.GHPetInfo.createIndex({ MallID: 1, UserId: 1, IsDel: 1 })
db.GHPetInfo.createIndex({ Phone: 1 })
db.GHPetInfo.createIndex({ CardNo: 1 })
db.GHPetInfo.createIndex({ Name: 1 })
```
