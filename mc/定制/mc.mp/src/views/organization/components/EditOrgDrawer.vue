<template>
  <el-drawer
    :title="title"
    :visible.sync="drawerVisible"
    direction="rtl"
    size="420px"
    :before-close="handleClose"
  >
    <div class="edit-org-drawer">
      <el-form ref="form" :model="form" :rules="rules" label-width="90px" size="small">
        <el-form-item label="节点类型：">
          <el-tag size="mini" :type="typeTagType">{{ typeText }}</el-tag>
        </el-form-item>
        <el-form-item label="编码：">
          <span class="readonly-text">{{ form.code || '-' }}</span>
        </el-form-item>
        <el-form-item label="名称：" prop="name">
          <el-input v-model.trim="form.name" maxlength="20" show-word-limit placeholder="请输入名称" />
        </el-form-item>
        <el-form-item label="排序：">
          <el-input v-model="form.sortNum" type="number" placeholder="请输入排序号" />
        </el-form-item>
        <el-form-item label="描述：">
          <el-input
            v-model="form.desc"
            type="textarea"
            :rows="3"
            maxlength="100"
            show-word-limit
            placeholder="请输入描述"
          />
        </el-form-item>
      </el-form>
      <div class="drawer-footer">
        <el-button @click="drawerVisible = false">取 消</el-button>
        <el-button type="primary" :loading="submitting" @click="confirmSave">保 存</el-button>
      </div>
    </div>
  </el-drawer>
</template>

<script>
import { Message } from 'element-ui'
import { updateProject } from '@/api/organization/organization'

export default {
  name: 'EditOrgDrawer',
  props: {
    visible: { type: Boolean, default: false },
    nodeData: { type: Object, default: () => ({}) },
  },
  data() {
    return {
      form: {},
      submitting: false,
      rules: {
        name: [{ required: true, message: '请输入名称', trigger: 'blur' }],
      },
    }
  },
  computed: {
    drawerVisible: {
      get() { return this.visible },
      set(val) { this.$emit('update:visible', val) },
    },
    typeText() {
      return this.typeName(this.form.orgType)
    },
    typeTagType() {
      switch (this.form.orgType) {
        case 1: return 'danger'
        case 2: return 'warning'
        case 3: return 'success'
        case 4: return 'info'
        default: return ''
      }
    },
    title() {
      return `编辑${this.typeName(this.nodeData && this.nodeData.orgType)}`
    },
  },
  watch: {
    visible(val) {
      if (val) {
        // 用传入节点初始化表单
        this.form = {
          id: this.nodeData.id,
          name: this.nodeData.name,
          code: this.nodeData.code,
          orgType: this.nodeData.orgType,
          sortNum: this.nodeData.sortNum,
          desc: this.nodeData.desc,
          parentId: this.nodeData.parentId,
          groupId: this.nodeData.groupId || this.nodeData.code,
        }
        this.$nextTick(() => {
          this.$refs.form && this.$refs.form.clearValidate()
        })
      }
    },
  },
  methods: {
    typeName(orgType) {
      switch (orgType) {
        case 1: return '集团'
        case 2: return '分组'
        case 3: return '项目'
        case 4: return '商户'
        default: return '节点'
      }
    },
    handleClose(done) {
      this.drawerVisible = false
      if (typeof done === 'function') done()
    },
    async confirmSave() {
      this.$refs.form.validate(async (valid) => {
        if (!valid) return
        this.submitting = true
        try {
          const requestForm = {
            groupId: this.form.groupId,
            name: this.form.name,
            type: this.form.orgType,
            sortNum: this.form.sortNum,
            desc: this.form.desc,
            parentId: this.form.parentId,
          }
          const res = await updateProject(this.form.id, requestForm)
          if (res.m === 1) {
            Message({ message: '修改成功', type: 'success', duration: 2000 })
            this.$emit('saved', { ...this.nodeData, ...requestForm })
            this.drawerVisible = false
          }
        } catch (e) {
          // 拦截器已提示
        } finally {
          this.submitting = false
        }
      })
    },
  },
}
</script>

<style lang="scss" scoped>
.edit-org-drawer {
  padding: 0 20px 20px;
}
.readonly-text {
  color: #909399;
  font-size: 13px;
}
.drawer-footer {
  margin-top: 24px;
  text-align: right;
  border-top: 1px solid #ebeef5;
  padding-top: 16px;
}
</style>
