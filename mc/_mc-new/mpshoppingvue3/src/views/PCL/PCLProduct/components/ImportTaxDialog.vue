<template>
  <el-dialog v-model="showProxy" title="批量导入商品税率" width="30%">
    <el-text type="info">以导出商品excel为模板，在指定列上填写税率相关信息，导入即可</el-text>
    <el-upload
      ref="uploadRef"
      action="#"
      :limit="1"
      :file-list="fileList"
      :http-request="uploadFileHandle"
      accept=".xlsx,.xls"
      style="margin-top: 20px"
    >
      <el-button type="primary">选择文件</el-button>
    </el-upload>
    <template #footer>
      <el-button @click="showProxy = false">取消</el-button>
      <el-button type="primary" :loading="importing" @click="handleImport">导入Excel</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { useDebounce } from '@/utils/debouncedRef'
import { importTaxAPI } from '../api'

const props = defineProps<{
  show: boolean
}>()

const emit = defineEmits<{
  (e: 'update:show', val: boolean): void
  (e: 'success'): void
}>()

const showProxy = useVModel(props, 'show', emit)
const importing = ref(false)
const uploadRef = ref()
const fileList = ref<any[]>([])
const uploadedFile = ref<File | null>(null)

watch(showProxy, (val) => {
  if (val) {
    fileList.value = []
    uploadedFile.value = null
  }
})

// 上传文件回调：仅保存文件对象，不上传 CDN
const _doUpload = useDebounce(async (obj: any) => {
  uploadedFile.value = obj.file
  ElMessage.success('文件已选择：' + obj.file.name)
})

const uploadFileHandle = (obj: any): Promise<unknown> => {
  _doUpload(obj)
  return Promise.resolve()
}

const handleImport = async () => {
  if (!uploadedFile.value) {
    ElMessage.warning('请先选择文件')
    return
  }
  importing.value = true
  try {
    const formData = new FormData()
    formData.append('file', uploadedFile.value, uploadedFile.value.name)
    const result = await importTaxAPI(formData) as any
    if (result?.Code === 1) {
      ElMessage.success('导入成功')
      showProxy.value = false
      fileList.value = []
      uploadedFile.value = null
      emit('success')
    } else {
      ElMessage.error(result?.Message || '导入失败')
    }
  } catch (error) {
    console.error('导入税率失败:', error)
    ElMessage.error('导入税率失败')
  } finally {
    importing.value = false
  }
}
</script>