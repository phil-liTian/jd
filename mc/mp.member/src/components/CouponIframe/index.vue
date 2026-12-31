<template>
  <el-dialog v-model="showModel" :title="title" width="80%" :before-close="handleCancel">
    <iframe v-loading="loading" id="iframeCouponID" style="width: 100%; min-height: 900px; border: 0 none; overflow-y: auto" :src="iframeUrl" @load="iframeLoad"></iframe>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, onBeforeUnmount } from 'vue'
import { useRoute } from 'vue-router'

const emit = defineEmits<{
  (e: 'confirm', data: any): void
}>()

const showModel = ref(false)
const route = useRoute()
const mallID = ref(route.query.mallID || 0)
const COUPON_BASE_URL = process.env.VUE_APP_COUPON || 'https://coupon.mp-t.mallcoo.cn'
const iframeUrl = ref(`${COUPON_BASE_URL}/CVRuleTemp/SelCVRule/ListWhole?mallid=${mallID.value}&platformsToShow="1,3"&orgurl=${document.location.origin}`)
const title = ref('选择券')
const loading = ref(true)

const handleEvent = (e: any) => {
  const { returnItem } = e.data
  if (returnItem) {
    emit('confirm', e.data)
    showModel.value = false
  }
}

const handleCancel = () => {
  showModel.value = false
}

const showData = () => {
  showModel.value = true
}

const iframeLoad = () => {
  window.removeEventListener('message', handleEvent)
  window.addEventListener('message', handleEvent)
  loading.value = false
}

onBeforeUnmount(() => {
  window.removeEventListener('message', handleEvent)
})

defineExpose({
  showData,
})
</script>

<style lang="scss" scoped></style>