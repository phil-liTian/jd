<template>
  <div>
    <span @click="isShowHandle">客服</span>
    <div
      :style="{
        position: 'fixed',
        right: '0px',
        top: '0px',
        width: divWidth,
      }"
    >
      <iframe :src="servicesrc" ref="iframewindowService" :style="sObj" @load="loadServiceHandle"></iframe>
    </div>
  </div>
</template>
<script>
import { defineComponent, ref, reactive, onMounted } from 'vue'
import config from '@/utils/config'

export default defineComponent({
  setup() {
    let isShowDiv = ref(false)
    let divWidth = ref(0)
    let iframewindowService = ref(null)
    let sObj = reactive({ width: '100%', height: window.innerHeight + 'px', border: 0, overflowY: 'scroll' })
    let servicesrc = ref(config.baseService)
    let data = reactive({ a: 1 })

    const loadServiceHandle = (e) => {
      e.target.contentWindow.postMessage(
        {
          type: 'mp-pagedocmessage',
          fromSource: { a: data.a, PageUrl: location.href },
        },
        '*'
      )
    }

    const postMessage = (data) => {
      console.log(data,'data')
      iframewindowService.value.contentWindow.postMessage(
        {
          type: 'mp-pagedocmessage',
          fromSource: data,
        },
        '*'
      )
    }

    const getServiceMessage = () => {
      window.addEventListener('message', (e) => {
        let { type, fromSource } = e.data
        if (type == 'mp-servicemessage') {
          let { isShow } = fromSource || {}
          console.log(isShow, 'isShow')
          isShowDiv.value = isShow
        }
      })
    }

    const isShowHandle = () => {
      postMessage({ isShow: true })
      divWidth.value = '545px'
      isShowDiv.value = true
    }

    onMounted(() => {
      getServiceMessage()
      window.onresize = () => {
        sObj.height = window.innerHeight + 'px'
      }
    })

    return {
      divWidth,
      servicesrc,
      sObj,
      iframewindowService,
      isShowDiv,
      loadServiceHandle,
      isShowHandle,
    }
  },
})
</script>
