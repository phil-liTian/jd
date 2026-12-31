<template>
  <el-dialog v-model="showModel" :title="title" width="1000px" :before-close="handleCancel">
    <iframe
      v-if="iframeUrl"
      id="iframeID"
      style="width: 100%; min-height: 400px; border: 0 none; overflow-y: auto"
      :src="iframeUrl"
      @load="iframeLoad"
      v-loading="loading"
    ></iframe>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="default" @click="handleCancel">取消</el-button>
        <el-button type="primary" @click="handleConfirm">确定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, watch, onBeforeUnmount } from 'vue'
import { useRoute } from 'vue-router'
import config from '@/utils/config'

interface Props {
  configData: {
    id: number
    qywxUserIds: Array<number>
    businessCode: string
    businessName: string
    iframeType: number
  }
}

const props = withDefaults(defineProps<Props>(), {
  configData: () => {
    return {
      id: 0,
      qywxUserIds: [],
      businessCode: '',
      businessName: '',
      iframeType: 0,
    }
  },
})

const emit = defineEmits<{
  (e: 'confirm', id: number): void
  (e: 'cancel'): void
}>()

const showModel = ref(false)
const route = useRoute()
const mallID = ref(route.query.mallID || 0)
const iframeUrl = ref('')
const id = ref(0)
const title = ref('')
const loading = ref(true)

let qyIframe: any = null
let handleEvent: any = null

watch(
  () => props.configData,
  (val) => {
    if (val) {
      let url = ''
      if (val.iframeType === 1) {
        url = `${config.mpBase}/a/commpage/wecom/selectcustomer?mallID=${mallID.value}`
        title.value = '客户列表'
      } else if (val.iframeType === 2) {
        url = `${config.mpBase}/a/commpage/wecom/selectcorp?mallID=${mallID.value}`
        title.value = '客户群列表'
      }
      if (url) {
        if (iframeUrl.value && url !== iframeUrl.value) {
          qyIframe = null
        }
        iframeUrl.value = url
      }
      if (val.iframeType) {
        loading.value = true
        showModel.value = true
        handleEvent = (e: any) => {
          let { type, data } = e.data
          if (type == `mp-wecom-${val.iframeType}-close-message`) {
            id.value = data.id
            showModel.value = false
            emit('confirm', data.id)
          }
        }
        if (qyIframe) {
          getCodeData()
        }
      }
    }
  },
  {
    deep: true,
    immediate: true,
  }
)

const handleConfirm = () => {
  qyIframe.postMessage(
    {
      type: `mp-wecom-${props.configData.iframeType}-confirm-message`,
    },
    '*'
  )
}

const handleCancel = () => {
  showModel.value = false
  emit('cancel')
}

const iframeLoad = () => {
  qyIframe = document.getElementById('iframeID').contentWindow
  window.removeEventListener('message', handleEvent)
  window.addEventListener('message', handleEvent)
  getCodeData()
}

const getCodeData = () => {
  const { id, qywxUserIds = [], businessCode, businessName, iframeType } = props.configData
  qyIframe.postMessage(
    {
      type: `mp-wecom-${iframeType}-open-message`,
      data: {
        id,
        qywxUserIds: JSON.parse(JSON.stringify(qywxUserIds)),
        businessCode,
        businessName,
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
  handleConfirm,
})
</script>

<style lang="scss" scoped></style>
