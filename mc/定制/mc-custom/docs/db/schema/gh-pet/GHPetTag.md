# GHPetTag 集合设计

## 集合说明

光环集团宠物标签预设。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| _id | Long | 主键（自增） |
| MallID | Long | 商场 ID |
| Name | String | 标签名称 |
| UseCount | Integer | 使用次数 |
| IsEnable | Integer | 是否启用：1启用 0禁用 |
| Status | Integer | 状态：1启用 0禁用 |
| CreateTime | DateTime | 创建时间 |
| UpdateTime | DateTime | 更新时间 |
| IsDel | Boolean | 软删除 |

## 索引设计

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_mallid_isdel | MallID + IsDel | 联合 | 按商场过滤有效标签 |

### 创建语句

```javascript
db.GHPetTag.createIndex({ MallID: 1, IsDel: 1 })
```
