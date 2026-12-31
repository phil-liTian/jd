<template>
  <el-dialog v-model="showModel" :title="title" width="80%" :before-close="handleCancel">
    <iframe v-loading="loading" id="qyKfID" style="width: 100%; min-height: 900px; border: 0 none; overflow-y: auto" :src="iframeUrl" @load="iframeLoad"></iframe>
    <template #footer>
      <el-button @click="handleCancel">取消</el-button>
      <el-button type="primary" @click="handleSave">确认</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, onBeforeUnmount } from 'vue'
import { ElMessage } from 'element-plus'
import { useRoute } from 'vue-router'
import store from '@/store'
interface Props {
  mallId?: number
  shopId?: number
}

const props = defineProps<Props>()

const emit = defineEmits<{
  (e: 'confirm', data: any): void
}>()

const showModel = ref(false)
const route = useRoute()
const mallID = ref(props.mallId || Number(store.getters.mallId))
const shopID = ref(props.shopId || 0)
// 当前已选坐席 id（回显用）
const selectQwkfId = ref<string | number>('')
const iframeUrl = ref('')
const title = ref('企微客服')
const loading = ref(true)
// iframe contentWindow 引用
let qyIframe: Window | null = null

// iframe 回传 mp-wecom-4-confirm-message（含 returnItem）时直接 emit 并关闭
const handleEvent = (e: MessageEvent) => {
  if (!e.data || typeof e.data !== 'object') return
  const { type, data } = e.data
  if (type === 'mp-wecom-4-close-message' && data) {
    emit('confirm', data)
    showModel.value = false
  }
}

const getCodeData = () => {
  if (!qyIframe) return
  qyIframe.postMessage(
    {
      type: 'mp-wecom-4-open-message',
      data: {
        id: selectQwkfId.value,
        shopId: shopID.value,
      },
    },
    '*',
  )
}

const handleCancel = () => {
  showModel.value = false
}

// 点击"确认"：通知 iframe 用户确认，iframe 会回传含 returnItem 的消息，由 handleEvent 处理
const handleSave = () => {
  if (!qyIframe) {
    ElMessage.warning('页面尚未加载完成，请稍后重试')
    return
  }
  qyIframe.postMessage(
    {
      type: 'mp-wecom-4-confirm-message',
    },
    '*',
  )
}

const showData = (data: any) => {
  mallID.value = data.mallId || Number(store.getters.mallId) || 0
  shopID.value = data.shopId || 0
  selectQwkfId.value = data.qwkfId || data.id || ''
  iframeUrl.value = `${config.local}/a/commpage/wecom/selectservice?mallID=${mallID.value}`
  loading.value = true
  showModel.value = true
}

const iframeLoad = () => {
  qyIframe = (document.getElementById('qyKfID') as HTMLIFrameElement)?.contentWindow ?? null
  if (!qyIframe) return
  window.removeEventListener('message', handleEvent)
  window.addEventListener('message', handleEvent)
  getCodeData()
  loading.value = false
}

onBeforeUnmount(() => {
  window.removeEventListener('message', handleEvent)
})

defineExpose({
  showData,
})
</script>

<style lang="scss" scoped>
:deep(.el-dialog__footer) {
  display: flex;
  align-items: center;
}
</style>
