<template>
  <div>
    <el-card class="app-container">
      <div slot="header" class="breed-header">
        <el-tabs v-model="activeTab" @tab-click="handleTabChange">
          <el-tab-pane label="狗狗品种" name="dog" />
          <el-tab-pane label="猫咪品种" name="cat" />
          <el-tab-pane label="其他" name="other" />
        </el-tabs>
        <div class="breed-header-actions">
          <el-button v-if="checkPermission('GHPETBreedManage')" type="primary" size="small" icon="el-icon-plus" @click="handleAdd">新增品种</el-button>
          <el-button v-if="checkPermission('GHPETBreedManage')" size="small" icon="el-icon-upload2" @click="importDialogVisible = true">批量导入</el-button>
        </div>
      </div>

      <el-table v-loading="loading" :data="currentList" border>
        <el-table-column prop="id" label="ID" width="100" />
        <el-table-column prop="name" label="品种名称" />
        <el-table-column prop="sort" label="排序" width="80" />
        <el-table-column label="操作" width="160">
          <template slot-scope="scope">
            <el-button v-if="checkPermission('GHPETBreedManage')" type="text" size="small" @click="handleEdit(scope.row)">编辑</el-button>
            <el-button v-if="checkPermission('GHPETBreedManage')" type="text" size="small" class="btn-danger" @click="handleDelete(scope.row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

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

    <el-dialog title="批量导入品种" :visible.sync="importDialogVisible" width="500px">
      <el-upload ref="importUpload" :auto-upload="false" :limit="1" accept=".xlsx,.xls" action=""
        :on-change="handleFileChange">
        <el-button size="small" type="primary">选择文件</el-button>
        <div slot="tip" class="el-upload__tip">支持 .xlsx / .xls 格式，列：品种名称、类型(dog/cat/other)、排序</div>
      </el-upload>
      <span slot="footer">
        <el-button @click="importDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="importLoading" @click="submitImport">确认导入</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { getBreedList, saveBreed, deleteBreed, importBreeds } from '@/api/gh-pet-api'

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
      },
      importDialogVisible: false,
      importLoading: false,
      importFile: null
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
        if (res.d && res.d.bizCode === 1) {
          this.breedData = res.d.data
        }
      } finally {
        this.loading = false
      }
    },
    handleTabChange() { },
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
      await deleteBreed({ Id: row.id })
      this.$message.success('删除成功')
      this.fetchBreeds()
    },
    submitBreed() {
      this.$refs.breedForm.validate(async (valid) => {
        if (!valid) return
        this.saveLoading = true
        try {
          await saveBreed({
            Id: this.breedForm.id,
            Name: this.breedForm.name,
            Type: this.activeTab,
            Sort: this.breedForm.sort
          })
          this.$message.success('保存成功')
          this.dialogVisible = false
          this.fetchBreeds()
        } finally {
          this.saveLoading = false
        }
      })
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
        const res = await importBreeds(this.importFile)
        if (res.d && res.d.bizCode === 1) {
          this.$message.success('导入成功')
          this.importDialogVisible = false
          this.importFile = null
          this.$refs.importUpload && this.$refs.importUpload.clearFiles()
          this.fetchBreeds()
        }
      } finally {
        this.importLoading = false
      }
    }
  }
}
</script>

<style scoped>
.app-container {
  min-height: calc(100vh - 90px);
  margin-top: 10px;
}

.breed-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.breed-header-actions {
  display: flex;
  gap: 8px;
}

.breed-header .el-tabs {
  margin-bottom: 0;
}

.btn-danger {
  color: #f56c6c;
}
</style>
