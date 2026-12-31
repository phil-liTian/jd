<template>
  <div>
    <el-card class="app-container">
      <div slot="header" class="page-header">
        <span class="page-title">宠物标签预设管理</span>
        <el-button v-if="checkPermission('GHPETTagManage')" type="primary" size="small" icon="el-icon-plus" @click="handleAdd">新增标签</el-button>
      </div>

      <el-alert title="在此预设的标签，将在 C 端小程序用户添加/编辑宠物信息时供用户选择。" type="info" :closable="false" class="tip-alert" />

      <el-table v-loading="loading" :data="tagList" class="full-table">
        <el-table-column prop="id" label="标签ID" width="120" />
        <el-table-column prop="name" label="标签名称" min-width="200">
          <template slot-scope="scope">
            <el-tag size="small">{{ scope.row.name }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="160">
          <template slot-scope="scope">
            <el-button v-if="checkPermission('GHPETTagManage')" type="text" size="small" @click="handleEdit(scope.row)">编辑</el-button>
            <el-button v-if="checkPermission('GHPETTagManage')" type="text" size="small" class="btn-danger" @click="handleDelete(scope.row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog :title="dialogTitle" :visible.sync="dialogVisible" width="400px">
      <el-form ref="tagForm" :model="tagForm" :rules="rules" label-width="80px">
        <el-form-item label="标签名称" prop="name">
          <el-input v-model="tagForm.name" placeholder="请输入标签名称" />
        </el-form-item>
      </el-form>
      <span slot="footer">
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="saveLoading" @click="submitTag">确定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { getPetTagList, savePetTag, deletePetTag } from '@/api/gh-pet-api'

export default {
  name: 'GHPetTagConfig',
  data() {
    return {
      loading: false,
      tagList: [],
      dialogVisible: false,
      dialogTitle: '新增标签',
      saveLoading: false,
      tagForm: { id: null, name: '' },
      rules: {
        name: [{ required: true, message: '请输入标签名称', trigger: 'blur' }]
      }
    }
  },
  created() {
    this.fetchTags()
  },
  methods: {
    async fetchTags() {
      this.loading = true
      try {
        const res = await getPetTagList({})
        if (res.d && res.d.bizCode === 1) {
          this.tagList = res.d.data.list || []
        }
      } finally {
        this.loading = false
      }
    },
    handleAdd() {
      this.dialogTitle = '新增标签'
      this.tagForm = { id: null, name: '' }
      this.dialogVisible = true
    },
    handleEdit(row) {
      this.dialogTitle = '编辑标签'
      this.tagForm = { id: row.id, name: row.name }
      this.dialogVisible = true
    },
    async handleDelete(row) {
      await this.$confirm('确定删除该标签？', '提示', { type: 'warning' })
      await deletePetTag({ Id: row.id })
      this.$message.success('删除成功')
      this.fetchTags()
    },
    submitTag() {
      this.$refs.tagForm.validate(async (valid) => {
        if (!valid) return
        this.saveLoading = true
        try {
          await savePetTag({
            Id: this.tagForm.id,
            Name: this.tagForm.name
          })
          this.$message.success('保存成功')
          this.dialogVisible = false
          this.fetchTags()
        } finally {
          this.saveLoading = false
        }
      })
    }
  }
}
</script>

<style scoped>
.app-container {
  min-height: calc(100vh - 90px);
  margin-top: 10px;
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.page-title {
  font-size: 16px;
  font-weight: 500;
}

.tip-alert {
  margin-bottom: 20px;
}

.full-table {
  width: 100%;
}

.btn-danger {
  color: #f56c6c;
}
</style>
