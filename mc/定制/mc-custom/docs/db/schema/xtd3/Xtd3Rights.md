# Xtd3Rights 索引设计

## 集合说明

新天地V3 权益主表，全局字段（图片随卡级存关联表）。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| ID | Long | 主键 |
| Name | String | 权益名称 |
| Status | Integer | 状态（1启用 0停用） |
| DisplayType | Integer | 展示期限类型（1长期 2时间段） |
| StartTime | DateTime | 起始时间 |
| EndTime | DateTime | 结束时间 |
| Weight | Integer | 权重（C 端降序） |
| Type | Integer | 类型（1海报 2月月领券 3积分换礼） |
| RedirectUrl | String | 调整地址 |
| CategoryID | Long | 所属分类 ID |
| MemberPromotions | Array | 关联会员优惠内嵌数组（Type=2/3 时必填），每项含 PromotionID/PromotionName/Images[{CardLevelID, Image}] |
| Backgrounds | Array | 按卡级背景图（Type=3 积分换礼），每项含 CardLevelID/Image，建议尺寸 716*832 |
| AdImage | String | 广告图（Type=3 积分换礼，单张） |
| MallID | Long | 商场 ID |
| IsDel | Boolean | 软删除 |

## 索引列表

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_mallid_isdel | MallID + IsDel | 复合 | 按商场过滤有效记录（高频查询必须） |
| idx_categoryid_isdel | CategoryID + IsDel | 复合 | 按分类过滤 |
| idx_status_isdel | Status + IsDel | 复合 | 按启用状态过滤 |

## 创建语句

```javascript
db.Xtd3Rights.createIndex({ MallID: 1, IsDel: 1 })
db.Xtd3Rights.createIndex({ CategoryID: 1, IsDel: 1 })
db.Xtd3Rights.createIndex({ Status: 1, IsDel: 1 })
```

## 查询场景说明

- 后台分页：`MallID + IsDel` 命中 `idx_mallid_isdel`，可选 `Name`/`Status`/`DisplayType`/`CategoryID` 精确匹配，按卡级筛选时先查关联表得 `_id` 集合再 `in`。
- C 端：按 `_id in(...) + MallID + Status=1 + IsDel`，命中 `idx_mallid_isdel`。
