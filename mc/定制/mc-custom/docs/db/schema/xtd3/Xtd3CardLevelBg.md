# Xtd3CardLevelBg 索引设计

## 集合说明

新天地V3 卡级背景图全局配置。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| ID | Long | 主键 |
| CardLevelID | String | 卡级编码 |
| BackgroundImage | String | 卡级背景图 |
| MallID | Long | 商场 ID |
| IsDel | Boolean | 软删除 |

## 索引列表

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_cardlevelid_isdel | CardLevelID + IsDel | 复合 | 按卡级取背景图（C 端/保存 upsert） |
| idx_mallid_isdel | MallID + IsDel | 复合 | 按商场过滤（后台回显全量） |

## 创建语句

```javascript
db.Xtd3CardLevelBg.createIndex({ CardLevelID: 1, IsDel: 1 })
db.Xtd3CardLevelBg.createIndex({ MallID: 1, IsDel: 1 })
```

## 查询场景说明

- 后台回显：`MallID + IsDel` 命中 `idx_mallid_isdel`，取全量后按卡级补齐系统卡级。
- C 端取当前卡级背景图：`MallID + CardLevelID + IsDel` 命中 `idx_cardlevelid_isdel`。
- 保存 upsert：`MallID + CardLevelID + IsDel` 定位单条。
