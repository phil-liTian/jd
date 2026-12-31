# Vue 页面生成器

## 触发条件

当需要为后台管理系统创建新页面时使用，包括：
- 新增表格列表页
- 新增表单配置页
- 新增 CRUD 管理页
- 根据 UE 设计稿生成页面

## 页面类型模板

### 1. 表格列表页

适用于：数据列表展示、搜索、分页、导出

```vue
<template>
  <div class="app-container">
    <el-card>
      <div slot="header" class="card-header">
        <span>页面标题</span>
        <div class="header-actions">
          <el-input v-model="searchKeyword" size="small" placeholder="搜索..." style="width: 240px" @keyup.enter.native="handleSearch">
            <el-button slot="append" icon="el-icon-search" @click="handleSearch" />
          </el-input>
          <el-button size="small" type="primary" icon="el-icon-plus" @click="handleAdd">新增</el-button>
        </div>
      </div>
      <el-table v-loading="loading" :data="list" border>
        <!-- 列定义 -->
        <el-table-column label="操作" width="160" fixed="right">
          <template slot-scope="scope">
            <el-button type="text" size="small" @click="handleEdit(scope.row)">编辑</el-button>
            <el-button type="text" size="small" style="color:#f56c6c" @click="handleDelete(scope.row)">删除</el-button>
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
  </div>
</template>

<script>
import { queryList, deleteItem } from '@/api/custom/{mall}/{module}'

export default {
  name: 'PageName',
  data() {
    return {
      loading: false,
      list: [],
      searchKeyword: '',
      pagination: { pageIndex: 1, pageSize: 20, total: 0 }
    }
  },
  created() {
    this.fetchList()
  },
  methods: {
    async fetchList() {
      this.loading = true
      try {
        const res = await queryList({
          keyword: this.searchKeyword,
          pageIndex: this.pagination.pageIndex,
          pageSize: this.pagination.pageSize
        })
        if (res.d) {
          this.list = res.d.list || []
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
    handleAdd() { /* 打开新增对话框或跳转 */ },
    handleEdit(row) { /* 打开编辑对话框 */ },
    async handleDelete(row) {
      await this.$confirm('确定删除？', '提示', { type: 'warning' })
      await deleteItem({ id: row.id })
      this.$message.success('删除成功')
      this.fetchList()
    }
  }
}
</script>

<style scoped>
.card-header { display: flex; justify-content: space-between; align-items: center; }
.header-actions { display: flex; align-items: center; gap: 16px; }
</style>
```

### 2. 配置页

适用于：开关配置、参数设置

```vue
<template>
  <div class="app-container">
    <el-card>
      <h3 style="margin-bottom: 24px">配置标题</h3>
      <el-form ref="form" :model="form" label-position="top" style="max-width: 600px">
        <el-form-item label="字段名" required>
          <el-input v-model="form.field" placeholder="请输入" />
        </el-form-item>
        <el-form-item label="开关">
          <el-switch v-model="form.enabled" />
        </el-form-item>
      </el-form>
      <div style="margin-top: 24px">
        <el-button type="primary" :loading="saveLoading" @click="handleSave">保存</el-button>
      </div>
    </el-card>
  </div>
</template>

<script>
import { getConfig, saveConfig } from '@/api/custom/{mall}/{module}'

export default {
  name: 'ConfigPage',
  data() {
    return { form: {}, saveLoading: false }
  },
  created() { this.fetchConfig() },
  methods: {
    async fetchConfig() {
      const res = await getConfig({})
      if (res.d) this.form = res.d
    },
    async handleSave() {
      this.saveLoading = true
      try {
        await saveConfig(this.form)
        this.$message.success('保存成功')
      } finally {
        this.saveLoading = false
      }
    }
  }
}
</script>
```

## 文件命名规范

- 页面文件：`src/views/custom/{商场缩写}/{功能}/{页面名}.vue`
- API 文件：`src/api/custom/{商场缩写}/{功能}.js`
- 路由模块：`src/router/modules/custom/{商场缩写}-{功能}.js`

## 执行步骤

1. 确认页面类型（列表/配置/表单）
2. 创建 API 文件
3. 创建路由配置
4. 创建页面文件
5. 在 router/index.js 中引入路由模块
