<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-con-box">
        <el-form :model="formData.advancedConfig" label-width="156px" :inline="false" class="order-form">
          <el-form-item label="学生勋章ID：">
            <el-input v-model="formData.advancedConfig.medalId" placeholder="请输入学生勋章ID" style="width: 40%"></el-input>
          </el-form-item>
          <el-form-item label="">
            <el-button type="primary" @click="submit" :loading="loadingSubmit" v-if="checkPermission('verifyConfigAdvancedSave')">保存</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import type { ElForm } from 'element-plus'
import { ElMessage } from 'element-plus'
import { useRoute, useRouter } from 'vue-router'
import { verifyConfigSave } from '@/api/student'

const router = useRouter()
const loadingSubmit = ref(false)

const formData: any = reactive({
  id: '',
  saveType: 3,
  advancedConfig: {
    medalId: '',
  },
})

const submit = async () => {
  loadingSubmit.value = true
  formData.saveType = 3
  const res: any = await verifyConfigSave(formData)
  if (res.m == 1) {
    if (res.d.bizCode === 1) {
      ElMessage({
        message: '保存成功',
        type: 'success',
      })
    } else {
      ElMessage.error(res.d?.msg)
    }
  }
  loadingSubmit.value = false
}
const initData = (data: any) => {
  formData.id = data ? data.id : ''
  formData.advancedConfig = data.advancedConfig ? data.advancedConfig : formData.advancedConfig
}
defineExpose({
  initData,
})
onMounted(() => {
  // 初始进入后加载数据
})
onActivated(() => {})
</script>
<style lang="scss" scoped></style>
