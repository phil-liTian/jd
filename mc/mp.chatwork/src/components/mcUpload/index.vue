/* eslint-disable vue/require-valid-default-prop */
<template>
  <el-upload
    v-loading="loading"
    class="jt-upload"
    action="#"
    list-type="picture-card"
    :limit="props.setting.limit"
    :file-list="list"
    :http-request="handleUpload"
    accept=".jpg,.png,.jpeg,JPG,JPEG"
    :before-upload="handleBeforeUpload"
    :on-change="handleChange"
    :class="{ hide: list?.length === props.setting.limit }"
    style="position: relative"
    :drag="props.setting.drag"
  >
    <template v-if="props.setting.drag">
      <el-icon class="el-icon--upload">
        <upload-filled />
      </el-icon>
      <div class="el-upload__text">将文件拖到此处，或<em>点击上传</em></div>
    </template>
    <el-icon v-else>
      <Plus />
    </el-icon>
    <template #file="{ file }">
      <div>
        <img class="el-upload-list__item-thumbnail" :src="file.url" alt="" />
        <span class="el-upload-list__item-actions">
          <span class="el-upload-list__item-preview" @click="handlePictureCardPreview(file)">
            <el-icon><zoom-in /></el-icon>
          </span>
          <span class="el-upload-list__item-delete" @click="handleRemove(file)">
            <el-icon>
              <Delete />
            </el-icon>
          </span>
        </span>
        <div v-if="handlemainfun(file)" class="mainPic">主图</div>
      </div>
    </template>

    <jt-button v-if="setting.showResetBtn" class="reset-btn" type="primary"> 重置 </jt-button>
    <template #tip>
      <div class="el-upload__tip">
        <template v-if="setting.tip"><el-tag type="warning" size="small">注意！</el-tag>{{ setting.tip }}</template>
        <template v-else><slot name="tip"></slot></template>
      </div>
    </template>
  </el-upload>

  <el-dialog v-model="dialogVisible">
    <img class="image-style" w-full :src="dialogImageUrl" alt="Preview Image" />
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import type { UploadFile, UploadProps, UploadRawFile } from 'element-plus'
import { Delete, Plus, ZoomIn, UploadFilled } from '@element-plus/icons-vue'
import { uploadSuccess } from '@/utils/img'

interface settingType {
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
  fileType: number // 文件1|视频2
  listType: string // 'text' | 'picture' | 'picture-card'
  autoUpload: boolean
  limit: number
  folder?: string
  isSquare: boolean
  showMain: boolean // 是否展示做下角的主图图标
  showResetBtn?: boolean // 是否展示重置按钮
  drag?: boolean // 是否启用拖拽上传
}

const dialogImageUrl = ref('')
const dialogVisible = ref(false)
const list = ref<any>()

const props = withDefaults(defineProps<{ setting: settingType }>(), {
  setting: () => {
    return {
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
      listType: '',
      autoUpload: true,
      limit: 1,
      isSquare: false,
      showMain: false,
      showResetBtn: false,
      drag: false,
    }
  },
})

const defaultSetting = {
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
  listType: '',
  autoUpload: true,
  limit: 1,
  isSquare: false,
  showMain: false,
}
const orgImage = ref<any>([])
const setting = computed({
  get() {
    return { ...defaultSetting, ...props.setting }
  },
  set(value: any) {
    console.log('value', value)
  },
})

watch(
  () => props.setting.fileList,
  () => {
    list.value = props.setting.fileList
  },
  {
    immediate: true,
    deep: true,
  }
)
const handlemainfun = (file: any) => {
  const index = list.value.findIndex((item: any) => item.uid === file.uid)
  const indexs = orgImage.value.findIndex((item: any) => item.uid === file.uid)

  return (index === 0 || indexs === 0) && props.setting.showMain
}
const handleChange = (file: any, fileList: any) => {
  orgImage.value = fileList
}
const loading = ref(false)

const emit = defineEmits(['change'])

const handleRemove = (file: any) => {
  const index = orgImage.value.findIndex((f: any) => f.uid === file.uid)
  orgImage.value.splice(index, 1)
  list.value.splice(index, 1)
  emit('change', list.value)
}

const handlePictureCardPreview = (file: any) => {
  dialogImageUrl.value = file.url!
  dialogVisible.value = true
}

const handleBeforeUpload: UploadProps['beforeUpload'] = async (rawFile) => {
  console.log('handleBeforeUpload')
  const isJPG = rawFile.type === 'image/jpg' || rawFile.type === 'image/jpeg' || rawFile.type === 'image/png' // || file.type === 'image/gif'

  console.log('props', props)
  const isLt2M = props.setting.size ? rawFile.size / 1024 / 1024 <= props.setting.size : true
  if (!isJPG) {
    ElMessage.error('文件格式错误，请上传图片类型,如：JPG，PNG后缀的文件。')
  }
  if (!isLt2M) {
    ElMessage.error(`上传图片不能大于${props.setting.size ? props.setting.size * 1024 : ''}kb`)
  }
  let isSize: any = true
  if (props.setting.width || props.setting.height || props.setting.minWidth || props.setting.minHeight || props.setting.maxWidth || props.setting.maxHeight) {
    isSize = await getSizeStatus(rawFile)
  }
  return isJPG && isLt2M && isSize
}

function getSizeStatus(file: UploadRawFile) {
  let errorStr = ''
  return new Promise((resolve, reject) => {
    let width = setting.value.width
    let height = setting.value.height
    let maxWidth = setting.value.maxWidth
    let maxHeight = setting.value.maxHeight
    let minWidth = setting.value.minWidth
    let minHeight = setting.value.minHeight
    let isSquare = setting.value.isSquare
    let _URL = window.URL || window.webkitURL
    let image = new Image()
    image.onload = function () {
      let valid = false

      if (width && height) {
        valid = image.width === width && image.height === height
        errorStr = `上传图片不符合，只能是${width}*${height}`
      } else if (width) {
        valid = image.width === width
        errorStr = `上传图片不符合，宽度只能是${width}`
      } else if (height) {
        valid = image.height === height
        errorStr = `上传图片不符合，高度只能是${width}`
      }
      if (maxWidth && maxHeight) {
        valid = image.width <= maxWidth && image.height <= maxHeight
        errorStr = `上传图片不符合，最大宽高是${maxWidth}*${maxHeight},当前宽高${image.width}*${image.height}`
      } else if (maxWidth) {
        valid = image.width <= maxWidth
        errorStr = `上传图片不符合，最大宽度是${maxWidth},当前宽度${image.width}`
      } else if (maxHeight) {
        valid = image.height <= maxHeight
        errorStr = `上传图片不符合，最大高度是${maxHeight},当前高度${image.height}`
      }
      if (minWidth && minHeight) {
        valid = image.width >= minWidth && image.height >= minHeight
        errorStr = `上传图片不符合，最小宽高为${minWidth}*${minHeight},当前宽高${image.width}*${image.height}`
      } else if (minWidth) {
        valid = image.width >= minWidth
        errorStr = `上传图片不符合，最小宽度是${minWidth},,当前宽度${image.width}`
      } else if (minHeight) {
        valid = image.height >= minHeight
        errorStr = `上传图片不符合，最小高度是${maxHeight},当前高度${image.height}`
      }

      if (isSquare) {
        valid = image.width === image.height
        if (!valid) {
          ElMessage.error(`上传图片宽高必须相同`)
        }
      }

      valid ? resolve(true) : reject()
    }
    image.src = _URL.createObjectURL(file)
  }).then(
    () => {
      return file
    },
    (e: any) => {
      console.log(e)
      ElMessage.error(errorStr)
      return Promise.reject(false)
    }
  )
}

const handleUpload = async (data: UploadFile) => {
  try {
    const res = await uploadSuccess(data, { size: props.setting.size, width: props.setting.width, height: props.setting.height })
    loading.value = false
    // const result: any = [{ name: data.file.name, url: res.prev, filePath: res.path }]
    list.value.push({ name: data.file.name, url: res.prev, filePath: res.path })
    emit('change', list.value)
  } catch (err) {
    loading.value = false
    if (err) {
      ElMessage({
        type: 'error',
        message: err as string,
      })
      return
    }
  }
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
  white-space: pre-line;
  color: #999;
}

.el-upload-box {
  :deep(.el-upload-list__item) {
    & + .el-upload {
      display: none;
    }
  }
}
.mainPic {
  position: absolute;
  left: 0;
  bottom: 0;
  width: 30px;
  height: 20px;
  background-color: #409eff;
  color: #fff;
  font-size: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 0 8px 0 0;
  // clip-path: polygon(0 100%, 0 0, 100% 100%);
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
</style>
