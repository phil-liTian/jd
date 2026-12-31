# GHPetBreed 集合设计

## 集合说明

光环集团宠物品种字典。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| _id | Long | 主键（自增） |
| MallID | Long | 商场 ID |
| Name | String | 品种名称 |
| Type | String | 类型：dog/cat/other |
| Sort | Integer | 排序 |
| Status | Integer | 状态：1启用 0禁用 |
| CreateTime | DateTime | 创建时间 |
| UpdateTime | DateTime | 更新时间 |
| IsDel | Boolean | 软删除 |

## 索引设计

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_mallid_type_isdel | MallID + Type + IsDel | 联合 | 按商场 + 类型过滤品种 |

### 联合索引前缀覆盖

| 索引名 | 可命中的查询前缀 |
|--------|----------------|
| idx_mallid_type_isdel | `MallID` / `MallID + Type` / `MallID + Type + IsDel` |

### 创建语句

```javascript
db.GHPetBreed.createIndex({ MallID: 1, Type: 1, IsDel: 1 })
```
