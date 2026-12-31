# Xtd3RightsCardLevel 索引设计

## 集合说明

新天地V3 权益-卡级关联（多对多），图片随卡级存此表。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| ID | Long | 主键 |
| RightsID | Long | 权益 ID |
| CardLevelID | String | 卡级编码（MemberCardConfigModel.code） |
| Image | String | 该卡级下权益图片 |
| MallID | Long | 商场 ID |
| IsDel | Boolean | 软删除 |

## 索引列表

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_rightsid_isdel | RightsID + IsDel | 复合 | 按权益查关联（回显/列表 tag） |
| idx_cardlevelid_isdel | CardLevelID + IsDel | 复合 | 按卡级查权益（C 端/列表筛选） |
| idx_mallid_isdel | MallID + IsDel | 复合 | 按商场过滤 |

## 创建语句

```javascript
db.Xtd3RightsCardLevel.createIndex({ RightsID: 1, IsDel: 1 })
db.Xtd3RightsCardLevel.createIndex({ CardLevelID: 1, IsDel: 1 })
db.Xtd3RightsCardLevel.createIndex({ MallID: 1, IsDel: 1 })
```

## 查询场景说明

- 后台按卡级筛选权益：`CardLevelID + IsDel` 命中 `idx_cardlevelid_isdel`，取 `RightsID` 集合。
- 权益编辑回显 / 列表卡级 tag：`RightsID in(...) + IsDel` 命中 `idx_rightsid_isdel`。
- C 端按卡级取权益图片：`CardLevelID + IsDel` 命中 `idx_cardlevelid_isdel`。
