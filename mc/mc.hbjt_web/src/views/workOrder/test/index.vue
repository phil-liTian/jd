<template>
  <jt-page title="接口配置">
    <el-form :model="form" label-width="190px">
      <el-form-item label="apiKey：">
        <el-input type="text" v-model="form.apiKey" placeholder="请输入apiKey" class="wd-320"></el-input>
      </el-form-item>
      <el-form-item label="apiUrl：">
        <el-input type="text" v-model="form.apiUrl" placeholder="请输入apiUrl" class="wd-320"></el-input>
      </el-form-item>
      <el-form-item label="appCode：">
        <el-input type="text" v-model="form.appCode" placeholder="请输入appCode" class="wd-320"></el-input>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="saveConfig">保存</el-button>
      </el-form-item>
    </el-form>
  </jt-page>
</template>

<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage,ElMessageBox } from 'element-plus'
import { getDifySettingsApi, addOrEditDifyApi } from '../../../api/assistant'

const $route = useRoute()
const popFormRef = ref()

interface FormData {
  apiKey: string
  apiUrl: string
  appCode: string
  id?: number
}

const form = ref<FormData>({
  apiKey: '',
  apiUrl: '',
  appCode: '',
})

const saveConfig = async () => {
  try {
    const mallId = $route.query.mallId
    const appCode = form.value.appCode?form.value.appCode:$route.query.appCode
    const resData = await addOrEditDifyApi({
      ...form.value,
      mallId,
      appCode,
    })
    if(resData.d.bizCode === 1){
      ElMessage.success('保存成功')
    }
  } catch (error) {
    console.error('保存配置失败:', error)
  }
}

const getConfig = async () => {
  try {
    const mallId = $route.query.mallId
    const resData = await getDifySettingsApi({id:0, mallId,appCode:$route.query.appCode||0})
    if(resData){
      form.value.apiKey = resData.apiKey
      form.value.apiUrl = resData.apiUrl
      form.value.id = resData.id || 0
      // 如果后端返回了 appCode，使用后端的值，否则保持 URL 参数的值
      if (resData.appCode) {
        form.value.appCode = resData.appCode
      }
    } 
  } catch (error) {
    console.error('获取配置失败:', error)
  }
}

// 初始化 appCode 从 URL 参数
const initAppCodeFromUrl = () => {
  const urlAppCode = $route.query.appCode as string
  if (urlAppCode) {
    form.value.appCode = urlAppCode
  }
}

onMounted(() => {
  // 先从 URL 获取 appCode
  initAppCodeFromUrl()
  // 然后获取配置（如果后端有 appCode 会覆盖 URL 的值）
  getConfig()
})
</script>

<style lang="scss" scoped>
.time {
  display: flex;
}
.add_btn {
  width: 100%;
  margin-bottom: 20px;
}
.truncate {
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}
</style>
