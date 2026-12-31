<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-con-box">
        <el-form :model="formData.shareConfig" label-width="156px" :inline="false" class="order-form" v-if="!isLoading">
          <el-form-item prop="image" label="图片">
            <custom-upload
              :height="400"
              :width="500"
              :showStyWidth="250"
              :showStyHeight="200"
              fieldKey="image"
              v-model="formData.shareConfig"
              takeCare="请上传500PX*400PX；图片格式支持：PNG、JPG、JPEG；最大支持4M"
            ></custom-upload>
          </el-form-item>
          <el-form-item label="转发标题：">
            <el-input v-model="formData.shareConfig.title" placeholder="请输入转发标题" style="width: 40%"></el-input>
          </el-form-item>
          <el-form-item label="转发内容：">
            <el-input v-model="formData.shareConfig.desc" placeholder="请输入转发内容" type="textarea" :rows="3" style="width: 40%"></el-input>
          </el-form-item>

          <el-form-item label="">
            <el-button type="primary" @click="submit" :loading="loadingSubmit" v-if="checkPermission('verifyConfigSave')">保存</el-button>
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
import customUpload from '@/components/customUpload/index.vue'
import { verifyConfigSave } from '@/api/student'

const router = useRouter()
const route = useRoute()
const loadingSubmit = ref(false)
const isLoading = ref(true)

const formData: any = reactive({
  id: '',
  shareConfig: {
    desc: '',
    image: '',
    title: '',
    url: '',
  },
  saveType: 2,
})

const submit = async () => {
  loadingSubmit.value = true
  formData.saveType = 2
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
  isLoading.value = false
  formData.id = data ? data.id : ''
  formData.shareConfig = data.shareConfig ? data.shareConfig : formData.shareConfig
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
