# GHPetTagConfig 集合设计

## 集合说明

光环集团宠物标签配置。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| _id | Long | 主键（自增） |
| MallID | Long | 商场 ID |
| TagId | Long | 标签 ID |
| IsEnable | Integer | 是否启用：1启用 0禁用 |
| CreateTime | DateTime | 创建时间 |
| UpdateTime | DateTime | 更新时间 |
| IsDel | Boolean | 软删除 |

## 索引设计

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_mallid_isdel | MallID + IsDel | 联合 | 按商场查询有效配置 |

### 创建语句

```javascript
db.GHPetTagConfig.createIndex({ MallID: 1, IsDel: 1 })
```
