# Xtd3RightsCategory 索引设计

## 集合说明

新天地V3 权益分类（全局字典），不分卡级，按商场隔离。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| ID | Long | 主键 |
| Name | String | 分类名称 |
| Icon | String | 分类 icon 图片地址 |
| Sort | Integer | 排序 |
| Status | Integer | 状态（1启用 0停用） |
| MallID | Long | 商场 ID |
| IsDel | Boolean | 软删除 |

## 索引列表

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_mallid_isdel | MallID + IsDel | 复合 | 按商场过滤有效记录（高频查询必须） |
| idx_status_isdel | Status + IsDel | 复合 | 按启用状态过滤 |

## 创建语句

```javascript
db.Xtd3RightsCategory.createIndex({ MallID: 1, IsDel: 1 })
db.Xtd3RightsCategory.createIndex({ Status: 1, IsDel: 1 })
```

## 查询场景说明

- 后台列表查询：`MallID + IsDel` 命中 `idx_mallid_isdel`，可选追加 `Name`/`Status` 精确匹配。
- C 端分类列表：`MallID + Status=1 + IsDel` 命中 `idx_mallid_isdel` + `idx_status_isdel`。
