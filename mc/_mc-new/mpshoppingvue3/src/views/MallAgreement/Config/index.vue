<template>
  <el-card  >
    <h3>商户协议配置</h3>
    <el-divider />
    <el-form label-width="150" ref="ruleFormRef" :model="formData" :rules="rules">
      <el-form-item label="商户协议标题：" prop="Title">
        <el-input
          :maxlength="100"
          style="width: 400px"
          placeholder="请输入商户协议标题"
          v-model="formData.Title"
          clearable
        />
        <el-col><el-text type="info">不超过100个字</el-text></el-col>
      </el-form-item>
      <el-form-item label="商户协议内容：" prop="Content">
        <mcEditor class="wd-800" v-model="formData.Content" :init="{ images_upload_url: imgUrl }" />
      </el-form-item>
      <el-form-item>
        <el-button type="primary" :loading="loading" @click="handleSubmit">提交</el-button>
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script lang="ts" setup>
import { mcEditor } from 'mc_editor_v3'
import { getMallAgreementInfoAPI, saveMallAgreementAPI } from './api'
import type { MallAgreement } from './etypes'
import store from '@/store'

const ruleFormRef = ref<FormInstance>()
const loading = ref(false)
const imgUrl = ref(config.upload)

const formData = ref<MallAgreement>({
  ID: 0,
  MallID: store.getters.mallId,
  Title: '',
  Content: '',
})

const rules = reactive<FormRules>({
  Title: [{ required: true, trigger: 'blur', message: '请填写协议标题' }],
  Content: [{ required: true, trigger: 'blur', message: '请填写协议内容' }],
})

// 获取协议信息
const getAgreementInfo = async () => {
  try {
    const result: any = await getMallAgreementInfoAPI({ mallId: store.getters.mallId })
    if (result?.Code === 1 && result.Data) {
      formData.value.ID = result.Data.ID
      formData.value.Title = result.Data.Title
      formData.value.Content = result.Data.Content
    }
  } catch (error) {
    console.error('获取协议信息失败', error)
  }
}

// 提交保存
const handleSubmit = async () => {
  if (!ruleFormRef.value) return

  await ruleFormRef.value.validate(async (valid) => {
    if (valid) {
      loading.value = true
      try {
        const params = {
          ID: formData.value.ID,
          Title: formData.value.Title,
          Content: formData.value.Content,
        }
        const result: any = await saveMallAgreementAPI(params, store.getters.mallId)
        if (result?.Code === 1) {
          ElMessage.success('保存成功')
          formData.value.ID = result.Data
        } else {
          ElMessage.error(result?.Message || '保存失败')
        }
      } catch (error) {
        console.error('保存失败', error)
        ElMessage.error('保存失败')
      } finally {
        loading.value = false
      }
    }
  })
}

onMounted(() => {
  getAgreementInfo()
})
</script>

<style lang="scss" scoped>
.wd-800 {
  width: 800px;
}
</style>