# 新版组织架构 设计文档

- 日期：2026-08-13
- 参考实现：`/Users/litian.phil/mc/crm/crm.permission/src/views/organization`
- 目标项目：`/Users/litian.phil/mc/h5/mc.mpuser.pmsn`
- 范围：组织架构树主页 + 项目组管理页，与旧版 `/organization/list` 长期并存，无替换计划

## 1. 背景与目标

crm.permission 已实现新版组织架构（左侧组织树 + 右侧成员管理 + 项目组管理页），使用 element-plus + remoteApp(JDTable/JDForm/JDModal) 子应用。本目标项目 mc.mpuser.pmsn 为 Vue 2 + element-ui 2.13.2 技术栈，无 JDTable/JDForm 子应用，需将 crm.permission 的功能等价迁移到本项目技术栈，并在新的路由路径下暴露，旧版保留不动。

关键约束：
- 后端 v2 接口已上线，路径与 crm.permission 一致，直接复用。
- 项目组管理复用 crm.permission 的 BusinessPool 接口。
- 关联项目选项数据复用 crm.permission 的 ProjectReq.requestGetProjectList。
- 表格/表单/弹窗用 element-ui 2 原生组件，不引入 JDTable/JDForm/JDModal/JDHooks。
- 用户选择器迁移到 element-ui 2，保留左右双面板 + 搜索 + 滚动加载交互。
- 权限点复用现有 `OrganizationEdit`。
- 菜单由用户后台自行配置，本设计仅暴露两个路由路径。

## 2. 目录结构与文件清单

```
src/
  api/
    organizationV2/
      organization.js         # 8 个 v2 接口 + OrganizationType 枚举
      businessPool.js         # 5 个 BusinessPool 接口 + BusinessType 枚举
      project.js              # requestGetProjectList（关联项目下拉）
      account.js              # requestGetPageUser（用户选择器用，若现有 api/account 无可复用）
  components/
    roleSelector/
      index.vue               # 用户多选弹窗（element-ui 2）
  views/
    organizationV2/
      index.vue               # 组织架构树主页 → /organization/new
      components/
        organization-form.vue # 新增/编辑组织抽屉
      data.config.js          # 成员表格列定义
    groupV2/
      index.vue               # 项目组管理页 → /organization/group
      components/
        GroupAdd.vue          # 新增/编辑项目组弹窗
        DescriptionModal.vue  # 使用情况弹窗
      data.config.js          # 表格列定义
  router/modules/
    organizationV2.js         # 新增路由模块
```

旧版 `views/organization/list.vue`、`api/organization/organization.js`、`router/modules/organization.js` 保留不动。

## 3. 组织架构树主页（`views/organizationV2/index.vue`）

### 布局
左右两栏。
- 左栏 292px：标题「组织架构」+ 搜索框 + 「+」按钮（仅 `organizationData` 为空时显示，用于新增根集团）+ el-tree（lazy 懒加载）+ 底部「X个集团, Y个项目」统计。
- 右栏 flex:1：当前选中组织详情 + 成员表格。

### el-tree
- `node-key="id"`、`lazy`、`:load="load"`、`:props="{ children:'children', label:'label', isLeaf:'isLeaf' }"`、`:expand-on-click-node="false"`。
- 节点模板：行内名称（按 level 加 `level-1/2/3` 图标样式）+ 两个 dropdown 图标按钮（添加 / 操作）。
  - 添加 dropdown：项目、分组两项（`handleAddProject` / `handleAddGroup`）。
  - 操作 dropdown：删除（`handleDelete`）。
  - 显隐规则：`data.level < 3` 显示「添加」按钮；`data.level >= 3`（项目、商户）隐藏「添加」。删除按钮始终显示。
- 节点点击 `handleNodeClick`：更新 `currentOrganization`、`currentOrganizationId`；若 `hasChild && !node.expanded` 则 `node.expand()`。
- 搜索：`watch(searchValue)` + 防抖 500ms → `loadOrganizationData(keyword)`。

### 层级定义（OrganizationType）
- 1 = GROUP 集团（level-1，根）
- 2 = PROJECT_GROUP 项目组（level-2）
- 3 = PROJECT 项目（level-3，叶子，无添加按钮）
- 4 = MERCHANT 商户（level-4，叶子，无添加按钮）

### 右栏详情
- 头部：组织名 + 「编辑」按钮（`handleEditOrganization`，按 `currentOrganization.type` 设置 `formType`，打开抽屉）。
- 信息行：组织编码（label 动态：集团编码/项目组编码/项目编码/商户编码）+ 描述。
- 成员表格：复用现有 `Pagination` 组件 + `el-table`，调 `requestPostOrganizationGetBindUsers({ id, pageIndex, pageSize })`。
  - 列：昵称 nickName、账号 accountNo、管理组织 manageableOrganizationList.join、角色 roleNameList.join、操作（移除成员）。
  - 工具栏：「添加成员」按钮 → 打开 `roleSelector`，确认后 `requestPostOrganizationBindUsers`，成功后 `reload`。

### 删除/保存后刷新（沿用 crm.permission `loadData` 逻辑）
- 定位 `currentNode.parent`，若 `parentNode.level > 0`：`parentNode.loaded = false` → 重新 `load(parentNode, newChildren => treeRef.updateKeyChildren(parentNode.data.id, newChildren))`。
- 最后 `loadOrganizationCount()` 刷新统计。

### 权限
新增/编辑/删除按钮包 `v-if="checkPermission('OrganizationEdit')"`。

## 4. 组织表单抽屉（`organization-form.vue`）

### 形态
`el-drawer`，宽度 500px，标题动态：「新增/编辑 + 类型名 + 信息」。

### Props
- `visible: boolean`（.sync）
- `isEdit: boolean`
- `type: OrganizationType`
- `parentId?: number`
- `initialData?: { id, name, orgCode, desc, type }`

### 字段（element-ui 2 `el-form`，label-width 100px）
1. 名称 — label 动态：集团名称/项目组名称/项目名称/商户名称；required；max 50。
2. 编码 — label 动态：集团编码/项目组编码/项目编码/商户编码；required；正则 `/^[A-Za-z0-9]+$/`；编辑时禁用。
3. 描述 — textarea。
4. 操作区（绝对定位底部右对齐）：取消 / 确定。

### 提交流程
1. `formEl.validate()`。
2. `await requestPostOrganizationAddOrUpdate(form)`（form 含 `id?` / `parentId?` / `type` / `name` / `orgCode` / `desc`）。
3. `ElMessage.success('组织信息保存成功')` → `resetForm()` → `emit('update:visible', false)` → `emit('submit', form)`。
4. 失败：静默，保留抽屉打开，由拦截器统一弹错。

### watch
- `watch(() => props.visible)` 为 true 时：`isEdit && initialData` 则 `Object.assign(form, initialData)`；否则重置为 `{ parentId, name:'', orgCode:'', desc:'', type }`。

### 调用方
`:visible.sync="showForm"` `:type="formType"` `:is-edit="isEditMode"` `:initial-data="currentOrganization"` `:parent-id="currentOrganizationId"` `@submit="loadData"`。

## 5. 用户选择器（`components/roleSelector/index.vue`）

### 形态
`el-dialog`，宽度 1000px，标题「选择人员」，`:close-on-click-modal="false"`。

### Props
- `show: boolean`（.sync）
- `defaultSelectedIds: number[]`
- `maxSelectCount: number = 100`
- `roleId?: string`（保留入参，本期不用于过滤）

### Emits
`update:show`、`confirm({ userIds, users })`、`cancel`。

### 布局
左右两面板 + 中间分割线 + 底部按钮。
- 左面板：标题「人员」+ 搜索框（el-input + suffix 搜索图标）+ 全选 checkbox（含 indeterminate 半选态）+ 用户列表（滚动加载）。
- 中间：圆形 → 按钮（仅装饰，禁用态由 `selectedUserIds.length === 0` 控制）。
- 右面板：标题「已选：人员 N」+「清空」按钮 + 限制提示「最多只能选择 100 项」+ 已选列表（头像 + 名字 + 移除）。
- 底部：取消 / 确定。

### 用户列表项
checkbox + 头像（el-avatar 32px，无图取 name 首字）+ 名字；点击行 toggle 选中；选中态高亮 `#ecf5ff` + 名字 `#409eff`。

### 数据加载
- `loadUserList(isLoadMore)`：调 `requestGetPageUser({ keyWord, pageIndex, pageSize: 200 })`。
- 首次/搜索：重置 `currentPage=1`、`hasMore=true`、`userList=newUsers`。
- 加载更多：`userList = [...userList, ...newUsers]`。
- `hasMore = newUsers.length === pageSize`。
- 字段映射：`id = user.id || userId`、`name = nickName || name || userName`、`avatar`、`department`。

### 滚动加载
`@scroll` 监听列表容器，距底 < 50px 且非加载中且有更多 → `currentPage++` → `loadUserList(true)`。

### 搜索
`@input` + 防抖 300ms → `loadUserList(false)`。防抖用 lodash 或手写 `setTimeout`。

### 全选
computed get 判断当前列表是否全在已选；set true 时把当前列表中未选的逐个加入（受 `maxSelectCount` 限制，超限 `ElMessage.warning`）；set false 时从已选中移除当前列表所有项。

### 接口来源
优先复用现有 `api/account/account.js` 中的用户分页接口；若字段签名一致直接 import，否则在 `api/organizationV2/account.js` 新建 `requestGetPageUser`。实现阶段先 grep 现有 account 接口确认。

### 确认/取消
- 确认：emit `confirm({ userIds, users })` → 关闭弹窗。
- 取消：恢复 `selectedUserIds = [...defaultSelectedIds]`、清空 `searchKeyword` → emit `cancel` → 关闭。

## 6. 项目组管理页（`views/groupV2/index.vue`）

### 形态
顶部标题「项目组管理」+ 搜索表单 + 操作按钮 + 表格 + 分页。

### 顶部搜索区（element-ui 2 `el-form inline`）
- 关键字 input（placeholder：请输入项目组ID、项目组名称搜索）。
- 包含项目 select（options 暂留空，待后端确认；若后端无该筛选，可先不渲染）。
- 搜索 / 重置按钮。

### 操作栏
「创建项目组」按钮（`v-if="checkPermission('OrganizationEdit')"`）→ `handleAdd`（清空 `currentGroupInfo`，打开 `GroupAdd` 弹窗）。

### 表格列（`data.config.js` 导出 `groupTableColumns`）
| 列 | prop | 宽 | 备注 |
|---|---|---|---|
| 项目组名称 | name | min 160 | — |
| 项目组编码 | code | 120 | — |
| 关联项目 | project | min 160 | formatter：`row.relatedProjectNameList.join(',')` |
| 使用情况 | usage | 100 | 点击「查看」→ `handleViewUsage(row)` |
| 操作 | action | 120 fixed right | list: [{ label:'编辑', type:'primary', key:'edit' }] |

### 操作按钮点击 `handleBtnClick({ item, row })`
- `item.key === 'edit'` → `handleEdit(row.id)`：调 `requestGetBusinessPoolDetail(id)` → 填 `currentGroupInfo` → 打开 `GroupAdd` 弹窗。
- 本期不在操作列做删除（与 crm.permission 一致）。

### 使用情况弹窗
`handleViewUsage(row)` → `requestGetBusinessPoolUsageDescriptions(row.id)` → 填 `descriptionModalData` → 打开 `DescriptionModal`。

### 分页
复用现有 `Pagination` 组件，`total / page / limit` 双向，`@pagination` 触发 `getPageList`。

### 列表加载 `getPageList()`
- 调 `requestPostBusinessPoolPage({ pageIndex, pageSize, keyword, projectIdList })`。
- 响应按 `{ d }` 结构取数据：`res.d.list` / `res.d.total`。若实际返回结构不同，在 api 层归一。
- 搜索字段：`keyword` 来自搜索区；`projectIdList` 暂不传。

## 7. GroupAdd 表单弹窗（`views/groupV2/components/GroupAdd.vue`）

### 形态
`el-dialog`，宽度 500px，标题动态：`groupInfo.id ? '编辑项目组' : '新增项目组'`，`:close-on-click-modal="false"`。

### Props
- `show: boolean`（.sync）
- `groupInfo: Object`（默认 `{}`）

### Emits
`update:show`、`refresh`。

### 字段（element-ui 2 `el-form`，label-width 100px）
1. 项目组名称 — `name`，input，required，max 50。
2. 项目组编码 — `code`，input，required，max 50，字母数字正则；编辑时禁用。
3. 关联项目 — `projectIdList`，`el-select multiple filterable`，options 来自 `projectList`。
4. 描述 — `description`，textarea，rows 4，max 500。

### 数据加载
`watch(() => props.show)` 为 true 时 → `fetchProjectList()`：调 `requestGetProjectList({ pageNum:1, pageSize:1000 })`，映射为 `{ label: name, value: id }`。

### 校验 rules
- name：required + max 50。
- code：required + `/^[A-Za-z0-9]+$/` + max 50。
- projectIdList：非必填。

### 提交流程 `handleAddGroup`
1. `formEl.validate()`。
2. 组装 `submitData = { ...data, id: groupInfo.id || undefined }`。
3. `await requestPostBusinessPoolAddOrUpdate(submitData)`。
4. `Message.success(\`项目组${groupInfo.id ? '更新' : '新增'}成功\`)`（`Message` from `element-ui`）。
5. 关闭弹窗 → `$nextTick` 后 `emit('refresh')` 触发列表刷新。
6. 失败：`Message.error('保存项目组失败，请稍后重试')`，保留弹窗。

### 取消
`emit('update:show', false)`，不 reset 表单（下次打开时 `groupInfo` 变更触发 form 重置）。

### 关键修正
- crm.permission 用 `JDForm` + `useForm` + schema 配置；本方案按指示用 element-ui 2 原生 `el-form` + 直接写 template 字段。`data.config.js` 只保留表格列定义。
- `createMessage` 替换为 `Message` from `element-ui`。

## 8. DescriptionModal 使用情况弹窗

### 形态
`el-dialog`，宽度 800px，标题「使用情况」，无底部按钮。

### Props
- `visible: boolean`（.sync）
- `modalData: Object`（默认 `{}`，结构 `{ dataSource: [] }`）

### 表格列（固定写死）
| 列 | prop | 宽 |
|---|---|---|
| 应用 | application | — |
| 功能 | function | 200 |
| 实例编码 | instanceCode | 150 |
| 使用时间 | usageTime | 180 |

### 数据源
`dataSource` ref，初始示例一条。`watch(() => props.modalData, { immediate: true })`：若 `newVal.dataSource` 存在则覆盖。

### 关闭
`el-dialog` 默认行为，点 X 或遮罩关闭。

## 9. API 层（`api/organizationV2/`）

统一用 `request` from `@/utils/request`，baseURL 走 `VUE_APP_PMSNAPI` → `/pmsnapi` → 代理 `https://mp-t.mallcoo.cn/api/pmsn/`。

### `organization.js`
```js
import { request } from '@/utils/request'

export const OrganizationType = { GROUP: 1, PROJECT_GROUP: 2, PROJECT: 3, MERCHANT: 4 }

requestPostOrganizationAddOrUpdate(data)    // POST /api/pmsn/organization/v2/addOrUpdate
requestPostOrganizationDelete(id)           // POST /api/pmsn/organization/v2/delete { id }
requestGetOrganizationList(keyword)         // POST /api/pmsn/organization/v2/getList { keyword }
requestGetOrganizationListByParentId(parentId)  // POST /api/pmsn/organization/v2/getListByParentId { id }
requestPostOrganizationBindUsers(data)      // POST /api/pmsn/organization/v2/bindUsers { organizationId, userIds }
requestPostOrganizationGetBindUsers(data)   // POST /api/pmsn/organization/v2/getBindUsers { id, pageIndex, pageSize }
requestPostOrganizationGetCount()           // POST /api/pmsn/organization/v2/getCount
requestPostOrganizationRemoveUserFromOrganization(data)  // POST /api/pmsn/organization/v2/removeUserFromOrganization
```

### `businessPool.js`
```js
export const BusinessType = { UNCONFIGURED: 0, MEMBER_POOL: 1, POINT_POOL: 2, MEMBER_POINT_POOL: 3 }

requestPostBusinessPoolAddOrUpdate(data)        // POST /api/pmsn/app/userBusinessPool/addOrUpdate
requestGetBusinessPoolDetail(id)                // POST /api/pmsn/app/userBusinessPool/getDetail { id }
requestPostBusinessPoolPage(params)             // POST /api/pmsn/app/userBusinessPool/getPage
requestGetBusinessPoolUsageDescription(id)      // POST /api/pmsn/app/userBusinessPool/getUsageDescription
requestGetBusinessPoolUsageDescriptions(id)     // POST /api/pmsn/app/userBusinessPool/getUsageDescriptions
```

### `project.js`
```js
requestGetProjectList(data)   // URL 以 crm.permission apis/project/index.ts 为准；实现阶段先 Read 该文件确认 URL
```

### `account.js`
优先复用现有 `api/account/account.js` 用户分页接口；若字段签名一致直接 import，否则新建 `requestGetPageUser`。实现阶段先 grep 现有 account 接口确认。

### 响应解包
现有 `request` 拦截器按 `{ d, m, c }` 结构处理。后端 v2 / BusinessPool 接口若返回同结构则直接 `res.d`；若不一致在调用处适配。**先按 `{ d }` 结构编写**，联调时校验。

## 10. 路由配置（`router/modules/organizationV2.js`）

新建文件，不动现有 `router/modules/organization.js`。

```js
import Layout from "@/layout";

const organizationV2 = [
  {
    path: "/organization",
    component: Layout,
    children: [
      {
        path: "/organization/new",
        name: "organizationV2Index",
        component: () => import("@/views/organizationV2/index"),
        meta: {
          title: "组织架构",
          icon: "dashboard",
          PermissionName: "OrganizationV2List",
          activeMenu: "organizationV2Index",
        },
      },
      {
        path: "/organization/group",
        name: "groupV2Index",
        component: () => import("@/views/groupV2/index"),
        meta: {
          title: "项目组管理",
          icon: "dashboard",
          PermissionName: "GroupV2List",
          activeMenu: "groupV2Index",
        },
      },
    ],
  },
];

export default organizationV2;
```

### 注意点
1. 旧 `organization.js` 已注册 `/organization` 父级 + `/organization/list` 子级。新模块同样用 `/organization` 父级，仅暴露 `/organization/new` 和 `/organization/group`，不与 `/organization/list` 冲突。
2. 在 `router/index.js` 的 `modules` 数组里 import `organizationV2.js` 并加入。实现阶段先读 `router/index.js` 确认写法。
3. **不设 `redirect`**，避免与旧模块的 `redirect: "/organization/list"` 冲突。用户访问 `/organization` 仍跳旧版 `/organization/list`；新版通过 `/organization/new` 与 `/organization/group` 直接访问。
4. 菜单由后台配置，路由 `name`/`PermissionName`/`activeMenu` 已定义便于挂接。

## 11. 错误处理、测试与上线

### 错误处理
- API 错误：现有 `request_fn.js` 拦截器统一弹错，业务层不再 try/catch 弹错，仅控制 loading 与弹窗开关。
- 业务失败静默保留：表单提交失败时 `validate` throw / 接口 reject 后，抽屉/弹窗保持打开。
- 删除/绑定成员等敏感操作前置 `ElMessageBox.confirm`/`$confirm` 二次确认。
- 树懒加载失败 `resolve([])` 兜底，避免节点卡死。

### 测试策略（无单测框架，依赖手测）
启动 `npm run dev`，逐项手测：
- 树页：根节点加载、搜索、点击展开、添加集团/项目组/项目、编辑、删除、刷新子节点、底部统计。
- 右栏：组织详情字段动态 label、成员表格分页、添加成员（选择器搜索/全选/滚动加载/确认/取消）、移除成员。
- 项目组页：列表分页、搜索、创建项目组（含关联项目多选）、编辑、使用情况弹窗。
- 4 层组织：集团 → 项目组 → 项目 → 商户，level 判断与按钮显隐。

### 上线/灰度
- 新版与旧版并存，菜单后台配置后才对外可见，可灰度开放。
- 无破坏性改动，无数据库迁移、无构建配置变更。
- 回滚：菜单后台移除新版入口即对用户不可见；代码侧删除 `organizationV2.js` 路由模块即可彻底回滚。
