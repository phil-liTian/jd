<template>
  <el-card  >
     <h3>经营许可管理</h3>
    <el-divider />
    <el-form ref="ruleFormRef" :model="formData" label-width="200">
      <el-form-item label="C端展示经营许可信息：">
        <el-switch v-model="formData.IsOpen" />
        <el-col>
          <el-text type="info">根据《电商法》相关规定，电子商务经营者应当持续公示营业执照信息、与其经营业务有关的行政许可信息</el-text>
        </el-col>
      </el-form-item>
      <el-form-item label="请录入经营许可证明材料：" prop="Desc" required>
        <mcEditor v-model="formData.Desc" :init="{ images_upload_url: uploadUrl }" class="wd-800" />
        <el-col>
          <el-text type="info">请录入经营许可证明材料（如营业执照等）</el-text>
        </el-col>
      </el-form-item>
      <el-form-item label-width="200px" style="margin: 60px 0">
        <el-button type="primary" :loading="loading" @click="handleSubmit">提 交</el-button>
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script lang="ts" setup>
import { mcEditor } from 'mc_editor_v3'
import { getQualifyConfig, saveQualifyConfig } from './api'
import type { QualifyFormData } from './etypes'
import store from '@/store'
import { ElMessage } from 'element-plus'

const route = useRoute()
const router = useRouter()
const ruleFormRef = ref<FormInstance>()
const loading = ref(false)

const uploadUrl = ref(config.upload)

const formData = ref<QualifyFormData>({
  mallID: store.getters.mallId,
  shopID: Number(store.getters.shopId) || 0,
  IsOpen: false,
  Desc: '',
})

const rules = reactive<FormRules>({
  Desc: [{ required: true, trigger: 'blur', message: '请输入经营许可证明材料' }],
})

// 获取资质配置
const getQualifyInfo = async () => {
  try {
    const result = await getQualifyConfig({
      mallID: formData.value.mallID,
      shopID: formData.value.shopID,
      type: formData.value.shopID > 0 ? 2 : 1,
    })
    if (result?.Code === 1 && result.Data) {
      formData.value.IsOpen = result.Data.IsOpen
      formData.value.Desc = result.Data.Desc
    }
  } catch (error) {
    console.error('获取资质配置失败:', error)
  }
}

// 提交表单
const handleSubmit = async () => {
  if (!formData.value.Desc) {
    ElMessage.warning('请输入经营许可证明材料！')
    return
  }

  loading.value = true
  try {
    const result = await saveQualifyConfig({
      mallID: formData.value.mallID,
      shopID: formData.value.shopID,
      IsOpen: formData.value.IsOpen,
      Desc: formData.value.Desc,
      type: formData.value.shopID > 0 ? 2 : 1,
    })
    if (result?.Code === 1) {
      ElMessage.success('保存成功！')
    } else {
      ElMessage.error(result?.Message || '保存失败')
    }
  } catch (error) {
    console.error('保存资质配置失败:', error)
    ElMessage.error('保存失败')
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  getQualifyInfo()
})
</script>

<style lang="scss" scoped></style>
