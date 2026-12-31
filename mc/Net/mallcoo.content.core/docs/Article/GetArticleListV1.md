# GetArticleListV1 - 文章列表接口

> 用于消费助手场景，查询指定商场的已发布文章列表，支持按分类过滤、排除分类、控制是否返回列表隐藏数据。

## 基本信息

| 项目 | 说明 |
|------|------|
| 请求方式 | POST |
| 接口路径 | `/Article/GetArticleListV1` |
| 默认排序 | 按发布时间降序（PublishTime desc） |
| 固定状态 | 仅返回已发布（Published）文章 |

---

## 请求参数

`Content-Type: application/json`

| 字段 | 类型 | 必填 | 默认值 | 说明 |
|------|------|------|--------|------|
| `MallID` | long | 是 | — | 商场 ID |
| `PageIndex` | int | 是 | — | 页码，从 1 开始 |
| `PageSize` | int | 是 | — | 每页数量 |
| `IncludeHidden` | int | 否 | `0` | 是否返回列表隐藏数据：`0` 不返回（默认），`1` 返回 |
| `CategoryIds` | long[] | 否 | null | 一级分类 ID 集合，按集合内任意 ID 过滤；为空时不限制 |
| `SubCategoryIds` | long[] | 否 | null | 二级分类 ID 集合，按集合内任意 ID过滤；为空时不限制 |
| `ExcludeCategoryIds` | long[] | 否 | null | 排除的一级分类 ID 集合；为空时不排除 |
| `ExcludeSubCategoryIds` | long[] | 否 | null | 排除的二级分类 ID 集合；为空时不排除 |

### 请求示例

```json
{
  "MallID": 100001,
  "PageIndex": 1,
  "PageSize": 10,
  "IncludeHidden": 0,
  "CategoryIds": [1001, 1002],
  "SubCategoryIds": [2001],
  "ExcludeCategoryIds": [1099],
  "ExcludeSubCategoryIds": [2099]
}
```

---

## 响应参数

| 字段 | 类型 | 说明 |
|------|------|------|
| `m` | int | 状态码：`1` 成功，其他为失败 |
| `e` | string | 错误信息，成功时为空 |
| `d` | ArticleItem[] | 文章列表数据 |

### ArticleItem 对象

| 字段 | 类型 | 说明 |
|------|------|------|
| `ID` | long | 文章自增 ID |
| `Title` | string | 文章标题 |
| `Author` | string | 作者 |
| `Photo` | string | 列表页封面图（宽度 300px） |
| `PublishTime` | string | 发布时间，格式 `yyyy-MM-dd HH:mm:ss` |

### 响应示例

```json
{
  "m": 1,
  "e": "",
  "d": [
    {
      "ID": 88888,
      "Title": "文章标题示例",
      "Author": "作者名",
      "Photo": "https://img.mallcoo.cn/xxx.jpg",
      "PublishTime": "2026-08-20 10:00:00"
    }
  ]
}
```

---

## 过滤逻辑说明

| 参数 | 为空时行为 | 非空时行为 |
|------|-----------|-----------|
| `IncludeHidden = 0` | 仅返回 `IsDisplayOnList = true` 的文章 | — |
| `IncludeHidden = 1` | 返回全部（含列表隐藏）文章 | — |
| `CategoryIds` | 不按一级分类限制 | 取集合内任意一级分类的文章（IN 查询） |
| `SubCategoryIds` | 不按二级分类限制 | 取集合内任意二级分类的文章（IN 查询） |
| `ExcludeCategoryIds` | 不排除任何一级分类 | 排除集合内一级分类的文章（NOT IN 查询） |
| `ExcludeSubCategoryIds` | 不排除任何二级分类 | 排除集合内二级分类的文章（NOT IN 查询） |

> `CategoryIds` 与 `ExcludeCategoryIds` 可同时使用，实际查询为 AND 关系（先包含后排除）。

---

## 相关文件

| 文件 | 说明 |
|------|------|
| `Mc.Content.Service.WebApi/Controllers/ArticleController.cs` | 接口入口 |
| `Mc.Content.Service.ContractModel/Article/Params/ArticleRequest.cs` | 请求模型 |
| `Mc.Content.Service.ContractModel/Article/Params/ArticleResponse.cs` | 响应模型 |
| `Mc.Content.MP.Business/Article/ArticleBusiness.cs` | 业务层 |
| `Mc.Content.MP.Repository/Article/ArticleRepo.cs` | 数据层（MongoDB） |