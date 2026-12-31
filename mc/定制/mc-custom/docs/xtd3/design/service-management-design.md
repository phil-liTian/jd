# 新天地V3 服务管理 — 需求与设计文档

> **最后更新**：2026-09-22

---

## 一、需求概述

新天地V3 服务管理模块，提供商场服务信息的后台管理和 C 端展示。

- **C 端**：展示服务分类列表（带服务项），查看服务项详情
- **B 端**：服务分类和服务项的增删改查、启用/禁用、置顶、拖拽排序

### 数据结构

复用旧表 `XTDServiceConfig`，通过 `Level` 字段区分：
- `Level=1`：服务分类（含首页展示图、置顶大图）
- `Level=2`：服务项（通过 `ParentId` 关联分类，含缩略图、说明、富文本内容）

---

## 二、C端接口

**Controller**：`Xtd3ServiceController`（mc-custom-host-api，端口 8082）
**基路径**：`/api/customv3`
**登录校验**：所有接口 `ON_DEMAND`

### 2.1 查询服务分类列表（带服务项）

- **URL**：`POST /Xtd3Service/GetCategoryList`
- **说明**：返回所有启用状态的服务分类，每个分类下含该分类的启用服务项列表。分类按 IsTop 降序 + SortOrder 升序，服务项按 SortOrder 升序。

**请求**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |

**响应**：`List<Xtd3ServiceCategoryListResponse>`

```json
{
  "m": 1,
  "d": [
    {
      "id": 1,
      "categoryName": "停车服务",
      "image": "https://...",
      "isTop": true,
      "topImage": "https://...",
      "items": [
        {
          "id": 101,
          "itemName": "代客泊车",
          "thumbnailImage": "https://...",
          "description": "专人代客泊车服务"
        }
      ]
    }
  ]
}
```

### 2.2 查询服务项详情

- **URL**：`POST /Xtd3Service/GetItemDetail`

**请求**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |
| ItemId | Long | 是 | 服务项 ID |

**响应**：`Xtd3ServiceItemDetailResponse`

```json
{
  "m": 1,
  "d": {
    "id": 101,
    "categoryId": 1,
    "categoryName": "停车服务",
    "itemName": "代客泊车",
    "thumbnailImage": "https://...",
    "description": "专人代客泊车服务",
    "content": "<p>富文本内容...</p>"
  }
}
```

---

## 三、B端接口

**Controller**：`Xtd3ServiceMpController`（mc-custom-host-mp，端口 8081）
**基路径**：`/api/customv3`
**权限点**：
- `XTD3ServiceView`（查看）— 测试 ID=6037，正式 ID=5432
- `XTD3ServiceManage`（管理）— 测试 ID=6038，正式 ID=5433

### 3.1 服务分类

| 接口 | URL | 权限 | 说明 |
|------|-----|------|------|
| 分类列表 | `POST /Xtd3Service/GetCategoryList` | View | 按 SortOrder 升序 |
| 新建/编辑分类 | `POST /Xtd3Service/SaveCategory` | Manage | 分类名限10字；置顶时自动取消其他分类置顶 |
| 删除分类 | `POST /Xtd3Service/DeleteCategory` | Manage | 校验是否有服务项，有则拒绝 |
| 切换启用/禁用 | `POST /Xtd3Service/ChangeCategoryStatus` | Manage | BizStatus 1↔2 |
| 切换置顶 | `POST /Xtd3Service/ChangeCategoryTop` | Manage | 同商场仅一个置顶 |
| 拖拽排序 | `POST /Xtd3Service/SortCategory` | Manage | 传入有序 ID 列表 |

**分类请求（SaveCategory）**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |
| Id | Long | 否 | 有值=编辑，无值=新建 |
| CategoryName | String | 是 | 分类名称（限10字） |
| Image | String | 否 | 首页展示图（308×308） |
| IsTop | Boolean | 否 | 是否置顶 |
| TopImage | String | 否 | 置顶大图（652×200） |

### 3.2 服务项

| 接口 | URL | 权限 | 说明 |
|------|-----|------|------|
| 服务项分页 | `POST /Xtd3Service/GetItemList` | View | 支持按分类筛选 + 关键词搜索 |
| 新建/编辑服务项 | `POST /Xtd3Service/SaveItem` | Manage | 服务名限10字；校验分类存在 |
| 删除服务项 | `POST /Xtd3Service/DeleteItem` | Manage | 软删除 |
| 切换启用/禁用 | `POST /Xtd3Service/ChangeItemStatus` | Manage | BizStatus 1↔2 |
| 拖拽排序 | `POST /Xtd3Service/SortItem` | Manage | 传入有序 ID 列表 |

**服务项分页请求（GetItemList）**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |
| CategoryId | Long | 否 | 按分类筛选 |
| Keyword | String | 否 | 按服务名称搜索（正则不区分大小写） |
| PageIndex | Integer | 是 | 页码，从 1 开始 |
| PageSize | Integer | 是 | 每页条数 |

**服务项请求（SaveItem）**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |
| Id | Long | 否 | 有值=编辑，无值=新建 |
| CategoryId | Long | 是 | 所属分类 ID |
| ItemName | String | 是 | 服务名称（限10字） |
| ThumbnailImage | String | 否 | 列表小图（240×240） |
| Description | String | 否 | 服务说明（限20字） |
| Content | String | 否 | 富文本内容 |

---

## 四、数据模型

详见 [XTDServiceConfig 集合设计](../../db/schema/xtd3/XTDServiceConfig.md)

---

## 五、关键文件索引

### 后端

| 文件 | 说明 |
|------|------|
| `mc-custom-pojo/.../xtd3service/Xtd3ServiceCategory.java` | 服务分类实体（Level=1） |
| `mc-custom-pojo/.../xtd3service/Xtd3ServiceItem.java` | 服务项实体（Level=2） |
| `mc-custom-core/.../Xtd3ServiceService.java` | C端 Service |
| `mc-custom-host-api/.../Xtd3ServiceController.java` | C端 Controller |
| `mc-custom-mpcore/.../Xtd3ServiceMpService.java` | B端 Service |
| `mc-custom-host-mp/.../Xtd3ServiceMpController.java` | B端 Controller |
