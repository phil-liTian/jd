<template>
  <div class="app-container">
    <el-card>
      <h3 class="page-title">宠物管理服务协议设置</h3>

      <el-form ref="agreementForm" :model="form" label-position="top" class="agreement-form">
        <el-form-item label="协议标题" required>
          <el-input v-model="form.title" placeholder="请输入协议标题" />
        </el-form-item>
        <el-form-item label="协议正文" required>
          <div class="editor-wrapper">
            <editor v-model="form.content" />
          </div>
        </el-form-item>
      </el-form>

      <div class="form-actions">
        <el-button v-if="checkPermission('GHPETAgreementEdit')" type="primary" :loading="saveLoading" @click="handleSave">发布更新</el-button>
      </div>
    </el-card>
  </div>
</template>

<script>
import { getAgreement, saveAgreement } from '@/api/gh-pet-api'
import Editor from '@/components/Editor'

export default {
  name: 'GHPetAgreement',
  components: { Editor },
  data() {
    return {
      form: { title: '', content: '' },
      saveLoading: false
    }
  },
  created() {
    this.fetchAgreement()
  },
  methods: {
    async fetchAgreement() {
      const res = await getAgreement({})
      if (res.d && res.d.bizCode === 1) {
        const data = res.d.data
        this.form.title = data.title || ''
        this.form.content = data.content || ''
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
        await saveAgreement({ Title: this.form.title, Content: this.form.content })
        this.$message.success('发布成功')
      } finally {
        this.saveLoading = false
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

.page-title {
  margin-bottom: 24px;
}

.agreement-form {
  max-width: 800px;
}

.editor-wrapper {
  min-height: 400px;
}

.editor-wrapper ::v-deep .ql-container.ql-snow {
  min-height: 350px;
}

.editor-wrapper ::v-deep .ql-editor {
  min-height: 350px;
}

.form-actions {
  margin-top: 24px;
}
</style>
