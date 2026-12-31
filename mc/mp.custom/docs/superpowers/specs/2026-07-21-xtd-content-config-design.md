# XTD 内容管理页面 · 设计文档

**日期：** 2026-07-21
**模块：** 新天地（XTD）后台 · 内容管理
**对接文档：** `接口对接.md`（XTD 内容配置 CRUD，4 个接口）

## 目标

在 `src/views/custom/xtd/` 下新增「内容管理」页面，实现一级内容分类 + 其下二级分类列表的增删改查。新增/编辑合并为弹窗形式，二级分类通过单独弹窗选择（接口预留）。

## 范围

- 仅前端实现，不动公共层（request、layout、store、components 等）。
- 4 个接口：Save（新增/编辑合并）、GetList（分页）、Get（详情）、Delete（逻辑删除）。
- 返回结构按项目惯用 `{ m, e, d: { bizCode, msg, data } }`，**不按文档的 `{Code, Message, Data}`**。用户后续会改后端返回对齐。

## 文件结构

```
src/api/xtd-api.js                          ← 追加 4 个 ContentConfig 接口
src/views/custom/xtd/contentConfig/
  ├── contentConfigList.vue                 ← 列表页 + 内置新增/编辑弹窗
  └── components/
      └── selectSecondCategory.vue          ← 「选择二级分类」弹窗（接口预留）
src/router/modules/xtd.js                   ← 追加 1 条路由
```

不新增独立编辑页（弹窗内完成），路由只加一条（列表页）。

## API 定义

追加到 [src/api/xtd-api.js](src/api/xtd-api.js)，复用文件顶部已有的 `baseUrl = process.env.VUE_APP_CustomV3` 与 `request`：

```javascript
// XTD 内容管理 - 内容配置 CRUD
export function saveContentConfig(data) {
  return request({ url: baseUrl + "/XTD/ContentConfig/Save", data })
}
export function getContentConfigList(data) {
  return request({ url: baseUrl + "/XTD/ContentConfig/GetList", data })
}
export function getContentConfig(data) {
  return request({ url: baseUrl + "/XTD/ContentConfig/Get", data })
}
export function deleteContentConfig(data) {
  return request({ url: baseUrl + "/XTD/ContentConfig/Delete", data })
}
```

- `request` 默认 POST，`MallID` 由 [request_fn.js:93](src/utils/request_fn.js#L93) 拦截器自动注入，页面不手传。
- 成功判断：`res.d && res.d.bizCode === 1`；取值：`res.d.data`。
- 禁止 `res.d.data || res.d` 这类 fallback。

## 数据字段

### 一级分类（内容配置）

| 字段        | 类型    | 说明                                       |
| ----------- | ------- | ------------------------------------------ |
| ID          | Long    | 编辑时必传，新增传 0                       |
| Rank        | Integer | 排序（升序）                               |
| FirstName   | String  | 一级分类名称（必填）                       |
| FirstImage  | String  | 一级分类图片                               |
| DisplayType | Integer | 展示形式（下拉枚举，前端约定，后端仅存储） |
| Modules     | Array   | 二级分类列表（元素含 Id/Name/Image）       |
| Status      | Integer | -1 删除 / 0 禁用 / 1 启用（新增默认 1）    |

### 二级分类（Modules 元素）

| 字段  | 类型   | 说明                                   |
| ----- | ------ | -------------------------------------- |
| Id    | Long   | 二级分类 id（由选择弹窗接口返回）      |
| Name  | String | 二级分类名称                           |
| Image | String | 二级分类图片（选填，每行单独上传）     |

### 列表/详情附带字段

`Creator / CreatorId`、`Updator / UpdatorId`、`CreateTime / UpdateTime`、`IsDel`。

## 返回结构约定（与文档不同，按项目惯用）

GetList 分页内层统一为 `{ totalCount, data }`（用户后续改后端对齐）：

```javascript
{
  m: 1, e: "",
  d: {
    bizCode: 1, msg: "",
    data: {
      totalCount: 1,
      data: [ { ID, Rank, FirstName, FirstImage, DisplayType, Status, Modules: [...], ... } ]
    }
  }
}
```

## 页面设计

### 1. 列表页 `contentConfigList.vue`

参考 [conventionShopList.vue](src/views/custom/xtd/conventionShop/conventionShopList.vue) 结构（`mg-box / mg-tit-bar / mg-con-box / mg-search-box / mg-operation-box / mg-result-box / mg-pagination-box`）。

- **查询区**：一级分类名称（模糊）、状态（启用/禁用/全部）、查询按钮。
- **操作区**：`新增内容配置` 按钮 → 打开弹窗（`ID=0`）。
- **表格列**：
  - ID
  - 排序 Rank
  - 一级分类名称 FirstName
  - 一级图片 FirstImage（`el-image` 缩略图，`formatImgUrl`）
  - 展示形式 DisplayType（枚举文案 `displayTypeEnum[值]`）
  - 二级分类 Modules（数量，如 `3 个`，hover 或点击可看名称列表）
  - 状态（`statusEnum`：1 启用 / 0 禁用）
  - 修改人/修改时间（`${Updator}/${$moment(UpdateTime).format('YYYY-MM-DD HH:mm:ss')}`）
  - 操作：编辑 / 启用（Status=0 时）/ 禁用（Status=1 时）/ 删除
- **分页**：复用 `@/components/Pagination`。
- **删除**：`this.$confirm` 二次确认 → `deleteContentConfig({ id })`。
- **启用/禁用**：文档无独立接口，通过 `Save` 传原 ID + 改 Status 实现（`saveContentConfig` 不弹窗，直接调）。
- **mallId**：从 `this.$route.query.mallid` 取（列表页 query 里带），接口本身不手传 MallID。

### 2. 新增/编辑弹窗（列表页内 `el-dialog`）

`dialogVisible` 控制，`dialogTitle` 随 ID 切换「新增/编辑」。

- `FirstName` 一级分类名称（`el-input`，必填）
- `FirstImage` 一级图片（`custom-upload`，参考 [donationProjectEdit.vue](src/views/custom/xtd/donationProject/donationProjectEdit.vue)）
- `DisplayType` 展示形式（`el-select`，枚举：1=图文列表 / 2=图标网格 / 3=大图轮播，先放默认占位，后续可调）
- `Rank` 排序（`el-input type="Number"`）
- `Modules` 二级分类动态列表：
  - `添加二级分类` 按钮 → 打开 `selectSecondCategory` 弹窗（预留接口）
  - 弹窗勾选返回 `{ id, name }` 列表，回填到 `Modules`
  - 每行显示：名称、图片上传框（`custom-upload` fKey 按行处理，**选填**）、删除按钮
- **保存**：`ID≤0` 新增 / `ID>0` 编辑，统一调 `saveContentConfig`，成功后关弹窗 + 刷新列表（`getList(1)`）。
- **编辑回填**：打开编辑弹窗时调 `getContentConfig({ id })` 取详情填入表单。
- 新增时 `Status` 默认 1。

### 3. 二级分类选择弹窗 `selectSecondCategory.vue`（接口预留）

- `el-dialog` + `el-checkbox` 或 `el-table` 多选。
- **接口未定**：先预留 `getSecondCategoryList` 调用位置（api 暂不实现，或写一个待替换的占位函数返回空数组），结构与 `selectShop` 类似。
- 勾选确认 → `@OK` 回传 `[{ id, name }]` 给父组件。
- 已选过的 id 做去重（避免重复添加）。

## 路由

追加到 [src/router/modules/xtd.js](src/router/modules/xtd.js) 主 `xtd` 数组的 children 内：

```javascript
{
  path: "contentConfigList",
  component: () => import("@/views/custom/xtd/contentConfig/contentConfigList.vue"),
  name: "XTDContentConfigList",
  meta: { title: "内容管理", icon: "custom", affix: true, mall: true }
}
```

## 枚举常量

```javascript
// 展示形式（前端约定，后端仅存储）
displayTypeEnum: { 1: "图文列表", 2: "图标网格", 3: "大图轮播" }
// 状态
statusEnum: { 1: "启用", 0: "禁用", "-1": "删除" }
```

## 错误处理

- 接口失败统一：`res.m === 1` 判 HTTP 层；`res.d.bizCode === 1` 判业务层；非成功 `this.$message.error(res.d.msg || res.e || '网络异常，请稍后重试')`。
- 表单 `el-form` 校验（`FirstName` 必填）。
- 删除/启用/禁用均 `this.$confirm` 二次确认。

## 样式

- 优先 Tailwind CSS 工具类做布局/间距/文字/状态色。
- `el-table` 设置 `style="width: 100%"`。
- `.app-container` 设 `min-height: calc(100vh - 80px)`。
- `<style scoped>` 仅用于覆盖 Element UI 内部样式等 Tailwind 覆盖不了的场景。

## 待确认 / 后置项

1. **二级分类查询接口**：待用户确认接口路径/参数/返回字段，替换 `selectSecondCategory` 中的占位调用。
2. **DisplayType 枚举**：当前先放默认占位（1=图文列表/2=图标网格/3=大图轮播），具体取值含义待产品确认后调整。
3. **返回结构对齐**：用户后续改后端，使 GetList 返回 `{ totalCount, data }` 且整体走 `{ m, e, d:{bizCode,msg,data} }`。
