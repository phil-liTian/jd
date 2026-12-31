# Xtd3CommunityConfig 集合设计

## 集合说明

新天地V3 社区认证页配置卡片，用于 C 端社区身份认证首页展示。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| _id | Long | 主键（自增） |
| MallID | Long | 商场 ID |
| Type | String | 卡片类型：poster=海报 nearbyOffice=周边办公认证 |
| Image | String | 卡片图片（718×240） |
| SysfunctionID | String | 系统功能 ID（poster 跳转用） |
| CmsType | Integer | 跳转类型：0=系统功能 2=自定义链接 |
| Url | String | 自定义跳转链接（CmsType=2 时用） |
| SortOrder | Long | 排序权重，越小越靠前 |
| CreateTime | DateTime | 创建时间 |
| UpdateTime | DateTime | 更新时间 |
| IsDel | Boolean | 软删除 |

## 索引设计

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_mallid_isdel | MallID + IsDel | 联合 | C端/MP端：按商场查询配置卡片列表 |

### 创建语句

```javascript
db.Xtd3CommunityConfig.createIndex({ MallID: 1, IsDel: 1 })
```

### 查询场景

| 场景 | 条件 | 命中索引 |
|------|------|---------|
| C端/MP端 getConfigList | MallID + IsDel（按 SortOrder 排序） | idx_mallid_isdel |
| MP端 增删改查 | _id | 主键 |
