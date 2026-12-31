# XTDServiceConfig 集合设计（服务分类 & 服务项）

## 集合说明

新天地V3 服务管理复用旧表 `XTDServiceConfig`，通过 `Level` 字段区分分类(Level=1)和服务项(Level=2)。

> **注意**：分类和服务项存储在同一个集合中，`Level=1` 为分类，`Level=2` 为服务项。服务项通过 `ParentId` 关联分类。

## 字段说明（公共字段）

| 字段名 | 类型 | 说明 |
|--------|------|------|
| _id | Long | 主键（自增） |
| MallID | Long | 商场 ID |
| Level | Integer | 层级：1=分类 2=服务项 |
| ServiceName | String | 名称（分类名/服务名，旧表字段） |
| SortOrder | Long | 排序权重，越小越靠前 |
| BizStatus | Integer | 业务状态：1=启用 2=禁用 |
| CreateTime | DateTime | 创建时间 |
| UpdateTime | DateTime | 更新时间 |
| IsDel | Boolean | 软删除 |

## 分类特有字段（Level=1）

| 字段名 | 类型 | 说明 |
|--------|------|------|
| Image | String | 首页展示图（308×308） |
| IsTop | Boolean | 是否置顶（同商场最多一个） |
| TopImage | String | 置顶大图（652×200） |

## 服务项特有字段（Level=2）

| 字段名 | 类型 | 说明 |
|--------|------|------|
| ParentId | Long | 所属分类 ID（旧表字段） |
| ThumbnailImage | String | 列表小图（240×240） |
| Description | String | 服务说明（限20字） |
| Content | String | 富文本内容 |

## 索引设计

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_mallid_level_isdel | MallID + Level + IsDel | 联合 | 按商场 + 层级过滤有效记录 |
| idx_mallid_parentid_level_isdel | MallID + ParentId + Level + IsDel | 联合 | 查询分类下服务项 |
| idx_mallid_level_bizstatus_isdel | MallID + Level + BizStatus + IsDel | 联合 | C端查询启用记录 |

### 联合索引前缀覆盖

| 索引名 | 可命中的查询前缀 |
|--------|----------------|
| idx_mallid_level_isdel | `MallID` / `MallID + Level` / `MallID + Level + IsDel` |
| idx_mallid_parentid_level_isdel | `MallID + ParentId + Level` / `MallID + ParentId + Level + IsDel` |

### 创建语句

```javascript
db.XTDServiceConfig.createIndex({ MallID: 1, Level: 1, IsDel: 1 })
db.XTDServiceConfig.createIndex({ MallID: 1, ParentId: 1, Level: 1, IsDel: 1 })
db.XTDServiceConfig.createIndex({ MallID: 1, Level: 1, BizStatus: 1, IsDel: 1 })
```

### 查询场景

| 场景 | 条件 | 命中索引 |
|------|------|---------|
| MP端 分类列表 | MallID + Level=1 + IsDel | idx_mallid_level_isdel |
| C端 启用分类列表 | MallID + Level=1 + BizStatus=1 + IsDel | idx_mallid_level_bizstatus_isdel |
| MP端 服务项分页 | MallID + Level=2 + IsDel(+ParentId) | idx_mallid_parentid_level_isdel |
| C端 分类下服务项 | MallID + ParentId + Level=2 + BizStatus=1 + IsDel | idx_mallid_parentid_level_isdel |
| 删除分类前校验 | MallID + ParentId + Level=2 + IsDel | idx_mallid_parentid_level_isdel |
| 排序数计数 | MallID + Level + IsDel | idx_mallid_level_isdel |
