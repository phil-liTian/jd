<template>
  <div>
    <div v-if="isInit">
      <mcCropper :options="options" :disabled="disabled" @submit="submit" @cancel="cancel" />
    </div>
  </div>
</template>
<script>
import { reactive, toRefs, onMounted } from 'vue'
import { mcCropper } from 'mc_cropper_v3'
import config from '@/utils/config'
export default {
  name: 'App',
  components: {
    mcCropper,
  },
  setup () {
    const state = reactive({
      key: '',
      options: {
        uploadUrl: `${config.upload}/UpLoad/UpLoadBase64`,
      },
      disabled: false,
      isInit: false,
      resJSON: null,
    })
    window.addEventListener('message', (e) => {
      let { type, fromSource, disabled } = e.data
      if (type == 'mp-parentmessage') {
        state.key = fromSource.key
        state.options = fromSource
        state.options.uploadUrl = `${config.upload}/UpLoad/UpLoadBase64`
        state.disabled = disabled
        state.isInit = true
      }
    })
    const submit = (res) => {
      console.log(res, '-----submit------')
      state.isInit = false
      window.parent.postMessage(
        {
          type: 'mp-childmessage',
          fromSource: { resJSON: res, key: state.key },
        },
        '*'
      )
    }
    const cancel = (res) => {
      console.log(res, '-----cancel------')
      state.isInit = false
      window.parent.postMessage(
        {
          type: 'mp-childmessage',
          fromSource: { resJSON: '', key: state.key },
        },
        '*'
      )
    }

    onMounted(() => { })
    return {
      ...toRefs(state),
      submit,
      cancel,
    }
  },
}
</script>
<style lang="scss" scoped></style>
