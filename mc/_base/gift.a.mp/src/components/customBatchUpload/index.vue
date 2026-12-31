<template>
  <!-- <ul class="el-upload-list el-upload-list--picture-card"> -->
  <draggable :list="list" :item-key="getItemKey" class="el-upload-list el-upload-list--picture-card el-upload-custom-list">
    <!-- 使用 #item 插槽来定义列表项的显示 -->
    <template #item="{ element, index }">
      <li class="el-upload-list__item is-success">
        <img class="el-upload-list__item-thumbnail" :src="formatImgUrlUtils(element, width, height)" alt="" />
        <span class="el-upload-list__item-actions">
          <span class="el-upload-list__item-preview" @click="handlePictureCardPreview(element)">
            <el-icon><zoom-in /></el-icon>
          </span>
          <span class="el-upload-list__item-delete" @click="handleRemove(index)">
            <el-icon><Delete /></el-icon>
          </span>
        </span>
      </li>
    </template>
    <template #footer>
      <div style=" position: relative;
  width: 178px;
  height: 178px;">
        <mcCropper :options="options" @submit="submit" class="my-cropper" v-if="list.length < 10 && isShow"> </mcCropper>
        <el-icon style="position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);"><Plus /></el-icon>
      </div>
    </template>
  </draggable>

  <el-dialog v-model="dialogVisible" v-if="dialogVisible">
    <img w-full :src="formatImgUrlUtils(dialogUrl, width, height)" alt="Preview Image" />
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref } from 'vue'
import { ElMessage } from 'element-plus'
import { formatImgUrl, uploadSuccess } from '@/utils'
import config from '@/utils/config'
import { mcCropper } from 'mc_cropper_v3'
let options = ref({
  uploadType: 'original',
  uploadUrl: `${config.uploadUrl}/UpLoad/UpLoadBase64`,
  fixed: true,
  maxSize: 4,
  fixedNumber: [5, 4],
  autoCropWidth: 500,
  autoCropHeight: 400,
  fixedBox: false,
  canMoveBox: true,
  canMove: false,
  centerBox: true,
})
const props = defineProps({
  modelValue: {
    type: Object,
    default: null,
  },
  fieldKey: {
    //图片地址
    type: String,
    default: '',
  },
  width: {
    //实际宽
    type: Number,
    default: null,
  },
  height: {
    //实际高
    type: Number,
    default: null,
  },
  showStyWidth: {
    //展示宽
    type: Number,
    default: null,
  },
  showStyHeight: {
    //展示高
    type: Number,
    default: null,
  },
})
const isShow = ref(false)
const imageUrl = ref('')
let list = ref([])
let dialogVisible = ref(false)
let dialogUrl = ref('')
const emit = defineEmits(['update:modelValue'])
const formatImgUrlUtils = (path: any, width: any, height: any) => {
  return formatImgUrl(path, width, height)
}
const handlePictureCardPreview = (path: any) => {
  dialogUrl.value = path
  dialogVisible.value = true
}
const submit = (data: any) => {
  isShow.value = false
  list.value.push('sp_mall/' + data.filePath)
  props.modelValue[props.fieldKey] = list.value
  emit('update:modelValue', props.modelValue)
  isShow.value = true
}
const handleRemove = (index: number) => {
  list.value.splice(index, 1)
  props.modelValue[props.fieldKey] = list.value
  emit('update:modelValue', props.modelValue)
}
const getItemKey = (item: any) => {
  console.log(item, item)
}

onMounted(() => {
  if (props.modelValue && props.fieldKey) {
    list.value = props.modelValue[props.fieldKey] || []
  }
  Object.assign(options.value, {
    fixedNumber: [props.width, props.height],
    autoCropWidth: props.width,
    autoCropHeight: props.height,
  })
  isShow.value = true
})
</script>
<style scoped>
.el-upload-custom-list /deep/.el-upload-list__item {
  width: 178px !important;
  height: 178px !important;
}
.my-cropper {
  width: 178px;
  height: 178px;
}
.label-tip {
  line-height: 30px;
  margin-top: 5px;
}
.label-danger {
  background-color: #dfba49;
  color: #ffffff;
  font-size: 12px;
  padding: 3px 6px 3px 6px;
}
.my-cropper /deep/.cropper {
  width: 100%;
  height: 100%;
  border-radius: 5px;
}
.my-cropper /deep/.cropper-l {
  width: 100%;
  height: 100%;
}
</style>
