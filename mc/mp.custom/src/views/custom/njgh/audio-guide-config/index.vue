<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <customTable
        ref="customTab"
        v-model="searchData"
        :SearchFun="getAudioGuideList"
        :ResetFun="resetFun"
        :PageSize="20"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="120px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="语音讲解名称">
                  <el-input v-model="searchData.name" clearable placeholder="请输入语音讲解名称"></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" type="primary" icon="el-icon-plus" @click="openEditDialog(null)">
            新增语音讲解
          </el-button>
        </template>

        <template #TableContent>
          <el-table-column label="序号" type="index" :index="indexMethod" width="60" align="center" />
          <el-table-column label="语音讲解名称" prop="name" min-width="200" show-overflow-tooltip />
          <el-table-column label="操作" width="260" align="center">
            <template slot-scope="{ row }">
              <el-button size="mini" type="primary" @click="openEditDialog(row)">编辑</el-button>
              <el-button size="mini" type="danger" @click="handleDelete(row)">删除</el-button>
              <el-button size="mini" type="text" @click="copyUrl(row, $event)">复制地址</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <!-- 新增/编辑弹窗 -->
    <el-dialog
      :title="editForm.id ? '编辑语音讲解' : '新增语音讲解'"
      :visible.sync="editDialogVisible"
      width="1000px"
      :close-on-click-modal="false"
      @close="resetEditForm"
    >
      <el-form :model="editForm" :rules="editRules" ref="editFormRef" label-width="110px" v-loading="detailLoading">
        <el-form-item label="语音讲解名称" prop="name">
          <el-input v-model="editForm.name" maxlength="50" show-word-limit placeholder="请输入语音讲解名称" style="width: 400px;" />
        </el-form-item>

        <el-tabs v-model="activeTab" type="border-card" style="margin-top: 8px;">
          <el-tab-pane label="中文配置" name="zh">
            <el-form-item label="富文本内容" :required="true">
              <quill-editor
                v-model="editForm.zh.richTextContent"
                class="myQuillEditor"
                style="width: 100%;"
                :height="300"
              />
            </el-form-item>
            <el-form-item label="视频号ID">
              <el-input v-model="editForm.zh.videoId" placeholder="请输入视频号ID" style="width: 400px;" />
            </el-form-item>
            <el-form-item label="feedID">
              <el-input v-model="editForm.zh.feedId" placeholder="请输入feedID" style="width: 400px;" />
            </el-form-item>
            <el-form-item label="feedToken">
              <el-input v-model="editForm.zh.feedToken" placeholder="请输入feedToken" style="width: 400px;" />
            </el-form-item>
          </el-tab-pane>
          <el-tab-pane label="英文配置" name="en">
            <el-form-item label="富文本内容" :required="true">
              <quill-editor
                v-model="editForm.en.richTextContent"
                class="myQuillEditor"
                style="width: 100%;"
                :height="300"
              />
            </el-form-item>
            <el-form-item label="视频号ID">
              <el-input v-model="editForm.en.videoId" placeholder="请输入视频号ID" style="width: 400px;" />
            </el-form-item>
            <el-form-item label="feedID">
              <el-input v-model="editForm.en.feedId" placeholder="请输入feedID" style="width: 400px;" />
            </el-form-item>
            <el-form-item label="feedToken">
              <el-input v-model="editForm.en.feedToken" placeholder="请输入feedToken" style="width: 400px;" />
            </el-form-item>
          </el-tab-pane>
        </el-tabs>
      </el-form>
      <div slot="footer">
        <el-button @click="editDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleSave" :loading="saving">保存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import handleClipboard from '@/utils/clipboard'
import customTable from '@/components/customTableV2'
import QuillEditor from '@/components/QuillEditor'
import {
  listAudioGuideConfig,
  getAudioGuideConfigDetail,
  saveAudioGuideConfig,
  deleteAudioGuideConfig
} from '@/api/njgh-api'

import { mapGetters } from 'vuex'

const buildEmptyForm = () => ({
  id: null,
  name: '',
  zh: { richTextContent: '', videoId: '', feedId: '', feedToken: '' },
  en: { richTextContent: '', videoId: '', feedId: '', feedToken: '' }
})

export default {
  name: 'NJGHAudioGuideConfig',
  components: { customTable, QuillEditor },
  data() {
    return {
      saving: false,
      detailLoading: false,
      searchData: {
        name: ''
      },
      activeTab: 'zh',
      editDialogVisible: false,
      editForm: buildEmptyForm(),
      editRules: {
        name: [{ required: true, message: '请输入语音讲解名称', trigger: 'blur' }]
      }
    }
  },
  computed: {
    ...mapGetters(['mallId'])
  },
  methods: {
    indexMethod(index) {
      const pageIndex = this.searchData.pageIndex || 1
      const pageSize = this.searchData.pageSize || 20
      return (pageIndex - 1) * pageSize + index + 1
    },

    copyUrl(row, event) {
      handleClipboard(
        `${process.env.VUE_APP_MHost}a/custom/${this.mallId}/visitorBuilding/voiceGuide?Id=${row.id}`,
        event
      )
    },

    getAudioGuideList(params) {
      const mallID = this.$store.getters.mallID
      return listAudioGuideConfig({
        mallID,
        pageIndex: params.pageIndex || 1,
        pageSize: params.pageSize || 20,
        name: params.name || undefined
      })
    },

    resetFun() {
      this.searchData.name = ''
      this.$refs.customTab.getList(1)
    },

    async openEditDialog(row) {
      this.editDialogVisible = true
      this.activeTab = 'zh'
      this.$nextTick(() => {
        this.$refs.editFormRef && this.$refs.editFormRef.clearValidate()
      })

      if (!row) {
        this.editForm = buildEmptyForm()
        return
      }

      this.detailLoading = true
      try {
        const mallID = this.$store.getters.mallID
        const res = await getAudioGuideConfigDetail({ mallID, id: row.id })
        if (res && res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          const d = res.d.data
          this.editForm = {
            id: d.id,
            name: d.name || '',
            zh: {
              richTextContent: (d.zh && d.zh.richTextContent) || '',
              videoId: (d.zh && d.zh.videoId) || '',
              feedId: (d.zh && d.zh.feedId) || '',
              feedToken: (d.zh && d.zh.feedToken) || ''
            },
            en: {
              richTextContent: (d.en && d.en.richTextContent) || '',
              videoId: (d.en && d.en.videoId) || '',
              feedId: (d.en && d.en.feedId) || '',
              feedToken: (d.en && d.en.feedToken) || ''
            }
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
      this.activeTab = 'zh'
      this.$refs.editFormRef && this.$refs.editFormRef.clearValidate()
    },

    handleSave() {
      this.$refs.editFormRef.validate(async valid => {
        if (!valid) {
          this.activeTab = 'zh'
          return
        }
        // 手动校验 zh/en 富文本必填
        if (!this.editForm.zh.richTextContent || !this.editForm.zh.richTextContent.trim()) {
          this.$message.warning('中文富文本内容必填')
          this.activeTab = 'zh'
          return
        }
        if (!this.editForm.en.richTextContent || !this.editForm.en.richTextContent.trim()) {
          this.$message.warning('英文富文本内容必填')
          this.activeTab = 'en'
          return
        }
        this.saving = true
        try {
          const mallID = this.$store.getters.mallID
          const payload = {
            mallID,
            id: this.editForm.id || null,
            name: this.editForm.name,
            zh: {
              richTextContent: this.editForm.zh.richTextContent,
              videoId: this.editForm.zh.videoId,
              feedId: this.editForm.zh.feedId,
              feedToken: this.editForm.zh.feedToken
            },
            en: {
              richTextContent: this.editForm.en.richTextContent,
              videoId: this.editForm.en.videoId,
              feedId: this.editForm.en.feedId,
              feedToken: this.editForm.en.feedToken
            }
          }
          const res = await saveAudioGuideConfig(payload)
          if (res && res.m == 1 && res.d && res.d.bizCode == 1) {
            this.$message.success('保存成功')
            this.editDialogVisible = false
            this.$refs.customTab.getList()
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
      this.$confirm(`确认删除语音讲解「${row.name}」？此操作不可恢复`, '提示', {
        type: 'warning',
        confirmButtonText: '确定删除',
        cancelButtonText: '取消'
      })
        .then(async () => {
          try {
            const mallID = this.$store.getters.mallID
            const res = await deleteAudioGuideConfig({ mallID, id: row.id })
            if (res && res.m == 1 && res.d && res.d.bizCode == 1) {
              this.$message.success('删除成功')
              this.$refs.customTab.getList()
            } else {
              this.$message.error((res && res.d && res.d.msg) || (res && res.e) || '删除失败')
            }
          } catch (e) {
            this.$message.error('删除失败')
          }
        })
        .catch(() => {})
    }
  }
}
</script>

<style scoped>
</style>