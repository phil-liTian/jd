<template>
  <div class="hello">
    <iframe ref="iframeRef" scrolling="yes" style="width: 100%; height: 890px" :src="obj.url + host" frameborder="0" @load="onIframeLoad"></iframe>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from 'vue'

// 使用 ref 定义 iframe 的引用
const iframeRef = ref(null)
const strObj = ref({})
const host = ref(document.location.origin)
const emit = defineEmits(['getSelectCoupon'])

const props = defineProps({
  obj: Object,
})

const onIframeLoad = () => {
  const iframe = iframeRef.value
  if (iframe && iframe.contentDocument && iframe.contentDocument.body) {
    // const iframeHeight = iframe.contentDocument.body.scrollHeight
    // iframe.style.height = `${iframeHeight}px`
  }
}

onMounted(() => {
  window.addEventListener('message', handleMessage, false)
})

onUnmounted(() => {
  window.removeEventListener('message', handleMessage)
})

const handleMessage = (e) => {
  if (e.data && e.data.returnItem && e.data.returnItem.ID) {
    emit('getSelectCoupon', e.data)
  }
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
