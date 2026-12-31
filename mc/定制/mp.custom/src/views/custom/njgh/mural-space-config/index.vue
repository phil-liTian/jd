<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>

      <div class="mg-con-box">
        <!-- 顶部操作栏 -->
        <div style="margin-bottom: 12px;">
          <el-button type="primary" icon="el-icon-plus" @click="openEditDialog(null)">
            新增展区
          </el-button>
          <el-button icon="el-icon-refresh" @click="fetchList">刷新</el-button>
        </div>

        <!-- 展区列表 -->
        <el-table :data="tableData" border style="width: 100%;">
          <el-table-column label="ID" prop="id" width="180" show-overflow-tooltip />
          <el-table-column label="展区名称" prop="name" min-width="160" show-overflow-tooltip />
          <el-table-column label="展示类型" width="110" align="center">
            <template slot-scope="{ row }">
              <el-tag v-if="row.displayType === 1" size="small">富文本</el-tag>
              <el-tag v-else size="small" type="success">图文列表</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="260" align="center">
            <template slot-scope="{ row }">
              <el-button size="mini" type="primary" @click="openEditDialog(row)">编辑</el-button>
              <el-button size="mini" type="danger" @click="handleDelete(row)">删除</el-button>
              <el-button size="mini" type="text" @click="copyUrl(row, $event)">复制地址</el-button>
            </template>
          </el-table-column>
        </el-table>

        <div v-if="!loading && tableData.length === 0" style="text-align: center; color: #999; padding: 32px 0;">
          暂无展区，点击「新增展区」添加
        </div>
      </div>
    </div>

    <!-- 新增/编辑弹窗 -->
    <el-dialog
      :title="editForm.id ? '编辑展区' : '新增展区'"
      :visible.sync="editDialogVisible"
      width="1000px"
      :close-on-click-modal="false"
      @close="resetEditForm"
    >
      <el-form :model="editForm" :rules="editRules" ref="editFormRef" label-width="110px" v-loading="detailLoading">
        <el-form-item label="展区名称" prop="name">
          <el-input v-model="editForm.name" maxlength="50" show-word-limit placeholder="请输入展区名称" style="width: 400px;" />
        </el-form-item>
        <el-form-item label="展示类型" prop="displayType">
          <el-radio-group v-model="editForm.displayType" :disabled="!!editForm.id">
            <el-radio :label="1">富文本</el-radio>
            <el-radio :label="2">图文列表</el-radio>
          </el-radio-group>
          <div v-if="!!editForm.id" style="color: #999; font-size: 12px; line-height: 1.4;">编辑时不可修改展示类型</div>
        </el-form-item>

        <!-- 富文本模式 -->
        <el-form-item v-if="editForm.displayType === 1" label="富文本内容">
          <quill-editor
            v-model="editForm.richTextContent"
            class="myQuillEditor"
            style="width: 100%;"
            :height="300"
          />
        </el-form-item>

        <!-- 图文列表模式 -->
        <el-form-item v-if="editForm.displayType === 2" label="图文列表">
          <div style="margin-bottom: 8px;">
            <el-button type="primary" size="mini" icon="el-icon-plus" @click="openImageItemDialog(null)">
              新增图文项
            </el-button>
          </div>
          <el-table :data="editForm.imageItems" border size="mini" style="width: 100%;">
            <el-table-column label="序号" type="index" width="60" align="center" />
            <el-table-column label="图片" width="110" align="center">
              <template slot-scope="{ row }">
                <img
                  v-if="row.imageUrl"
                  :src="formatImgUrl(row.imageUrl, 160, 100)"
                  style="width: 80px; height: 50px; object-fit: cover; border-radius: 2px;"
                />
                <span v-else style="color: #ccc; font-size: 12px;">未上传</span>
            </template>
            </el-table-column>
            <el-table-column label="标题" prop="title" min-width="120" show-overflow-tooltip />
            <el-table-column label="副标题" prop="subtitle" min-width="120" show-overflow-tooltip />
            <el-table-column label="调整位置" width="150" align="center">
              <template slot-scope="{ $index }">
                <el-button size="mini" :disabled="$index === 0" @click="moveImageItemUp($index)">上移</el-button>
                <el-button size="mini" :disabled="$index === editForm.imageItems.length - 1" @click="moveImageItemDown($index)">下移</el-button>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="160" align="center">
              <template slot-scope="{ row, $index }">
                <el-button size="mini" type="primary" @click="openImageItemDialog(row, $index)">编辑</el-button>
                <el-button size="mini" type="danger" @click="removeImageItem($index)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <div v-if="editForm.imageItems.length === 0" style="text-align: center; color: #999; padding: 12px 0;">
            暂无图文项
          </div>
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button @click="editDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleSaveScene" :loading="saving">保存</el-button>
      </div>
    </el-dialog>

    <!-- 图文项子弹窗 -->
    <el-dialog
      :title="imageItemIndex === null ? '新增图文项' : '编辑图文项'"
      :visible.sync="imageItemDialogVisible"
      width="600px"
      append-to-body
      @close="resetImageItemDialog"
    >
      <el-form :model="imageItemForm" label-width="100px">
        <el-form-item label="图片">
          <custom-cropper
            v-model="imageItemForm"
            f-key="imageUrl"
            :width="699"
            :height="300"
            :show-sty="{ width: 233, height: 100 }"
            check-tip="请上传699px*300px的图片"
          />
        </el-form-item>
        <el-form-item label="标题" required>
          <el-input v-model="imageItemForm.title" maxlength="10" show-word-limit placeholder="请输入标题（10字以内）" />
        </el-form-item>
        <el-form-item label="副标题">
          <el-input v-model="imageItemForm.subtitle" maxlength="30" show-word-limit placeholder="请输入副标题（30字以内）" />
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button @click="imageItemDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="confirmImageItem">确定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import handleClipboard from '@/utils/clipboard'
import CustomCropper from '@/components/customUpload/customCropper.vue'
import QuillEditor from '@/components/QuillEditor'
import {
  getMuralSpaceList,
  getMuralSpaceDetail,
  saveMuralSpaceScene,
  deleteMuralSpaceScene
} from '@/api/njgh-api'
import { formatImgUrl } from '@/utils'
import { mapGetters } from 'vuex'

const buildEmptyForm = () => ({
  id: null,
  name: '',
  displayType: 1,
  richTextContent: '',
  imageItems: []
})

export default {
  name: 'NJGHMuralSpaceConfig',
  components: { CustomCropper, QuillEditor },
  data() {
    return {
      loading: false,
      saving: false,
      detailLoading: false,
      tableData: [],
      // 编辑弹窗
      editDialogVisible: false,
      editForm: buildEmptyForm(),
      editRules: {
        name: [{ required: true, message: '请输入展区名称', trigger: 'blur' }],
        displayType: [{ required: true, message: '请选择展示类型', trigger: 'change' }]
      },
      // 图文项子弹窗
      imageItemDialogVisible: false,
      imageItemIndex: null,
      imageItemForm: { imageUrl: '', title: '', subtitle: '' }
    }
  },
  created() {
    this.fetchList()
  },
  computed: {
    ...mapGetters(['mallId'])
  },
  methods: {
    formatImgUrl(path, w, h) {
      return formatImgUrl(path, w, h)
    },
    copyUrl(row, event) {
      handleClipboard(
        `${process.env.VUE_APP_MHost}a/custom/${this.mallId}/visitorBuilding/muralSpace?Id=${row.id}`,
        event
      )
    },
    async fetchList() {
      this.loading = true
      try {
        const mallID = this.$store.getters.mallID
        const res = await getMuralSpaceList({ mallID })
        if (res && res.m == 1 && res.d && res.d.bizCode == 1) {
          this.tableData = Array.isArray(res.d.data) ? res.d.data : []
        } else {
          this.$message.error((res && res.d && res.d.msg) || (res && res.e) || '获取列表失败')
        }
      } catch (e) {
        this.$message.error('获取列表失败')
      } finally {
        this.loading = false
      }
    },

    async openEditDialog(row) {
      this.editDialogVisible = true
      this.$nextTick(() => {
        this.$refs.editFormRef && this.$refs.editFormRef.clearValidate()
      })

      if (!row) {
        // 新增
        this.editForm = buildEmptyForm()
        return
      }

      // 编辑：按 ID 拉详情回填
      this.detailLoading = true
      try {
        const mallID = this.$store.getters.mallID
        const res = await getMuralSpaceDetail({ mallID, id: row.id })
        if (res && res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          const d = res.d.data
          this.editForm = {
            id: d.id,
            name: d.name || '',
            displayType: d.displayType || 1,
            richTextContent: d.richTextContent || '',
            imageItems: Array.isArray(d.imageItems)
              ? d.imageItems.map(it => ({
                  imageUrl: it.imageUrl || '',
                  title: it.title || '',
                  subtitle: it.subtitle || ''
                }))
              : []
          }
        } else {
          this.$message.error((res && res.d && res.d.msg) || (res && res.e) || '获取详情失败')
          this.editDialogVisible = false
        }
      } catch (e) {
        this.$message.error('获取详情失败')
        this.editDialogVisible = false
      } finally {
        this.detailLoading = false
      }
    },

    resetEditForm() {
      this.editForm = buildEmptyForm()
      this.$refs.editFormRef && this.$refs.editFormRef.clearValidate()
    },

    handleSaveScene() {
      this.$refs.editFormRef.validate(async valid => {
        if (!valid) return
        this.saving = true
        try {
          const mallID = this.$store.getters.mallID
          const payload = {
            mallID,
            id: this.editForm.id || null,
            name: this.editForm.name,
            displayType: this.editForm.displayType,
            richTextContent: this.editForm.displayType === 1 ? this.editForm.richTextContent : '',
            imageItems:
              this.editForm.displayType === 2
                ? this.editForm.imageItems.map(it => ({
                    imageUrl: it.imageUrl,
                    title: it.title,
                    subtitle: it.subtitle
                  }))
                : []
          }
          const res = await saveMuralSpaceScene(payload)
          if (res && res.m == 1 && res.d && res.d.bizCode == 1) {
            this.$message.success('保存成功')
            this.editDialogVisible = false
            this.fetchList()
          } else {
            this.$message.error((res && res.d && res.d.msg) || (res && res.e) || '保存失败')
          }
        } catch (e) {
          this.$message.error('保存失败')
        } finally {
          this.saving = false
        }
      })
    },

    handleDelete(row) {
      this.$confirm(`确认删除展区「${row.name}」？此操作不可恢复`, '提示', {
        type: 'warning',
        confirmButtonText: '确定删除',
        cancelButtonText: '取消'
      })
        .then(async () => {
          try {
            const mallID = this.$store.getters.mallID
            const res = await deleteMuralSpaceScene({ mallID, id: row.id })
            if (res && res.m == 1 && res.d && res.d.bizCode == 1) {
              this.$message.success('删除成功')
              this.fetchList()
            } else {
              this.$message.error((res && res.d && res.d.msg) || (res && res.e) || '删除失败')
            }
          } catch (e) {
            this.$message.error('删除失败')
          }
        })
        .catch(() => {})
    },

    // ===== 图文项子弹窗 =====
    openImageItemDialog(row, index) {
      if (row) {
        this.imageItemForm = {
          imageUrl: row.imageUrl,
          title: row.title,
          subtitle: row.subtitle
        }
        this.imageItemIndex = index
      } else {
        this.imageItemForm = { imageUrl: '', title: '', subtitle: '' }
        this.imageItemIndex = null
      }
      this.imageItemDialogVisible = true
    },
    confirmImageItem() {
      if (!this.imageItemForm.title || !this.imageItemForm.title.trim()) {
        this.$message.warning('请输入标题')
        return
      }
      const item = {
        imageUrl: this.imageItemForm.imageUrl,
        title: this.imageItemForm.title,
        subtitle: this.imageItemForm.subtitle
      }
      if (this.imageItemIndex === null) {
        this.editForm.imageItems.push(item)
      } else {
        this.$set(this.editForm.imageItems, this.imageItemIndex, item)
      }
      this.imageItemDialogVisible = false
    },
    resetImageItemDialog() {
      this.imageItemForm = { imageUrl: '', title: '', subtitle: '' }
      this.imageItemIndex = null
    },
    removeImageItem(index) {
      this.$confirm('确认删除该图文项？', '提示', { type: 'warning' })
        .then(() => {
          this.editForm.imageItems.splice(index, 1)
        })
        .catch(() => {})
    },
    moveImageItemUp(index) {
      if (index <= 0) return
      const items = this.editForm.imageItems
      const cur = items[index]
      this.$set(items, index, items[index - 1])
      this.$set(items, index - 1, cur)
    },
    moveImageItemDown(index) {
      const items = this.editForm.imageItems
      if (index >= items.length - 1) return
      const cur = items[index]
      this.$set(items, index, items[index + 1])
      this.$set(items, index + 1, cur)
    }
  }
}
</script>

<style scoped>
</style>