<template>
  <el-dialog v-model="dialogVisible" title="素材上传" width="50%" :close-on-click-modal="false">
    <div style="text-align:center;padding:40px;">
      <mcCropper :options="uploadImageOptions" @submit="cropimageSubmit" :key="uploadImageOptions.initImgUrl" />
    </div>
    <template #footer>
      <el-button type="primary" @click="handleSave">保存</el-button>
      <el-button @click="dialogVisible = false">取消</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { LabelAddSourceAPI } from '../api'
import { mcCropper } from 'mc_cropper_v3'

interface Props {
  visible: boolean
  mallId: number
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'success'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const dialogVisible = ref(false)
const uploadImageOptions = ref<any>({
  iconOptions: {
    uploadType: 'topBottom',
    content: '请上传宽、高不超过120PX,1M以内的图片',
    maxSize: 1,
    autoCrop: true,
    autoCropWidth: 120,
    autoCropHeight: 120,
    fixedNumber: [120, 120],
    initImgUrl: '',
     uploadUrl:`${config.upload}/UpLoad/UpLoadBase64`
  },
})

watch(() => props.visible, (newVal) => {
  dialogVisible.value = newVal
  if (newVal) {
    uploadImageOptions.value.iconOptions.initImgUrl = ''
  }
})

watch(dialogVisible, (newVal) => {
  emit('update:visible', newVal)
})

//图片裁剪组件确定
const cropimageSubmit = (e: any) => {
  uploadImageOptions.value.iconOptions.initImgUrl = e.fullPath
}

const handleSave = async () => {
  if (!uploadImageOptions.value.iconOptions.initImgUrl) {
    ElMessage.warning('请先上传素材')
    return
  }
  try {
    const res = await LabelAddSourceAPI({ mallId: props.mallId, imgUrl: uploadImageOptions.value.iconOptions.initImgUrl })
    if (res.Code === 1) {
      ElMessage.success('添加素材成功')
      emit('success')
      dialogVisible.value = false
    } else {
      ElMessage.error(res.Message || '添加失败')
    }
  } catch (error) {
    ElMessage.error('添加失败')
  }
}
</script>