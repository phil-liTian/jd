<template>
  <el-dialog :title="title" v-model="showdiscountCoreVisible" width="90%" :close-on-click-modal="false" :close-on-press-escape="false" :show-close="false">
    <iframe ref="iframeRef" scrolling="yes" style="width: 100%; height: 890px" :src="src" frameborder="0" @load="onIframeLoad"></iframe>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="primary" @click="cancel">取消</el-button>
        <el-button type="primary" @click="confirm" :disabled="isDisabled">确认</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from 'vue'
import store from '@/store'
import config from '@/utils/config'
// 使用 ref 定义 iframe 的引用
const iframeRef = ref(null)
const emit = defineEmits(['confirm', 'cancel'])
const url = ref(`${config.baseUrl}/a/commpage/pay?mallID=${store.getters.mallId}&SceneID=51&BusiType=6`)
let src = ref('')
const isDisabled = ref(false)
const props = defineProps({
  id: {
    //展示宽
    type: String,
    default: null,
  },
  businessId: {
    businessId: Number,
    default: 0,
  },
})
const showdiscountCoreVisible = ref(true)
let title = ref('')
onMounted(() => {
  let srcUrl = url.value
  //初始化url
  if (props.businessId) {
    srcUrl = srcUrl + `&BusinessID=${props.businessId}`
  }
  if (props.id) {
    srcUrl = srcUrl + `&ID=${props.id}`
  }
  src.value = srcUrl
  window.addEventListener('message', handleMessage, false)
})

onUnmounted(() => {
  window.removeEventListener('message', handleMessage)
})

const handleMessage = (e) => {
  let { type, fromSource, data } = e.data
  console.log('获取ID值' + e.data)
  if (type == 'mp-paymessage') {
    console.log(fromSource, 'fromSource')
    let { resResult, titledata } = fromSource
    if (titledata && titledata.BusiTypeName) {
      title.value = `${titledata.BusiTypeName} ${titledata.SceneName}${props.businessId || ''}`
    }
    if (resResult && resResult.d && resResult.d.ID) {
      emit('confirm', resResult.d)
    }
  }
  if (type == 'mp-paypoststart') {
    //保存按钮禁用
    isDisabled.value = true
  }
  if (type == 'mp-paypostend') {
    isDisabled.value = false
  }
}
//确认
const confirm = () => {
  //向iframe 发送消息
  if (iframeRef.value) {
    const iframe = iframeRef.value
    iframe.contentWindow.postMessage(
      {
        type: 'mp-wantmessage',
      },
      '*'
    )
  }
}
//取消
const cancel = () => {
  emit('cancel')
}
</script>

<style scoped>
h3 {
  margin: 40px 0 0;
}
ul {
  list-style-type: none;
  padding: 0;
}
li {
  display: inline-block;
  margin: 0 10px;
}
a {
  color: #42b983;
}
</style>
