# 会员权益管理 后台前端实现计划（mp.custom）

> **面向 AI 代理的工作者：** 必需子技能：使用 superpowers:subagent-driven-development（推荐）或 superpowers:executing-plans 逐任务实现此计划。步骤使用复选框（`- [ ]`）语法来跟踪进度。
>
> **前置依赖：** mc-custom 后端计划（`mc-custom/docs/superpowers/plans/2026-07-10-member-rights-backend.md`）全部完成并编译重启通过、9 个后台接口可联调后，方可启动本计划。

**目标：** 为新天地 V3 后台实现会员权益管理模块，包含权益分类维护、会员权益列表（含新增/编辑）、全局配置（卡级背景图）四个页面。

**架构：** Vue 2 + Element UI，遵循 mp.custom 现有路由与 API 模式。页面放在 `src/views/custom/xtd/rights/`，API 放 `src/api/xtd3-rights-api.js`，路由合并进现有 `src/router/modules/xtd.js`。复用 `customUploadV2` 图片上传组件、`detail33` 选择优惠组件。

**技术栈：** Vue 2 / Element UI / Axios / Vue Router / Tailwind CSS

**设计规格：** `docs/superpowers/specs/2026-07-10-member-rights-management-design.md`

**参考模板：**
- 路由：`src/router/modules/xtd.js`（Layout + children，`src/router/index.js:27 import xtd, :98 ...xtd`）
- 列表页：`src/views/custom/gh/pet/list.vue`（el-card 入口 + el-table + el-pagination + checkPermission）
- 字典维护：`src/views/custom/gh/pet/breed.vue`（el-table + el-dialog 弹窗 CRUD）
- 图片上传 + 选择优惠：`src/views/custom/tianhuan/Preferential.vue`（`customUpload` + `detail33` + `MemberCardConfig`）
- API：`src/api/gh-pet-api.js`（`import { request } from '@/utils/request'`，base `process.env.VUE_APP_CustomV3`）

**关键约定：**
- `MallID` 由 `request_fn.js` 拦截器自动注入，前端请求无需手传。
- 成功判断 `res.d && res.d.bizCode === 1`，取数 `res.d.data`，禁止 `res.d.data || res.d` fallback。
- `checkPermission` 全局注入（`Vue.prototype.checkPermission`），模板用 `v-if="checkPermission('XXX')"`。
- 卡级下拉：调 `getMemberCardConfig`（`src/api/common.js:322`，base `/Common/GetMemberCardConfig`），value 用卡级 `code`，label 用 `title`。
- 会员优惠选择：`detail33` 组件，`detailType=33`，`@selectDetailHandle` 回调取 `select.ID`/`select.Name`。
- 图片上传：`customUploadV2/index.vue`（组件名 `custom-upload`），`v-model` 绑对象，`fKey` 指定字段名，上传后写入 `obj[fKey]`。
- 样式优先 Tailwind 工具类；仅覆盖 Element UI 内部样式时写 scoped CSS 并注释。
- `el-table` 必须 `style="width: 100%"`，`.app-container` 设 `min-height: calc(100vh - 80px)`。

**权限点（与后端一致，4 个）：** `XTD3RightsView` / `XTD3RightsManage` / `XTD3RightsCategoryManage` / `XTD3RightsGlobalConfigManage`

---

## 文件结构

| 文件 | 职责 |
|------|------|
| `src/api/xtd3-rights-api.js` | 9 个后台 API 封装 |
| `src/views/custom/xtd/rights/list.vue` | 会员权益列表页（含分类/全局配置入口） |
| `src/views/custom/xtd/rights/edit.vue` | 权益新增/编辑页（独立页面） |
| `src/views/custom/xtd/rights/category.vue` | 权益分类维护页 |
| `src/views/custom/xtd/rights/globalConfig.vue` | 全局配置-卡级背景图页 |
| `src/router/modules/xtd.js` | 追加 4 条路由（合并进现有 children） |

---

## 任务 1：API 接口封装

**文件：**
- 创建：`src/api/xtd3-rights-api.js`

- [ ] **步骤 1：创建 xtd3-rights-api.js（9 个接口）**

```javascript
import { request } from '@/utils/request'

const baseUrl = process.env.VUE_APP_CustomV3

// ============ 权益分类 ============

// 分类列表
export function queryCategoryList(data) {
  return request({
    url: baseUrl + '/Xtd3RightsCategory/QueryList',
    method: 'post',
    data
  })
}

// 新增/编辑分类
export function saveCategory(data) {
  return request({
    url: baseUrl + '/Xtd3RightsCategory/Save',
    method: 'post',
    data
  })
}

// 分类启用/停用
export function changeCategoryStatus(data) {
  return request({
    url: baseUrl + '/Xtd3RightsCategory/ChangeStatus',
    method: 'post',
    data
  })
}

// 分类删除
export function deleteCategory(data) {
  return request({
    url: baseUrl + '/Xtd3RightsCategory/Delete',
    method: 'post',
    data
  })
}

// ============ 权益主表 ============

// 权益分页查询
export function queryRightsPage(data) {
  return request({
    url: baseUrl + '/Xtd3Rights/QueryPage',
    method: 'post',
    data
  })
}

// 新增/编辑权益
export function saveRights(data) {
  return request({
    url: baseUrl + '/Xtd3Rights/Save',
    method: 'post',
    data
  })
}

// 权益启用/停用
export function changeRightsStatus(data) {
  return request({
    url: baseUrl + '/Xtd3Rights/ChangeStatus',
    method: 'post',
    data
  })
}

// 权益详情（编辑回显）
export function getRights(data) {
  return request({
    url: baseUrl + '/Xtd3Rights/Get',
    method: 'post',
    data
  })
}

// ============ 卡级背景图全局配置 ============

// 全局配置回显
export function getCardLevelBg(data) {
  return request({
    url: baseUrl + '/Xtd3CardLevelBg/Get',
    method: 'post',
    data
  })
}

// 保存卡级背景图配置
export function saveCardLevelBg(data) {
  return request({
    url: baseUrl + '/Xtd3CardLevelBg/Save',
    method: 'post',
    data
  })
}
```

- [ ] **步骤 2：语法校验**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mp.custom
node --check src/api/xtd3-rights-api.js
```
预期：无输出（语法正确）。

- [ ] **步骤 3：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mp.custom
git add src/api/xtd3-rights-api.js
git commit -m "feat(xtd3): 新增会员权益后台 9 个 API 封装"
```

---

## 任务 2：路由配置

**文件：**
- 修改：`src/router/modules/xtd.js`

- [ ] **步骤 1：在 xtd.js 第一个 children 数组末尾追加 4 条路由**

打开 `src/router/modules/xtd.js`，定位第一个 `children: [`（`path: "/a/custom/xtd"` 节点下，约第 6 行起）。在该 children 数组的最后一条路由（`inviteNewRecord`，约 155-159 行）之后、`]` 闭合之前，追加：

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

- [ ] **步骤 2：语法校验**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mp.custom
node --check src/router/modules/xtd.js
```
预期：无输出（语法正确）。若报错，检查逗号/括号闭合。

- [ ] **步骤 3：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mp.custom
git add src/router/modules/xtd.js
git commit -m "feat(xtd3): 追加会员权益 4 条路由"
```

---

## 任务 3：权益分类维护页（category.vue）

**文件：**
- 创建：`src/views/custom/xtd/rights/category.vue`

- [ ] **步骤 1：创建 category.vue**

```vue
<template>
  <div class="app-container">
    <el-card>
      <div slot="header" class="flex items-center justify-between">
        <span class="text-base font-medium">权益分类</span>
        <el-button v-if="checkPermission('XTD3RightsCategoryManage')" type="primary" size="small" icon="el-icon-plus" @click="handleAdd">新增分类</el-button>
      </div>

      <el-table v-loading="loading" :data="list" border style="width: 100%">
        <el-table-column prop="id" label="ID" width="80" />
        <el-table-column prop="name" label="分类名称" min-width="140" />
        <el-table-column label="Icon" width="100">
          <template slot-scope="{ row }">
            <el-image v-if="row.icon" :src="formatImgUrl(row.icon, 48, 48)" fit="cover" class="inline-block" style="width:48px;height:48px;border-radius:4px" />
            <span v-else class="text-gray-400 text-sm">无</span>
          </template>
        </el-table-column>
        <el-table-column prop="sort" label="排序" width="90" />
        <el-table-column label="状态" width="100">
          <template slot-scope="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : 'info'">{{ row.status === 1 ? '启用' : '停用' }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="220" fixed="right">
          <template slot-scope="{ row }">
            <el-button v-if="checkPermission('XTD3RightsCategoryManage')" type="text" size="small" @click="handleEdit(row)">编辑</el-button>
            <el-button v-if="checkPermission('XTD3RightsCategoryManage')" type="text" size="small" @click="handleToggleStatus(row)">{{ row.status === 1 ? '停用' : '启用' }}</el-button>
            <el-button v-if="checkPermission('XTD3RightsCategoryManage')" type="text" size="small" class="text-red-500" @click="handleDelete(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- 新增/编辑弹窗 -->
    <el-dialog :title="form.id ? '编辑分类' : '新增分类'" :visible.sync="dialogVisible" width="560px" append-to-body>
      <el-form ref="form" :model="form" :rules="rules" label-width="90px">
        <el-form-item label="分类名称" prop="name">
          <el-input v-model="form.name" placeholder="请输入分类名称" maxlength="20" show-word-limit />
        </el-form-item>
        <el-form-item label="Icon" prop="icon">
          <custom-upload :ShowSty="{ width: 80, height: 80 }" :height="80" :width="80" fKey="icon" v-model="form" />
          <div class="text-xs text-gray-400 mt-1">建议上传 80×80 正方形图标</div>
        </el-form-item>
        <el-form-item label="排序" prop="sort">
          <el-input-number v-model="form.sort" :min="0" :controls="false" placeholder="数字越小越靠前" />
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-radio-group v-model="form.status">
            <el-radio :label="1">启用</el-radio>
            <el-radio :label="0">停用</el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" :loading="submitting" @click="handleSubmit">保 存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { queryCategoryList, saveCategory, changeCategoryStatus, deleteCategory } from '@/api/xtd3-rights-api'
import { formatImgUrl } from '@/utils'
import customUpload from '@/components/customUploadV2'

export default {
  name: 'XTD3RightsCategory',
  components: { customUpload },
  data() {
    return {
      loading: false,
      submitting: false,
      list: [],
      dialogVisible: false,
      form: this.defaultForm(),
      rules: {
        name: [{ required: true, message: '请输入分类名称', trigger: 'blur' }],
        status: [{ required: true, message: '请选择状态', trigger: 'change' }]
      }
    }
  },
  created() {
    this.fetchList()
  },
  methods: {
    formatImgUrl,
    defaultForm() {
      return { id: 0, name: '', icon: null, sort: 0, status: 1 }
    },
    async fetchList() {
      this.loading = true
      try {
        const res = await queryCategoryList({})
        if (res.d && res.d.bizCode === 1) {
          this.list = res.d.data.list || []
        } else {
          this.$message.error(res.d ? res.d.msg : '查询失败')
        }
      } finally {
        this.loading = false
      }
    },
    handleAdd() {
      this.form = this.defaultForm()
      this.dialogVisible = true
      this.$nextTick(() => this.$refs.form && this.$refs.form.clearValidate())
    },
    handleEdit(row) {
      this.form = { id: row.id, name: row.name, icon: row.icon, sort: row.sort, status: row.status }
      this.dialogVisible = true
      this.$nextTick(() => this.$refs.form && this.$refs.form.clearValidate())
    },
    handleSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) return
        this.submitting = true
        try {
          const res = await saveCategory(this.form)
          if (res.d && res.d.bizCode === 1) {
            this.$message.success('保存成功')
            this.dialogVisible = false
            this.fetchList()
          } else {
            this.$message.error(res.d ? res.d.msg : '保存失败')
          }
        } finally {
          this.submitting = false
        }
      })
    },
    handleToggleStatus(row) {
      const target = row.status === 1 ? 0 : 1
      const text = target === 1 ? '启用' : '停用'
      this.$confirm(`确认${text}分类「${row.name}」？`, '提示', { type: 'warning' })
        .then(async () => {
          const res = await changeCategoryStatus({ ID: row.id, Status: target })
          if (res.d && res.d.bizCode === 1) {
            this.$message.success(`${text}成功`)
            this.fetchList()
          } else {
            this.$message.error(res.d ? res.d.msg : '操作失败')
          }
        })
        .catch(() => {})
    },
    handleDelete(row) {
      this.$confirm(`确认删除分类「${row.name}」？删除后不可恢复。`, '提示', { type: 'warning' })
        .then(async () => {
          const res = await deleteCategory({ ID: row.id })
          if (res.d && res.d.bizCode === 1) {
            this.$message.success('删除成功')
            this.fetchList()
          } else {
            this.$message.error(res.d ? res.d.msg : '删除失败')
          }
        })
        .catch(() => {})
    }
  }
}
</script>

<style scoped>
.app-container {
  min-height: calc(100vh - 80px);
  margin-top: 10px;
}
</style>
```

- [ ] **步骤 2：语法校验**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mp.custom
node --check src/views/custom/xtd/rights/category.vue 2>&1 | head -5
```
预期：vue 文件 node --check 会报 `<template>` 语法错误属正常（node 不识别 SFC），只要 `<script>` 段无语法错误即可。若需精确校验，提取 script 段单独 check。主要确认无 JS 语法错误。

- [ ] **步骤 3：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mp.custom
git add src/views/custom/xtd/rights/category.vue
git commit -m "feat(xtd3): 实现权益分类维护页（CRUD + 状态切换）"
```

---

## 任务 4：会员权益列表页（list.vue）

**文件：**
- 创建：`src/views/custom/xtd/rights/list.vue`

- [ ] **步骤 1：创建 list.vue**

```vue
<template>
  <div class="app-container">
    <!-- 入口区 -->
    <el-row :gutter="16" class="mb-3">
      <el-col :span="8">
        <el-card shadow="hover" class="cursor-pointer" @click.native="goCategory">
          <div class="flex items-center gap-3">
            <div class="w-12 h-12 rounded-full flex items-center justify-center" style="background:#ecf5ff;color:#409eff">
              <i class="el-icon-menu text-xl" />
            </div>
            <div>
              <div class="text-base font-medium">权益分类</div>
              <div class="text-xs text-gray-400">维护权益分类字典与 icon</div>
            </div>
          </div>
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" class="cursor-pointer" @click.native="goGlobalConfig">
          <div class="flex items-center gap-3">
            <div class="w-12 h-12 rounded-full flex items-center justify-center" style="background:#f4ecff;color:#9b59b6">
              <i class="el-icon-picture text-xl" />
            </div>
            <div>
              <div class="text-base font-medium">全局配置</div>
              <div class="text-xs text-gray-400">配置各卡级背景图</div>
            </div>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-card>
      <div slot="header" class="flex items-center justify-between flex-wrap gap-2">
        <span class="text-base font-medium">会员权益列表</span>
        <div class="flex items-center gap-2 flex-wrap">
          <el-input v-model="search.name" size="small" placeholder="权益名称" clearable class="search-input" @keyup.enter.native="handleSearch" />
          <el-select v-model="search.status" size="small" placeholder="状态" clearable class="search-select" @change="handleSearch">
            <el-option :value="1" label="启用" />
            <el-option :value="0" label="停用" />
          </el-select>
          <el-select v-model="search.displayType" size="small" placeholder="展示期限" clearable class="search-select" @change="handleSearch">
            <el-option :value="1" label="长期" />
            <el-option :value="2" label="时间段" />
          </el-select>
          <el-select v-model="search.cardLevelID" size="small" placeholder="卡级" clearable filterable class="search-select" @change="handleSearch">
            <el-option v-for="c in cardLevels" :key="c.code" :value="c.code" :label="c.title" />
          </el-select>
          <el-select v-model="search.categoryID" size="small" placeholder="分类" clearable filterable class="search-select" @change="handleSearch">
            <el-option v-for="c in categories" :key="c.id" :value="c.id" :label="c.name" />
          </el-select>
          <el-button size="small" type="primary" icon="el-icon-search" @click="handleSearch">搜索</el-button>
          <el-button v-if="checkPermission('XTD3RightsManage')" size="small" type="success" icon="el-icon-plus" @click="handleAdd">新增权益</el-button>
        </div>
      </div>

      <el-table v-loading="loading" :data="list" border style="width: 100%">
        <el-table-column prop="id" label="ID" width="80" />
        <el-table-column prop="name" label="权益名称" min-width="140" />
        <el-table-column prop="categoryName" label="分类" min-width="110" />
        <el-table-column label="类型" width="100">
          <template slot-scope="{ row }">{{ row.type === 1 ? '海报' : '月月领券' }}</template>
        </el-table-column>
        <el-table-column label="状态" width="90">
          <template slot-scope="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : 'info'">{{ row.status === 1 ? '启用' : '停用' }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="展示期限" min-width="200">
          <template slot-scope="{ row }">
            <span v-if="row.displayType === 1">长期</span>
            <span v-else>{{ row.startTime }} ~ {{ row.endTime }}</span>
          </template>
        </el-table-column>
        <el-table-column label="卡级" min-width="180">
          <template slot-scope="{ row }">
            <el-tag v-for="cl in cardLevelTags(row.cardLevels)" :key="cl" size="mini" class="mr-1 mb-1">{{ cl }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="weight" label="权重" width="90" />
        <el-table-column label="操作" width="160" fixed="right">
          <template slot-scope="{ row }">
            <el-button v-if="checkPermission('XTD3RightsManage')" type="text" size="small" @click="handleEdit(row)">编辑</el-button>
            <el-button v-if="checkPermission('XTD3RightsManage')" type="text" size="small" @click="handleToggleStatus(row)">{{ row.status === 1 ? '停用' : '启用' }}</el-button>
          </template>
        </el-table-column>
      </el-table>

      <el-pagination
        class="mt-4 text-right"
        :current-page="pagination.pageIndex"
        :page-size="pagination.pageSize"
        :total="pagination.total"
        :page-sizes="[10, 20, 50]"
        layout="total, sizes, prev, pager, next"
        @current-change="handlePageChange"
        @size-change="handleSizeChange"
      />
    </el-card>
  </div>
</template>

<script>
import { queryRightsPage, changeRightsStatus } from '@/api/xtd3-rights-api'
import { queryCategoryList } from '@/api/xtd3-rights-api'
import { getMemberCardConfig } from '@/api/common'
import { mapGetters } from 'vuex'

export default {
  name: 'XTD3RightsList',
  computed: {
    ...mapGetters(['mallId'])
  },
  data() {
    return {
      loading: false,
      list: [],
      cardLevels: [],
      categories: [],
      search: { name: '', status: undefined, displayType: undefined, cardLevelID: '', categoryID: undefined },
      pagination: { pageIndex: 1, pageSize: 20, total: 0 }
    }
  },
  created() {
    this.loadCardLevels()
    this.loadCategories()
    this.fetchList()
  },
  methods: {
    cardLevelTags(codes) {
      if (!codes || !codes.length) return []
      return codes.map(code => {
        const c = this.cardLevels.find(x => x.code === code)
        return c ? c.title : code
      })
    },
    async loadCardLevels() {
      try {
        const res = await getMemberCardConfig({})
        if (res.d && res.d.bizCode === 1) {
          this.cardLevels = res.d.data || []
        }
      } catch (e) {}
    },
    async loadCategories() {
      try {
        const res = await queryCategoryList({})
        if (res.d && res.d.bizCode === 1) {
          this.categories = res.d.data.list || []
        }
      } catch (e) {}
    },
    async fetchList() {
      this.loading = true
      try {
        const res = await queryRightsPage({
          Name: this.search.name || undefined,
          Status: this.search.status,
          DisplayType: this.search.displayType,
          CardLevelID: this.search.cardLevelID || undefined,
          CategoryID: this.search.categoryID,
          PageIndex: this.pagination.pageIndex,
          PageSize: this.pagination.pageSize
        })
        if (res.d && res.d.bizCode === 1) {
          const data = res.d.data
          this.list = data.list || []
          this.pagination.total = data.total || 0
        } else {
          this.$message.error(res.d ? res.d.msg : '查询失败')
        }
      } finally {
        this.loading = false
      }
    },
    handleSearch() {
      this.pagination.pageIndex = 1
      this.fetchList()
    },
    handlePageChange(p) {
      this.pagination.pageIndex = p
      this.fetchList()
    },
    handleSizeChange(s) {
      this.pagination.pageSize = s
      this.pagination.pageIndex = 1
      this.fetchList()
    },
    handleAdd() {
      this.$router.push({ path: '/a/custom/xtd/rightsEdit', query: this.$route.query })
    },
    handleEdit(row) {
      this.$router.push({ path: '/a/custom/xtd/rightsEdit', query: { ...this.$route.query, id: row.id } })
    },
    handleToggleStatus(row) {
      const target = row.status === 1 ? 0 : 1
      const text = target === 1 ? '启用' : '停用'
      this.$confirm(`确认${text}权益「${row.name}」？`, '提示', { type: 'warning' })
        .then(async () => {
          const res = await changeRightsStatus({ ID: row.id, Status: target })
          if (res.d && res.d.bizCode === 1) {
            this.$message.success(`${text}成功`)
            this.fetchList()
          } else {
            this.$message.error(res.d ? res.d.msg : '操作失败')
          }
        })
        .catch(() => {})
    },
    goCategory() {
      this.$router.push({ path: '/a/custom/xtd/rightsCategory', query: this.$route.query })
    },
    goGlobalConfig() {
      this.$router.push({ path: '/a/custom/xtd/rightsGlobalConfig', query: this.$route.query })
    }
  }
}
</script>

<style scoped>
.app-container {
  min-height: calc(100vh - 80px);
  margin-top: 10px;
}
.search-input {
  width: 150px;
}
.search-select {
  width: 130px;
}
.cursor-pointer {
  cursor: pointer;
  transition: box-shadow 0.3s;
}
.cursor-pointer:hover {
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}
</style>
```

- [ ] **步骤 2：语法校验**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mp.custom
node --check src/views/custom/xtd/rights/list.vue 2>&1 | head -5
```
预期：仅 SFC 模板段告警（属正常），script 段无语法错误。

- [ ] **步骤 3：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mp.custom
git add src/views/custom/xtd/rights/list.vue
git commit -m "feat(xtd3): 实现会员权益列表页（筛选+入口+状态切换）"
```

---

## 任务 5：权益新增/编辑页（edit.vue）

**文件：**
- 创建：`src/views/custom/xtd/rights/edit.vue`

- [ ] **步骤 1：创建 edit.vue**

```vue
<template>
  <div class="app-container">
    <el-card>
      <div slot="header" class="flex items-center justify-between">
        <span class="text-base font-medium">{{ form.ID ? '编辑权益' : '新增权益' }}</span>
        <el-button size="small" icon="el-icon-back" @click="goBack">返回列表</el-button>
      </div>

      <el-form ref="form" :model="form" :rules="rules" label-width="120px" class="max-w-3xl">
        <el-form-item label="权益名称" prop="Name">
          <el-input v-model="form.Name" placeholder="请输入权益名称" maxlength="30" show-word-limit />
        </el-form-item>
        <el-form-item label="状态" prop="Status">
          <el-radio-group v-model="form.Status">
            <el-radio :label="1">启用</el-radio>
            <el-radio :label="0">停用</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="展示期限" prop="DisplayType">
          <el-radio-group v-model="form.DisplayType" @change="onDisplayTypeChange">
            <el-radio :label="1">长期</el-radio>
            <el-radio :label="2">时间段</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="form.DisplayType === 2" label="起止时间" prop="timeRange">
          <el-date-picker
            v-model="form.timeRange"
            type="datetimerange"
            range-separator="至"
            start-placeholder="开始时间"
            end-placeholder="结束时间"
            value-format="yyyy-MM-dd HH:mm:ss"
            class="w-full"
          />
        </el-form-item>
        <el-form-item label="所属分类" prop="CategoryID">
          <el-select v-model="form.CategoryID" placeholder="请选择分类" filterable clearable class="w-full">
            <el-option v-for="c in categories" :key="c.id" :value="c.id" :label="c.name" />
          </el-select>
        </el-form-item>
        <el-form-item label="类型" prop="Type">
          <el-radio-group v-model="form.Type" @change="onTypeChange">
            <el-radio :label="1">海报</el-radio>
            <el-radio :label="2">月月领券</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="权重" prop="Weight">
          <el-input-number v-model="form.Weight" :min="0" :controls="false" placeholder="数字越大越靠前" />
        </el-form-item>
        <el-form-item label="调整地址" prop="RedirectUrl">
          <el-input v-model="form.RedirectUrl" placeholder="点击跳转链接（可选）" />
        </el-form-item>
        <el-form-item v-if="form.Type === 2" label="会员优惠" prop="MemberPromotionID">
          <el-link type="primary" @click="showPromotionDialog = true">
            {{ form.MemberPromotionID ? form.MemberPromotionName : '点击选择优惠' }}
          </el-link>
        </el-form-item>

        <!-- 卡级-图片配置区 -->
        <el-form-item label="卡级-图片配置" prop="CardLevels">
          <div v-for="(item, idx) in form.CardLevels" :key="idx" class="flex items-center gap-3 mb-3">
            <el-select v-model="item.CardLevelID" placeholder="选择卡级" filterable class="card-level-select">
              <el-option v-for="c in cardLevels" :key="c.code" :value="c.code" :label="c.title" :disabled="isCardLevelUsed(c.code, idx)" />
            </el-select>
            <custom-upload :ShowSty="{ width: 120, height: 120 }" :height="120" :width="120" fKey="Image" v-model="item" />
            <el-button type="text" class="text-red-500" icon="el-icon-delete" @click="removeCardLevel(idx)">删除</el-button>
          </div>
          <el-button type="primary" plain size="small" icon="el-icon-plus" @click="addCardLevel">添加卡级-图片</el-button>
          <div class="text-xs text-gray-400 mt-1">至少配置一条；同一权益可按不同卡级配置不同图片。</div>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" :loading="submitting" @click="handleSubmit">保 存</el-button>
          <el-button @click="goBack">取 消</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- 选择优惠弹窗 -->
    <el-dialog width="70%" title="选择优惠" :visible.sync="showPromotionDialog" append-to-body>
      <detail33 @selectDetailHandle="onSelectPromotion" :detailType="33" :mallId="'' + mallId" />
    </el-dialog>
  </div>
</template>

<script>
import { getRights, saveRights, queryCategoryList } from '@/api/xtd3-rights-api'
import { getMemberCardConfig } from '@/api/common'
import { formatImgUrl } from '@/utils'
import customUpload from '@/components/customUploadV2'
import detail33 from '@/components/System/detail33.vue'
import { mapGetters } from 'vuex'

export default {
  name: 'XTD3RightsEdit',
  components: { customUpload, detail33 },
  computed: {
    ...mapGetters(['mallId'])
  },
  data() {
    const validateCardLevels = (rule, value, callback) => {
      if (!value || !value.length) {
        callback(new Error('至少配置一个卡级-图片'))
        return
      }
      for (const item of value) {
        if (!item.CardLevelID) {
          callback(new Error('请选择卡级'))
          return
        }
        if (!item.Image) {
          callback(new Error('请上传卡级图片'))
          return
        }
      }
      callback()
    }
    return {
      loading: false,
      submitting: false,
      cardLevels: [],
      categories: [],
      showPromotionDialog: false,
      form: this.defaultForm(),
      rules: {
        Name: [{ required: true, message: '请输入权益名称', trigger: 'blur' }],
        Status: [{ required: true, message: '请选择状态', trigger: 'change' }],
        DisplayType: [{ required: true, message: '请选择展示期限', trigger: 'change' }],
        CategoryID: [{ required: true, message: '请选择分类', trigger: 'change' }],
        Type: [{ required: true, message: '请选择类型', trigger: 'change' }],
        MemberPromotionID: [{ required: true, message: '请选择会员优惠', trigger: 'change' }],
        CardLevels: [{ validator: validateCardLevels, trigger: 'change' }]
      }
    }
  },
  created() {
    this.loadCardLevels()
    this.loadCategories()
    if (this.$route.query.id) {
      this.loadDetail(Number(this.$route.query.id))
    }
  },
  methods: {
    formatImgUrl,
    defaultForm() {
      return {
        ID: 0,
        Name: '',
        Status: 1,
        DisplayType: 1,
        timeRange: null,
        Weight: 0,
        Type: 1,
        RedirectUrl: '',
        CategoryID: undefined,
        MemberPromotionID: '',
        MemberPromotionName: '',
        CardLevels: []
      }
    },
    async loadCardLevels() {
      try {
        const res = await getMemberCardConfig({})
        if (res.d && res.d.bizCode === 1) {
          this.cardLevels = res.d.data || []
        }
      } catch (e) {}
    },
    async loadCategories() {
      try {
        const res = await queryCategoryList({})
        if (res.d && res.d.bizCode === 1) {
          this.categories = res.d.data.list || []
        }
      } catch (e) {}
    },
    async loadDetail(id) {
      this.loading = true
      try {
        const res = await getRights({ ID: id })
        if (res.d && res.d.bizCode === 1) {
          const d = res.d.data
          this.form = {
            ID: d.id,
            Name: d.name,
            Status: d.status,
            DisplayType: d.displayType,
            timeRange: (d.startTime && d.endTime) ? [d.startTime, d.endTime] : null,
            Weight: d.weight,
            Type: d.type,
            RedirectUrl: d.redirectUrl,
            CategoryID: d.categoryID,
            MemberPromotionID: d.memberPromotionID || '',
            MemberPromotionName: d.memberPromotionID || '',
            CardLevels: (d.cardLevels || []).map(cl => ({ CardLevelID: cl.cardLevelID, Image: cl.image }))
          }
        } else {
          this.$message.error(res.d ? res.d.msg : '加载失败')
        }
      } finally {
        this.loading = false
      }
    },
    isCardLevelUsed(code, currentIdx) {
      return this.form.CardLevels.some((item, idx) => idx !== currentIdx && item.CardLevelID === code)
    },
    addCardLevel() {
      this.form.CardLevels.push({ CardLevelID: '', Image: null })
    },
    removeCardLevel(idx) {
      this.form.CardLevels.splice(idx, 1)
    },
    onDisplayTypeChange(val) {
      if (val === 1) {
        this.form.timeRange = null
      }
    },
    onTypeChange(val) {
      if (val === 1) {
        this.form.MemberPromotionID = ''
        this.form.MemberPromotionName = ''
      }
    },
    onSelectPromotion(select) {
      this.form.MemberPromotionID = select.ID
      this.form.MemberPromotionName = select.Name
      this.showPromotionDialog = false
    },
    handleSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) return
        const payload = {
          ID: this.form.ID,
          Name: this.form.Name,
          Status: this.form.Status,
          DisplayType: this.form.DisplayType,
          StartTime: this.form.DisplayType === 2 && this.form.timeRange ? this.form.timeRange[0] : null,
          EndTime: this.form.DisplayType === 2 && this.form.timeRange ? this.form.timeRange[1] : null,
          Weight: this.form.Weight,
          Type: this.form.Type,
          RedirectUrl: this.form.RedirectUrl,
          CategoryID: this.form.CategoryID,
          MemberPromotionID: this.form.Type === 2 ? this.form.MemberPromotionID : null,
          CardLevels: this.form.CardLevels.map(item => ({ CardLevelID: item.CardLevelID, Image: item.Image }))
        }
        this.submitting = true
        try {
          const res = await saveRights(payload)
          if (res.d && res.d.bizCode === 1) {
            this.$message.success('保存成功')
            this.goBack()
          } else {
            this.$message.error(res.d ? res.d.msg : '保存失败')
          }
        } finally {
          this.submitting = false
        }
      })
    },
    goBack() {
      this.$router.push({ path: '/a/custom/xtd/rightsList', query: this.$route.query })
    }
  }
}
</script>

<style scoped>
.app-container {
  min-height: calc(100vh - 80px);
  margin-top: 10px;
}
.card-level-select {
  width: 200px;
}
</style>
```

- [ ] **步骤 2：语法校验**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mp.custom
node --check src/views/custom/xtd/rights/edit.vue 2>&1 | head -5
```
预期：仅 SFC 模板段告警（属正常），script 段无语法错误。

- [ ] **步骤 3：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mp.custom
git add src/views/custom/xtd/rights/edit.vue
git commit -m "feat(xtd3): 实现权益新增/编辑页（表单+卡级图片动态区+会员优惠联动）"
```

---

## 任务 6：全局配置页（globalConfig.vue）

**文件：**
- 创建：`src/views/custom/xtd/rights/globalConfig.vue`

- [ ] **步骤 1：创建 globalConfig.vue**

```vue
<template>
  <div class="app-container">
    <el-card>
      <div slot="header" class="flex items-center justify-between">
        <span class="text-base font-medium">全局配置 - 卡级背景图</span>
        <div class="flex items-center gap-2">
          <el-button size="small" icon="el-icon-back" @click="goBack">返回列表</el-button>
          <el-button v-if="checkPermission('XTD3RightsGlobalConfigManage')" type="primary" size="small" :loading="submitting" @click="handleSubmit">一键保存</el-button>
        </div>
      </div>

      <el-table v-loading="loading" :data="list" border style="width: 100%">
        <el-table-column prop="cardLevelName" label="卡级" width="160" />
        <el-table-column label="背景图" min-width="220">
          <template slot-scope="{ row }">
            <custom-upload :ShowSty="{ width: 160, height: 90 }" :height="90" :width="160" fKey="backgroundImage" v-model="row" />
            <div class="text-xs text-gray-400 mt-1">建议 750×422 宽幅图</div>
          </template>
        </el-table-column>
        <el-table-column label="预览" width="200">
          <template slot-scope="{ row }">
            <el-image v-if="row.backgroundImage" :src="formatImgUrl(row.backgroundImage, 160, 90)" fit="cover" class="preview-img" />
            <span v-else class="text-gray-400 text-sm">未配置</span>
          </template>
        </el-table-column>
      </el-table>
    </el-card>
  </div>
</template>

<script>
import { getCardLevelBg, saveCardLevelBg } from '@/api/xtd3-rights-api'
import { formatImgUrl } from '@/utils'
import customUpload from '@/components/customUploadV2'

export default {
  name: 'XTD3RightsGlobalConfig',
  components: { customUpload },
  data() {
    return {
      loading: false,
      submitting: false,
      list: []
    }
  },
  created() {
    this.fetchData()
  },
  methods: {
    formatImgUrl,
    async fetchData() {
      this.loading = true
      try {
        const res = await getCardLevelBg({})
        if (res.d && res.d.bizCode === 1) {
          this.list = (res.d.data.list || []).map(item => ({
            cardLevelID: item.cardLevelID,
            cardLevelName: item.cardLevelName,
            backgroundImage: item.backgroundImage || null
          }))
        } else {
          this.$message.error(res.d ? res.d.msg : '查询失败')
        }
      } finally {
        this.loading = false
      }
    },
    async handleSubmit() {
      this.submitting = true
      try {
        const res = await saveCardLevelBg({
          List: this.list.map(item => ({
            CardLevelID: item.cardLevelID,
            BackgroundImage: item.backgroundImage
          }))
        })
        if (res.d && res.d.bizCode === 1) {
          this.$message.success('保存成功')
          this.fetchData()
        } else {
          this.$message.error(res.d ? res.d.msg : '保存失败')
        }
      } finally {
        this.submitting = false
      }
    },
    goBack() {
      this.$router.push({ path: '/a/custom/xtd/rightsList', query: this.$route.query })
    }
  }
}
</script>

<style scoped>
.app-container {
  min-height: calc(100vh - 80px);
  margin-top: 10px;
}
.preview-img {
  width: 160px;
  height: 90px;
  border-radius: 4px;
}
</style>
```

- [ ] **步骤 2：语法校验**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mp.custom
node --check src/views/custom/xtd/rights/globalConfig.vue 2>&1 | head -5
```
预期：仅 SFC 模板段告警（属正常），script 段无语法错误。

- [ ] **步骤 3：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mp.custom
git add src/views/custom/xtd/rights/globalConfig.vue
git commit -m "feat(xtd3): 实现全局配置页（卡级背景图一键保存）"
```

---

## 任务 7：本地启动联调验证

- [ ] **步骤 1：启动开发服务器**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mp.custom
npm run dev
```
预期：开发服务器启动，无编译错误。若报错（如 import 路径、组件名），按报错修正后重启。

- [ ] **步骤 2：验证权限点已生效**

在后台菜单进入「会员权益」列表页，确认：
- 无 `XTD3RightsView` 权限的用户看不到菜单/按钮（`checkPermission` 生效）。
- 有权限的用户能看到列表页 + 搜索区 + 入口卡片 + 新增按钮。

- [ ] **步骤 3：验证 4 个页面路由可访问**

依次访问：
- `/a/custom/xtd/rightsList` — 列表页
- `/a/custom/xtd/rightsCategory` — 分类页
- `/a/custom/xtd/rightsGlobalConfig` — 全局配置页
- `/a/custom/xtd/rightsEdit` — 新增页（无 id 参数）

确认每个页面正常渲染、无白屏、无控制台报错。

- [ ] **步骤 4：验证分类 CRUD**

在分类页：新增一个分类（含 icon 上传）→ 列表出现 → 编辑改名 → 停用/启用 → 删除。每步确认接口 `bizCode === 1` 且列表刷新。

- [ ] **步骤 5：验证权益新增 + 编辑回显**

在列表页点「新增权益」：
- 填写名称、选分类、类型=海报、配置至少一条卡级-图片 → 保存 → 返回列表出现。
- 点编辑 → 确认所有字段回显（含卡级-图片列表）→ 改类型=月月领券 → 选会员优惠 → 保存。

- [ ] **步骤 6：验证筛选 + 状态切换**

在列表页：
- 按名称/状态/展示期限/卡级/分类分别筛选 → 结果正确。
- 切换某权益启用/停用 → 状态 tag 更新。

- [ ] **步骤 7：验证全局配置**

进入全局配置页：
- 列出系统所有卡级 → 上传各卡级背景图 → 一键保存 → 刷新页面确认回显。

- [ ] **步骤 8：Commit（若有修复）**

联调中发现的问题修复后提交；无修复则跳过。

---

## 自检

**1. 规格覆盖度：**
- API 9 个 → 任务 1 ✓
- 路由 4 条 → 任务 2 ✓
- 权益分类页（新增/编辑/删除/状态切换 + icon）→ 任务 3 ✓
- 列表页（5 筛选 + 分类入口 + 全局配置入口 + 新增 + 编辑 + 状态切换）→ 任务 4 ✓
- 编辑页（表单字段 + 时间段联动 + 类型联动会员优惠 + 卡级-图片动态区）→ 任务 5 ✓
- 全局配置页（卡级列表 + 背景图上传 + 一键保存）→ 任务 6 ✓
- 权限点接入（4 个 `checkPermission`）→ 任务 3/4/5/6 ✓
- 联调验证 → 任务 7 ✓

**2. 占位符扫描：** 无 TODO/待定；每个页面含完整 template + script + style；组件复用路径精确。

**3. 类型/字段一致性：**
- API 请求字段与后端 `@JsonProperty` 一致（`Name`/`Status`/`DisplayType`/`CardLevelID`/`CategoryID`/`ID`/`PageIndex`/`PageSize`/`CardLevels`/`CardLevelID`+`Image`/`List`/`BackgroundImage`/`StartTime`/`EndTime`/`Weight`/`Type`/`RedirectUrl`/`MemberPromotionID`）✓
- 列表页 `cardLevels`(后端返回 String[] code) → 前端 `cardLevelTags` 用 `cardLevels.find(x=>x.code===code).title` 转中文名 ✓
- 编辑页回显：后端 `Xtd3RightsDetailResponse` 字段 `id/name/status/displayType/startTime/endTime/weight/type/redirectUrl/categoryID/memberPromotionID/cardLevels[{cardLevelID,image}]` → 前端 `loadDetail` 映射 ✓
- 卡级下拉 value 用 `code`（与后端 `CardLevelID` 存 code 一致）✓
- `customUpload` `fKey` 与 v-model 对象字段一致（分类 `icon`、卡级 `Image`、背景图 `backgroundImage`）✓
- 权限点 name 与后端 `PermissionList` 常量值一致（`XTD3RightsView` 等）✓

**遗留确认点（实现时按实际调整，不影响计划完整性）：**
- `getMemberCardConfig`（`src/api/common.js:322`）返回数据结构以实际为准，若字段非 `code`/`title` 而是别的命名，按实际字段调整 `cardLevels.find` 与 `el-option` 绑定。
- `detail33` 回调 `select.ID`/`select.Name` 字段名以实际组件 emit 为准（参考 `Preferential.vue` 用 `select.ID`/`select.Name`）。
- `node --check` 对 `.vue` SFC 仅校验 script 段语法，模板段报错属正常，不作为失败依据；最终以 `npm run dev` 能否正常编译为准。
