<template>
  <div class="upload-container">
    <el-upload
      v-if="list.length < setting.limit"
      v-loading="loading"
      class="jt-upload"
      action="#"
      :list-type="'picture-card'"
      :limit="setting.limit"
      :file-list="[]"
      :http-request="handleUpload"
      :accept="acceptedFileTypes"
      :before-upload="handleBeforeUpload"
      :drag="setting.drag"
    >
      <template v-if="setting.drag">
        <el-icon class="el-icon--upload">
          <upload-filled />
        </el-icon>
        <div class="el-upload__text">
          将文件拖到此处，或<em>点击上传</em>
        </div>
      </template>
      <el-icon v-else>
        <Plus />
      </el-icon>
    </el-upload>
  </div>

  <el-dialog v-model="dialogVisible">
    <img
      class="image-style"
      w-full
      :src="dialogImageUrl"
      alt="Preview Image"
    >
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import type { UploadFile, UploadProps, UploadRawFile, UploadRequestOptions, UploadProgressEvent } from 'element-plus'

interface CustomUploadAjaxError {
  status: number;
  method: string;
  url: string;
  name: string;
  message: string;
}
import { Delete, Plus, ZoomIn, UploadFilled, Document } from '@element-plus/icons-vue'
import { uploadFile, uploadSuccess } from '../utils/img'

interface SettingType {
  fileList: any[]
  width?: number
  height?: number
  minWidth?: number
  minHeight?: number
  maxWidth?: number
  maxHeight?: number
  size?: number
  accept: string
  tip?: string
  fileType: number
  listType: 'text' | 'picture' | 'picture-card'
  autoUpload: boolean
  limit: number
  folder?: string
  isSquare: boolean
  showMain: boolean
  showResetBtn?: boolean
  drag?: boolean
}

export type { SettingType }

const props = withDefaults(defineProps<{ setting: SettingType }>(), {
  setting: () => ({
    fileList: [],
    width: 0,
    height: 0,
    maxWidth: 0,
    maxHeight: 0,
    minWidth: 0,
    minHeight: 0,
    size: 0,
    accept: '',
    tip: '',
    fileType: 0,
    listType: 'text',
    autoUpload: true,
    limit: 3,
    isSquare: false,
    showMain: false,
    showResetBtn: false,
    drag: false,
  }),
})

const dialogImageUrl = ref('')
const dialogVisible = ref(false)
const list = ref<UploadFile[]>(props.setting.fileList)
const loading = ref(false)

const emit = defineEmits(['change', 'update:modelValue'])

watch(() => props.setting.fileList, (newValue) => {
  list.value = newValue
}, { deep: true })

const acceptedFileTypes = '.docx,.pdf,.jpg,.png,.bmp,.jpeg,.zip,.rar'

const handleRemove = (file: UploadFile) => {
  const index = list.value.findIndex((f) => f.uid === file.uid)
  if (index !== -1) {
    list.value.splice(index, 1)
    emit('change', list.value)
    emit('update:modelValue', list.value)
  }
}

const handlePictureCardPreview = (file: UploadFile) => {
  dialogImageUrl.value = file.url!
  dialogVisible.value = true
}

const handleBeforeUpload: UploadProps['beforeUpload'] = async (rawFile) => {
  const isValidType = acceptedFileTypes.split(',').includes(`.${rawFile.name.split('.').pop()}`)
  const isLt2M = props.setting.size ? rawFile.size / 1024 / 1024 <= props.setting.size : true

  if (!isValidType) {
    ElMessage.error('文件格式错误，请上传指定类型的文件。')
  }
  if (!isLt2M) {
    ElMessage.error(`上传文件不能大于${props.setting.size}M`)
  }

  return isValidType && isLt2M
}

const handleUpload = async (options: UploadRequestOptions) => {
  try {
    loading.value = true
    const fileExtension = options.file.name.split('.').pop()?.toLowerCase()
    const imageExtensions = ['jpg', 'png', 'bmp', 'jpeg']
    let res
    if (fileExtension && imageExtensions.includes(fileExtension)) {
      res = await uploadSuccess({
        ...options,
        size: props.setting.size,
        width: props.setting.width,
        height: props.setting.height
      })
    } else {
      res = await uploadFile({
        ...options,
        size: props.setting.size
      })
    }

    loading.value = false
    
    // 检查是否达到了上传限制
    if (list.value.length < props.setting.limit) {
      const newFile: UploadFile = {
        name: options.file.name,
        url: fileExtension && imageExtensions.includes(fileExtension) ? res.prev : res.fullPath,
        uid: Date.now(),
        status: 'success'
      }
      list.value.push(newFile)
      emit('change', list.value)
      emit('update:modelValue', list.value)
      options.onSuccess(res)
    } else {
      ElMessage.warning('已达到上传限制')
      const error: CustomUploadAjaxError = {
        status: 400,
        method: 'POST',
        url: '',
        name: options.file.name,
        message: '已达到上传限制'
      }
      options.onError(error)
    }
  } catch (err) {
    loading.value = false
    const errorMessage = err instanceof Error ? err.message : '上传失败'
    ElMessage({
      type: 'error',
      message: errorMessage,
    })
    const uploadError: CustomUploadAjaxError = {
      status: 500,
      method: 'POST',
      url: '',
      name: options.file.name,
      message: errorMessage
    }
    options.onError(uploadError)
  }
}
</script>

<style lang="scss" scoped>
.upload-container {
  display: flex;
  flex-direction: column;
}

.hide {
  :deep(.el-upload) {
    display: none;
  }

  :deep(.el-upload--picture-card) {
    display: none;
  }
}

.el-upload__tip {
  line-height: 1.5;
  white-space: pre-line;
  color: #999;
}

.jt-upload {
  position: relative;
  .reset-btn {
    position: absolute;
    bottom: 0;
    left: calc(100% + 10px);
  }
}

.image-style {
  width: 100%;
  height: 100%;
}

:deep(.el-upload-dragger) {
  padding: 0;
  border: 0;
  .el-icon--upload {
    margin: 3px 0 0;
  }
  .el-upload__text {
    padding: 0 10px;
  }
}

.file-list {
  margin-top: 20px;
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

.file-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 10px;
  border: 1px solid #dcdfe6;
  border-radius: 4px;
  width: calc(33.33% - 7px);
  position: relative;
}

.file-thumbnail {
  width: 100%;
  height: 100px;
  object-fit: cover;
  margin-bottom: 10px;
}

.file-icon {
  font-size: 50px;
  margin-bottom: 10px;
}

.file-name {
  width: 100%;
  text-align: center;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.delete-icon {
  cursor: pointer;
  color: #f56c6c;
  position: absolute;
  right: 5px;
  top: 5px;
}
:deep(.el-upload-list__item){
  display:none!important;
}
</style>
