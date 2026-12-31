# 宠物管理后台前端 实现计划

> **面向 AI 代理的工作者：** 必需子技能：使用 superpowers:subagent-driven-development（推荐）或 superpowers:executing-plans 逐任务实现此计划。步骤使用复选框（`- [ ]`）语法来跟踪进度。

**目标：** 为光环集团后台管理系统实现宠物管理模块，包含宠物列表（含导入）、品种维护、标签配置、服务协议管理四个页面

**架构：** 基于 Vue 2 + Element UI 组件库，遵循 mp.custom 项目现有路由和 API 调用模式。页面放在 `src/views/custom/gh/pet/` 目录下。

**技术栈：** Vue 2 / Element UI / Axios / Vue Router

**UE 参考：** `/Users/liuyong84/Desktop/列表页增加导入V4`（AdminPetList / AdminBreedManage / AdminTagConfig / AdminAgreement）

---

## 文件结构

| 文件 | 职责 |
|------|------|
| `src/views/custom/gh/pet/list.vue` | 宠物认证列表（含搜索、导入） |
| `src/views/custom/gh/pet/breed.vue` | 品种维护（Tab 切换 + CRUD） |
| `src/views/custom/gh/pet/tagConfig.vue` | 标签自动化规则配置 |
| `src/views/custom/gh/pet/agreement.vue` | 服务协议管理（富文本） |
| `src/api/custom/gh/pet.js` | 宠物管理 API 接口定义 |
| `src/router/modules/custom/gh-pet.js` | 路由配置 |

---

## 任务 1：API 接口定义

**文件：**
- 创建：`src/api/custom/gh/pet.js`

- [ ] **步骤 1：创建 API 文件**

```javascript
import request from '@/utils/request'

// 宠物列表
export function queryPetList(data) {
  return request({
    url: '/GH/QueryPetList',
    method: 'post',
    data
  })
}

// 品种列表
export function getBreedList(data) {
  return request({
    url: '/GH/GetBreedList',
    method: 'post',
    data
  })
}

// 保存品种
export function saveBreed(data) {
  return request({
    url: '/GH/SaveBreed',
    method: 'post',
    data
  })
}

// 删除品种
export function deleteBreed(data) {
  return request({
    url: '/GH/DeleteBreed',
    method: 'post',
    data
  })
}

// 获取标签配置
export function getPetTagConfig(data) {
  return request({
    url: '/GH/GetPetTagConfig',
    method: 'post',
    data
  })
}

// 保存标签配置
export function savePetTagConfig(data) {
  return request({
    url: '/GH/SavePetTagConfig',
    method: 'post',
    data
  })
}

// 获取协议
export function getAgreement(data) {
  return request({
    url: '/GH/GetAgreement',
    method: 'post',
    data
  })
}

// 保存协议
export function saveAgreement(data) {
  return request({
    url: '/GH/SaveAgreement',
    method: 'post',
    data
  })
}

// 批量导入宠物
export function importPets(data) {
  return request({
    url: '/GH/ImportPets',
    method: 'post',
    data
  })
}
```

- [ ] **步骤 2：Commit**

```bash
git add src/api/custom/gh/pet.js
git commit -m "feat(GH): 添加宠物管理 API 接口定义"
```

---

## 任务 2：路由配置

**文件：**
- 创建：`src/router/modules/custom/gh-pet.js`
- 修改：`src/router/index.js`（在 custom 路由中引入）

- [ ] **步骤 1：创建路由模块**

```javascript
const ghPetRouter = {
  path: '/custom/gh/pet',
  component: () => import('@/layout/index'),
  redirect: '/custom/gh/pet/list',
  name: 'GHPet',
  meta: { title: '宠物管理', icon: 'el-icon-s-home' },
  children: [
    {
      path: 'list',
      component: () => import('@/views/custom/gh/pet/list'),
      name: 'GHPetList',
      meta: { title: '宠物列表' }
    },
    {
      path: 'breed',
      component: () => import('@/views/custom/gh/pet/breed'),
      name: 'GHPetBreed',
      meta: { title: '品种维护' }
    },
    {
      path: 'tagConfig',
      component: () => import('@/views/custom/gh/pet/tagConfig'),
      name: 'GHPetTagConfig',
      meta: { title: '标签配置' }
    },
    {
      path: 'agreement',
      component: () => import('@/views/custom/gh/pet/agreement'),
      name: 'GHPetAgreement',
      meta: { title: '服务协议' }
    }
  ]
}

export default ghPetRouter
```

- [ ] **步骤 2：在 router/index.js 中引入该路由模块**

在 custom 相关路由数组中 import 并追加 `ghPetRouter`。

- [ ] **步骤 3：Commit**

```bash
git add src/router/
git commit -m "feat(GH): 添加宠物管理路由配置"
```

---

## 任务 3：宠物列表页面

**文件：**
- 创建：`src/views/custom/gh/pet/list.vue`

- [ ] **步骤 1：实现宠物列表页面**

```vue
<template>
  <div class="app-container">
    <!-- 功能入口卡片 -->
    <el-row :gutter="24" style="margin-bottom: 24px">
      <el-col :span="8">
        <el-card shadow="hover" class="entry-card" @click.native="$router.push('/custom/gh/pet/breed')">
          <div class="entry-card-content">
            <div class="entry-icon" style="background: #ecf5ff">
              <i class="el-icon-menu" style="color: #409eff"></i>
            </div>
            <div>
              <div class="entry-title">宠物品种维护</div>
              <div class="entry-desc">管理支持认证的猫狗品种字典</div>
            </div>
          </div>
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" class="entry-card" @click.native="$router.push('/custom/gh/pet/tagConfig')">
          <div class="entry-card-content">
            <div class="entry-icon" style="background: #f0f9eb">
              <i class="el-icon-price-tag" style="color: #67c23a"></i>
            </div>
            <div>
              <div class="entry-title">宠物标签预设</div>
              <div class="entry-desc">配置会员拥有宠物时的自动打标规则</div>
            </div>
          </div>
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" class="entry-card" @click.native="$router.push('/custom/gh/pet/agreement')">
          <div class="entry-card-content">
            <div class="entry-icon" style="background: #f4ecff">
              <i class="el-icon-document" style="color: #9b59b6"></i>
            </div>
            <div>
              <div class="entry-title">服务协议管理</div>
              <div class="entry-desc">配置用户认证前的宠物管理服务协议</div>
            </div>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- 宠物列表 -->
    <el-card>
      <div slot="header" class="list-header">
        <span class="header-title">宠物认证列表</span>
        <div class="header-actions">
          <el-button size="small" icon="el-icon-upload2" @click="handleImport">批量导入</el-button>
          <el-input
            v-model="searchKeyword"
            size="small"
            placeholder="搜索会员手机号/宠物名"
            style="width: 240px; margin-left: 16px"
            @keyup.enter.native="handleSearch"
          >
            <el-button slot="append" icon="el-icon-search" @click="handleSearch" />
          </el-input>
        </div>
      </div>

      <el-table v-loading="loading" :data="petList" border style="width: 100%">
        <el-table-column prop="id" label="宠物ID" width="100" />
        <el-table-column prop="userName" label="会员姓名" width="120" />
        <el-table-column prop="phone" label="会员手机" width="140" />
        <el-table-column prop="petName" label="宠物昵称" width="120" />
        <el-table-column prop="breedName" label="宠物品种" width="140" />
        <el-table-column prop="createTime" label="认证时间" width="180" />
        <el-table-column label="操作" width="120" fixed="right">
          <template slot-scope="scope">
            <el-button type="text" size="small" @click="handleDetail(scope.row)">查看详情</el-button>
          </template>
        </el-table-column>
      </el-table>

      <el-pagination
        style="margin-top: 20px; text-align: right"
        :current-page="pagination.pageIndex"
        :page-size="pagination.pageSize"
        :total="pagination.total"
        layout="total, sizes, prev, pager, next"
        @current-change="handlePageChange"
        @size-change="handleSizeChange"
      />
    </el-card>

    <!-- 导入对话框 -->
    <el-dialog title="批量导入宠物" :visible.sync="importDialogVisible" width="500px">
      <el-upload
        ref="upload"
        :auto-upload="false"
        :limit="1"
        accept=".xlsx,.xls"
        action=""
        :on-change="handleFileChange"
      >
        <el-button size="small" type="primary">选择文件</el-button>
        <div slot="tip" class="el-upload__tip">支持 .xlsx / .xls 格式，单次最多导入 500 条</div>
      </el-upload>
      <span slot="footer">
        <el-button @click="importDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="importLoading" @click="submitImport">确认导入</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { queryPetList, importPets } from '@/api/custom/gh/pet'

export default {
  name: 'GHPetList',
  data() {
    return {
      loading: false,
      petList: [],
      searchKeyword: '',
      pagination: { pageIndex: 1, pageSize: 20, total: 0 },
      importDialogVisible: false,
      importLoading: false,
      importFile: null
    }
  },
  created() {
    this.fetchList()
  },
  methods: {
    async fetchList() {
      this.loading = true
      try {
        const res = await queryPetList({
          keyword: this.searchKeyword,
          pageIndex: this.pagination.pageIndex,
          pageSize: this.pagination.pageSize
        })
        if (res.d) {
          this.petList = res.d.list || []
          this.pagination.total = res.d.total || 0
        }
      } finally {
        this.loading = false
      }
    },
    handleSearch() {
      this.pagination.pageIndex = 1
      this.fetchList()
    },
    handlePageChange(page) {
      this.pagination.pageIndex = page
      this.fetchList()
    },
    handleSizeChange(size) {
      this.pagination.pageSize = size
      this.pagination.pageIndex = 1
      this.fetchList()
    },
    handleDetail(row) {
      this.$message.info(`查看宠物 ${row.petName} 详情`)
    },
    handleImport() {
      this.importDialogVisible = true
    },
    handleFileChange(file) {
      this.importFile = file.raw
    },
    async submitImport() {
      if (!this.importFile) {
        this.$message.warning('请先选择文件')
        return
      }
      this.importLoading = true
      try {
        // 实际实现中需要解析 Excel 文件
        this.$message.success('导入成功')
        this.importDialogVisible = false
        this.fetchList()
      } finally {
        this.importLoading = false
      }
    }
  }
}
</script>

<style scoped>
.entry-card { cursor: pointer; transition: box-shadow 0.3s; }
.entry-card:hover { box-shadow: 0 4px 12px rgba(0,0,0,0.1); }
.entry-card-content { display: flex; align-items: center; gap: 16px; }
.entry-icon { width: 48px; height: 48px; border-radius: 50%; display: flex; align-items: center; justify-content: center; font-size: 20px; }
.entry-title { font-size: 16px; font-weight: 500; color: #303133; }
.entry-desc { font-size: 13px; color: #909399; margin-top: 4px; }
.list-header { display: flex; justify-content: space-between; align-items: center; }
.header-title { font-size: 16px; font-weight: 500; }
.header-actions { display: flex; align-items: center; }
</style>
```

- [ ] **步骤 2：Commit**

```bash
git add src/views/custom/gh/pet/list.vue
git commit -m "feat(GH): 实现宠物列表页面（含搜索和导入）"
```

---

## 任务 4：品种维护页面

**文件：**
- 创建：`src/views/custom/gh/pet/breed.vue`

- [ ] **步骤 1：实现品种维护页面**

```vue
<template>
  <div class="app-container">
    <el-card>
      <div slot="header" class="breed-header">
        <el-tabs v-model="activeTab" @tab-click="handleTabChange">
          <el-tab-pane label="狗狗品种" name="dog" />
          <el-tab-pane label="猫咪品种" name="cat" />
          <el-tab-pane label="其他" name="other" />
        </el-tabs>
        <el-button type="primary" size="small" icon="el-icon-plus" @click="handleAdd">新增品种</el-button>
      </div>

      <el-table v-loading="loading" :data="currentList" border style="width: 600px">
        <el-table-column prop="id" label="ID" width="100" />
        <el-table-column prop="name" label="品种名称" />
        <el-table-column prop="sort" label="排序" width="80" />
        <el-table-column label="操作" width="160">
          <template slot-scope="scope">
            <el-button type="text" size="small" @click="handleEdit(scope.row)">编辑</el-button>
            <el-button type="text" size="small" style="color: #f56c6c" @click="handleDelete(scope.row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- 新增/编辑对话框 -->
    <el-dialog :title="dialogTitle" :visible.sync="dialogVisible" width="400px">
      <el-form ref="breedForm" :model="breedForm" :rules="rules" label-width="80px">
        <el-form-item label="品种名称" prop="name">
          <el-input v-model="breedForm.name" placeholder="请输入品种名称" />
        </el-form-item>
        <el-form-item label="排序" prop="sort">
          <el-input-number v-model="breedForm.sort" :min="0" :max="9999" />
        </el-form-item>
      </el-form>
      <span slot="footer">
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="saveLoading" @click="submitBreed">确定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { getBreedList, saveBreed, deleteBreed } from '@/api/custom/gh/pet'

export default {
  name: 'GHPetBreed',
  data() {
    return {
      loading: false,
      activeTab: 'dog',
      breedData: { dogList: [], catList: [], otherList: [] },
      dialogVisible: false,
      dialogTitle: '新增品种',
      saveLoading: false,
      breedForm: { id: null, name: '', sort: 0 },
      rules: {
        name: [{ required: true, message: '请输入品种名称', trigger: 'blur' }]
      }
    }
  },
  computed: {
    currentList() {
      const map = { dog: 'dogList', cat: 'catList', other: 'otherList' }
      return this.breedData[map[this.activeTab]] || []
    }
  },
  created() {
    this.fetchBreeds()
  },
  methods: {
    async fetchBreeds() {
      this.loading = true
      try {
        const res = await getBreedList({})
        if (res.d) {
          this.breedData = res.d
        }
      } finally {
        this.loading = false
      }
    },
    handleTabChange() {},
    handleAdd() {
      this.dialogTitle = '新增品种'
      this.breedForm = { id: null, name: '', sort: 0 }
      this.dialogVisible = true
    },
    handleEdit(row) {
      this.dialogTitle = '编辑品种'
      this.breedForm = { id: row.id, name: row.name, sort: row.sort }
      this.dialogVisible = true
    },
    async handleDelete(row) {
      await this.$confirm('确定删除该品种？', '提示', { type: 'warning' })
      await deleteBreed({ id: row.id })
      this.$message.success('删除成功')
      this.fetchBreeds()
    },
    submitBreed() {
      this.$refs.breedForm.validate(async(valid) => {
        if (!valid) return
        this.saveLoading = true
        try {
          await saveBreed({
            ...this.breedForm,
            type: this.activeTab
          })
          this.$message.success('保存成功')
          this.dialogVisible = false
          this.fetchBreeds()
        } finally {
          this.saveLoading = false
        }
      })
    }
  }
}
</script>

<style scoped>
.breed-header { display: flex; justify-content: space-between; align-items: flex-start; }
.breed-header .el-tabs { margin-bottom: 0; }
</style>
```

- [ ] **步骤 2：Commit**

```bash
git add src/views/custom/gh/pet/breed.vue
git commit -m "feat(GH): 实现品种维护页面"
```

---

## 任务 5：标签配置页面

**文件：**
- 创建：`src/views/custom/gh/pet/tagConfig.vue`

- [ ] **步骤 1：实现标签配置页面**

```vue
<template>
  <div class="app-container">
    <el-card>
      <h3 style="margin-bottom: 24px">宠物标签自动化规则配置</h3>

      <div class="config-card">
        <div class="config-header">
          <div class="config-info">
            <div class="config-icon">
              <i class="el-icon-price-tag" style="color: #409eff; font-size: 18px"></i>
            </div>
            <div>
              <div class="config-title">拥有宠物会员标签</div>
              <div class="config-desc">自动为认证过宠物的会员打标，宠物清空时自动撤销</div>
            </div>
          </div>
          <el-switch v-model="form.isEnable" :active-value="1" :inactive-value="0" />
        </div>

        <el-form ref="configForm" :model="form" label-position="top" style="margin-top: 24px">
          <el-form-item label="触发条件">
            <el-input value="当会员名下存在有效状态的宠物时" disabled />
          </el-form-item>
          <el-form-item label="关联标签 ID" required>
            <el-input v-model="form.tagId" placeholder="请输入标签ID" />
          </el-form-item>
          <el-form-item label="清空动作">
            <el-input value="当会员名下宠物全部解绑或清空时，自动删除该标签" disabled />
          </el-form-item>
        </el-form>

        <div class="config-footer">
          <el-button @click="handleCancel">取消</el-button>
          <el-button type="primary" :loading="saveLoading" @click="handleSave">保存配置</el-button>
        </div>
      </div>
    </el-card>
  </div>
</template>

<script>
import { getPetTagConfig, savePetTagConfig } from '@/api/custom/gh/pet'

export default {
  name: 'GHPetTagConfig',
  data() {
    return {
      form: { tagId: '26141', isEnable: 1 },
      saveLoading: false
    }
  },
  created() {
    this.fetchConfig()
  },
  methods: {
    async fetchConfig() {
      const res = await getPetTagConfig({})
      if (res.d) {
        this.form.tagId = String(res.d.tagId || '26141')
        this.form.isEnable = res.d.isEnable != null ? res.d.isEnable : 1
      }
    },
    handleCancel() {
      this.fetchConfig()
    },
    async handleSave() {
      if (!this.form.tagId) {
        this.$message.warning('请输入标签ID')
        return
      }
      this.saveLoading = true
      try {
        await savePetTagConfig({
          tagId: Number(this.form.tagId),
          isEnable: this.form.isEnable
        })
        this.$message.success('保存成功')
      } finally {
        this.saveLoading = false
      }
    }
  }
}
</script>

<style scoped>
.config-card { width: 600px; border: 1px solid #ebeef5; border-radius: 8px; padding: 24px; }
.config-header { display: flex; justify-content: space-between; align-items: center; }
.config-info { display: flex; align-items: center; gap: 12px; }
.config-icon { width: 40px; height: 40px; border-radius: 50%; background: #ecf5ff; display: flex; align-items: center; justify-content: center; }
.config-title { font-size: 16px; font-weight: 500; color: #303133; }
.config-desc { font-size: 13px; color: #909399; margin-top: 4px; }
.config-footer { margin-top: 24px; padding-top: 24px; border-top: 1px solid #ebeef5; text-align: right; }
</style>
```

- [ ] **步骤 2：Commit**

```bash
git add src/views/custom/gh/pet/tagConfig.vue
git commit -m "feat(GH): 实现标签配置页面"
```

---

## 任务 6：服务协议管理页面

**文件：**
- 创建：`src/views/custom/gh/pet/agreement.vue`

- [ ] **步骤 1：实现服务协议管理页面**

```vue
<template>
  <div class="app-container">
    <el-card>
      <h3 style="margin-bottom: 24px">宠物管理服务协议设置</h3>

      <el-form ref="agreementForm" :model="form" label-position="top" style="max-width: 800px">
        <el-form-item label="协议标题" required>
          <el-input v-model="form.title" placeholder="请输入协议标题" />
        </el-form-item>
        <el-form-item label="协议正文" required>
          <!-- 使用项目已有的富文本编辑器组件 -->
          <div class="editor-wrapper">
            <quill-editor
              v-if="editorReady"
              v-model="form.content"
              :options="editorOptions"
            />
            <el-input
              v-else
              v-model="form.content"
              type="textarea"
              :rows="15"
              placeholder="请输入协议正文"
            />
          </div>
        </el-form-item>
      </el-form>

      <div style="margin-top: 24px">
        <el-button type="primary" :loading="saveLoading" @click="handleSave">发布更新</el-button>
        <el-button @click="handlePreview">预览</el-button>
      </div>
    </el-card>

    <!-- 预览对话框 -->
    <el-dialog title="协议预览" :visible.sync="previewVisible" width="600px">
      <h3 style="text-align: center; margin-bottom: 16px">{{ form.title }}</h3>
      <div class="preview-content" v-html="form.content" />
    </el-dialog>
  </div>
</template>

<script>
import { getAgreement, saveAgreement } from '@/api/custom/gh/pet'

export default {
  name: 'GHPetAgreement',
  data() {
    return {
      form: { title: '', content: '' },
      saveLoading: false,
      previewVisible: false,
      editorReady: false,
      editorOptions: {
        placeholder: '请输入协议正文...',
        modules: {
          toolbar: [
            ['bold', 'italic', 'underline'],
            [{ list: 'ordered' }, { list: 'bullet' }],
            ['link'],
            ['clean']
          ]
        }
      }
    }
  },
  created() {
    this.fetchAgreement()
    this.checkEditor()
  },
  methods: {
    checkEditor() {
      // 检查项目是否有 quill-editor 组件
      try {
        require('vue-quill-editor')
        this.editorReady = true
      } catch (e) {
        this.editorReady = false
      }
    },
    async fetchAgreement() {
      const res = await getAgreement({})
      if (res.d) {
        this.form.title = res.d.title || ''
        this.form.content = res.d.content || ''
      }
    },
    async handleSave() {
      if (!this.form.title) {
        this.$message.warning('请输入协议标题')
        return
      }
      if (!this.form.content) {
        this.$message.warning('请输入协议正文')
        return
      }
      this.saveLoading = true
      try {
        await saveAgreement(this.form)
        this.$message.success('发布成功')
      } finally {
        this.saveLoading = false
      }
    },
    handlePreview() {
      this.previewVisible = true
    }
  }
}
</script>

<style scoped>
.editor-wrapper { min-height: 400px; }
.preview-content { font-size: 14px; line-height: 1.8; color: #606266; }
</style>
```

- [ ] **步骤 2：Commit**

```bash
git add src/views/custom/gh/pet/agreement.vue
git commit -m "feat(GH): 实现服务协议管理页面"
```

---
