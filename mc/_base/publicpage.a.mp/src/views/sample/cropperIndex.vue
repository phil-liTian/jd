<template>
  <div class="home">
    <input type="file" accept="image/*" ref="uploadInputRef" @change="onChange" />
    <div>请上传{{ cropWidth }}PX*{{ cropHeight }}PX,大小在{{ imageSize }}KB以内的图片，仅支持{{ imageType }}格式</div>
    <img v-if="previewImage" :src="previewImage" alt="预览图" style="max-width: 100%; max-height: 100%" />
    <!-- <el-dialog :title="'选择图片'" v-model="iframeVisible" :width="'1000px'" @opened="opened"> -->
    <div v-show="iframeVisible">
    <iframe :src="iframesrc" ref="iframewindowCropper" :style="sObj"></iframe>
    </div>
    <!-- </el-dialog> -->
  </div>
</template>

<script>
import { defineComponent, reactive, toRefs, ref, onMounted, nextTick } from 'vue'
import config from '@/utils/config'
const URL = window.URL || window.webkitURL
export default defineComponent({
  setup() {
    let iframesrc = ref(config.baseCropper)
    let sObj = reactive({ width: '100%', height: '100%', border: 0 ,position:'fixed',top:0,left:0})
    let iframewindowCropper = ref(null)
    let iframeVisible = ref(false)
    let uploadInputRef = ref()
    let fileTarget = {}
    const state = reactive({
      cropWidth: 750,
      cropHeight: 1200,
      imageSize: 500,
      imageType: 'png/jpg/jpeg/gif',
      imagePath: '',
      fixed: false, //是否固定宽高比
      previewImage: null,
    })
    /**向iframe发送信息 */
    const iframePostMessage = (data) => {
      // iframewindowCropper.value.onload = () => {
        iframewindowCropper.value.contentWindow.postMessage(
          {
            type: 'mp-parentmessage',
            fromSource: data,
          },
          '*'
        )
      // }
    }
    const opened = () => {}
    const onChange = (e) => {
      console.log(e.valueOf(),"eeeeeeeeeeee")
      const file = e.target.files[0]
      console.log(file, 'file')
      fileTarget = file
      iframeVisible.value = true
       nextTick(() => {
        let message = {
          // cropWidth: state.cropWidth,
          // cropHeight: state.cropHeight,
          // imageSize: state.imageSize,
          // imageType: state.imageType,
          uploadType: 'original',
          fixed: state.fixed,
          imageFile: fileTarget,
        }
        iframePostMessage(message)
      })

      // postMessage({ imagePath: file })
    }
    /**接收来自iframe的信息 */
    window.addEventListener('message', (e) => {
      let { type, fromSource } = e.data
      if (type == 'mp-childmessage') {
        let { previewImage } = fromSource
        if (previewImage) {
          state.previewImage = previewImage
        }
        uploadInputRef.value.value = ''
        iframeVisible.value = false
      }
    })
    onMounted(() => {})
    return {
      opened,
      iframesrc,
      uploadInputRef,
      sObj,
      iframewindowCropper,
      ...toRefs(state),
      onChange,
      iframeVisible,
      iframePostMessage,
      // getMessage,
    }
  },
})
</script>

<style lang="scss"></style>
