# 新版组织架构 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在 mc.mpuser.pmsn（Vue 2 + element-ui 2.13.2）中新增组织架构树主页与项目组管理页，与旧版 `/organization/list` 并存，后端复用 crm.permission 已上线的 v2 接口。

**Architecture:** 顶级独立目录 `views/organizationV2`、`views/groupV2`、`api/organizationV2`，新增路由模块 `router/modules/organizationV2.js`，旧版零侵入。表格用 element-ui 2 原生 `el-table` + 现有 `Pagination` 组件，表单/弹窗用 `el-form`/`el-dialog`/`el-drawer`。用户选择器迁移自 crm.permission 的 roleSelector，element-plus → element-ui 2。

**Tech Stack:** Vue 2.6.12、element-ui 2.13.2、vue-router 3.4.3、axios 0.19.2、vuex 3.5.1、SCSS。无单测框架，验证依赖手测 + 浏览器控制台。

## Global Constraints

- 所有回答与代码注释使用中文（自然语言部分），代码标识符保持英文。
- 不得执行 `git commit`、`git push`（用户规则）；每个 Task 末尾的 commit 步骤改为「请用户自行执行」。
- element-ui 2 组件属性用 `.sync` 修饰符而非 `v-model:propName`。
- API 请求统一用 `request` from `@/utils/request`，baseURL 走 `VUE_APP_PMSNAPI`。
- 响应解包：拦截器返回 `{ d, m, e }` 结构，业务层 `res.d` 取数据。`m === 1` 为成功。
- 权限校验：`this.checkPermission('OrganizationEdit')` 返回布尔（已通过 `Vue.prototype.checkPermission` 全局注入）。
- `Pagination`、`EmptyArea`、`LoadingArea` 已在 `main.js` 全局注册，模板中可直接使用，无需 import。
- `el-avatar`、`el-transfer` 等 element-ui 2 组件可直接使用。
- 路径暴露：`/organization/new`（树主页）、`/organization/group`（项目组管理页）。
- 路由 `name`：`organizationV2Index`、`groupV2Index`（避免与旧版 `organizationList` 冲突）。
- 新模块不设 `redirect`，避免与旧模块 `redirect: "/organization/list"` 冲突。
- 4 层组织：集团（1，根）/ 项目组（2）/ 项目（3）/ 商户（4，叶子）。
- 树节点添加按钮显隐：`data.level < 3` 显示；项目、商户不能添加子节点。
- 删除按钮：所有节点都显示。
- 表单提交失败时保留弹窗打开状态，由拦截器统一弹错。

---

## File Structure

### 新增文件

**API 层**
- `src/api/organizationV2/organization.js` — 8 个 v2 组织接口 + `OrganizationType` 枚举
- `src/api/organizationV2/businessPool.js` — 5 个 BusinessPool 接口 + `BusinessType` 枚举
- `src/api/organizationV2/project.js` — `requestGetProjectList` 关联项目下拉
- `src/api/organizationV2/account.js` — `requestGetPageUser` 用户选择器分页

**组件**
- `src/components/roleSelector/index.vue` — 用户多选弹窗（element-ui 2）

**视图 - 组织架构树主页**
- `src/views/organizationV2/index.vue` — 主页
- `src/views/organizationV2/components/organization-form.vue` — 新增/编辑抽屉
- `src/views/organizationV2/data.config.js` — 成员表格列定义

**视图 - 项目组管理页**
- `src/views/groupV2/index.vue` — 主页
- `src/views/groupV2/components/GroupAdd.vue` — 新增/编辑弹窗
- `src/views/groupV2/components/DescriptionModal.vue` — 使用情况弹窗
- `src/views/groupV2/data.config.js` — 表格列定义

**路由**
- `src/router/modules/organizationV2.js` — 新路由模块

### 修改文件
- `src/router/index.js` — 在 `constantRoutes` 数组中合并 `organizationV2` 模块

### 不动文件
- `src/views/organization/list.vue`（旧版）
- `src/api/organization/organization.js`（旧版 API）
- `src/router/modules/organization.js`（旧版路由）

---

## Task 1: API 层 — 组织 v2 接口

**Files:**
- Create: `src/api/organizationV2/organization.js`

**Interfaces:**
- Produces:
  - `OrganizationType` 枚举对象：`{ GROUP: 1, PROJECT_GROUP: 2, PROJECT: 3, MERCHANT: 4 }`
  - `requestPostOrganizationAddOrUpdate(data)` → POST `/api/pmsn/organization/v2/addOrUpdate` body=data
  - `requestPostOrganizationDelete(id)` → POST `/api/pmsn/organization/v2/delete` body=`{ id }`
  - `requestGetOrganizationList(keyword)` → POST `/api/pmsn/organization/v2/getList` body=`{ keyword }`
  - `requestGetOrganizationListByParentId(parentId)` → POST `/api/pmsn/organization/v2/getListByParentId` body=`{ id: parentId }`
  - `requestPostOrganizationBindUsers(data)` → POST `/api/pmsn/organization/v2/bindUsers` body=data
  - `requestPostOrganizationGetBindUsers(data)` → POST `/api/pmsn/organization/v2/getBindUsers` body=data
  - `requestPostOrganizationGetCount()` → POST `/api/pmsn/organization/v2/getCount` body=`{}`
  - `requestPostOrganizationRemoveUserFromOrganization(data)` → POST `/api/pmsn/organization/v2/removeUserFromOrganization` body=data

- [ ] **Step 1: 创建目录与文件**

```bash
mkdir -p src/api/organizationV2
```

- [ ] **Step 2: 写入 `src/api/organizationV2/organization.js`**

```js
import { request } from '@/utils/request'

export const OrganizationType = {
  GROUP: 1,
  PROJECT_GROUP: 2,
  PROJECT: 3,
  MERCHANT: 4,
}

export function requestPostOrganizationAddOrUpdate(data) {
  return request({
    url: '/api/pmsn/organization/v2/addOrUpdate',
    method: 'post',
    data,
  })
}

export function requestPostOrganizationDelete(id) {
  return request({
    url: '/api/pmsn/organization/v2/delete',
    method: 'post',
    data: { id },
  })
}

export function requestGetOrganizationList(keyword) {
  return request({
    url: '/api/pmsn/organization/v2/getList',
    method: 'post',
    data: { keyword },
  })
}

export function requestGetOrganizationListByParentId(parentId) {
  return request({
    url: '/api/pmsn/organization/v2/getListByParentId',
    method: 'post',
    data: { id: parentId },
  })
}

export function requestPostOrganizationBindUsers(data) {
  return request({
    url: '/api/pmsn/organization/v2/bindUsers',
    method: 'post',
    data,
  })
}

export function requestPostOrganizationGetBindUsers(data) {
  return request({
    url: '/api/pmsn/organization/v2/getBindUsers',
    method: 'post',
    data,
  })
}

export function requestPostOrganizationGetCount() {
  return request({
    url: '/api/pmsn/organization/v2/getCount',
    method: 'post',
    data: {},
  })
}

export function requestPostOrganizationRemoveUserFromOrganization(data) {
  return request({
    url: '/api/pmsn/organization/v2/removeUserFromOrganization',
    method: 'post',
    data,
  })
}

export default {
  OrganizationType,
  requestPostOrganizationAddOrUpdate,
  requestPostOrganizationDelete,
  requestGetOrganizationList,
  requestGetOrganizationListByParentId,
  requestPostOrganizationBindUsers,
  requestPostOrganizationGetBindUsers,
  requestPostOrganizationGetCount,
  requestPostOrganizationRemoveUserFromOrganization,
}
```

- [ ] **Step 3: 手测**

启动 dev server，浏览器控制台执行：

```js
fetch('/pmsnapi/api/pmsn/organization/v2/getCount', { method: 'POST', credentials: 'include', headers: { 'Content-Type': 'application/json' }, body: '{}' }).then(r => r.json()).then(console.log)
```

预期：返回 `{ m: 1, d: { organizationCount, projectCount } }` 或拦截器弹错（接口未上线时），但路径拼接正确。

- [ ] **Step 4: 请用户自行 commit**

```bash
git add src/api/organizationV2/organization.js
git commit -m "feat(organizationV2): 新增组织架构 v2 API 层"
```

---

## Task 2: API 层 — BusinessPool 接口

**Files:**
- Create: `src/api/organizationV2/businessPool.js`

**Interfaces:**
- Produces:
  - `BusinessType` 枚举：`{ UNCONFIGURED: 0, MEMBER_POOL: 1, POINT_POOL: 2, MEMBER_POINT_POOL: 3 }`
  - `requestPostBusinessPoolAddOrUpdate(data)` → POST `/api/pmsn/app/userBusinessPool/addOrUpdate`
  - `requestGetBusinessPoolDetail(id)` → POST `/api/pmsn/app/userBusinessPool/getDetail` body=`{ id }`
  - `requestPostBusinessPoolPage(params)` → POST `/api/pmsn/app/userBusinessPool/getPage` body=params
  - `requestGetBusinessPoolUsageDescription(id)` → POST `/api/pmsn/app/userBusinessPool/getUsageDescription` body=`{ id }`
  - `requestGetBusinessPoolUsageDescriptions(id)` → POST `/api/pmsn/app/userBusinessPool/getUsageDescriptions` body=`{ id }`

- [ ] **Step 1: 写入 `src/api/organizationV2/businessPool.js`**

```js
import { request } from '@/utils/request'

export const BusinessType = {
  UNCONFIGURED: 0,
  MEMBER_POOL: 1,
  POINT_POOL: 2,
  MEMBER_POINT_POOL: 3,
}

export function requestPostBusinessPoolAddOrUpdate(data) {
  return request({
    url: '/api/pmsn/app/userBusinessPool/addOrUpdate',
    method: 'post',
    data,
  })
}

export function requestGetBusinessPoolDetail(id) {
  return request({
    url: '/api/pmsn/app/userBusinessPool/getDetail',
    method: 'post',
    data: { id },
  })
}

export function requestPostBusinessPoolPage(params) {
  return request({
    url: '/api/pmsn/app/userBusinessPool/getPage',
    method: 'post',
    data: params,
  })
}

export function requestGetBusinessPoolUsageDescription(id) {
  return request({
    url: '/api/pmsn/app/userBusinessPool/getUsageDescription',
    method: 'post',
    data: { id },
  })
}

export function requestGetBusinessPoolUsageDescriptions(id) {
  return request({
    url: '/api/pmsn/app/userBusinessPool/getUsageDescriptions',
    method: 'post',
    data: { id },
  })
}

export default {
  BusinessType,
  requestPostBusinessPoolAddOrUpdate,
  requestGetBusinessPoolDetail,
  requestPostBusinessPoolPage,
  requestGetBusinessPoolUsageDescription,
  requestGetBusinessPoolUsageDescriptions,
}
```

- [ ] **Step 2: 手测**

浏览器控制台执行：

```js
fetch('/pmsnapi/api/pmsn/app/userBusinessPool/getPage', { method: 'POST', credentials: 'include', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ pageIndex: 1, pageSize: 10 }) }).then(r => r.json()).then(console.log)
```

预期：返回 `{ m: 1, d: { list, total, ... } }`。

- [ ] **Step 3: 请用户自行 commit**

```bash
git add src/api/organizationV2/businessPool.js
git commit -m "feat(organizationV2): 新增 BusinessPool API 层"
```

---

## Task 3: API 层 — 项目与账户接口

**Files:**
- Create: `src/api/organizationV2/project.js`
- Create: `src/api/organizationV2/account.js`

**Interfaces:**
- Produces:
  - `requestGetProjectList(data)` → POST `/api/pmsn/project/getList` body=data
  - `requestGetPageUser(params)` → POST `/api/pmsn/account/getPageUser` body=params（params 结构 `{ keyWord, pageIndex, pageSize }`）

- [ ] **Step 1: 写入 `src/api/organizationV2/project.js`**

```js
import { request } from '@/utils/request'

export function requestGetProjectList(data) {
  return request({
    url: '/api/pmsn/project/getList',
    method: 'post',
    data,
  })
}

export default {
  requestGetProjectList,
}
```

- [ ] **Step 2: 写入 `src/api/organizationV2/account.js`**

```js
import { request } from '@/utils/request'

export function requestGetPageUser(params) {
  return request({
    url: '/api/pmsn/account/getPageUser',
    method: 'post',
    data: params,
  })
}

export default {
  requestGetPageUser,
}
```

- [ ] **Step 3: 手测**

浏览器控制台：

```js
fetch('/pmsnapi/api/pmsn/project/getList', { method: 'POST', credentials: 'include', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ pageNum: 1, pageSize: 1000 }) }).then(r => r.json()).then(console.log)
fetch('/pmsnapi/api/pmsn/account/getPageUser', { method: 'POST', credentials: 'include', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ keyWord: '', pageIndex: 1, pageSize: 200 }) }).then(r => r.json()).then(console.log)
```

预期：项目列表与用户分页接口均返回成功结构。

- [ ] **Step 4: 请用户自行 commit**

```bash
git add src/api/organizationV2/project.js src/api/organizationV2/account.js
git commit -m "feat(organizationV2): 新增项目列表与用户分页 API"
```

---

## Task 4: 用户选择器组件

**Files:**
- Create: `src/components/roleSelector/index.vue`

**Interfaces:**
- Consumes:
  - `requestGetPageUser({ keyWord, pageIndex, pageSize })` from `@/api/organizationV2/account`
- Produces:
  - Vue 组件 `<role-selector :show.sync="x" :default-selected-ids="[]" @confirm="..." @cancel="..." />`
  - `confirm` payload：`{ userIds: number[], users: Array<{ id, name, avatar, department }> }`

- [ ] **Step 1: 创建目录与文件**

```bash
mkdir -p src/components/roleSelector
```

- [ ] **Step 2: 写入组件 `src/components/roleSelector/index.vue`**

```vue
<template>
  <el-dialog
    :visible.sync="visible"
    title="选择人员"
    :width="'1000px'"
    :close-on-click-modal="false"
    append-to-body
    custom-class="role-selector-dialog"
  >
    <div class="role-selector">
      <!-- 左面板 -->
      <div class="role-selector__left-panel">
        <div class="panel-header">
          <h3 class="panel-title">人员</h3>
        </div>
        <div class="search-section">
          <el-input
            v-model="searchKeyword"
            placeholder="输入昵称、账号搜索"
            clearable
            prefix-icon="el-icon-search"
            @input="handleSearch"
          />
        </div>
        <div class="select-all-section">
          <el-checkbox
            :value="isSelectAll"
            :indeterminate="isIndeterminate"
            @change="handleSelectAll"
          >全选</el-checkbox>
        </div>
        <div
          v-loading="loading"
          ref="userListRef"
          class="user-list"
          @scroll="handleScroll"
        >
          <div
            v-for="user in userList"
            :key="user.id"
            class="user-item"
            :class="{ 'user-item--selected': selectedUserIds.includes(user.id) }"
            @click="handleUserToggle(user)"
          >
            <el-checkbox
              :value="selectedUserIds.includes(user.id)"
              @change="handleUserToggle(user)"
              @click.native.stop
            />
            <el-avatar :size="32" :src="user.avatar" class="user-avatar">{{ (user.name || '?').charAt(0) }}</el-avatar>
            <span class="user-name">{{ user.name }}</span>
          </div>
          <EmptyArea v-if="!loading && userList.length === 0" />
          <div v-if="isLoadingMore" class="load-more-tip">加载中...</div>
          <div v-if="!hasMore && !loading && userList.length > 0" class="no-more-tip">没有更多数据了</div>
        </div>
      </div>
      <!-- 中间分割线 -->
      <div class="role-selector__divider">
        <el-button
          type="primary"
          icon="el-icon-d-arrow-right"
          circle
          size="mini"
          :disabled="selectedUserIds.length === 0"
        />
      </div>
      <!-- 右面板 -->
      <div class="role-selector__right-panel">
        <div class="panel-header">
          <h3 class="panel-title">已选：人员 {{ selectedUserIds.length }}</h3>
          <el-button
            type="text"
            size="small"
            :disabled="selectedUserIds.length === 0"
            @click="handleClearAll"
          >清空</el-button>
        </div>
        <div class="limit-tip">最多只能选择 {{ maxSelectCount }} 项</div>
        <div class="selected-list">
          <div
            v-for="userId in selectedUserIds"
            :key="userId"
            class="selected-item"
          >
            <el-avatar :size="32" :src="getUserById(userId) && getUserById(userId).avatar" class="user-avatar">
              {{ getUserById(userId) && (getUserById(userId).name || '?').charAt(0) }}
            </el-avatar>
            <span class="user-name">{{ getUserById(userId) && getUserById(userId).name }}</span>
            <el-button
              type="text"
              icon="el-icon-close"
              size="small"
              @click="handleRemoveUser(userId)"
            />
          </div>
        </div>
      </div>
    </div>
    <div slot="footer" class="role-selector__footer">
      <el-button @click="handleCancel">取消</el-button>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { Message } from 'element-ui'
import { requestGetPageUser } from '@/api/organizationV2/account'

export default {
  name: 'RoleSelector',
  props: {
    show: { type: Boolean, default: false },
    defaultSelectedIds: { type: Array, default: () => [] },
    maxSelectCount: { type: Number, default: 100 },
    roleId: { type: String, default: '' },
  },
  data() {
    return {
      searchKeyword: '',
      userList: [],
      selectedUserIds: [],
      loading: false,
      isLoadingMore: false,
      hasMore: true,
      currentPage: 1,
      pageSize: 200,
      debounceTimer: null,
    }
  },
  computed: {
    visible: {
      get() { return this.show },
      set(val) { this.$emit('update:show', val) },
    },
    isSelectAll: {
      get() {
        return this.userList.length > 0 &&
          this.userList.every(u => this.selectedUserIds.includes(u.id))
      },
      set() { /* 在 handleSelectAll 中处理 */ },
    },
    isIndeterminate() {
      const selectedInFiltered = this.userList.filter(u => this.selectedUserIds.includes(u.id))
      return selectedInFiltered.length > 0 && selectedInFiltered.length < this.userList.length
    },
  },
  watch: {
    show(val) {
      if (val) {
        this.selectedUserIds = [...this.defaultSelectedIds]
        this.searchKeyword = ''
        this.loadUserList(false)
      }
    },
  },
  methods: {
    async loadUserList(isLoadMore) {
      if (isLoadMore) {
        this.isLoadingMore = true
      } else {
        this.loading = true
        this.currentPage = 1
        this.hasMore = true
      }
      try {
        const res = await requestGetPageUser({
          keyWord: this.searchKeyword,
          pageIndex: this.currentPage,
          pageSize: this.pageSize,
        })
        const data = (res && res.d && res.d.data) || (res && res.d) || []
        const newUsers = (Array.isArray(data) ? data : []).map(u => ({
          id: u.id || u.userId,
          name: u.nickName || u.name || u.userName || '未知用户',
          avatar: u.avatar || u.avatarUrl || '',
          department: u.department || u.deptName || '',
        }))
        if (isLoadMore) {
          this.userList = [...this.userList, ...newUsers]
        } else {
          this.userList = newUsers
        }
        this.hasMore = newUsers.length === this.pageSize
      } catch (e) {
        this.hasMore = false
      } finally {
        this.loading = false
        this.isLoadingMore = false
      }
    },
    handleScroll(e) {
      const target = e.target
      const scrollBottom = target.scrollHeight - target.scrollTop - target.clientHeight
      if (scrollBottom < 50 && !this.loading && !this.isLoadingMore && this.hasMore) {
        this.currentPage++
        this.loadUserList(true)
      }
    },
    handleSearch() {
      if (this.debounceTimer) clearTimeout(this.debounceTimer)
      this.debounceTimer = setTimeout(() => {
        this.loadUserList(false)
      }, 300)
    },
    handleSelectAll(checked) {
      if (checked) {
        const newSelected = [...this.selectedUserIds]
        this.userList.forEach(u => {
          if (!newSelected.includes(u.id)) {
            if (newSelected.length >= this.maxSelectCount) return
            newSelected.push(u.id)
          }
        })
        if (newSelected.length >= this.maxSelectCount) {
          Message.warning(`最多只能选择 ${this.maxSelectCount} 人`)
        }
        this.selectedUserIds = newSelected
      } else {
        const ids = new Set(this.userList.map(u => u.id))
        this.selectedUserIds = this.selectedUserIds.filter(id => !ids.has(id))
      }
    },
    handleUserToggle(user) {
      const idx = this.selectedUserIds.indexOf(user.id)
      if (idx > -1) {
        this.selectedUserIds.splice(idx, 1)
      } else {
        if (this.selectedUserIds.length >= this.maxSelectCount) {
          Message.warning(`最多只能选择 ${this.maxSelectCount} 人`)
          return
        }
        this.selectedUserIds.push(user.id)
      }
    },
    getUserById(userId) {
      return this.userList.find(u => u.id === userId) || null
    },
    handleClearAll() {
      this.selectedUserIds = []
    },
    handleRemoveUser(userId) {
      const idx = this.selectedUserIds.indexOf(userId)
      if (idx > -1) this.selectedUserIds.splice(idx, 1)
    },
    handleConfirm() {
      const selectedUsers = this.userList.filter(u => this.selectedUserIds.includes(u.id))
      this.$emit('confirm', {
        userIds: [...this.selectedUserIds],
        users: selectedUsers,
      })
      this.visible = false
    },
    handleCancel() {
      this.selectedUserIds = [...this.defaultSelectedIds]
      this.searchKeyword = ''
      this.$emit('cancel')
      this.visible = false
    },
  },
}
</script>

<style scoped lang="scss">
.role-selector {
  display: flex;
  height: 500px;
  background: #f8f9fa;
  &__left-panel, &__right-panel {
    flex: 1;
    background: #fff;
    border-radius: 8px;
    display: flex;
    flex-direction: column;
    margin: 10px;
    box-shadow: 0 1px 3px rgba(0,0,0,0.1);
    overflow: hidden;
  }
  &__divider {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 60px;
  }
  &__footer {
    display: flex;
    justify-content: flex-end;
    gap: 12px;
  }
}
.panel-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px 16px;
  border-bottom: 1px solid #ebeef5;
  .panel-title {
    margin: 0;
    font-size: 14px;
    font-weight: 500;
  }
}
.search-section {
  padding: 12px 16px;
  border-bottom: 1px solid #ebeef5;
}
.select-all-section {
  padding: 8px 16px;
  border-bottom: 1px solid #ebeef5;
}
.limit-tip {
  padding: 8px 16px;
  font-size: 12px;
  color: #909399;
  background: #f5f7fa;
  border-bottom: 1px solid #ebeef5;
}
.user-list, .selected-list {
  flex: 1;
  overflow-y: auto;
  padding: 4px 0;
}
.user-item, .selected-item {
  display: flex;
  align-items: center;
  padding: 8px 16px;
  cursor: pointer;
  &:hover { background: #f5f7fa; }
  .user-avatar { margin: 0 12px; flex-shrink: 0; }
  .user-name {
    flex: 1;
    font-size: 14px;
    color: #303133;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
}
.user-item--selected {
  background: #ecf5ff;
  .user-name { color: #409eff; }
}
.selected-item {
  cursor: default;
  &:hover .el-button { opacity: 1; }
  .el-button { opacity: 0; transition: opacity 0.2s; }
}
.no-more-tip, .load-more-tip {
  margin: 12px 0;
  text-align: center;
  color: #909399;
  font-size: 12px;
}
</style>
```

- [ ] **Step 3: 手测**

临时在某页面（如 `views/workspace/index.vue` 或新建一个 dev 路由）引入 `<role-selector :show.sync="x" @confirm="onConfirm" />`，点击打开，验证：
- 用户列表加载、搜索 300ms 防抖、滚动到底加载下一页、全选/半选、单选切换、清空、移除、确认 emit、取消 emit。

- [ ] **Step 4: 请用户自行 commit**

```bash
git add src/components/roleSelector/index.vue
git commit -m "feat(roleSelector): 新增用户多选弹窗组件（element-ui 2）"
```

---

## Task 5: 成员表格列配置

**Files:**
- Create: `src/views/organizationV2/data.config.js`

**Interfaces:**
- Produces:
  - `memberTableColumns` 数组，结构供 `el-table-column` 渲染使用（非 schema，而是列元数据，调用方按需 `<el-table-column v-for>`）

- [ ] **Step 1: 创建目录与文件**

```bash
mkdir -p src/views/organizationV2/components
```

- [ ] **Step 2: 写入 `src/views/organizationV2/data.config.js`**

```js
export const memberTableColumns = [
  { prop: 'nickName', label: '昵称', width: 120, align: 'left' },
  { prop: 'accountNo', label: '账号', width: 140, align: 'left' },
  {
    prop: 'manageableOrganizationList',
    label: '管理组织',
    minWidth: 160,
    align: 'left',
    formatter: row => (row.manageableOrganizationList || []).join(',') || '-',
  },
  {
    prop: 'roleNameList',
    label: '角色',
    width: 160,
    align: 'left',
    formatter: row => (row.roleNameList || []).join(',') || '-',
  },
  { prop: 'action', label: '操作', width: 120, align: 'center', fixed: 'right' },
]
```

- [ ] **Step 3: 请用户自行 commit**

```bash
git add src/views/organizationV2/data.config.js
git commit -m "feat(organizationV2): 新增成员表格列配置"
```

---

## Task 6: 组织表单抽屉

**Files:**
- Create: `src/views/organizationV2/components/organization-form.vue`

**Interfaces:**
- Consumes:
  - `OrganizationType` from `@/api/organizationV2/organization`
  - `requestPostOrganizationAddOrUpdate(form)` from `@/api/organizationV2/organization`
- Produces:
  - Vue 组件 `<organization-form :visible.sync="x" :is-edit="bool" :type="OrganizationType.X" :parent-id="n" :initial-data="obj" @submit="cb" />`
  - `submit` payload：当前 form 对象（含 id?/parentId?/type/name/orgCode/desc）

- [ ] **Step 1: 写入 `src/views/organizationV2/components/organization-form.vue`**

```vue
<template>
  <el-drawer
    :visible.sync="drawerVisible"
    :title="title"
    :size="'500px'"
    :before-close="handleClose"
    append-to-body
  >
    <el-form
      ref="formRef"
      :model="form"
      :rules="rules"
      label-width="100px"
      class="organization-form"
    >
      <el-form-item :label="formLabels.name" prop="name">
        <el-input v-model="form.name" :placeholder="`请输入${formLabels.name}`" maxlength="50" show-word-limit />
      </el-form-item>
      <el-form-item :label="formLabels.orgCode" prop="orgCode">
        <el-input
          v-model="form.orgCode"
          :placeholder="`请输入${formLabels.orgCode}`"
          :disabled="isEdit"
        />
      </el-form-item>
      <el-form-item :label="formLabels.desc" prop="desc">
        <el-input v-model="form.desc" :placeholder="`请输入${formLabels.desc}`" type="textarea" :rows="4" maxlength="200" show-word-limit />
      </el-form-item>
      <el-form-item class="form-actions">
        <el-button @click="handleCancel">取消</el-button>
        <el-button type="primary" :loading="submitting" @click="handleSubmit">确定</el-button>
      </el-form-item>
    </el-form>
  </el-drawer>
</template>

<script>
import { Message } from 'element-ui'
import {
  OrganizationType,
  requestPostOrganizationAddOrUpdate,
} from '@/api/organizationV2/organization'

const TYPE_LABELS = {
  [OrganizationType.GROUP]: { name: '集团名称', orgCode: '集团编码', desc: '集团描述', short: '集团' },
  [OrganizationType.PROJECT_GROUP]: { name: '项目组名称', orgCode: '项目组编码', desc: '项目组描述', short: '项目组' },
  [OrganizationType.PROJECT]: { name: '项目名称', orgCode: '项目编码', desc: '项目描述', short: '项目' },
  [OrganizationType.MERCHANT]: { name: '商户名称', orgCode: '商户编码', desc: '商户描述', short: '商户' },
}

export default {
  name: 'OrganizationForm',
  props: {
    visible: { type: Boolean, default: false },
    isEdit: { type: Boolean, default: false },
    type: { type: Number, default: OrganizationType.GROUP },
    parentId: { type: [Number, String], default: '' },
    initialData: { type: Object, default: () => ({}) },
  },
  data() {
    return {
      form: {
        name: '',
        orgCode: '',
        desc: '',
        type: this.type,
        parentId: this.parentId,
      },
      submitting: false,
    }
  },
  computed: {
    drawerVisible: {
      get() { return this.visible },
      set(val) { this.$emit('update:visible', val) },
    },
    formLabels() {
      return TYPE_LABELS[this.type] || TYPE_LABELS[OrganizationType.GROUP]
    },
    title() {
      const short = (TYPE_LABELS[this.type] || TYPE_LABELS[OrganizationType.GROUP]).short
      return this.isEdit ? `编辑${short}信息` : `新增${short}信息`
    },
    rules() {
      return {
        name: [
          { required: true, message: `请输入${this.formLabels.name}`, trigger: 'blur' },
          { max: 50, message: '不能超过50个字符', trigger: 'blur' },
        ],
        orgCode: [
          { required: true, message: `请输入${this.formLabels.orgCode}`, trigger: 'blur' },
          { pattern: /^[A-Za-z0-9]+$/, message: '只能包含字母和数字', trigger: 'blur' },
        ],
      }
    },
  },
  watch: {
    visible(val) {
      if (val) {
        if (this.isEdit && this.initialData && this.initialData.id) {
          this.form = {
            id: this.initialData.id,
            name: this.initialData.name || '',
            orgCode: this.initialData.orgCode || this.initialData.identifier || '',
            desc: this.initialData.desc || '',
            type: this.initialData.type || this.type,
            parentId: this.initialData.parentId,
          }
        } else {
          this.form = {
            name: '',
            orgCode: '',
            desc: '',
            type: this.type,
            parentId: this.parentId,
          }
        }
        this.$nextTick(() => {
          if (this.$refs.formRef) this.$refs.formRef.clearValidate()
        })
      }
    },
  },
  methods: {
    async handleSubmit() {
      try {
        await this.$refs.formRef.validate()
      } catch (e) {
        return
      }
      this.submitting = true
      try {
        await requestPostOrganizationAddOrUpdate(this.form)
        Message.success('组织信息保存成功')
        this.$emit('submit', { ...this.form })
        this.drawerVisible = false
      } catch (e) {
        // 拦截器已弹错，保持抽屉打开
      } finally {
        this.submitting = false
      }
    },
    handleCancel() {
      this.drawerVisible = false
    },
    handleClose(done) {
      done()
    },
  },
}
</script>

<style lang="scss" scoped>
.organization-form {
  padding: 10px 20px;
  .form-actions {
    position: absolute;
    right: 0;
    bottom: 0;
    left: 0;
    display: flex;
    justify-content: flex-end;
    gap: 10px;
    margin-bottom: 0;
    padding: 16px 20px;
    background: #fff;
    border-top: 1px solid #ebeef5;
  }
}
</style>
```

- [ ] **Step 2: 手测（与主页一起测）**

本组件依赖主页传入 props，单独无法运行。在 Task 7 主页完成后一起手测。

- [ ] **Step 3: 请用户自行 commit**

```bash
git add src/views/organizationV2/components/organization-form.vue
git commit -m "feat(organizationV2): 新增组织表单抽屉组件"
```

---

## Task 7: 组织架构树主页

**Files:**
- Create: `src/views/organizationV2/index.vue`

**Interfaces:**
- Consumes:
  - `OrganizationType`、`requestGetOrganizationList(keyword)`、`requestGetOrganizationListByParentId(parentId)`、`requestPostOrganizationGetCount()`、`requestPostOrganizationDelete(id)`、`requestPostOrganizationGetBindUsers(data)`、`requestPostOrganizationBindUsers(data)`、`requestPostOrganizationRemoveUserFromOrganization(data)` from `@/api/organizationV2/organization`
  - `memberTableColumns` from `./data.config`
  - `<organization-form>` from `./components/organization-form.vue`
  - `<role-selector>` from `@/components/roleSelector`
  - `<Pagination>`、`<EmptyArea>`、`<LoadingArea>` 全局组件
- Produces:
  - 路由 `/organization/new` 对应的视图组件

- [ ] **Step 1: 写入 `src/views/organizationV2/index.vue`**

```vue
<template>
  <div class="organization-v2-container">
    <!-- 左侧组织结构树 -->
    <div class="organization-tree">
      <h2 class="tree-title">组织架构</h2>
      <div class="search-box">
        <el-input
          v-model="searchValue"
          size="large"
          placeholder="请输入组织名称"
          prefix-icon="el-icon-search"
          clearable
        />
        <el-button
          v-if="!organizationData.length"
          size="large"
          icon="el-icon-plus"
          @click="handleAddRootGroup"
        />
      </div>
      <div class="tree-content">
        <el-tree
          ref="treeRef"
          :data="organizationData"
          lazy
          :load="load"
          node-key="id"
          :props="defaultProps"
          :expand-on-click-node="false"
          highlight-current
          @node-click="handleNodeClick"
        >
          <span slot-scope="{ node, data }" class="tree-node">
            <span class="node-content">
              <span :class="['node-name', `level-${data.level || 1}`]">{{ node.label }}</span>
            </span>
            <span v-if="checkPermission('OrganizationEdit')" class="node-actions">
              <el-dropdown
                v-if="data.level < 3"
                trigger="click"
                placement="bottom-start"
                @command="cmd => handleAddCommand(cmd, node, data)"
              >
                <span class="comm-icon" @click.stop>
                  <i class="el-icon-plus" />
                </span>
                <el-dropdown-menu slot="dropdown">
                  <el-dropdown-item command="project">项目</el-dropdown-item>
                  <el-dropdown-item command="group">分组</el-dropdown-item>
                </el-dropdown-menu>
              </el-dropdown>
              <el-dropdown
                trigger="click"
                placement="bottom-start"
                @command="cmd => handleOpCommand(cmd, data, node)"
              >
                <span class="comm-icon" @click.stop>
                  <i class="el-icon-more" />
                </span>
                <el-dropdown-menu slot="dropdown">
                  <el-dropdown-item command="delete">删除</el-dropdown-item>
                </el-dropdown-menu>
              </el-dropdown>
            </span>
          </span>
        </el-tree>
        <div class="tree-footer">
          <span>{{ organizationCount.groupCount }}个集团, {{ organizationCount.projectCount }}个项目</span>
        </div>
      </div>
    </div>

    <!-- 右侧详情与成员 -->
    <div v-if="currentOrganization" :key="currentOrganization.id" class="organization-detail">
      <div class="detail-header">
        <h2 class="org-name">{{ currentOrganization.name }}</h2>
        <el-button v-if="checkPermission('OrganizationEdit')" plain @click="handleEditOrganization">编辑</el-button>
      </div>
      <div class="org-info">
        <p><span class="info-label">{{ orgCodeLabel }}：</span>{{ currentOrganization.orgCode || currentOrganization.identifier || '-' }}</p>
        <p><span class="info-label">描述：</span>{{ currentOrganization.desc || '-' }}</p>
      </div>
      <div class="member-section">
        <div class="member-toolbar">
          <el-button v-if="checkPermission('OrganizationEdit')" type="primary" plain @click="showRoleSelect = true">添加成员</el-button>
        </div>
        <LoadingArea v-show="memberTable.listLoading" />
        <el-table v-if="memberTable.pageData.length" :data="memberTable.pageData" stripe border>
          <el-table-column
            v-for="col in memberTableColumns.filter(c => c.prop !== 'action')"
            :key="col.prop"
            :prop="col.prop"
            :label="col.label"
            :width="col.width"
            :min-width="col.minWidth"
            :align="col.align || 'left'"
            :formatter="col.formatter ? (row, col2, val) => col.formatter(row) : undefined"
          />
          <el-table-column label="操作" width="120" align="center" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" style="color: #ff4d4f" @click="handleRemoveMember(row)">移除成员</el-button>
            </template>
          </el-table-column>
        </el-table>
        <EmptyArea v-show="!memberTable.listLoading && !memberTable.pageData.length" />
        <div class="pagination-box">
          <Pagination
            v-show="memberTable.total > 0"
            :total="memberTable.total"
            :page.sync="memberTable.pageIndex"
            :limit.sync="memberTable.pageSize"
            @pagination="getBindUsers"
          />
        </div>
      </div>
    </div>
    <div v-else class="organization-detail empty-detail">
      <EmptyArea />
    </div>

    <organization-form
      :visible.sync="showForm"
      :is-edit="isEditMode"
      :type="formType"
      :initial-data="currentOrganization || {}"
      :parent-id="currentOrganizationId"
      @submit="loadData"
    />
    <role-selector
      :show.sync="showRoleSelect"
      @confirm="handleConfirmBindUsers"
    />
  </div>
</template>

<script>
import { Message, MessageBox } from 'element-ui'
import {
  OrganizationType,
  requestGetOrganizationList,
  requestGetOrganizationListByParentId,
  requestPostOrganizationGetCount,
  requestPostOrganizationDelete,
  requestPostOrganizationGetBindUsers,
  requestPostOrganizationBindUsers,
  requestPostOrganizationRemoveUserFromOrganization,
} from '@/api/organizationV2/organization'
import { memberTableColumns } from './data.config'
import OrganizationForm from './components/organization-form.vue'

export default {
  name: 'OrganizationV2Index',
  components: { OrganizationForm },
  data() {
    return {
      searchValue: '',
      organizationData: [],
      defaultProps: { children: 'children', label: 'label', isLeaf: 'isLeaf' },
      currentOrganization: null,
      currentOrganizationId: 0,
      currentNode: null,
      organizationCount: { groupCount: 0, projectCount: 0 },
      showForm: false,
      isEditMode: false,
      formType: OrganizationType.GROUP,
      showRoleSelect: false,
      memberTableColumns,
      memberTable: {
        pageIndex: 1,
        pageSize: 20,
        total: 0,
        pageData: [],
        listLoading: false,
      },
      debounceTimer: null,
    }
  },
  computed: {
    orgCodeLabel() {
      const t = this.currentOrganization && this.currentOrganization.type
      switch (t) {
        case OrganizationType.GROUP: return '集团编码'
        case OrganizationType.PROJECT_GROUP: return '项目组编码'
        case OrganizationType.PROJECT: return '项目编码'
        case OrganizationType.MERCHANT: return '商户编码'
        default: return '组织编码'
      }
    },
  },
  watch: {
    searchValue(val) {
      if (this.debounceTimer) clearTimeout(this.debounceTimer)
      this.debounceTimer = setTimeout(() => {
        this.loadOrganizationData(val)
      }, 500)
    },
  },
  created() {
    this.loadOrganizationData()
    this.loadOrganizationCount()
  },
  methods: {
    getOrganizationLevel(type) {
      switch (type) {
        case OrganizationType.GROUP: return 1
        case OrganizationType.PROJECT_GROUP: return 2
        case OrganizationType.PROJECT: return 3
        case OrganizationType.MERCHANT: return 4
        default: return 1
      }
    },
    transformOrganizationData(list) {
      const map = new Map()
      const result = []
      ;(list || []).forEach(o => {
        map.set(o.id, {
          id: o.id,
          label: o.name,
          level: this.getOrganizationLevel(o.type),
          isLeaf: !o.hasChild,
          ...o,
        })
      })
      ;(list || []).forEach(o => {
        const node = map.get(o.id)
        if (o.parentId && map.has(o.parentId)) {
          const parent = map.get(o.parentId)
          if (!parent.children) parent.children = []
          parent.children.push(node)
        } else {
          result.push(node)
        }
      })
      return result
    },
    async loadOrganizationData(keyword = '') {
      try {
        const res = await requestGetOrganizationList(keyword)
        this.organizationData = this.transformOrganizationData(res.d || [])
      } catch (e) {
        // 拦截器已弹错
      }
    },
    async loadOrganizationCount() {
      try {
        const res = await requestPostOrganizationGetCount()
        this.organizationCount = {
          groupCount: (res.d && res.d.organizationCount) || 0,
          projectCount: (res.d && res.d.projectCount) || 0,
        }
      } catch (e) {
        this.organizationCount = { groupCount: 0, projectCount: 0 }
      }
    },
    async load(node, resolve) {
      if (!node.data || !node.data.id) {
        resolve([])
        return
      }
      try {
        const res = await requestGetOrganizationListByParentId(node.data.id)
        const children = (res.d || []).map(item => ({
          id: item.id,
          label: item.name,
          level: this.getOrganizationLevel(item.type),
          isLeaf: !item.hasChild,
          ...item,
        }))
        resolve(children)
      } catch (e) {
        resolve([])
      }
    },
    handleNodeClick(data, node) {
      this.currentOrganization = data
      this.currentOrganizationId = data.id
      this.memberTable.pageIndex = 1
      this.getBindUsers()
      if (data.hasChild && !node.expanded) {
        node.expand()
      }
    },
    handleAddRootGroup() {
      this.isEditMode = false
      this.currentNode = null
      this.currentOrganization = null
      this.formType = OrganizationType.GROUP
      this.showForm = true
    },
    handleAddCommand(cmd, node, data) {
      this.isEditMode = false
      this.currentNode = node
      this.formType = cmd === 'project' ? OrganizationType.PROJECT : OrganizationType.PROJECT_GROUP
      this.showForm = true
    },
    handleOpCommand(cmd, data, node) {
      if (cmd === 'delete') this.handleDelete(data.id, node)
    },
    handleEditOrganization() {
      this.isEditMode = true
      this.formType = this.currentOrganization.type
      this.showForm = true
    },
    async handleDelete(id, node) {
      try {
        await MessageBox.confirm('确定删除该组织节点吗？', '删除确认', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
      } catch (e) {
        return
      }
      try {
        await requestPostOrganizationDelete(id)
        Message.success('删除成功')
        this.currentNode = node
        this.loadData()
      } catch (e) {
        // 拦截器已弹错
      }
    },
    async loadData() {
      const node = this.currentNode
      const parentNode = node && node.parent
      if (parentNode && parentNode.level > 0) {
        parentNode.loaded = false
        this.load(parentNode, newChildren => {
          this.$refs.treeRef.updateKeyChildren(parentNode.data.id, newChildren)
        })
      } else {
        await this.loadOrganizationData(this.searchValue)
      }
      this.loadOrganizationCount()
    },
    async getBindUsers() {
      if (!this.currentOrganizationId) return
      this.memberTable.listLoading = true
      try {
        const res = await requestPostOrganizationGetBindUsers({
          id: this.currentOrganizationId,
          pageIndex: this.memberTable.pageIndex,
          pageSize: this.memberTable.pageSize,
        })
        const d = res.d || {}
        this.memberTable.pageData = d.data || d.list || []
        this.memberTable.total = d.total || d.totalCount || 0
      } catch (e) {
        this.memberTable.pageData = []
        this.memberTable.total = 0
      } finally {
        this.memberTable.listLoading = false
      }
    },
    async handleConfirmBindUsers({ userIds }) {
      if (!userIds || !userIds.length) {
        Message.warning('请选择要绑定的用户')
        return
      }
      try {
        await requestPostOrganizationBindUsers({
          organizationId: this.currentOrganization.id,
          userIds,
        })
        Message.success('绑定成功')
        this.showRoleSelect = false
        this.memberTable.pageIndex = 1
        this.getBindUsers()
      } catch (e) {
        // 拦截器已弹错
      }
    },
    async handleRemoveMember(row) {
      try {
        await MessageBox.confirm(`确定要移除成员 "${row.nickName}" 吗？`, '移除确认', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
      } catch (e) {
        return
      }
      try {
        await requestPostOrganizationRemoveUserFromOrganization({
          organizationId: this.currentOrganizationId,
          userId: row.userId,
        })
        Message.success('成员移除成功')
        this.getBindUsers()
      } catch (e) {
        // 拦截器已弹错
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.organization-v2-container {
  display: flex;
  height: 100vh;
  width: 100%;
  overflow: hidden;
  background-color: #fff;
}
.organization-tree {
  width: 292px;
  border-right: 10px solid #f7f8f9;
  padding: 10px;
  display: flex;
  flex-direction: column;
  .tree-title {
    font-size: 16px;
    font-weight: 500;
    margin-bottom: 16px;
    color: #1f2d3d;
  }
  .search-box {
    display: flex;
    gap: 8px;
    margin-bottom: 20px;
    .el-input { flex: 1; }
  }
  .tree-content {
    position: relative;
    flex: 1;
    overflow-y: auto;
    .el-tree-node__content { height: 40px; }
    .tree-node {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: 8px 0;
      cursor: pointer;
      width: 100%;
      padding-right: 12px;
      .node-name {
        display: inline-flex;
        align-items: center;
        height: 40px;
        line-height: 40px;
        padding-left: 4px;
        &.level-1::before, &.level-2::before, &.level-3::before {
          content: '';
          display: inline-block;
          width: 16px;
          height: 16px;
          background: #409eff;
          border-radius: 3px;
          margin-right: 8px;
        }
        &.level-2::before { background: #67c23a; }
        &.level-3::before { background: #e6a23c; }
      }
      .node-actions {
        display: flex;
        opacity: 0;
        transition: opacity 0.2s;
        .comm-icon {
          display: flex;
          align-items: center;
          justify-content: center;
          width: 24px;
          height: 24px;
          background-color: #e8eaed;
          border-radius: 4px;
          margin-left: 4px;
          color: #606266;
          &:hover { background-color: #d3d6d9; }
        }
      }
      &:hover .node-actions { opacity: 1; }
    }
    .tree-footer {
      position: absolute;
      bottom: 0;
      left: 50%;
      transform: translateX(-50%);
      margin-top: 16px;
      font-size: 12px;
      color: #8392a5;
    }
  }
}
.organization-detail {
  flex: 1;
  padding: 24px;
  overflow-y: auto;
  &.empty-detail {
    display: flex;
    align-items: center;
    justify-content: center;
  }
  .detail-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;
    .org-name { font-size: 20px; font-weight: 500; color: #1f2d3d; }
  }
  .org-info {
    display: flex;
    background: #f7f8fa;
    padding: 16px;
    border-radius: 4px;
    margin-bottom: 24px;
    flex-wrap: wrap;
    p {
      margin: 8px 0;
      line-height: 1.5;
      width: 50%;
      .info-label { color: #8392a5; display: inline-block; }
    }
  }
  .member-toolbar {
    margin-bottom: 12px;
  }
  .pagination-box {
    margin-top: 12px;
    text-align: right;
  }
}
</style>
```

- [ ] **Step 2: 手测**

需要先完成 Task 10 路由配置才能访问 `/organization/new`。手测推迟到 Task 10 后统一执行。

- [ ] **Step 3: 请用户自行 commit**

```bash
git add src/views/organizationV2/index.vue
git commit -m "feat(organizationV2): 新增组织架构树主页"
```

---

## Task 8: 项目组表格列配置

**Files:**
- Create: `src/views/groupV2/data.config.js`

**Interfaces:**
- Produces:
  - `groupTableColumns` 数组

- [ ] **Step 1: 创建目录与文件**

```bash
mkdir -p src/views/groupV2/components
```

- [ ] **Step 2: 写入 `src/views/groupV2/data.config.js`**

```js
export const groupTableColumns = [
  { prop: 'name', label: '项目组名称', minWidth: 160, align: 'left' },
  { prop: 'code', label: '项目组编码', width: 120, align: 'left' },
  {
    prop: 'relatedProjectNameList',
    label: '关联项目',
    minWidth: 160,
    align: 'left',
    formatter: row => (row.relatedProjectNameList || []).join(',') || '-',
  },
  { prop: 'usage', label: '使用情况', width: 100, align: 'center', slotName: 'usage' },
  { prop: 'action', label: '操作', width: 120, align: 'center', fixed: 'right', slotName: 'action' },
]
```

- [ ] **Step 3: 请用户自行 commit**

```bash
git add src/views/groupV2/data.config.js
git commit -m "feat(groupV2): 新增项目组表格列配置"
```

---

## Task 9: 使用情况弹窗 DescriptionModal

**Files:**
- Create: `src/views/groupV2/components/DescriptionModal.vue`

**Interfaces:**
- Consumes: 无外部依赖
- Produces:
  - Vue 组件 `<description-modal :visible.sync="x" :modal-data="{ dataSource: [] }" />`

- [ ] **Step 1: 写入 `src/views/groupV2/components/DescriptionModal.vue`**

```vue
<template>
  <el-dialog
    :visible.sync="visible"
    title="使用情况"
    :width="'800px'"
    append-to-body
  >
    <div class="usage-modal">
      <el-table :data="dataSource" border stripe size="medium">
        <el-table-column prop="application" label="应用" />
        <el-table-column prop="function" label="功能" width="200" />
        <el-table-column prop="instanceCode" label="实例编码" width="150" />
        <el-table-column prop="usageTime" label="使用时间" width="180" />
      </el-table>
    </div>
  </el-dialog>
</template>

<script>
export default {
  name: 'DescriptionModal',
  props: {
    visible: { type: Boolean, default: false },
    modalData: { type: Object, default: () => ({}) },
  },
  data() {
    return {
      dataSource: [
        { application: 'CRM', function: '客户关系管理', instanceCode: '110112', usageTime: '2025/10/10 23:39:40' },
      ],
    }
  },
  computed: {
    visible: {
      get() { return this.$props.visible },
      set(val) { this.$emit('update:visible', val) },
    },
  },
  watch: {
    modalData: {
      immediate: true,
      handler(newVal) {
        if (newVal && newVal.dataSource) {
          this.dataSource = newVal.dataSource
        }
      },
    },
  },
}
</script>

<style scoped lang="scss">
.usage-modal {
  padding: 16px;
}
</style>
```

> 注意：`computed.visible` 与 `props.visible` 同名会冲突，需把 computed 改名为 `dialogVisible`，并修改模板 `:visible.sync="dialogVisible"`。修正版见下。

- [ ] **Step 2: 修正命名冲突**

修正后的 `<script>` 与模板：

```vue
<template>
  <el-dialog
    :visible.sync="dialogVisible"
    title="使用情况"
    :width="'800px'"
    append-to-body
  >
    <div class="usage-modal">
      <el-table :data="dataSource" border stripe size="medium">
        <el-table-column prop="application" label="应用" />
        <el-table-column prop="function" label="功能" width="200" />
        <el-table-column prop="instanceCode" label="实例编码" width="150" />
        <el-table-column prop="usageTime" label="使用时间" width="180" />
      </el-table>
    </div>
  </el-dialog>
</template>

<script>
export default {
  name: 'DescriptionModal',
  props: {
    visible: { type: Boolean, default: false },
    modalData: { type: Object, default: () => ({}) },
  },
  data() {
    return {
      dataSource: [],
    }
  },
  computed: {
    dialogVisible: {
      get() { return this.visible },
      set(val) { this.$emit('update:visible', val) },
    },
  },
  watch: {
    modalData: {
      immediate: true,
      handler(newVal) {
        if (newVal && newVal.dataSource) {
          this.dataSource = newVal.dataSource
        } else {
          this.dataSource = []
        }
      },
    },
  },
}
</script>
```

> 直接以修正版覆盖 Step 1 的文件内容，不要保留冲突版本。

- [ ] **Step 3: 请用户自行 commit**

```bash
git add src/views/groupV2/components/DescriptionModal.vue
git commit -m "feat(groupV2): 新增使用情况弹窗组件"
```

---

## Task 10: GroupAdd 项目组表单弹窗

**Files:**
- Create: `src/views/groupV2/components/GroupAdd.vue`

**Interfaces:**
- Consumes:
  - `requestPostBusinessPoolAddOrUpdate(data)` from `@/api/organizationV2/businessPool`
  - `requestGetProjectList(data)` from `@/api/organizationV2/project`
- Produces:
  - Vue 组件 `<group-add :show.sync="x" :group-info="obj" @refresh="cb" />`

- [ ] **Step 1: 写入 `src/views/groupV2/components/GroupAdd.vue`**

```vue
<template>
  <el-dialog
    :visible.sync="dialogVisible"
    :title="groupInfo.id ? '编辑项目组' : '新增项目组'"
    :width="'500px'"
    :close-on-click-modal="false"
    append-to-body
  >
    <el-form
      ref="formRef"
      :model="form"
      :rules="rules"
      label-width="100px"
    >
      <el-form-item label="项目组名称" prop="name">
        <el-input v-model="form.name" placeholder="请输入项目组名称" maxlength="50" show-word-limit />
      </el-form-item>
      <el-form-item label="项目组编码" prop="code">
        <el-input
          v-model="form.code"
          placeholder="请输入项目组编码"
          maxlength="50"
          :disabled="!!groupInfo.id"
        />
      </el-form-item>
      <el-form-item label="关联项目" prop="projectIdList">
        <el-select
          v-model="form.projectIdList"
          multiple
          filterable
          clearable
          placeholder="请选择关联项目"
          style="width: 100%"
        >
          <el-option
            v-for="p in projectList"
            :key="p.value"
            :label="p.label"
            :value="p.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="描述" prop="description">
        <el-input
          v-model="form.description"
          type="textarea"
          :rows="4"
          maxlength="500"
          show-word-limit
          placeholder="请输入描述信息"
        />
      </el-form-item>
    </el-form>
    <div slot="footer">
      <el-button @click="handleCancel">取消</el-button>
      <el-button type="primary" :loading="submitting" @click="handleSubmit">确定</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { Message } from 'element-ui'
import { requestPostBusinessPoolAddOrUpdate } from '@/api/organizationV2/businessPool'
import { requestGetProjectList } from '@/api/organizationV2/project'

export default {
  name: 'GroupAdd',
  props: {
    show: { type: Boolean, default: false },
    groupInfo: { type: Object, default: () => ({}) },
  },
  data() {
    return {
      form: {
        name: '',
        code: '',
        projectIdList: [],
        description: '',
      },
      projectList: [],
      submitting: false,
      rules: {
        name: [
          { required: true, message: '请输入项目组名称', trigger: 'blur' },
          { max: 50, message: '不能超过50个字符', trigger: 'blur' },
        ],
        code: [
          { required: true, message: '请输入项目组编码', trigger: 'blur' },
          { pattern: /^[A-Za-z0-9]+$/, message: '只能包含字母和数字', trigger: 'blur' },
        ],
      },
    }
  },
  computed: {
    dialogVisible: {
      get() { return this.show },
      set(val) { this.$emit('update:show', val) },
    },
  },
  watch: {
    show(val) {
      if (val) {
        this.fetchProjectList()
        const info = this.groupInfo || {}
        this.form = {
          id: info.id,
          name: info.name || '',
          code: info.code || '',
          projectIdList: info.projectIdList || [],
          description: info.description || '',
        }
        this.$nextTick(() => {
          if (this.$refs.formRef) this.$refs.formRef.clearValidate()
        })
      }
    },
  },
  methods: {
    async fetchProjectList() {
      try {
        const res = await requestGetProjectList({ pageNum: 1, pageSize: 1000 })
        const list = (res && (res.d && (res.d.list || res.d.data) || res.d)) || []
        this.projectList = (Array.isArray(list) ? list : []).map(p => ({
          label: p.name || p.projectName || p.pjName,
          value: p.id || p.projectId,
        }))
      } catch (e) {
        this.projectList = []
      }
    },
    handleCancel() {
      this.dialogVisible = false
    },
    async handleSubmit() {
      try {
        await this.$refs.formRef.validate()
      } catch (e) {
        return
      }
      this.submitting = true
      try {
        const submitData = {
          name: this.form.name,
          code: this.form.code,
          projectIdList: this.form.projectIdList,
          description: this.form.description,
        }
        if (this.groupInfo.id) submitData.id = this.groupInfo.id
        await requestPostBusinessPoolAddOrUpdate(submitData)
        Message.success(`项目组${this.groupInfo.id ? '更新' : '新增'}成功`)
        this.dialogVisible = false
        this.$nextTick(() => {
          this.$emit('refresh')
        })
      } catch (e) {
        // 拦截器已弹错
      } finally {
        this.submitting = false
      }
    },
  },
}
</script>
```

- [ ] **Step 2: 手测（与 Task 11 主页一起测）**

- [ ] **Step 3: 请用户自行 commit**

```bash
git add src/views/groupV2/components/GroupAdd.vue
git commit -m "feat(groupV2): 新增项目组表单弹窗"
```

---

## Task 11: 项目组管理主页

**Files:**
- Create: `src/views/groupV2/index.vue`

**Interfaces:**
- Consumes:
  - `requestPostBusinessPoolPage(params)`、`requestGetBusinessPoolDetail(id)`、`requestGetBusinessPoolUsageDescriptions(id)` from `@/api/organizationV2/businessPool`
  - `groupTableColumns` from `./data.config`
  - `<group-add>` from `./components/GroupAdd.vue`
  - `<description-modal>` from `./components/DescriptionModal.vue`
  - `<Pagination>`、`<EmptyArea>`、`<LoadingArea>` 全局组件
- Produces:
  - 路由 `/organization/group` 对应的视图组件

- [ ] **Step 1: 写入 `src/views/groupV2/index.vue`**

```vue
<template>
  <div class="group-v2-page">
    <div class="mg-tit-bar">
      <h1>项目组管理</h1>
    </div>
    <div class="mg-con-box">
      <div class="mg-search-box">
        <el-form :inline="true" :model="searchData" size="small">
          <el-form-item label="关键字">
            <el-input
              v-model="searchData.keyword"
              placeholder="请输入项目组ID、项目组名称搜索"
              clearable
              style="width: 280px"
            />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" icon="el-icon-search" @click="searchFuc">搜索</el-button>
            <el-button @click="resetSearch">重置</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div v-if="checkPermission('OrganizationEdit')" class="mg-operation-box">
        <el-button type="primary" plain @click="handleAdd">创建项目组</el-button>
      </div>
      <div class="mg-result-box hasloading">
        <LoadingArea v-show="table.listLoading" />
        <el-table v-if="table.pageData.length" :data="table.pageData" stripe border>
          <el-table-column
            v-for="col in staticColumns"
            :key="col.prop"
            :prop="col.prop"
            :label="col.label"
            :width="col.width"
            :min-width="col.minWidth"
            :align="col.align || 'left'"
            :formatter="col.formatter ? (row, c, val) => col.formatter(row) : undefined"
          />
          <el-table-column label="使用情况" width="100" align="center">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="handleViewUsage(row)">查看</el-button>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="120" align="center" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="handleEdit(row)">编辑</el-button>
            </template>
          </el-table-column>
        </el-table>
        <EmptyArea v-show="!table.listLoading && !table.pageData.length" />
      </div>
      <div class="mg-pagination-box">
        <Pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="getPageList"
        />
      </div>
    </div>

    <group-add :show.sync="showGroupEdit" :group-info="currentGroupInfo" @refresh="refreshList" />
    <description-modal :visible.sync="showDescriptionModal" :modal-data="descriptionModalData" />
  </div>
</template>

<script>
import { Message } from 'element-ui'
import {
  requestPostBusinessPoolPage,
  requestGetBusinessPoolDetail,
  requestGetBusinessPoolUsageDescriptions,
} from '@/api/organizationV2/businessPool'
import { groupTableColumns } from './data.config'
import GroupAdd from './components/GroupAdd.vue'
import DescriptionModal from './components/DescriptionModal.vue'

export default {
  name: 'GroupV2Index',
  components: { GroupAdd, DescriptionModal },
  data() {
    return {
      searchData: { keyword: '' },
      table: {
        pageIndex: 1,
        pageSize: 20,
        total: 0,
        pageData: [],
        listLoading: false,
      },
      showGroupEdit: false,
      currentGroupInfo: {},
      showDescriptionModal: false,
      descriptionModalData: {},
    }
  },
  computed: {
    staticColumns() {
      // 排除 slot 列（usage、action）
      return groupTableColumns.filter(c => !c.slotName)
    },
  },
  created() {
    this.getPageList()
  },
  methods: {
    async getPageList() {
      this.table.listLoading = true
      try {
        const res = await requestPostBusinessPoolPage({
          pageIndex: this.table.pageIndex,
          pageSize: this.table.pageSize,
          keyword: this.searchData.keyword,
        })
        const d = (res && res.d) || {}
        this.table.pageData = d.list || d.data || []
        this.table.total = d.total || d.totalCount || 0
      } catch (e) {
        this.table.pageData = []
        this.table.total = 0
      } finally {
        this.table.listLoading = false
      }
    },
    searchFuc() {
      this.table.pageIndex = 1
      this.getPageList()
    },
    resetSearch() {
      this.searchData.keyword = ''
      this.table.pageIndex = 1
      this.getPageList()
    },
    handleAdd() {
      this.currentGroupInfo = {}
      this.showGroupEdit = true
    },
    async handleEdit(row) {
      try {
        const res = await requestGetBusinessPoolDetail(row.id)
        this.currentGroupInfo = (res && res.d) || row
        this.showGroupEdit = true
      } catch (e) {
        Message.error('获取项目组详情失败')
      }
    },
    async handleViewUsage(row) {
      try {
        const res = await requestGetBusinessPoolUsageDescriptions(row.id)
        this.descriptionModalData = { dataSource: (res && res.d) || [] }
        this.showDescriptionModal = true
      } catch (e) {
        Message.error('获取使用情况列表失败')
      }
    },
    refreshList() {
      this.getPageList()
    },
  },
}
</script>

<style lang="scss" scoped>
.group-v2-page {
  padding: 20px;
  .mg-tit-bar {
    margin-bottom: 16px;
    h1 { font-size: 18px; font-weight: 500; }
  }
  .mg-search-box {
    margin-bottom: 12px;
  }
  .mg-operation-box {
    margin-bottom: 12px;
  }
  .mg-pagination-box {
    margin-top: 12px;
    text-align: right;
  }
}
</style>
```

- [ ] **Step 2: 手测（与 Task 12 路由后统一测）**

- [ ] **Step 3: 请用户自行 commit**

```bash
git add src/views/groupV2/index.vue
git commit -m "feat(groupV2): 新增项目组管理主页"
```

---

## Task 12: 路由模块与合并

**Files:**
- Create: `src/router/modules/organizationV2.js`
- Modify: `src/router/index.js`

**Interfaces:**
- Consumes: `Layout` from `@/layout`
- Produces: 路由 `/organization/new`、`/organization/group`

- [ ] **Step 1: 写入 `src/router/modules/organizationV2.js`**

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

- [ ] **Step 2: 修改 `src/router/index.js`**

在文件顶部 import 区加入：

```js
import organizationV2 from "./modules/organizationV2";
```

在 `constantRoutes` 数组中 `...organization,` 之后加入 `...organizationV2,`：

```js
export const constantRoutes = [
  ...auth,
  ...account,
  ...role,
  ...permission,
  ...authconfig,
  ...loginlog,
  ...organization,
  ...organizationV2,
  ...menu,
  // ... 其余保持原样
]
```

- [ ] **Step 3: 手测（最终验证）**

启动 `npm run dev`，登录后直接访问：
- `http://localhost:<port>/organization/new` — 验证：
  - 左侧树加载、搜索、点击节点、添加集团/项目组/项目、编辑、删除、刷新。
  - 右侧详情字段 label 随类型变化、成员表格分页、添加成员（role-selector 弹窗）、移除成员。
  - 4 层组织（集团/项目组/项目/商户）按钮显隐正确：level<3 显示「+」dropdown，level>=3 不显示。
- `http://localhost:<port>/organization/group` — 验证：
  - 列表分页、搜索、重置、创建项目组（含关联项目多选）、编辑、使用情况弹窗。

控制台关注：接口路径 `/pmsnapi/api/pmsn/organization/v2/*` 与 `/pmsnapi/api/pmsn/app/userBusinessPool/*` 是否 200，`updateKeyChildren` 是否报 warning。

- [ ] **Step 4: 请用户自行 commit**

```bash
git add src/router/modules/organizationV2.js src/router/index.js
git commit -m "feat(router): 新增组织架构 v2 与项目组管理路由"
```

---

## 验收清单

实现完成后，逐项确认：

- [ ] `/organization/new` 可访问，左侧树加载、搜索、懒加载展开正常。
- [ ] 添加集团/项目组/项目节点，抽屉表单提交后树刷新。
- [ ] 编辑组织节点，编码字段禁用，提交后详情更新。
- [ ] 删除组织节点（含二次确认），父节点子项刷新。
- [ ] 4 层组织 level 判断正确：项目、商户节点无「+」按钮。
- [ ] 右侧成员表格分页、添加成员（role-selector 全流程）、移除成员（含二次确认）。
- [ ] `/organization/group` 可访问，列表分页、搜索、重置。
- [ ] 创建项目组：名称/编码/关联项目多选/描述，提交后列表刷新。
- [ ] 编辑项目组：编码禁用，详情回填。
- [ ] 使用情况弹窗打开、表格列展示正确。
- [ ] 旧版 `/organization/list` 仍可访问，功能不受影响。
- [ ] 浏览器控制台无未捕获错误，接口路径正确。
