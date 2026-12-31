/* eslint-disable vue/require-valid-default-prop */
<template>
  <div>
    <template v-if="setting.listType === 'picture-card'">
      <el-upload
        v-loading="loading"
        action="#"
        :class="{ hide: list.length && setting.limit === 1 }"
        :list-type="setting.listType"
        :limit="setting.limit"
        :file-list="list"
        :accept="setting.accept"
        :http-request="handleUpload"
        :before-upload="handleBeforeUpload"
        style="position: relative"
      >
        <el-icon><Plus /></el-icon>
        <template #file="{ file }">
          <div>
            <img class="el-upload-list__item-thumbnail" :src="file.url" alt="" />
            <span class="el-upload-list__item-actions">
              <span class="el-upload-list__item-preview" @click="handlePictureCardPreview(file)">
                <el-icon><zoom-in /></el-icon>
              </span>
              <span class="el-upload-list__item-delete" @click="handleRemove(file)">
                <el-icon><Delete /></el-icon>
              </span>
            </span>
          </div>
        </template>
        <template #tip>
          <div class="el-upload__tip">{{ setting.tip }}</div>
        </template>
      </el-upload>

      <el-dialog v-model="dialogVisible">
        <img w-full :src="dialogImageUrl" alt="Preview Image" />
      </el-dialog>
    </template>

    <template v-else>
      <el-upload
        action="#"
        :list-type="setting.listType"
        :accept="setting.accept"
        :limit="setting.limit"
        :file-list="list"
        :http-request="handleUpload"
        :before-upload="handleBeforeUpload"
        :on-remove="handleRemove"
      >
        <el-button v-if="loading" plain type="default" loading>上传中</el-button>
        <el-button v-else plain type="default" :icon="Upload">上传文件</el-button>
        <template #tip>
          <div class="el-upload__tip">{{ setting.tip }}</div>
        </template>
      </el-upload>
    </template>
  </div>
</template>

<script lang="ts" setup>
import { ref, watch, computed } from 'vue'
import { ElMessage } from 'element-plus'
import type { UploadFile, UploadProps } from 'element-plus'
import { uploadSuccess } from '@/utils/index'
import { Upload, Delete, Plus, ZoomIn } from '@element-plus/icons-vue'

interface settingType {
  fileList: []
  width?: number
  height?: number
  maxWidth?: number
  maxHeight?: number
  size?: number
  accept: string
  tip?: string
  fileType: number // 文件1|视频2
  listType: string // 'text' | 'picture' | 'picture-card'
  autoUpload: boolean
  limit: number
  folder?: string
}

const list: any = ref([])
const dialogImageUrl = ref('')
const dialogVisible = ref(false)
let loading = ref(false)

const props = withDefaults(defineProps<{ setting: settingType }>(), {
  setting: () => {
    return {
      fileList: [],
      width: 0,
      height: 0,
      maxWidth: 0,
      maxHeight: 0,
      size: 0,
      accept: '',
      tip: '',
      fileType: 0,
      listType: '',
      autoUpload: true,
      limit: 1,
    }
  },
})

const defaultSetting = {
  fileList: [],
  width: 0,
  height: 0,
  maxWidth: 0,
  maxHeight: 0,
  size: 0,
  accept: '',
  tip: '',
  fileType: 0,
  listType: '',
  autoUpload: true,
  limit: 1,
}

const setting = computed({
  get() {
    return { ...defaultSetting, ...props.setting }
  },
  set(value: any) {},
})

watch(
  () => setting.value.fileList,
  () => {
    list.value = setting.value.fileList
  },
  {
    immediate: true,
    deep: true,
  }
)

const emit = defineEmits<{
  (e: 'change', value: []): void
}>()

const handleRemove: UploadProps['onRemove'] = (file: UploadFile, uploadFiles) => {
  list.value = []
  emit('change', [])
}

const handleBeforeUpload = async (file: UploadFile) => {
  const isFileType = setting.value.accept?.split(',').some((item) => file.name.toLowerCase().includes(item))
  const isLt2M = setting.value.size ? file.size / 1024 / 1024 <= setting.value.size : true
  if (!isFileType) {
    ElMessage.error(`文件格式错误，请上传${setting.value.accept}后缀的文件。`)
  }
  if (!isLt2M) {
    ElMessage.error(`上传文件不能大于${setting.value.size}M`)
  }
  let isSize: any = true
  if (setting.value.width || setting.value.height || setting.value.maxWidth || setting.value.maxHeight) {
    isSize = await getSizeStatus(file)
  }
  return isFileType && isLt2M && isSize
}

function getSizeStatus(file: UploadFile) {
  return new Promise((resolve, reject) => {
    let width = setting.value.width
    let height = setting.value.height
    let maxWidth = setting.value.maxWidth
    let maxHeight = setting.value.maxHeight
    let _URL = window.URL || window.webkitURL
    let image = new Image()
    image.onload = function () {
      let valid = false

      if (width && height) {
        valid = image.width == width && image.height == height
      } else if (width) {
        valid = image.width == width
      } else if (height) {
        valid = image.height == height
      }

      if (maxWidth && maxHeight) {
        valid = image.width <= maxWidth && image.height <= maxHeight
      } else if (maxWidth) {
        valid = image.width <= maxWidth
      } else if (maxHeight) {
        valid = image.height <= maxHeight
      }

      valid ? resolve() : reject()
    }
    image.src = _URL.createObjectURL(file)
  }).then(
    () => {
      return file
    },
    () => {
      ElMessage.error(`上传图片尺寸不符合,只能是${setting.value.width}*${setting.value.height}`)
      return Promise.reject(false)
    }
  )
}

const handleUpload = async (data: UploadFile) => {
  if (setting.value.autoUpload) {
    try {
      const res = await uploadSuccess(data, null, {
        folder: setting.value.folder,
        type: setting.value.fileType,
      })
      loading.value = false
      if (res.fullPath) {
        const result: any = [{ name: data.file.name, url: res.fullPath, filePath: res.path, file: data.file }]
        emit('change', result)
      } else {
        ElMessage.error('上传错误')
        list.value = []
      }
    } catch (err) {
      loading.value = false
      if (err) {
        ElMessage.error(err)
        return
      }
    }
  } else {
    const result: any = [{ name: data.file.name, url: '', filePath: '', file: data.file }]
    emit('change', result)
  }
}

const handlePictureCardPreview = (file: UploadFile) => {
  dialogImageUrl.value = file.url!
  dialogVisible.value = true
}
</script>

<style lang="scss" scoped>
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
}

.el-upload-box {
  :deep(.el-upload-list__item) {
    & + .el-upload {
      display: none;
    }
  }
}
</style>
