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

const iframeUrl = `${configs.baseUrl}/m/assistant/home?mallId=${mallId}`

</script>
  
<style lang='scss' scoped>
.frame_box {
  width: 375px;
  height: 667px;
  margin: 50px auto;
  iframe {
    width: 100%;
    height: 100%;
  }
}
</style>
  
