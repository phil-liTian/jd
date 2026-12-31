# Element UI 常用模式

## 触发条件

当需要使用 Element UI 组件实现常见交互模式时使用，包括：
- 表格 + 分页组合
- 表单验证
- 对话框 CRUD
- 文件导入导出
- Tab 切换
- 开关配置

## 模式 1：表格 + 分页

```vue
<el-table v-loading="loading" :data="list" border>
  <el-table-column prop="name" label="名称" />
  <el-table-column prop="createTime" label="创建时间" width="180" />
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
```

## 模式 2：对话框表单

```vue
<el-dialog :title="dialogTitle" :visible.sync="dialogVisible" width="500px">
  <el-form ref="form" :model="form" :rules="rules" label-width="100px">
    <el-form-item label="名称" prop="name">
      <el-input v-model="form.name" placeholder="请输入" />
    </el-form-item>
    <el-form-item label="排序" prop="sort">
      <el-input-number v-model="form.sort" :min="0" />
    </el-form-item>
  </el-form>
  <span slot="footer">
    <el-button @click="dialogVisible = false">取消</el-button>
    <el-button type="primary" :loading="saveLoading" @click="handleSubmit">确定</el-button>
  </span>
</el-dialog>
```

```javascript
// JS 部分
data() {
  return {
    dialogVisible: false,
    dialogTitle: '新增',
    form: { name: '', sort: 0 },
    rules: {
      name: [{ required: true, message: '请输入名称', trigger: 'blur' }]
    },
    saveLoading: false
  }
},
methods: {
  handleAdd() {
    this.dialogTitle = '新增'
    this.form = { name: '', sort: 0 }
    this.dialogVisible = true
  },
  handleEdit(row) {
    this.dialogTitle = '编辑'
    this.form = { ...row }
    this.dialogVisible = true
  },
  handleSubmit() {
    this.$refs.form.validate(async(valid) => {
      if (!valid) return
      this.saveLoading = true
      try {
        await saveApi(this.form)
        this.$message.success('保存成功')
        this.dialogVisible = false
        this.fetchList()
      } finally {
        this.saveLoading = false
      }
    })
  }
}
```

## 模式 3：删除确认

```javascript
async handleDelete(row) {
  await this.$confirm('确定删除该记录？', '提示', { type: 'warning' })
  await deleteApi({ id: row.id })
  this.$message.success('删除成功')
  this.fetchList()
}
```

## 模式 4：Tab 切换

```vue
<el-tabs v-model="activeTab" @tab-click="handleTabChange">
  <el-tab-pane label="标签一" name="tab1" />
  <el-tab-pane label="标签二" name="tab2" />
</el-tabs>
```

## 模式 5：文件导入

```vue
<el-dialog title="批量导入" :visible.sync="importVisible" width="500px">
  <el-upload
    ref="upload"
    :auto-upload="false"
    :limit="1"
    accept=".xlsx,.xls"
    action=""
    :on-change="handleFileChange"
  >
    <el-button size="small" type="primary">选择文件</el-button>
    <div slot="tip" class="el-upload__tip">支持 .xlsx / .xls 格式</div>
  </el-upload>
  <span slot="footer">
    <el-button @click="importVisible = false">取消</el-button>
    <el-button type="primary" :loading="importLoading" @click="submitImport">确认导入</el-button>
  </span>
</el-dialog>
```

## 模式 6：功能入口卡片

```vue
<el-row :gutter="24">
  <el-col :span="8">
    <el-card shadow="hover" class="entry-card" @click.native="$router.push('/path')">
      <div class="entry-content">
        <div class="entry-icon" style="background: #ecf5ff">
          <i class="el-icon-xxx" style="color: #409eff"></i>
        </div>
        <div>
          <div class="entry-title">标题</div>
          <div class="entry-desc">描述文字</div>
        </div>
      </div>
    </el-card>
  </el-col>
</el-row>
```

```css
.entry-card { cursor: pointer; transition: box-shadow 0.3s; }
.entry-card:hover { box-shadow: 0 4px 12px rgba(0,0,0,0.1); }
.entry-content { display: flex; align-items: center; gap: 16px; }
.entry-icon { width: 48px; height: 48px; border-radius: 50%; display: flex; align-items: center; justify-content: center; font-size: 20px; }
.entry-title { font-size: 16px; font-weight: 500; color: #303133; }
.entry-desc { font-size: 13px; color: #909399; margin-top: 4px; }
```

## 模式 7：开关 + 配置表单

```vue
<div class="config-card">
  <div class="config-header">
    <div class="config-info">
      <span class="config-title">配置项名称</span>
      <span class="config-desc">配置项描述</span>
    </div>
    <el-switch v-model="form.isEnable" :active-value="1" :inactive-value="0" />
  </div>
  <el-form label-position="top" style="margin-top: 24px">
    <!-- 表单项 -->
  </el-form>
</div>
```

## 注意事项

- 表格必须加 `v-loading` 和 `border`
- 分页组件放在表格下方右对齐
- 操作列使用 `fixed="right"` 固定在右侧
- 删除按钮使用红色 `style="color:#f56c6c"`
- 对话框确认按钮必须加 `:loading` 防止重复提交
- 表单必须加 `ref` 用于验证和重置
