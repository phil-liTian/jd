# 会员权益管理 后台前端 交付文档（mp.custom）

> 交付日期：2026-07-10
> 对应计划：`docs/superpowers/plans/2026-07-10-member-rights-admin.md`
> 设计规格：`docs/superpowers/specs/2026-07-10-member-rights-management-design.md`
> 技术栈：Vue 2 + Element UI + Axios + Vue Router + Tailwind CSS

---

## 一、交付概览

为新天地 V3 后台实现「会员权益管理」模块，共 4 个页面 + 1 组 API 封装 + 4 条路由，全部完成并通过本地 `npm run dev` 编译验证（`DONE Compiled successfully`）。

| 类型 | 文件 | 说明 |
|------|------|------|
| API | `src/api/xtd3-rights-api.js` | 9 个后台接口封装 |
| 页面 | `src/views/custom/xtd/rights/list.vue` | 会员权益列表页（筛选 + 分类/全局配置入口 + 状态切换） |
| 页面 | `src/views/custom/xtd/rights/edit.vue` | 权益新增/编辑页（表单 + 卡级图片动态区 + 会员优惠联动） |
| 页面 | `src/views/custom/xtd/rights/category.vue` | 权益分类维护页（CRUD + 启停 + icon 上传） |
| 页面 | `src/views/custom/xtd/rights/globalConfig.vue` | 全局配置-卡级背景图页（一键保存） |
| 路由 | `src/router/modules/xtd.js` | 追加 4 条路由 |

---

## 二、页面路由

均挂在 `/a/custom/xtd` 节点下，`activeMenu` 统一指向列表页 `XTD3RightsList`。路由为 `history` 模式，商场上下文经 query 参数 `mallID` 传入。

| 路径 | 路由名 | 页面 | 菜单标题 |
|------|--------|------|----------|
| `/a/custom/xtd/rightsList` | `XTD3RightsList` | list.vue | 会员权益 |
| `/a/custom/xtd/rightsEdit` | `XTD3RightsEdit` | edit.vue | 权益编辑 |
| `/a/custom/xtd/rightsCategory` | `XTD3RightsCategory` | category.vue | 权益分类 |
| `/a/custom/xtd/rightsGlobalConfig` | `XTD3RightsGlobalConfig` | globalConfig.vue | 全局配置 |

页面跳转统一透传 `this.$route.query`（保留 MallID 等上下文）；编辑页通过 `query.id` 区分新增/编辑。

**完整访问链接（测试环境示例，mallID=10232）：**

| 页面 | 链接 |
|------|------|
| 会员权益列表 | `https://mp-t.mallcoo.cn/a/custom/xtd/rightsList?mallID=10232` |
| 权益分类维护 | `https://mp-t.mallcoo.cn/a/custom/xtd/rightsCategory?mallID=10232` |
| 全局配置-卡级背景图 | `https://mp-t.mallcoo.cn/a/custom/xtd/rightsGlobalConfig?mallID=10232` |
| 权益新增 | `https://mp-t.mallcoo.cn/a/custom/xtd/rightsEdit?mallID=10232` |
| 权益编辑（带 id） | `https://mp-t.mallcoo.cn/a/custom/xtd/rightsEdit?mallID=10232&id={权益ID}` |

> query 参数名为 `mallID`（大小写敏感，见 `permission.js:54`）。建议统一从列表页进入，分类/全局配置/新增/编辑均由列表页跳转并自动透传 `mallID`。

---

## 三、API 接口清单

base = `process.env.VUE_APP_CustomV3`（各环境均为 `/api/customv3`），`MallID` 由 `request_fn.js` 拦截器自动注入，前端不手传。

| 函数 | 方法 | URL | 用途 |
|------|------|-----|------|
| `queryCategoryList` | POST | `/Xtd3RightsCategory/QueryList` | 分类列表 |
| `saveCategory` | POST | `/Xtd3RightsCategory/Save` | 新增/编辑分类 |
| `changeCategoryStatus` | POST | `/Xtd3RightsCategory/ChangeStatus` | 分类启停 |
| `deleteCategory` | POST | `/Xtd3RightsCategory/Delete` | 分类删除 |
| `queryRightsPage` | POST | `/Xtd3Rights/QueryPage` | 权益分页查询 |
| `saveRights` | POST | `/Xtd3Rights/Save` | 新增/编辑权益 |
| `changeRightsStatus` | POST | `/Xtd3Rights/ChangeStatus` | 权益启停 |
| `getRights` | POST | `/Xtd3Rights/Get` | 权益详情回显 |
| `getCardLevelBg` | POST | `/Xtd3CardLevelBg/Get` | 卡级背景图回显 |
| `saveCardLevelBg` | POST | `/Xtd3CardLevelBg/Save` | 卡级背景图保存 |

> 注：函数共 10 个（含 `queryRightsPage`），对应计划中「9 个后台接口」的口径为「分类 4 + 权益 4 + 全局配置 2」按业务模块计。

**统一响应约定**：成功判断 `res.d && res.d.bizCode === 1`，取数 `res.d.data`；失败提示 `res.d.msg`。禁止 `res.d.data || res.d` fallback。

---

## 四、权限点（4 个，与后端一致）

模板中通过全局注入的 `checkPermission('XXX')` 控制按钮/操作可见性。

| 权限点 | 作用范围 |
|--------|----------|
| `XTD3RightsView` | 模块查看（菜单/列表可见） |
| `XTD3RightsManage` | 权益新增/编辑/启停 |
| `XTD3RightsCategoryManage` | 分类新增/编辑/删除/启停 |
| `XTD3RightsGlobalConfigManage` | 全局配置保存 |

---

## 五、关键字段约定（含与计划模板不符、按实际修正处）

实现时核对了计划中标注「以实际为准」的两个确认点，并做了修正：

### 1. 卡级下拉字段：`Code` / `Title`（非 `code` / `title`）

- `getMemberCardConfig`（`src/api/common.js:322`）返回项为 **PascalCase** 字段：`ID` / `Title` / `Code` / `CardLevel` 等。
- 核对后端 `MemberCardConfigModel` 确认：权益表存的 `CardLevelID` 对应卡级的 **`code`**（JSON `Code`）。
- 故 `list.vue`、`edit.vue` 的卡级下拉统一使用 `value=c.Code`、`label=c.Title`；列表页 `cardLevelTags` 用 `cardLevels.find(x => x.Code === code).Title` 转中文名。

### 2. 卡级图片上传：`:value` 绑定（非 `v-model`）

- `customUploadV2`（组件名 `custom-upload`）内部通过 `this.value[this.fKey] = res.path` **原地修改传入对象**（引用），不依赖 `input` 事件回传。
- 在 `edit.vue` 卡级-图片动态区（`v-for` 循环）中，对迭代别名 `item` 用 `v-model` 会触发 vue-loader 编译错误（"binding v-model directly to a v-for iteration alias"）。
- 已改用 `:value="item"` 绑定对象引用，组件原地写入 `item.Image` 即可生效。
- 其余非循环场景（分类 icon、卡级背景图）仍用 `v-model` + `fKey`，无此问题。

### 3. 会员优惠选择：`detail33` 组件

- `detailType=33`，`@selectDetailHandle` 回调取 `select.ID` / `select.Name`（已核对 `Preferential.vue` 用法确认）。
- 仅当权益 `Type=2`（月月领券）时展示并要求必填；`Type=1`（海报）时置空并不提交。

### 4. `customUpload` 各处 `fKey`

| 使用场景 | fKey | 绑定对象字段 |
|----------|------|--------------|
| 分类 icon | `icon` | `form.icon` |
| 卡级图片（编辑页） | `Image` | `item.Image` |
| 卡级背景图（全局配置） | `backgroundImage` | `row.backgroundImage` |

---

## 六、各页面提交请求字段（与后端 `@JsonProperty` 对齐）

**分类 Save**：`{ id, name, icon, sort, status }`
**分类 ChangeStatus / Delete**：`{ ID, Status }` / `{ ID }`
**权益 QueryPage**：`{ Name, Status, DisplayType, CardLevelID, CategoryID, PageIndex, PageSize }`
**权益 Save**：`{ ID, Name, Status, DisplayType, StartTime, EndTime, Weight, Type, RedirectUrl, CategoryID, MemberPromotionID, CardLevels:[{ CardLevelID, Image }] }`
**权益 ChangeStatus**：`{ ID, Status }`
**权益 Get**：`{ ID }`，回显映射后端 `id/name/status/displayType/startTime/endTime/weight/type/redirectUrl/categoryID/memberPromotionID/cardLevels[{cardLevelID,image}]`
**卡级背景图 Save**：`{ List:[{ CardLevelID, BackgroundImage }] }`

---

## 七、验证结果

- **编译**：`npm run dev` → `DONE Compiled successfully`；样式改造后 `vue-cli-service build` → `DONE Build complete`（0 error）。
- **发现并修复**：
  1. 编辑页 `v-model` 绑定 v-for 别名的编译错误（见五-2）。
  2. **样式修正**：初版误用了 Tailwind 工具类（`flex`/`items-center`/`gap-3`/`text-gray-400` 等），但**项目未集成 Tailwind**（无 `tailwind.config.js`、无依赖），导致类名全部失效、布局塌陷。已按项目约定（Element UI + scoped CSS）重写全部 4 页，命名对齐 `gh/pet` 模块（`entry-card`/`entry-icon`/`list-header`/`header-title`/`header-actions`/`form-tip` 等），详见第九节。

### 待人工联调（headless 环境无法执行，需浏览器 + 后端 9 接口联通后验证）

1. 权限点生效：无 `XTD3RightsView` 用户看不到菜单/按钮。
2. 4 个页面路由可访问、无白屏、无控制台报错。
3. 分类 CRUD 全流程（含 icon 上传）。
4. 权益新增 + 编辑回显（含卡级-图片列表回填）。
5. 列表 5 项筛选 + 状态切换。
6. 全局配置卡级列表加载 + 背景图上传 + 一键保存 + 刷新回显。

---

## 八、路由配置汇总

4 条路由追加在 `src/router/modules/xtd.js` 第一个 `children` 数组（`path: "/a/custom/xtd"` 节点下），紧跟在原 `inviteNewRecord` 路由之后。除列表页外，其余 3 页 `activeMenu` 均指向 `XTD3RightsList`，保证子页面激活时菜单高亮停留在「会员权益」。

```javascript
{
  path: "rightsList",
  component: () => import("@/views/custom/xtd/rights/list.vue"),
  name: "XTD3RightsList",
  meta: { title: "会员权益", icon: "custom", affix: true, mall: true }
},
{
  path: "rightsEdit",
  component: () => import("@/views/custom/xtd/rights/edit.vue"),
  name: "XTD3RightsEdit",
  meta: { title: "权益编辑", icon: "custom", affix: true, mall: true, activeMenu: "XTD3RightsList" }
},
{
  path: "rightsCategory",
  component: () => import("@/views/custom/xtd/rights/category.vue"),
  name: "XTD3RightsCategory",
  meta: { title: "权益分类", icon: "custom", affix: true, mall: true, activeMenu: "XTD3RightsList" }
},
{
  path: "rightsGlobalConfig",
  component: () => import("@/views/custom/xtd/rights/globalConfig.vue"),
  name: "XTD3RightsGlobalConfig",
  meta: { title: "全局配置", icon: "custom", affix: true, mall: true, activeMenu: "XTD3RightsList" }
},
```

**meta 字段说明：**

| 字段 | 值 | 含义 |
|------|-----|------|
| `title` | 会员权益 / 权益编辑 / 权益分类 / 全局配置 | 菜单与面包屑标题 |
| `icon` | `custom` | 菜单图标 |
| `affix` | `true` | 固定标签页 |
| `mall` | `true` | 需商场上下文（MallID） |
| `activeMenu` | `XTD3RightsList` | 子页面激活时高亮的菜单项（仅 3 个子页配置） |

**页面跳转关系：**

```
rightsList（列表 · 入口）
├── 操作区按钮「新增权益」 → rightsEdit（无 id）
├── 操作区按钮「权益分类」 → rightsCategory
├── 操作区按钮「全局配置」 → rightsGlobalConfig
└── 行操作「编辑」         → rightsEdit（query.id=行ID）

rightsEdit / rightsCategory / rightsGlobalConfig
└── 「返回列表」 → rightsList

所有跳转透传 this.$route.query（保留 MallID 等上下文）。
```

---

## 九、样式规范（与 xtd / baoanhuaqiang 模块对齐）

项目**未集成 Tailwind CSS**。4 个页面统一采用 xtd 模块主流约定 —— **全局 `mg-box` 布局骨架 + `customTableV2` 列表组件 + Element UI 默认配色**，与同模块 `donationProjectList`、`baoanhuaqiang/ownerManagement` 等页面完全一致，**不引入任何自定义主题/配色文件**。

**页面骨架（全局 `common.scss` 提供）：**

```
app-container
└── mg-box                白底卡片容器（min-height: calc(100vh - 80px)）
    ├── mg-tit-bar        顶部标题栏，标题取 $route.meta.title；右侧 .text-btn.act 返回按钮
    └── mg-con-box        内容区
        ├── mg-search-box   搜索表单区（列表页，由 customTableV2 提供）
        ├── mg-operation-box 操作按钮区（新增/入口/保存等）
        ├── mg-result-box    表格区
        └── mg-pagination-box 分页区（列表页，由 customTableV2 提供）
    └── mg-edit-box       表单编辑区（编辑页）
```

**列表页（list.vue）用 `customTableV2` 组件：**

- `v-model="searchData"` 绑定查询条件，`:SearchFun="getList"` 提供数据源，`:PageSize="20"`。
- 三个具名 slot：`#SearchContent`（搜索表单）、`#ActionBtn`（操作按钮，含"新增权益/权益分类/全局配置"三个入口）、`#TableContent`（表格列）。
- `getList(params)` 需返回 `{ m:1, d:{ data:{ data:[], totalCount:0 } } }` 结构；分页由组件内部管理，翻页/查询自动回调。
- 状态变更后调用 `this.$refs.customTab.getList(1)` 刷新。

**通用类约定：**

| 类名 | 用途 | 来源 |
|------|------|------|
| `.mg-box` / `.mg-tit-bar` / `.mg-con-box` / `.mg-edit-box` / `.mg-operation-box` / `.mg-result-box` | 页面骨架 | 全局 `common.scss` |
| `.text-btn` + `.act` | 标题栏右侧文字按钮（返回列表） | 全局 `common.scss` |
| `.form-tip` | 表单字段下方灰色提示 | 页面 scoped，`font-size:12px; color:#909399` |
| `.btn-danger` | 删除类文字按钮 | 页面 scoped，`color:#f56c6c` |
| `.text-muted` | 空值占位（"无"/"未配置"） | 页面 scoped，`color:#909399; font-size:13px` |
| `.card-level-tag` / `.icon-thumb` / `.preview-img` | tier 徽章 / 缩略图 / 预览图 | 页面 scoped |

**状态色**（Element UI 默认）：启用/成功 `#67c23a`、停用/信息 `#909399`、危险/删除 `#f56c6c`、主色 `#409eff`。启停状态用 `<el-tag :type="status===1?'success':'info'">` 渲染。

**说明：** 早前尝试过独立入口卡片区与自定义 `rights-theme.css`（墨黑+鎏金 / 命名空间主题），现已**全部移除**，回归 xtd 模块统一风格，各页 scoped 样式仅保留少量业务专属类。
