<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <customTable
          ref="customTab"
          v-model="searchData"
          :SearchFun="getList"
          :hasSearchBtn="true"
          :PageSize="20"
        >
          <template #SearchContent>
            <el-form ref="form" label-width="100px" size="large">
              <el-row :gutter="20">
                <el-col :span="8">
                  <el-form-item label="服务项名称：">
                    <el-input v-model="searchData.ItemName" placeholder="请输入服务项名称" clearable></el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="分类：">
                    <el-select v-model="searchData.CategoryId" placeholder="请选择" clearable filterable>
                      <el-option v-for="c in categories" :key="c.id" :value="c.id" :label="c.categoryName"></el-option>
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="状态：">
                    <el-select v-model="searchData.BizStatus" placeholder="请选择" clearable>
                      <el-option :value="1" label="启用"></el-option>
                      <el-option :value="2" label="停用"></el-option>
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>
            </el-form>
          </template>

          <template #ActionBtn>
            <el-button v-if="checkPermission('XTD3ServiceManage')" size="small" type="primary" plain @click="handleAdd">新建服务项</el-button>
            <el-button size="small" type="primary" plain @click="goCategory">服务分类</el-button>
          </template>

          <template #TableContent>
            <el-table-column prop="id" label="ID" width="80" align="center"></el-table-column>
            <el-table-column prop="itemName" label="服务项名称" min-width="140"></el-table-column>
            <el-table-column label="分类" min-width="120">
              <template slot-scope="{ row }">{{ getCategoryName(row.categoryId) }}</template>
            </el-table-column>
            <el-table-column label="缩略图" width="100" align="center">
              <template slot-scope="{ row }">
                <img v-if="row.thumbnailImage" :src="formatImgUrl(row.thumbnailImage)" class="thumb-img" />
                <span v-else>-</span>
              </template>
            </el-table-column>
            <el-table-column prop="description" label="说明" min-width="160" show-overflow-tooltip></el-table-column>
            <el-table-column label="状态" width="100">
              <template slot-scope="{ row }">
                <el-tag :type="row.bizStatus === 1 ? 'success' : 'info'">{{ row.bizStatus === 1 ? '启用' : '停用' }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="200" fixed="right">
              <template slot-scope="{ row }">
                <el-button v-if="checkPermission('XTD3ServiceManage')" type="text" size="small" @click="handleEdit(row)">编辑</el-button>
                <el-button v-if="checkPermission('XTD3ServiceManage')" type="text" size="small" :class="row.bizStatus === 1 ? 'op-btn-stop' : 'op-btn-start'" @click="handleToggleStatus(row)">{{ row.bizStatus === 1 ? '停用' : '启用' }}</el-button>
                <el-button v-if="checkPermission('XTD3ServiceManage')" type="text" size="small" class="op-btn-danger" @click="handleDelete(row)">删除</el-button>
              </template>
            </el-table-column>
          </template>

          <!-- 新建/编辑对话框 -->
          <el-dialog
            :title="formData.id > 0 ? '编辑服务项' : '新建服务项'"
            :visible.sync="dialogVisible"
            width="780px"
            :close-on-click-modal="false"
            append-to-body
            @close="handleDialogClose"
          >
            <el-form ref="formData" :model="formData" label-width="120px">
              <el-form-item
                label="所属分类："
                prop="categoryId"
                :rules="[{ required: true, message: '请选择所属分类', trigger: 'change' }]"
              >
                <el-select v-model="formData.categoryId" placeholder="请选择分类" class="form-select">
                  <el-option v-for="c in categories" :key="c.id" :label="c.categoryName" :value="c.id"></el-option>
                </el-select>
              </el-form-item>
              <el-form-item
                label="服务项名称："
                prop="itemName"
                :rules="[{ required: true, message: '请填写服务项名称', trigger: 'blur' }]"
              >
                <el-input v-model="formData.itemName" placeholder="请填写服务项名称" maxlength="10" show-word-limit class="form-input" />
              </el-form-item>
              <el-form-item label="缩略图：" prop="thumbnailImage">
                <custom-upload
                  :height="240"
                  :width="240"
                  :check="false"
                  :ShowSty="{ width: 80, height: 80 }"
                  fKey="thumbnailImage"
                  v-model="formData"
                />
                <div class="upload-tip">建议尺寸 240×240，支持 PNG / JPG / JPEG，不超过 4M</div>
              </el-form-item>
              <el-form-item label="服务说明：" prop="description">
                <el-input v-model="formData.description" placeholder="一句话说明（限20字）" maxlength="20" show-word-limit class="form-desc" />
              </el-form-item>
              <el-form-item
                label="富文本内容："
                prop="content"
                :rules="[{ required: true, message: '请填写富文本内容', trigger: 'blur' }]"
              >
                <div >
                  <QuillEditor class="editor-wrap" v-model="formData.content" :height="300" />
                </div>
              </el-form-item>
            </el-form>
            <span slot="footer">
              <el-button size="small" @click="dialogVisible = false">取消</el-button>
              <el-button size="small" type="primary" @click="submitForm" :loading="submitLoading">保存</el-button>
            </span>
          </el-dialog>
        </customTable>
      </div>
    </div>
  </div>
</template>

<script>
import customTable from '@/components/customTableV2'
import customUpload from '@/components/customUpload'
import QuillEditor from '@/components/QuillEditor'
import { formatImgUrl } from '@/utils'
import { mapGetters } from 'vuex'
import {
  getCategoryList,
  getItemList,
  getItemDetail,
  saveItem,
  deleteItem,
  changeItemStatus
} from '@/api/xtd3-service-api'

export default {
  name: 'XTDServiceIndex',
  components: { customTable, customUpload, QuillEditor },
  computed: {
    ...mapGetters(['mallId'])
  },
  data() {
    return {
      categories: [],
      searchData: {
        ItemName: '',
        CategoryId: '',
        BizStatus: ''
      },
      dialogVisible: false,
      submitLoading: false,
      formData: {
        id: 0,
        categoryId: null,
        itemName: '',
        thumbnailImage: '',
        description: '',
        content: ''
      }
    }
  },
  created() {
    this.loadCategories()
  },
  methods: {
    formatImgUrl(path) {
      return formatImgUrl(path)
    },
    getCategoryName(categoryId) {
      const c = this.categories.find(x => x.id === categoryId)
      return c ? c.categoryName : '-'
    },
    async loadCategories() {
      try {
        const res = await getCategoryList({ MallID: this.mallId })
        if (res.d && res.d.bizCode === 1) {
          const data = res.d.data
          this.categories = Array.isArray(data) ? data : (data && data.list) || []
        }
      } catch (e) {}
    },
    // customTableV2 数据源：返回 { m, d: { data: { data, totalCount } } }
    async getList(params) {
      try {
        const res = await getItemList({
          MallID: this.mallId,
          Keyword: this.searchData.ItemName || undefined,
          CategoryId: this.searchData.CategoryId === '' ? undefined : this.searchData.CategoryId,
          BizStatus: this.searchData.BizStatus === '' ? undefined : this.searchData.BizStatus,
          PageIndex: params.pageIndex || 1,
          PageSize: params.pageSize || 20
        })
        if (res.d && res.d.bizCode === 1) {
          const data = res.d.data
          return { m: 1, d: { data: { data: data.list || [], totalCount: data.total || 0 } } }
        }
        this.$message.error(res.d ? res.d.msg : '查询失败')
        return { m: 0, d: { data: { data: [], totalCount: 0 } } }
      } catch (e) {
        this.$message.error('查询失败，请稍后重试')
        return { m: 0, d: { data: { data: [], totalCount: 0 } } }
      }
    },
    goCategory() {
      this.$router.push({ path: '/a/custom/xtd/service/serviceCategory', query: this.$route.query })
    },
    handleAdd() {
      this.formData = { id: 0, categoryId: null, itemName: '', thumbnailImage: '', description: '', content: '' }
      this.openDialog()
    },
    async handleEdit(row) {
      const loading = this.$loading()
      try {
        const res = await getItemDetail({ id: row.id, MallID: this.mallId })
        if (res.d && res.d.bizCode === 1) {
          const item = res.d.data || {}
          this.formData = {
            id: item.id || row.id,
            categoryId: item.categoryId,
            itemName: item.itemName,
            thumbnailImage: item.thumbnailImage || '',
            description: item.description || '',
            content: item.content || ''
          }
          this.openDialog()
        } else {
          this.$message.error(res.d ? res.d.msg : '获取详情失败')
        }
      } catch (e) {
        this.$message.error('获取详情失败，请稍后重试')
      } finally {
        loading.close()
      }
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
        this.submitLoading = true
        const payload = {
          ID: this.formData.id,
          MallID: this.mallId,
          CategoryId: this.formData.categoryId,
          ItemName: this.formData.itemName,
          ThumbnailImage: this.formData.thumbnailImage,
          Description: this.formData.description,
          Content: this.formData.content
        }
        saveItem(payload)
          .then(res => {
            this.submitLoading = false
            if (res.d && res.d.bizCode === 1) {
              this.$message.success('保存成功')
              this.dialogVisible = false
              this.$refs.customTab.getList(1)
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
      this.$confirm(`确认删除服务项【${row.itemName}】吗？删除后不可恢复`, '提示', {
        type: 'warning'
      })
        .then(async () => {
          const res = await deleteItem({ id: row.id, MallID: this.mallId })
          if (res.d && res.d.bizCode === 1) {
            this.$message.success('删除成功')
            this.$refs.customTab.getList()
          } else {
            this.$message.error(res.d ? res.d.msg : '删除失败')
          }
        })
        .catch(() => {})
    },
    handleToggleStatus(row) {
      const target = row.bizStatus === 1 ? 2 : 1
      const text = target === 1 ? '启用' : '停用'
      this.$confirm(`确认${text}服务项「${row.itemName}」？`, '提示', { type: 'warning' })
        .then(async () => {
          const res = await changeItemStatus({ id: row.id, status: target, MallID: this.mallId })
          if (res.d && res.d.bizCode === 1) {
            this.$message.success(`${text}成功`)
            this.$refs.customTab.getList()
          } else {
            this.$message.error(res.d ? res.d.msg : '操作失败')
          }
        })
        .catch(() => {})
    }
  }
}
</script>

<style scoped>
.thumb-img {
  width: 50px;
  height: 50px;
  object-fit: cover;
}
.op-btn-stop {
  color: #f56c6c;
}
.op-btn-start {
  color: #67c23a;
}
.op-btn-danger {
  color: #f56c6c;
}
.form-select {
  width: 320px;
}
.form-input {
  width: 320px;
}
.form-desc {
  width: 400px;
}
.editor-wrap {
  width: 600px;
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
.el-select {
  width: 100%;
}
</style>
