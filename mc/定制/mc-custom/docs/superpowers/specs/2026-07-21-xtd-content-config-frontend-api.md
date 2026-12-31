# XTD 内容管理 CRUD 接口 · 前端对接文档

**日期：** 2026-07-21
**模块：** 新天地（XTD）后台 · 内容管理
**接口类型：** MPAPI（后台管理）
**权限点：** `XTDContentConfig`（所有接口统一校验）
**请求方式：** 全部 `POST`，`Content-Type: application/json`
**Controller 前缀：** `/XTD`

> 说明：以下 4 个接口对应"内容一级分类 + 其下二级分类列表"的增删改查。新增与编辑合并为一个 `Save` 接口（`ID`≤0 新增，`ID`>0 编辑）。所有接口必须传 `MallID`，后端按 `MallID + _id` 双重过滤防止跨商场越权。

---

## 通用返回结构（BizResult）

```json
{
  "Code": 1,          // 1 成功；0 业务失败
  "Message": "",      // 失败时的提示语
  "Data": {}          // 业务数据，随接口不同
}
```

业务失败对照：

| 场景 | Code | Message |
|------|------|---------|
| 编辑/详情/删除时记录不存在 | 0 | 内容配置不存在 |
| 新增失败 | 0 | 新增失败 |
| 编辑失败 | 0 | 更新失败 |
| 删除失败 | 0 | 删除失败 |
| 权限不足 | - | 由框架层拦截 |

---

## 数据字段说明

### 一级分类（内容配置）

| 字段 | 类型 | 说明 |
|------|------|------|
| ID | Long | 内容分类ID（唯一，后端自增主键）。新增无需传，编辑必传 |
| Rank | Integer | 排序（升序），前端可调整顺序后重新 Save |
| FirstName | String | 内容一级分类名称 |
| FirstImage | String | 内容一级分类图片 |
| DisplayType | Integer | 展示形式，取值含义由前端约定，后端仅存储 |
| Modules | Array | 内容二级分类列表 |
| Status | Integer | 状态：-1 删除 / 0 禁用 / 1 启用（新增默认 1） |

### 二级分类（Modules 元素）

| 字段 | 类型 | 说明 |
|------|------|------|
| Id | Long | 二级分类id（前端传入，后端原样存储） |
| Name | String | 二级分类名称 |
| Image | String | 二级分类图片 |

### 返回常规字段（列表/详情自动附带）

| 字段 | 类型 | 说明 |
|------|------|------|
| ID | Long | 主键 |
| Creator / CreatorId | String / Long | 创建人 / 创建人ID |
| Updator / UpdatorId | String / Long | 更新人 / 更新人ID |
| CreateTime / UpdateTime | DateTime | 创建 / 更新时间 |
| IsDel | Boolean | 是否删除 |

---

## 1. 新增 / 编辑内容配置

- **URL：** `POST /XTD/ContentConfig/Save`
- **说明：** `ID`≤0 新增；`ID`>0 编辑。编辑时二级分类列表整体替换。

**请求参数：**

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场ID |
| ID | Long | 否 | ≤0 新增，>0 编辑 |
| Rank | Integer | 否 | 排序 |
| FirstName | String | 是 | 一级分类名称 |
| FirstImage | String | 否 | 一级分类图片 |
| DisplayType | Integer | 否 | 展示形式 |
| Modules | Array | 否 | 二级分类列表，元素含 Id/Name/Image |

**请求示例：**

```json
{
  "MallID": 1000,
  "ID": 0,
  "Rank": 1,
  "FirstName": "美食",
  "FirstImage": "https://xxx/food.png",
  "DisplayType": 1,
  "Modules": [
    { "Id": 101, "Name": "中餐", "Image": "https://xxx/cn.png" },
    { "Id": 102, "Name": "西餐", "Image": "https://xxx/west.png" }
  ]
}
```

**返回示例：**

```json
{ "Code": 1, "Message": "", "Data": null }
```

---

## 2. 获取内容配置列表

- **URL：** `POST /XTD/ContentConfig/GetList`
- **说明：** 分页查询，支持按一级分类名称模糊查询、状态筛选。排序 `Rank ASC, _id DESC`。

**请求参数：**

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场ID |
| FirstName | String | 否 | 一级分类名称，模糊查询，空则不筛选 |
| Status | Integer | 否 | 状态筛选，空则查全部 |
| PageIndex | int | 是 | 页索引，从 1 开始 |
| PageSize | int | 是 | 每页数量，最小 1 |

**请求示例：**

```json
{
  "MallID": 1000,
  "FirstName": "美食",
  "Status": 1,
  "PageIndex": 1,
  "PageSize": 10
}
```

**返回示例：**

```json
{
  "Code": 1,
  "Message": "",
  "Data": {
    "Total": 1,
    "List": [
      {
        "ID": 1,
        "Rank": 1,
        "FirstName": "美食",
        "FirstImage": "https://xxx/food.png",
        "DisplayType": 1,
        "Status": 1,
        "Modules": [
          { "Id": 101, "Name": "中餐", "Image": "https://xxx/cn.png" }
        ],
        "Creator": "admin",
        "CreatorId": 88,
        "Updator": "admin",
        "UpdatorId": 88,
        "CreateTime": "2026-07-21T10:00:00",
        "UpdateTime": "2026-07-21T10:00:00",
        "IsDel": false
      }
    ]
  }
}
```

---

## 3. 获取内容配置详情

- **URL：** `POST /XTD/ContentConfig/Get`

**请求参数：**

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场ID |
| id | Long | 是 | 内容分类ID |

**请求示例：**

```json
{ "MallID": 1000, "id": 1 }
```

**返回示例：**

```json
{
  "Code": 1,
  "Message": "",
  "Data": {
    "ID": 1,
    "Rank": 1,
    "FirstName": "美食",
    "FirstImage": "https://xxx/food.png",
    "DisplayType": 1,
    "Status": 1,
    "Modules": [
      { "Id": 101, "Name": "中餐", "Image": "https://xxx/cn.png" }
    ],
    "Creator": "admin",
    "CreateTime": "2026-07-21T10:00:00",
    "UpdateTime": "2026-07-21T10:00:00",
    "IsDel": false
  }
}
```

---

## 4. 删除内容配置（逻辑删除）

- **URL：** `POST /XTD/ContentConfig/Delete`
- **说明：** 逻辑删除，将 `IsDel` 置为 true，列表不再返回。

**请求参数：**

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场ID |
| id | Long | 是 | 内容分类ID |

**请求示例：**

```json
{ "MallID": 1000, "id": 1 }
```

**返回示例：**

```json
{ "Code": 1, "Message": "", "Data": null }
```

---

## 接口速查表

| # | 功能 | 方法 | 路径 |
|---|------|------|------|
| 1 | 新增/编辑 | POST | /XTD/ContentConfig/Save |
| 2 | 分页列表 | POST | /XTD/ContentConfig/GetList |
| 3 | 详情 | POST | /XTD/ContentConfig/Get |
| 4 | 删除 | POST | /XTD/ContentConfig/Delete |