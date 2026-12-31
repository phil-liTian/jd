<template>
  <el-dialog v-model="visible" title="绑定HTML页面" width="800px" destroy-on-close>
    <el-form :model="form" label-width="100px">
      <el-form-item label="标题" required>
        <el-input v-model="form.title" placeholder="请输入标题" style="width: 400px" />
      </el-form-item>

      <el-form-item label="图片" required>
        <div class="image-upload-wrapper">
          <!-- <div class="image-preview">
            <img :src="previewImage" alt="预览图" />
          </div> -->
          <div class="upload-actions">
            <mcCropper :options="cropperOptions" @submit="handleCropSubmit" :key="cropperKey" />
            <el-button type="danger" plain @click="handleDeleteImage">删除</el-button>
          </div>
        </div>
        <!-- <div class="image-tip">
          <el-tag type="danger">注意!</el-tag>
          <span v-if="focusPhotosType === 3">图片尺寸限制：686*220；图片格式支持：PNG、JPG、GIF、JPEG、BMP；最大支持4M</span>
          <span v-else>图片尺寸限制：1280*570；图片格式支持：PNG、JPG、GIF、JPEG、BMP；最大支持4M</span>
        </div> -->
      </el-form-item>

      <el-form-item label="链接地址">
        <el-input v-model="form.url" placeholder="请输入链接地址" style="width: 400px" />
      </el-form-item>

      <el-form-item label="时间" v-if="focusPhotosType !== 3">
        <el-date-picker
          v-model="form.dateRange"
          type="daterange"
          range-separator="至"
          start-placeholder="开始日期"
          end-placeholder="结束日期"
          format="YYYY-MM-DD"
          value-format="YYYY-MM-DD"
          style="width: 400px"
        />
      </el-form-item>

      <el-form-item label="说明">
        <el-input
          v-model="form.content"
          type="textarea"
          :rows="3"
          placeholder="请输入说明"
          style="width: 400px"
        />
      </el-form-item>
    </el-form>

    <template #footer>
      <el-button @click="visible = false">取消</el-button>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { mcCropper } from 'mc_cropper_v3'
import { formatImgUrl } from '@/utils/img'

const props = defineProps<{
  modelValue: boolean
  focusPhotosType: number
  initialData?: {
    title: string
    photo: string
    url: string
    startTime: string
    endTime: string
    content: string
  }
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: boolean): void
  (e: 'confirm', data: {
    title: string
    photo: string
    url: string
    startTime: string
    endTime: string
    content: string
  }): void
}>()

const visible = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val),
})

const form = ref({
  title: '',
  photo: '',
  url: '',
  dateRange: [] as string[],
  content: '',
})

const cropperKey = ref(0)

const defaultImage = 'mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg'

const previewImage = computed(() => {
  return form.value.photo ? formatImgUrl(form.value.photo, 300, 200, 3) : formatImgUrl(defaultImage, 300, 200, 3)
})

const cropperOptions = computed(() => ({
  uploadType: 'topBottom',
  content: props.focusPhotosType === 3
    ? '建议尺寸：686*220px，最大支持4M，支持PNG、JPG、GIF、JPEG、BMP格式'
    : '建议尺寸：1280*570px，最大支持4M，支持PNG、JPG、GIF、JPEG、BMP格式',
  maxSize: 4,
  autoCrop: true,
  autoCropWidth: props.focusPhotosType === 3 ? 686 : 1280,
  autoCropHeight: props.focusPhotosType === 3 ? 220 : 570,
  fixedNumber: props.focusPhotosType === 3 ? [686, 220] : [1280, 570],
  initImgUrl: form.value.photo ? formatImgUrl(form.value.photo, 300, 200, 3) : '',
  uploadUrl:`${config.upload}/UpLoad/UpLoadBase64`
}))

// 监听弹窗打开，初始化数据
watch(visible, (val) => {
  if (val) {
    if (props.initialData) {
      form.value.title = props.initialData.title || ''
      form.value.photo = props.initialData.photo || ''
      form.value.url = props.initialData.url || ''
      form.value.dateRange = props.initialData.startTime && props.initialData.endTime
        ? [props.initialData.startTime, props.initialData.endTime]
        : []
      form.value.content = props.initialData.content || ''
    } else {
      form.value = {
        title: '',
        photo: '',
        url: '',
        dateRange: [],
        content: '',
      }
    }
    cropperKey.value++
  }
})

const handleCropSubmit = (data: any) => {
  form.value.photo = data.filePath
  cropperKey.value++
}

const handleDeleteImage = () => {
  form.value.photo = ''
  cropperKey.value++
}

const handleConfirm = () => {
  if (!form.value.title) {
    ElMessage.warning('请输入标题')
    return
  }
  if (!form.value.photo) {
    ElMessage.warning('请上传图片')
    return
  }

  emit('confirm', {
    title: form.value.title,
    photo: form.value.photo,
    url: form.value.url,
    startTime: form.value.dateRange?.[0] || '',
    endTime: form.value.dateRange?.[1] || '',
    content: form.value.content,
  })
  visible.value = false
}
</script>

<style scoped lang="scss">
.image-upload-wrapper {
  display: flex;
  gap: 16px;
  align-items: flex-start;
}

.image-preview {
  width: 300px;
  height: 160px;
  overflow: hidden;
  border: 1px solid #dcdfe6;
  border-radius: 4px;

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
  }
}

.upload-actions {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.image-tip {
  margin-top: 8px;
  display: flex;
  align-items: center;
  gap: 8px;
}
</style>