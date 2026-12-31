# Xtd3CommunityBuilding 集合设计

## 集合说明

新天地V3 社区认证页周边办公楼宇数据，nearbyOffice 认证类型的楼宇选择数据源，通过 MP 后台 Excel 导入。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| _id | Long | 主键（自增） |
| MallID | Long | 商场 ID |
| Name | String | 楼宇名称 |
| Letter | String | 拼音首字母（A-Z，后端用 pinyin4j 计算，用于分组） |
| SortOrder | Long | 排序权重，越小越靠前 |
| CreateTime | DateTime | 创建时间 |
| UpdateTime | DateTime | 更新时间 |
| IsDel | Boolean | 软删除 |

## 索引设计

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_mallid_isdel | MallID + IsDel | 联合 | C端/MP端：按商场查询楼宇列表 |

### 创建语句

```javascript
db.Xtd3CommunityBuilding.createIndex({ MallID: 1, IsDel: 1 })
```

### 查询场景

| 场景 | 条件 | 命中索引 |
|------|------|---------|
| C端/MP端 getBuildingList | MallID + IsDel（按 SortOrder 排序） | idx_mallid_isdel |
| MP端 导入前清空 | MallID | idx_mallid_isdel 前缀 |
| MP端 楼宇计数 | MallID + IsDel | idx_mallid_isdel |
