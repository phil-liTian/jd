/* eslint-disable vue/require-valid-default-prop */
<template>
  <el-upload v-loading="loading" action="#" list-type="picture-card" :limit="props.setting.limit" :file-list="list"
    :http-request="handleUpload" accept=".jpg,.png,.jpeg,JPG,JPEG,.bmp" :before-upload="handleBeforeUpload"
    :on-change="handleChange" :class="{ hide: list?.length == props.setting.limit }" style="position: relative"
    :disabled="props.setting.disabled">
    <el-icon>
      <Plus />
    </el-icon>
    <template #file="{ file, index }">
      <div>
        <img class="el-upload-list__item-thumbnail" :src="file.resourceUrl || file.url" alt="" />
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
    <template #tip>
      <el-col>
        <el-text type="info">{{ props.setting.tip }}</el-text>
      </el-col>
    </template>
  </el-upload>
  <el-dialog v-model="dialogVisible">
    <img w-full :src="dialogImageUrl" alt="Preview Image" />
  </el-dialog>
</template>

<script lang="ts" setup>
import { ElMessage } from 'element-plus'
import type { UploadFile, UploadProps, UploadRawFile } from 'element-plus'
import { Delete, Plus, ZoomIn } from '@element-plus/icons-vue'
const route = useRoute()
interface settingType {
  fileList: []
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
  showMain: boolean //是否展示做下角的主图图标
  disabled: boolean,
  phtype: number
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
      disabled: false,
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
  disabled: false,
}
const orgImage = ref<any>([])
const setting = computed({
  get() {
    return { ...defaultSetting, ...props.setting }
  },
  set(value: any) { },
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
  const index = list.value.findIndex((item: any) => item.uid === file?.uid)
  const indexs = orgImage.value.findIndex((item: any) => item.uid === file?.uid)

  return (index === 0 || indexs === 0) && props.setting.showMain
}
const handleChange = (file: any, fileList: any) => {
  console.log(file, 'handleChange')
  if (props.setting.disabled) return
  orgImage.value = fileList
}
const loading = ref(false)

const emit = defineEmits<{
  (e: 'change', value: []): void
}>()

const handleRemove = (file: any) => {
  if (props.setting.disabled) return
  const index = orgImage.value.findIndex((f: any) => f.uid === file?.uid)
  orgImage.value.splice(index, 1)
  list.value.splice(index, 1)
}

const handlePictureCardPreview = (file: any) => {
  dialogImageUrl.value = file.resourceUrl!
  dialogVisible.value = true
}

const handleBeforeUpload: UploadProps['beforeUpload'] = async (rawFile) => {
  console.log('handleBeforeUpload')
  const isJPG = rawFile.type === 'image/jpg' || rawFile.type === 'image/jpeg' || rawFile.type === 'image/png'  || rawFile.type === 'image/bmp'

  console.log('props', props)
  const isLt2M = props.setting.size ? rawFile.size / 1024 / 1024 <= props.setting.size : true
  if (!isJPG) {
    ElMessage.error('文件格式错误，请上传图片类型,如：JPG，PNG,bmp后缀的文件。')
  }
  if (!isLt2M) {
    ElMessage.error(`上传图片不能大于${props.setting.size}M`)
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
        valid = image.width == width && image.height == height
        errorStr = `上传图片不符合，只能是${width}*${height}`
      } else if (width) {
        valid = image.width == width
        errorStr = `上传图片不符合，宽度只能是${width}`
      } else if (height) {
        valid = image.height == height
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
        valid = image.width == image.height
        if (!valid) {
          ElMessage.error(`上传图片宽高必须相同`)
        }
      }

      valid ? resolve() : reject()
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
    const res = await aliuploadSuccess(data, { size: props.setting.size, width: props.setting.width, height: props.setting.height })
    loading.value = false
    console.log(res, '图片上传成功')
    list.value.push({ name: data.file.name, resourceUrl: res.resourceUrl, resourceId: res.resourceId,uid:data.file?.uid })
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
const aliuploadSuccess = (obj: any): Promise<any> => {
  return new Promise(async (resolve, reject) => {
    const param = new FormData()
    param.append('file', obj.file)
    param.append('fileKey', props.setting.phtype)
    param.append('mallId', route.query.mallID || '')
    try {
      const res: any = await alishopCouponUploadImage(param)
      // let file: any = parseFilePath(res.filePath, folder)
      // file.fullPath = res.fullPath
      if (res?.data) {
        console.log(res.data)
        resolve(res?.data)
      } else {
        console.log(res.data)
        reject(res?.d?.msg || '上传失败')
      }

    } catch (err) {
      reject(err)
    }
  })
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
    &+.el-upload {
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
</style>
