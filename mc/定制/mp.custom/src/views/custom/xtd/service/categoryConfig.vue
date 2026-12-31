<template>
  <div>
    <div class="mg-result-box">
      <el-button class="mb-20" v-if="checkPermission('XTD3ServiceManage')" type="primary" size="small" icon="el-icon-plus" @click="handleAdd">新建服务分类</el-button>
      <el-table :data="tableData" v-loading="loading" border stripe class="full-width">
        <el-table-column prop="id" label="分类ID" width="100" align="center" />
        <el-table-column prop="categoryName" label="分类名称" min-width="150" align="center" />
        <el-table-column label="展示图片" width="140" align="center">
          <template slot-scope="{ row }">
            <img
              v-if="row.image"
              :src="formatImgUrl(row.image)"
              class="cat-img"
            />
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column label="置顶" width="160" align="center">
          <template slot-scope="{ row }">
            <el-switch
              :value="!!row.isTop"
              active-color="#13ce66"
              inactive-color="#dcdfe6"
              @change="val => handleChangeTop(row, val)"
            />
            <span class="switch-label">
              {{ row.isTop ? '已置顶' : '-' }}
            </span>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="140" align="center">
          <template slot-scope="{ row }">
            <el-switch
              :value="row.bizStatus === 1"
              active-color="#13ce66"
              inactive-color="#dcdfe6"
              @change="val => handleChangeStatus(row, val)"
            />
            <span class="switch-label">
              {{ row.bizStatus === 1 ? '启用' : '禁用' }}
            </span>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="180" align="center">
          <template slot-scope="{ row }">
            <el-button v-if="checkPermission('XTD3ServiceManage')" type="text" size="small" @click="handleEdit(row)">编辑</el-button>
            <el-button v-if="checkPermission('XTD3ServiceManage')" type="text" size="small" class="btn-danger" @click="handleDelete(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <!-- 新建/编辑对话框 -->
    <el-dialog
      :title="formData.id > 0 ? '编辑服务分类' : '新建服务分类'"
      :visible.sync="dialogVisible"
      width="600px"
      :close-on-click-modal="false"
      @close="handleDialogClose"
    >
      <el-form ref="formData" :model="formData" label-width="120px">
        <el-form-item
          label="分类名称："
          prop="categoryName"
          :rules="[{ required: true, message: '请填写分类名称', trigger: 'blur' }]"
        >
          <el-input
            v-model="formData.categoryName"
            placeholder="请填写分类名称"
            maxlength="10"
            show-word-limit
            class="form-input"
          />
        </el-form-item>
        <el-form-item
          label="展示图片："
          prop="image"
          :rules="[{ required: true, message: '请上传图片', trigger: 'change' }]"
        >
          <custom-upload
            :height="308"
            :width="308"
            :check="false"
            :ShowSty="{ width: 100, height: 100 }"
            fKey="image"
            v-model="formData"
          />
          <div class="upload-tip">图片尺寸：308×308，支持 PNG / JPG / JPEG，不超过 4M</div>
        </el-form-item>
        <el-form-item label="是否置顶：" prop="isTop">
          <el-switch
            v-model="formData.isTop"
            active-color="#13ce66"
            inactive-color="#dcdfe6"
          />
          <span class="tip form-tip">
            同一商场下最多一个分类置顶
          </span>
        </el-form-item>
        <el-form-item
          v-if="formData.isTop"
          label="置顶大图："
          prop="topImage"
          :rules="[{ required: true, message: '请上传置顶大图', trigger: 'change' }]"
        >
          <custom-upload
            :height="200"
            :width="652"
            :check="false"
            :ShowSty="{ width: 326, height: 100 }"
            fKey="topImage"
            v-model="formData"
          />
          <div class="upload-tip">图片尺寸：652×200，置顶时必传，不超过 4M</div>
        </el-form-item>
      </el-form>
      <span slot="footer">
        <el-button size="small" @click="dialogVisible = false">取消</el-button>
        <el-button size="small" type="primary" @click="submitForm" :loading="submitLoading">保存</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from 'vuex'
import customUpload from '@/components/customUpload'
import { formatImgUrl } from '@/utils'
import {
  getCategoryList,
  saveCategory,
  deleteCategory,
  changeCategoryStatus,
  changeCategoryTop
} from '@/api/xtd3-service-api'

export default {
  name: 'Xtd3ServiceCategoryConfig',
  components: {
    customUpload
  },
  data() {
    return {
      loading: false,
      submitLoading: false,
      tableData: [],
      dialogVisible: false,
      formData: {
        id: 0,
        categoryName: '',
        image: '',
        isTop: false,
        topImage: ''
      }
    }
  },
  computed: {
    ...mapGetters(['mallId'])
  },
  mounted() {
    this.loadList()
  },
  methods: {
    formatImgUrl(path) {
      return formatImgUrl(path)
    },
    loadList() {
      this.loading = true
      getCategoryList({ MallID: this.mallId })
        .then(res => {
          this.loading = false
          if (res.d && res.d.bizCode === 1) {
            const data = res.d.data
            this.tableData = Array.isArray(data) ? data : (data && data.list) || []
          } else {
            this.$message.error(res.d ? res.d.msg : '查询失败')
          }
        })
        .catch(() => {
          this.loading = false
        })
    },
    handleAdd() {
      this.formData = { id: 0, categoryName: '', image: '', isTop: false, topImage: '' }
      this.openDialog()
    },
    handleEdit(row) {
      this.formData = {
        id: row.id,
        categoryName: row.categoryName,
        image: row.image,
        isTop: !!row.isTop,
        topImage: row.topImage || ''
      }
      this.openDialog()
    },
    openDialog() {
      this.dialogVisible = true
      this.$nextTick(() => {
        this.$refs.formData && this.$refs.formData.clearValidate()
      })
    },
    handleDialogClose() {
      this.$refs.formData && this.$refs.formData.resetFields()
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (!valid) return false
        if (this.formData.isTop && !this.formData.topImage) {
          this.$message.error('置顶分类必须上传置顶大图')
          return false
        }
        this.submitLoading = true
        const payload = {
          ID: this.formData.id,
          MallID: this.mallId,
          CategoryName: this.formData.categoryName,
          Image: this.formData.image,
          IsTop: this.formData.isTop,
          TopImage: this.formData.isTop ? this.formData.topImage : ''
        }
        saveCategory(payload)
          .then(res => {
            this.submitLoading = false
            if (res.d && res.d.bizCode === 1) {
              this.$message.success('保存成功')
              this.dialogVisible = false
              this.loadList()
            } else {
              this.$message.error(res.d ? res.d.msg : '保存失败')
            }
          })
          .catch(() => {
            this.submitLoading = false
          })
      })
    },
    handleDelete(row) {
      this.$confirm(`确认删除分类【${row.categoryName}】吗？删除后不可恢复`, '提示', {
        type: 'warning'
      })
        .then(() => {
          deleteCategory({ id: row.id, MallID: this.mallId }).then(res => {
            if (res.d && res.d.bizCode === 1) {
              this.$message.success('删除成功')
              this.loadList()
            } else {
              this.$message.error(res.d ? res.d.msg : '删除失败')
            }
          })
        })
        .catch(() => {})
    },
    handleChangeStatus(row, val) {
      const status = val ? 1 : 2
      changeCategoryStatus({
        id: row.id,
        status,
        MallID: this.mallId
      }).then(res => {
        if (res.d && res.d.bizCode === 1) {
          this.$message.success('操作成功')
          row.bizStatus = status
        } else {
          this.$message.error(res.d ? res.d.msg : '操作失败')
        }
      })
    },
    handleChangeTop(row, val) {
      if (val && !row.topImage) {
        this.$message.warning('置顶分类必须上传置顶大图，请先编辑上传')
        return
      }
      changeCategoryTop({
        id: row.id,
        isTop: val,
        topImage: val ? row.topImage || '' : '',
        MallID: this.mallId
      }).then(res => {
        if (res.d && res.d.bizCode === 1) {
          this.$message.success('操作成功')
          if (val) {
            this.tableData.forEach(item => {
              item.isTop = item.id === row.id
            })
          } else {
            row.isTop = false
          }
        } else {
          this.$message.error(res.d ? res.d.msg : '操作失败')
        }
      })
    }
  }
}
</script>

<style scoped>
.op-bar {
  margin-bottom: 12px;
}
.full-width {
  width: 100%;
}
.cat-img {
  width: 60px;
  height: 60px;
  object-fit: cover;
}
.switch-label {
  margin-left: 6px;
}
.btn-danger {
  color: #f56c6c;
}
.form-input {
  width: 320px;
}
.form-tip {
  margin-left: 12px;
  color: #999;
}
.tip {
  font-size: 12px;
}
.upload-tip {
  color: #f56c6c;
  background-color: #fef0f0;
  padding: 6px 10px;
  border-radius: 4px;
  display: inline-block;
  margin-top: 6px;
  font-size: 12px;
}
.mb-20{
  margin-bottom: 12px;
}
</style>
