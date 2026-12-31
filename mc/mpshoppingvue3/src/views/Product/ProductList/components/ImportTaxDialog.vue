<template>
  <el-dialog v-model="proxyShow" title="批量导入商品税率" width="40%" @close="handleClose">
    <el-text type="info">以导出商品excel为模板，在指定列上填写税率相关信息，导入即可</el-text>
    <el-upload
      ref="uploadRef"
      class="upload-demo"
      :auto-upload="false"
      :limit="1"
      :on-change="handleFileChange"
      :file-list="fileList"
      accept=".xlsx,.xls"
      drag
    >
      <el-icon class="el-icon--upload"><upload-filled /></el-icon>
      <div class="el-upload__text">将文件拖到此处，或<em>点击上传</em></div>
    </el-upload>
    <template #footer>
      <el-button type="primary" :loading="uploading" @click="handleUpload">导入Excel</el-button>
      <el-button @click="handleClose">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed } from 'vue'
import { UploadFilled } from '@element-plus/icons-vue'
import type { UploadFile, UploadInstance } from 'element-plus'

interface Props {
  show: boolean
  mallId?: number
}

interface Emits {
  (e: 'update:show', value: boolean): void
  (e: 'import', file: File): void
}

const props = withDefaults(defineProps<Props>(), {
  show: false,
  mallId: 0
})

const emit = defineEmits<Emits>()

const proxyShow = computed({
  get: () => props.show,
  set: (val) => emit('update:show', val)
})

const uploadRef = ref<UploadInstance>()
const fileList = ref<UploadFile[]>([])
const uploading = ref(false)
const selectedFile = ref<File | null>(null)

const handleFileChange = (file: UploadFile) => {
  if (file.raw) {
    selectedFile.value = file.raw
  }
}

const handleUpload = () => {
  if (!selectedFile.value) {
    ElMessage.warning('请选择文件')
    return
  }
  
  uploading.value = true
  emit('import', selectedFile.value)
  
  // 延迟关闭loading,等待父组件处理
  setTimeout(() => {
    uploading.value = false
  }, 2000)
}

const handleClose = () => {
  fileList.value = []
  selectedFile.value = null
  emit('update:show', false)
}
</script>

<style scoped lang="scss">
.upload-demo {
  margin-top: 20px;
}
</style>