<template>
  <el-drawer
    :visible.sync="drawerVisible"
    :title="title"
    :size="'500px'"
    :before-close="handleClose"
    append-to-body
  >
    <el-form
      ref="formRef"
      :model="form"
      :rules="rules"
      label-width="100px"
      class="organization-form"
    >
      <el-form-item :label="formLabels.name" prop="name">
        <el-input v-model="form.name" :placeholder="`请输入${formLabels.name}`" maxlength="50" show-word-limit />
      </el-form-item>
      <el-form-item :label="formLabels.orgCode" prop="orgCode">
        <el-input
          v-model="form.orgCode"
          :placeholder="`请输入${formLabels.orgCode}`"
          :disabled="isEdit"
        />
      </el-form-item>
      <el-form-item :label="formLabels.desc" prop="desc">
        <el-input v-model="form.desc" :placeholder="`请输入${formLabels.desc}`" type="textarea" :rows="4" maxlength="200" show-word-limit />
      </el-form-item>
      <el-form-item class="form-actions">
        <el-button @click="handleCancel">取消</el-button>
        <el-button type="primary" :loading="submitting" @click="handleSubmit">确定</el-button>
      </el-form-item>
    </el-form>
  </el-drawer>
</template>

<script>
import { Message } from 'element-ui'
import {
  OrganizationType,
  requestPostOrganizationAddOrUpdate,
} from '@/api/organizationV2/organization'

const TYPE_LABELS = {
  [OrganizationType.GROUP]: { name: '集团名称', orgCode: '集团编码', desc: '集团描述', short: '集团' },
  [OrganizationType.PROJECT_GROUP]: { name: '项目组名称', orgCode: '项目组编码', desc: '项目组描述', short: '项目组' },
  [OrganizationType.PROJECT]: { name: '项目名称', orgCode: '项目编码', desc: '项目描述', short: '项目' },
  [OrganizationType.MERCHANT]: { name: '商户名称', orgCode: '商户编码', desc: '商户描述', short: '商户' },
}

export default {
  name: 'OrganizationForm',
  props: {
    visible: { type: Boolean, default: false },
    isEdit: { type: Boolean, default: false },
    type: { type: Number, default: OrganizationType.GROUP },
    parentId: { type: [Number, String], default: '' },
    initialData: { type: Object, default: () => ({}) },
  },
  data() {
    return {
      form: {
        name: '',
        orgCode: '',
        desc: '',
        type: this.type,
        parentId: this.parentId,
      },
      submitting: false,
    }
  },
  computed: {
    drawerVisible: {
      get() { return this.visible },
      set(val) { this.$emit('update:visible', val) },
    },
    formLabels() {
      return TYPE_LABELS[this.type] || TYPE_LABELS[OrganizationType.GROUP]
    },
    title() {
      const short = (TYPE_LABELS[this.type] || TYPE_LABELS[OrganizationType.GROUP]).short
      return this.isEdit ? `编辑${short}信息` : `新增${short}信息`
    },
    rules() {
      return {
        name: [
          { required: true, message: `请输入${this.formLabels.name}`, trigger: 'blur' },
          { max: 50, message: '不能超过50个字符', trigger: 'blur' },
        ],
        orgCode: [
          { required: true, message: `请输入${this.formLabels.orgCode}`, trigger: 'blur' },
          { pattern: /^[A-Za-z0-9]+$/, message: '只能包含字母和数字', trigger: 'blur' },
        ],
      }
    },
  },
  watch: {
    visible(val) {
      if (val) {
        if (this.isEdit && this.initialData && this.initialData.id) {
          this.form = {
            id: this.initialData.id,
            name: this.initialData.name || '',
            orgCode: this.initialData.orgCode || this.initialData.identifier || '',
            desc: this.initialData.desc || '',
            type: this.initialData.type || this.type,
            parentId: this.initialData.parentId,
          }
        } else {
          this.form = {
            name: '',
            orgCode: '',
            desc: '',
            type: this.type,
            parentId: this.parentId,
          }
        }
        this.$nextTick(() => {
          if (this.$refs.formRef) this.$refs.formRef.clearValidate()
        })
      }
    },
  },
  methods: {
    async handleSubmit() {
      try {
        await this.$refs.formRef.validate()
      } catch (e) {
        return
      }
      this.submitting = true
      try {
        await requestPostOrganizationAddOrUpdate(this.form)
        Message.success('组织信息保存成功')
        this.$emit('submit', { ...this.form })
        this.drawerVisible = false
      } catch (e) {
        // 拦截器已弹错，保持抽屉打开
      } finally {
        this.submitting = false
      }
    },
    handleCancel() {
      this.drawerVisible = false
    },
    handleClose(done) {
      done()
    },
  },
}
</script>

<style lang="scss" scoped>
.organization-form {
  padding: 10px 20px;
  .form-actions {
    position: absolute;
    right: 0;
    bottom: 0;
    left: 0;
    display: flex;
    justify-content: flex-end;
    gap: 10px;
    margin-bottom: 0;
    padding: 16px 20px;
    background: #fff;
    border-top: 1px solid #ebeef5;
  }
}
</style>
