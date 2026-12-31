<template>
  <el-dialog
    :visible.sync="dialogVisible"
    :title="groupInfo.id ? '编辑项目组' : '新增项目组'"
    :width="'500px'"
    :close-on-click-modal="false"
    append-to-body
  >
    <el-form
      ref="formRef"
      :model="form"
      :rules="rules"
      label-width="100px"
    >
      <el-form-item label="项目组名称" prop="name">
        <el-input v-model="form.name" placeholder="请输入项目组名称" maxlength="50" show-word-limit />
      </el-form-item>
      <el-form-item label="项目组编码" prop="code">
        <el-input
          v-model="form.code"
          placeholder="请输入项目组编码"
          maxlength="50"
          :disabled="!!groupInfo.id"
        />
      </el-form-item>
      <el-form-item label="关联项目" prop="projectIdList">
        <el-select
          v-model="form.projectIdList"
          multiple
          filterable
          clearable
          placeholder="请选择关联项目"
          style="width: 100%"
        >
          <el-option
            v-for="p in projectList"
            :key="p.value"
            :label="p.label"
            :value="p.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="描述" prop="description">
        <el-input
          v-model="form.description"
          type="textarea"
          :rows="4"
          maxlength="500"
          show-word-limit
          placeholder="请输入描述信息"
        />
      </el-form-item>
    </el-form>
    <div slot="footer">
      <el-button @click="handleCancel">取消</el-button>
      <el-button type="primary" :loading="submitting" @click="handleSubmit">确定</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { Message } from 'element-ui'
import { requestPostBusinessPoolAddOrUpdate } from '@/api/organizationV2/businessPool'
import { requestGetProjectList } from '@/api/organizationV2/project'

export default {
  name: 'GroupAdd',
  props: {
    show: { type: Boolean, default: false },
    groupInfo: { type: Object, default: () => ({}) },
  },
  data() {
    return {
      form: {
        name: '',
        code: '',
        projectIdList: [],
        description: '',
      },
      projectList: [],
      submitting: false,
      rules: {
        name: [
          { required: true, message: '请输入项目组名称', trigger: 'blur' },
          { max: 50, message: '不能超过50个字符', trigger: 'blur' },
        ],
        code: [
          { required: true, message: '请输入项目组编码', trigger: 'blur' },
          { pattern: /^[A-Za-z0-9]+$/, message: '只能包含字母和数字', trigger: 'blur' },
        ],
      },
    }
  },
  computed: {
    dialogVisible: {
      get() { return this.show },
      set(val) { this.$emit('update:show', val) },
    },
  },
  watch: {
    show(val) {
      if (val) {
        this.fetchProjectList()
        const info = this.groupInfo || {}
        this.form = {
          id: info.id,
          name: info.name || '',
          code: info.code || '',
          projectIdList: info.projectIdList || [],
          description: info.description || '',
        }
        this.$nextTick(() => {
          if (this.$refs.formRef) this.$refs.formRef.clearValidate()
        })
      }
    },
  },
  methods: {
    async fetchProjectList() {
      try {
        const res = await requestGetProjectList({ pageNum: 1, pageSize: 1000 })
        const list = (res && (res.d && (res.d.list || res.d.data) || res.d)) || []
        this.projectList = (Array.isArray(list) ? list : []).map(p => ({
          label: p.name || p.projectName || p.pjName,
          value: p.id || p.projectId,
        }))
      } catch (e) {
        this.projectList = []
      }
    },
    handleCancel() {
      this.dialogVisible = false
    },
    async handleSubmit() {
      try {
        await this.$refs.formRef.validate()
      } catch (e) {
        return
      }
      this.submitting = true
      try {
        const submitData = {
          name: this.form.name,
          code: this.form.code,
          projectIdList: this.form.projectIdList,
          description: this.form.description,
        }
        if (this.groupInfo.id) submitData.id = this.groupInfo.id
        await requestPostBusinessPoolAddOrUpdate(submitData)
        Message.success(`项目组${this.groupInfo.id ? '更新' : '新增'}成功`)
        this.dialogVisible = false
        this.$nextTick(() => {
          this.$emit('refresh')
        })
      } catch (e) {
        // 拦截器已弹错
      } finally {
        this.submitting = false
      }
    },
  },
}
</script>
