<template>
  <div class="my-cropper">
    <mcCropper
      :options="options"
      @submit="submit"
      :style="{
        '--width': (showStyWidth || width) + 'px',
        '--height': (showStyHeight || height) + 'px',
      }"
      v-if="isShow"
    />
    <div v-if="takeCare" class="label-tip"><span class="label-danger">注意!</span>&nbsp;&nbsp;{{ takeCare }}</div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { formatImgUrl } from '@/utils'
import { mcCropper } from 'mc_cropper_v3'
import config from '@/utils/config'
let options = ref({
  uploadType: 'leftRight',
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
  takeCare: {
    //图片地址
    type: String,
    default: '',
  },
})
const isShow = ref(false)
onMounted(() => {
  //初始化options
  var url = ''
  if (props.modelValue && props.fieldKey) {
    url = formatImgUrl(props.modelValue[props.fieldKey], props.showStyWidth || props.width, props.showStyHeight || props.height)
  }
  Object.assign(options.value, {
    fixedNumber: [props.width, props.height],
    autoCropWidth: props.width,
    autoCropHeight: props.height,
    initImgUrl:url
  })
  isShow.value = true
})
const emit = defineEmits(['update:modelValue'])
const submit = (data) => {
  if (data) {
    props.modelValue[props.fieldKey]="sp_mall/"+data.filePath
    emit('update:modelValue',props.modelValue)
  } else {
    props.modelValue[props.fieldKey]=''
    emit('update:modelValue', props.modelValue)
  }
}
</script>
<style scoped lang="sass">
.my-cropper
  .mccropper
    width: var(--width)
    height: var(--height)
.label-tip
  line-height: 30px
  margin-top: 5px
.label-danger
    background-color: #dfba49
    color: #ffffff
    font-size: 12px
    padding: 3px 6px 3px 6px
</style>
<style scoped>
.my-cropper /deep/.cropper {
  width: 100%;
  height: 100%;
}
.my-cropper /deep/.cropper-l {
  width: 100%;
  height: 100%;
}
</style>
<!-- <style scoped lang="sass">
.upload-div
  width: var(--width)
  height: var(--height)
  position: relative
.con
  width: var(--width)
  height: var(--height)
  border: 1px dashed #d9d9d9
  display: flex
  justify-content: center
  align-items: center
  &:hover
    border-color: #409eff
  .icon-uploader
    line-height: 0px
.label-tip
  line-height: 30px
  margin-top: 5px
  .label-danger
    background-color: #dfba49
    color: #ffffff
    font-size: 12px
    padding: 3px 6px 3px 6px
.delimg
  cursor: pointer
  position: absolute
  left: var(--width)
  top: 0px
  background: #fff
  opacity: 0.6
  &:hover
    color: red

.icon-uploader-icon
  font-size: var(--fontsize)
  color: #8c939d
  position: absolute
  top: 50%
  left: 50%
  transform: translate(-50%, -50%)
img
  width: var(--width)
  height: var(--height)
</style> -->
