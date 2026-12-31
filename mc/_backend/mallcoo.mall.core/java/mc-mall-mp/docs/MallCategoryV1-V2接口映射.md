# 商场业态旧接口 → 当前接口映射

旧版 Java 路由前缀为 `/MallCategory/`，已删除；当前 Java 路由前缀为 `/mallCategory/`。下表仅供旧接口迁移时对照；请求方式和参数以当前控制器为准。

| 功能 | 旧版请求（已移除） | 当前请求 |
| --- | --- | --- |
| 查询一级业态 | `GET /MallCategory/List` | `GET /mallCategory/listParentMallCategories` |
| 分页查询业态 | `GET /MallCategory/ListView` | `GET /mallCategory/pageMallCategories` |
| 获取业态编辑数据 | `GET /MallCategory/Edit` | `GET /mallCategory/getMallCategoryEditData` |
| 新增或编辑业态 | `POST /MallCategory/DoEdit` | `POST /mallCategory/saveMallCategory` |
| 获取下一个业态编号 | `GET /MallCategory/GetMaxSubCode` | `GET /mallCategory/getNextMallCategoryCode` |
| 修改业态状态 | `POST /MallCategory/ChangeStatus` | `POST /mallCategory/changeMallCategoryStatus` |
| 检查商场是否有业态 | `GET /MallCategory/Check` | `GET /mallCategory/checkMallCategoriesExist` |
| 读取“全部”业态图标 | `POST /MallCategory/EditAllIcon` | `GET /mallCategory/getAllMallCategoryIcon` |
| 保存“全部”业态图标 | `POST /MallCategory/DoEditAllIcon` | `POST /mallCategory/saveAllMallCategoryIcon` |
| 查询父业态下的子业态 | `GET /MallCategory/GetSubCategoryList` | `GET /mallCategory/listChildMallCategoriesByParent` |
| 启用业态 | `POST /MallCategory/ChangeEnabledStatus` | `POST /mallCategory/enableMallCategory` |
| 禁用业态 | `POST /MallCategory/ChangeDisabledStatus` | `POST /mallCategory/disableMallCategory` |
| 删除业态 | `POST /MallCategory/DeleteMallCategory` | `POST /mallCategory/deleteMallCategory` |
| 导出业态列表 | `POST /MallCategory/Export` | `POST /mallCategory/exportMallCategories` |
| 修改业态权重 | `POST /MallCategory/ChangeRank` | `POST /mallCategory/changeMallCategoryRank` |
| 获取导入页上下文 | `GET /MallCategory/Excel` | `GET /mallCategory/getMallCategoryImportContext` |

迁移请求参数时注意：

| 旧版参数 | 当前参数或传参方式 |
| --- | --- |
| `mallID`、`mallid` | `mallId` |
| `id`（业态 ID） | `categoryId`；保存接口的 JSON 对象中仍为 `id` |
| `pcode`、`code`、`id1`（父业态代码） | `parentCode` |
| `formData`（JSON 字符串表单字段） | JSON 请求体：保存业态使用 `MallCategorySaveRequest`，保存图标使用 `MallCategoryIconRequest` |

当前分页接口返回 `ApiResponse<Pager<MallCategoryDto>>`，旧版的 `ListView` 曾返回包含当页列表、全量列表和总数的响应。旧版的 `sf`、`sd`、`jsFunc` 参数在当前分页接口中没有对应字段。迁移调用方时需检查响应字段、分页和排序的依赖。导出接口的空结果提示为纯文本响应。
