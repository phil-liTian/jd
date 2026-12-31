<template>
  <el-form-item label="商品图片" required>
    <div class="image-uploader">
      <div v-for="(image, index) in imageList" :key="index" class="image-item">
      <div class="image-preview">
        <img :src="image" alt="商品图片" />
        <div class="image-actions">
          <el-icon class="action-icon" @click="handlePreview(index)"><View /></el-icon>
          <el-icon class="action-icon delete" @click="handleRemove(index)"><Delete /></el-icon>
        </div>
      </div>
    </div>
    
    <div v-if="imageList.length < limit" class="upload-trigger" @click="handleAddImage">
      <el-icon class="upload-icon"><Plus /></el-icon>
    </div>
    
    <!-- 图片预览对话框 -->
    <el-dialog v-model="previewVisible" title="图片预览" width="800px">
      <img :src="previewUrl" alt="预览图片" style="width: 100%" />
    </el-dialog>
    
    <!-- 图片上传对话框 -->
    <el-dialog v-model="uploadVisible" title="上传图片" width="600px">
      <div class="upload-content">
        <mcCropper 
          v-if="currentUploadIndex === null"
          :options="cropperOptions" 
          @submit="handleCropSubmit" 
          :key="cropperOptions.initImgUrl" 
        />
        <!-- <div class="upload-tip">
          <el-text type="info">{{ cropperOptions.content }}</el-text>
        </div> -->
      </div>
    </el-dialog>
    </div>
  </el-form-item>
</template>

<script lang="ts" setup>
import { ref, watch } from 'vue'
import { Plus, View, Delete } from '@element-plus/icons-vue'
import { mcCropper } from 'mc_cropper_v3'
import { formatImgUrl } from '@/utils/img'

interface Props {
  modelValue: string[]
  limit?: number
  multiple?: boolean
  tip?: string
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  limit: 5,
  multiple: true,
  tip: '最多可上传5张图片，图片尺寸限制：640*640；图片格式支持：PNG、JPG、GIF、JPEG；最大支持4M',
  disabled: false
})

const emit = defineEmits(['update:modelValue'])

const previewVisible = ref(false)
const previewUrl = ref('')
const uploadVisible = ref(false)
const currentUploadIndex = ref<number | null>(null)

const imageList = ref<string[]>([])       // 展示用（fullPath 或 formatImgUrl 处理后的地址）
const filePathList = ref<string[]>([])    // 接口用（filePath）

// 图片裁剪配置
const cropperOptions = ref({
  uploadType: 'topBottom',
  content: props.tip,
  maxSize: 4,
  autoCrop: true,
  autoCropWidth: 640,
  autoCropHeight: 640,
  fixedNumber: [640, 640],
  initImgUrl: '',
   uploadUrl:`${config.upload}/UpLoad/UpLoadBase64`
})

// modelValue 存的是 filePath（接口用），展示时通过 formatImgUrl 转为 fullPath
watch(() => props.modelValue, (newVal) => {
  if (newVal && Array.isArray(newVal)) {
    filePathList.value = [...newVal]
    // 展示时转为完整 URL
    imageList.value = newVal.map(url => {
      if (!url) return url
      // 已经是完整 URL 就直接用，否则用 formatImgUrl 处理
      if (url.startsWith('https')) return url
      return formatImgUrl(url, 640, 640)
    })
  } else {
    imageList.value = []
    filePathList.value = []
  }
}, { immediate: true })

// 添加图片
const handleAddImage = () => {
  if (props.disabled) return
  currentUploadIndex.value = null
  cropperOptions.value.initImgUrl = ''
  uploadVisible.value = true
}

// 裁剪提交：displayList 存 fullPath 展示，filePathList 存 filePath 传给接口
const handleCropSubmit = (e: any) => {
  const fullPath = e.fullPath || ''
  const filePath = 'sp_mall/' + e.filePath || fullPath  // 优先 filePath，降级用 fullPath

  // 展示列表加 fullPath
  const newDisplayList = [...imageList.value, fullPath]
  imageList.value = newDisplayList

  // 接口列表加 filePath
  const newFilePathList = [...filePathList.value, filePath]
  filePathList.value = newFilePathList

  emit('update:modelValue', newFilePathList)
  uploadVisible.value = false
}

// 移除图片
const handleRemove = (index: number) => {
  if (props.disabled) return
  const newDisplayList = imageList.value.filter((_, i) => i !== index)
  imageList.value = newDisplayList
  const newFilePathList = filePathList.value.filter((_, i) => i !== index)
  filePathList.value = newFilePathList
  emit('update:modelValue', newFilePathList)
}

// 预览图片
const handlePreview = (index: number) => {
  previewUrl.value = imageList.value[index]
  previewVisible.value = true
}
</script>

<style scoped lang="scss">
.image-uploader {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  width: 100%;
  
  .image-item {
    position: relative;
    width: 148px;
    height: 148px;
    
    .image-preview {
      position: relative;
      width: 100%;
      height: 100%;
      border-radius: 4px;
      overflow: hidden;
      border: 1px solid #dcdfe6;
      
      img {
        width: 100%;
        height: 100%;
        object-fit: cover;
      }
      
      .image-actions {
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        display: flex;
        align-items: center;
        justify-content: center;
        background-color: rgba(0, 0, 0, 0.5);
        opacity: 0;
        transition: opacity 0.3s;
        
        &:hover {
          opacity: 1;
        }
        
        .action-icon {
          color: white;
          font-size: 20px;
          margin: 0 10px;
          cursor: pointer;
          
          &:hover {
            color: #409eff;
          }
          
          &.delete:hover {
            color: #f56c6c;
          }
        }
      }
    }
  }
  
  .upload-trigger {
    width: 148px;
    height: 148px;
    border: 1px dashed #d9d9d9;
    border-radius: 4px;
    display: flex;
    align-items: center;
    justify-content: center;
    cursor: pointer;
    transition: border-color 0.3s;
    
    &:hover {
      border-color: #409eff;
    }
    
    .upload-icon {
      font-size: 24px;
      color: #8c939d;
    }
  }
}

.upload-content {
  display: flex;
  flex-direction: column;
  align-items: center;
  
  .upload-tip {
    margin-top: 16px;
    text-align: center;
  }
}
</style>