<template>
  <el-dialog v-model="showModel" :title="title" width="1000px" :before-close="handleCancel">
    <iframe v-loading="loading" id="iframeID" style="width: 100%; min-height: 500px; border: 0 none; overflow-y: auto" :src="iframeUrl" @load="iframeLoad"></iframe>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ElMessage } from 'element-plus'
import { ref, onBeforeUnmount } from 'vue'
import { useRoute } from 'vue-router'
import store from '@/store'
const emit = defineEmits<{
  (e: 'confirm', data: any): void
}>()

const showModel = ref(false)
const route = useRoute()
const mallID = ref(store.getters.mallId || 0)
// status:  商户转态  1: 正常    |   0: 冻结  |   不传(默认): 正常和冻结
const shopData = ref<any>()
const iframeUrl = ref(`${config.local}/a/commpage/shop?mallId=${mallID.value}&status=1`)
const title = ref('选择商户')
const seletedData: any = ref([])
const loading = ref(true)

const handleEvent = (e: any) => {
  const { type, fromSource, searchData } = e.data
  if (type === 'mp-shopinfomessage' && fromSource?.length) {
    seletedData.value = fromSource
    handleConfirm()
  }
}

const handleConfirm = () => {
  if (!seletedData.value) {
    ElMessage.error('请选择商户')
  } else {
    emit('confirm', seletedData.value)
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
  const qyIframe = document.getElementById('iframeID').contentWindow
  window.removeEventListener('message', handleEvent)
  window.addEventListener('message', handleEvent)
  qyIframe.postMessage(
    {
      type: `mp-pagemessage`,
      fromSource: {
        searchData: seletedData.value,
      },
    },
    '*'
  )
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
