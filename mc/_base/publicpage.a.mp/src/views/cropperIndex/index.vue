<template>
  <div style="padding: 200px">
    <mcCropper :options="options" @submit="submit" ref="cropperRef" />
  </div>
</template>
<script>
import { reactive, toRefs, onMounted, ref } from 'vue'
import { mcCropper } from 'mc_cropper_v3'
import config from '@/utils/config'
// import { mcCropper } from '../../../../mallcoo_cropper_v3'
export default {
  name: 'App',
  components: {
    mcCropper,
  },
  setup () {
    const options = reactive({
      //上传图片展示的样式
      uploadType: 'leftRight',
      //是否固定图片尺寸(固定图片尺寸后就会按比例裁剪，否则就自由裁剪)
      // fixed: false,
      //说明
      content: '请上传宽750px,高度不大于400px,大小不超过4M，格式为jpg/png的图片',
      initImgUrl: '/@source_i1/sp_mall/6ey7j4e4-eb2e-4ddb-ad0d-40024c8a1fef_200x1_3_0_0.jpg',
      uploadUrl: `${config.upload}/UpLoad/UpLoadBase64`,
      // autoCrop: true,
      autoCropWidth: 750,
      autoCropHeight: 400,
    })
    let cropperRef = ref()
    const state = reactive({
      imagePath: '',
    })
    const submit = (item) => {
      state.imagePath = item
      cropperRef.value.showImg(item.fullPath)
      console.log(state.imagePath, 'imagePath')
    }
    onMounted(() => { })
    return {
      cropperRef,
      options,
      submit,
      ...toRefs(state),
    }
  },
}
</script>
<style lang="scss" scoped></style>
