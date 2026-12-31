<template>
  <el-form-item label="商品视频：">
    <el-upload
      :show-file-list="false"
      :before-upload="beforeUpload"
      :http-request="handleUpload"
      accept="video/mp4,video/webm,video/ogg"
      :disabled="disabled"
    >
      <el-button type="primary" :icon="Upload" :loading="uploading" :disabled="disabled">
        {{ videoUrl ? '重新上传' : '上传视频' }}
      </el-button>
      <template #tip>
        <el-text type="info">支持mp4等视频格式，文件大小不超过20MB</el-text>
      </template>
    </el-upload>

    <div v-if="videoUrl" class="video-preview">
      <video :src="videoUrl" controls style="max-width: 600px; max-height: 400px;" />
      <el-button type="danger" link :icon="Delete" @click="removeVideo" :disabled="disabled">
        删除视频
      </el-button>
    </div>
  </el-form-item>
</template>

<script lang="ts" setup>
import { ref, watch } from 'vue'
import { Upload, Delete } from '@element-plus/icons-vue'
import type { UploadProps, UploadRequestOptions } from 'element-plus'
import { formatVideoUrl } from '@/utils/img'
import { UpLoad } from '@/api/upload'

interface Props {
  modelValue: string
  maxSize?: number
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  maxSize: 20,
  disabled: false,
})

const emit = defineEmits(['update:modelValue'])

const videoUrl = ref(isNullOrEmpty(props.modelValue)? '': formatVideoUrl(props.modelValue))
const uploading = ref(false)

const beforeUpload: UploadProps['beforeUpload'] = (file) => {
  const isValidSize = file.size / 1024 / 1024 < props.maxSize
  if (!isValidSize) {
    ElMessage.error(`视频大小不能超过 ${props.maxSize}MB!`)
    return false
  }
  return true
}

const handleUpload = async (options: UploadRequestOptions) => {
  uploading.value = true
  try {
    const formData = new FormData()
    formData.append('file', options.file)
    formData.append('folder', 'medias')
    formData.append('UpLoadFileType', '1')
    const res = await UpLoad(formData)
    if (res?.fullPath) {
      videoUrl.value = res.fullPath
      emit('update:modelValue', `${res.filePath}`)
      ElMessage.success('视频上传成功')
    } else {
      ElMessage.error('视频上传失败')
    }
  } catch {
    ElMessage.error('视频上传失败')
  } finally {
    uploading.value = false
  }
}

const removeVideo = () => {
  ElMessageBox.confirm('确定要删除视频吗？', '删除确认', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(() => {
      videoUrl.value = ''
      emit('update:modelValue', '')
    })
    .catch(() => {})
}

watch(() => props.modelValue, (val) => {
  videoUrl.value = val || ''
})
</script>

<style scoped lang="scss">
.video-preview {
  margin-top: 10px;
  display: flex;
  flex-direction: column;
  align-items: flex-start;
  gap: 8px;
}
</style>
