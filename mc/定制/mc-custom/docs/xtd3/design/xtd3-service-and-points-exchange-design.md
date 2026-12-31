# 新天地V3 服务管理改造 设计文档

---

## 功能一：服务管理改造

### 1.1 背景

现有服务管理（`XTDServiceConfig` 表）只有「服务分类」，分类下关联的是 Content 系统已有的公共服务模块（通过 `moduleIds` 关联）。

**改造目标**：
- 保留服务分类的各种配置（名称、图片、置顶、排序等）
- **去掉关联已有服务模块**的功能
- 新增「服务项」的创建，服务项归属某个服务分类
- 新建表，与旧表 `XTDServiceConfig` 隔离

### 1.2 数据模型

#### 1.2.1 服务分类表 `Xtd3ServiceCategory`（新建）

> 保留旧表 `XTDServiceConfig` 的分类配置字段，去掉 `Modules` 字段。

| 字段 | 类型 | MongoDB Field | 说明 |
|------|------|---------------|------|
| id | long | `_id` | 主键自增 |
| mallId | Long | `MallID` | 商场ID（继承 BaseMallIdEntity） |
| categoryName | String | `CategoryName` | 分类名称，限10字 |
| image | String | `Image` | 首页展示图 308×308 |
| top | Boolean | `IsTop` | 是否置顶（同商场最多一个） |
| topImage | String | `TopImage` | 置顶大图 652×200 |
| sortOrder | long | `SortOrder` | 排序权重，越小越靠前 |
| bizStatus | int | `BizStatus` | 1=启用 2=禁用 |
| isDel | Boolean | `IsDel` | 软删除 |
| createTime/updateTime | LocalDateTime | `CreateTime`/`UpdateTime` | 创建/更新时间 |

#### 1.2.2 服务项表 `Xtd3ServiceItem`（新建）

| 字段 | 类型 | MongoDB Field | 说明 |
|------|------|---------------|------|
| id | long | `_id` | 主键自增 |
| mallId | Long | `MallID` | 商场ID |
| categoryId | long | `CategoryId` | 所属分类ID |
| itemName | String | `ItemName` | 服务名称，限10字 |
| thumbnailImage | String | `ThumbnailImage` | 列表小图 |
| description | String | `Description` | 服务说明，限20字 |
| content | String | `Content` | 富文本内容 |
| sortOrder | long | `SortOrder` | 排序权重 |
| bizStatus | int | `BizStatus` | 1=启用 2=禁用 |
| isDel | Boolean | `IsDel` | 软删除 |
| createTime/updateTime | LocalDateTime | `CreateTime`/`UpdateTime` | 创建/更新时间 |

### 1.3 MP 后台接口设计

#### Controller: `Xtd3ServiceMpController`（新建）
> 路径前缀：`/Xtd3Service`

| 接口 | 方法 | 说明 | 权限点 |
|------|------|------|--------|
| `/Xtd3Service/GetCategoryList` | POST | 查询服务分类列表 | XTD3ServiceView |
| `/Xtd3Service/SaveCategory` | POST | 新建/编辑服务分类 | XTD3ServiceManage |
| `/Xtd3Service/DeleteCategory` | POST | 删除服务分类（校验是否有服务项） | XTD3ServiceManage |
| `/Xtd3Service/ChangeCategoryStatus` | POST | 切换分类启用/禁用 | XTD3ServiceManage |
| `/Xtd3Service/ChangeCategoryTop` | POST | 切换分类置顶 | XTD3ServiceManage |
| `/Xtd3Service/SortCategory` | POST | 拖拽排序分类 | XTD3ServiceManage |
| `/Xtd3Service/GetItemList` | POST | 分页查询服务项列表（按分类筛选） | XTD3ServiceView |
| `/Xtd3Service/SaveItem` | POST | 新建/编辑服务项 | XTD3ServiceManage |
| `/Xtd3Service/DeleteItem` | POST | 删除服务项 | XTD3ServiceManage |
| `/Xtd3Service/ChangeItemStatus` | POST | 切换服务项启用/禁用 | XTD3ServiceManage |
| `/Xtd3Service/SortItem` | POST | 拖拽排序服务项 | XTD3ServiceManage |

#### Service: `Xtd3ServiceMpService`（新建，位于 mpcore）

核心逻辑：
- `saveCategory`：新建时自动追加 sortOrder 到末尾；置顶时取消其他分类的置顶
- `deleteCategory`：校验该分类下是否有服务项，有则报错
- `saveItem`：新建时校验 categoryId 存在；自动追加 sortOrder
- `deleteItem`：软删除
- `sortCategory`/`sortItem`：批量更新 sortOrder

### 1.4 C 端接口设计

#### Controller: `Xtd3ServiceController`（新建，位于 host-api）
> 路径前缀：`/Xtd3Service`

| 接口 | 方法 | 说明 |
|------|------|------|
| `/Xtd3Service/GetCategoryList` | POST | C端查询启用的服务分类列表（带服务项） |
| `/Xtd3Service/GetItemDetail` | POST | C端查询服务项详情 |

#### Service: `Xtd3ServiceService`（新建，位于 core）

核心逻辑：
- `getCategoryList`：查询 `BizStatus=1 && IsDel!=true` 的分类，按 SortOrder 排序，置顶排首位；每个分类下附带启用的服务项列表
- `getItemDetail`：按 ID 查服务项详情

### 1.5 MP 前端页面设计

| 页面 | 路径 | 说明 |
|------|------|------|
| `service/index.vue`（改造） | `/a/custom/xtd/service` | 服务管理入口页，Tab 切换「服务分类」和「服务项」 |
| `service/categoryConfig.vue`（改造自 serviceConfig.vue） | - | 服务分类列表+新建/编辑弹窗（去掉关联服务的 checkbox） |
| `service/itemList.vue`（新增） | - | 服务项列表，按分类筛选，支持新建/编辑/删除/排序 |

**改造要点**：
- `categoryConfig.vue` 删除「服务」checkbox-group 区域和 `loadModuleList` 逻辑
- 新增 `itemList.vue` 服务项管理页面
- `index.vue` 改为 Tab 布局

### 1.6 新增 API 文件

`src/api/xtd3-service-api.js`（新增）：
```javascript
// 分类管理
getCategoryList(data)       // POST /Xtd3Service/GetCategoryList
saveCategory(data)          // POST /Xtd3Service/SaveCategory
deleteCategory(data)        // POST /Xtd3Service/DeleteCategory
changeCategoryStatus(data)  // POST /Xtd3Service/ChangeCategoryStatus
changeCategoryTop(data)     // POST /Xtd3Service/ChangeCategoryTop
sortCategory(data)          // POST /Xtd3Service/SortCategory
// 服务项管理
getItemList(data)           // POST /Xtd3Service/GetItemList
saveItem(data)              // POST /Xtd3Service/SaveItem
deleteItem(data)            // POST /Xtd3Service/DeleteItem
changeItemStatus(data)      // POST /Xtd3Service/ChangeItemStatus
sortItem(data)              // POST /Xtd3Service/SortItem
```

### 1.7 权限点

| 权限点 code | 描述 | 绑定接口 |
|-------------|------|----------|
| `XTD3ServiceView` | 服务管理-列表查看 | GetCategoryList, GetItemList |
| `XTD3ServiceManage` | 服务管理-增删改 | SaveCategory, DeleteCategory, ChangeCategoryStatus, ChangeCategoryTop, SortCategory, SaveItem, DeleteItem, ChangeItemStatus, SortItem |

## 权限点汇总

| 权限点 code | 描述 | 功能 |
|-------------|------|------|
| `XTD3ServiceView` | 服务管理-列表查看 | 功能一 |
| `XTD3ServiceManage` | 服务管理-增删改 | 功能一 |

所属分组：`新天地定制`（测试 groupId=3741，生产 groupId=3490）

---

## 文件清单

### 后端（mc-custom）

| 层 | 文件 | 功能 | 说明 |
|----|------|------|------|
| pojo | `Xtd3ServiceCategory.java` | 服务分类实体 | 新建 |
| pojo | `Xtd3ServiceItem.java` | 服务项实体 | 新建 |
| contract | `Xtd3ServiceCategoryRequest.java` | MP分类新建/编辑请求 | 新建 |
| contract | `Xtd3ServiceItemRequest.java` | MP服务项新建/编辑请求 | 新建 |
| contract | `Xtd3ServiceItemQueryRequest.java` | MP服务项分页查询请求 | 新建 |
| contract | `Xtd3ServiceCategoryDto.java` | MP分类响应DTO | 新建 |
| contract | `Xtd3ServiceItemDto.java` | MP服务项响应DTO | 新建 |
| core | `Xtd3ServiceService.java` | C端服务管理Service | 新建 |
| mpcore | `Xtd3ServiceMpService.java` | MP服务管理Service | 新建 |
| host-api | `Xtd3ServiceController.java` | C端服务Controller | 新建 |
| host-mp | `Xtd3ServiceMpController.java` | MP服务管理Controller | 新建 |
| host-mp | `PermissionList.java` | 权限常量 | 修改 |

### 前端（mp.custom）

| 文件 | 说明 |
|------|------|
| `src/api/xtd3-service-api.js` | 服务管理API（新增） |
| `src/views/custom/xtd/service/index.vue` | 服务管理入口 |
| `src/views/custom/xtd/service/categoryConfig.vue` | 服务分类管理 |
| `src/router/modules/xtd.js` | 新增服务管理路由 |

### 小程序（Weapp.Custom）

| 文件 | 说明 |
|------|------|
| `views/communityService/api.js` | C端服务API（新增） |
| `views/communityService/index/index.js` | 服务分类列表页（新增） |
| `views/communityService/detail/index.js` | 服务项详情页（新增） |
