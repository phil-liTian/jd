<template>
  <div class="frame_box">
    <iframe :src="iframeUrl" frameborder="0"></iframe>
  </div>
</template>
  
<script lang='ts' setup>
import { useRoute } from 'vue-router'
import configs from '@/utils/config'

const route = useRoute()
const mallId = route.query.mallID
const pageId = route.query.pageId

const iframeUrl = `${configs.biUrl}/v2/dashboard/me/${mallId}?mpiframe=true#/${pageId}`

</script>
  
<style lang='scss' scoped>
.frame_box {
  width: 100%;
  height: 100%;
  iframe {
    width: 100%;
    height: 100%;
    min-height: 100vh;
  }
}
</style>
  
