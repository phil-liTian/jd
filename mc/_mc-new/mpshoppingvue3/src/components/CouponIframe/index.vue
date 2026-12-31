<template>
  <el-dialog v-model="showModel" :title="title" width="90%" :before-close="handleCancel">
    <iframe v-loading="loading" id="iframeCouponID" style="width: 100%; min-height: 900px; border: 0 none; overflow-y: auto" :src="iframeUrl" @load="iframeLoad"></iframe>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed, onBeforeUnmount } from 'vue'
import { useRoute } from 'vue-router'
import store from '@/store'

const props = withDefaults(
  defineProps<{
    /** 是否多选，默认 true（多选） */
    multiple?: boolean
  }>(),
  { multiple: true }
)

const emit = defineEmits<{
  (e: 'confirm', data: any): void
}>()

const showModel = ref(false)
const route = useRoute()
const mallID = ref(route.query.mallID || store.getters.mallId || 0)

const iframeUrl = computed(() => {
  if (props.multiple) {
    return `${config.coupon}/CVRuleTemp/SelCVRule/ListMultipleWhole?mallid=${mallID.value}&platformsToShow=1&orgurl=${document.location.origin}`
  }
  return `${config.coupon}/CVRuleTemp/SelCVRule/ListWhole?mallid=${mallID.value}&platformsToShow=1&orgurl=${document.location.origin}`
})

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
