<template>
  <el-dialog v-model="showModel" :title="title" width="1000px" :before-close="handleCancel" style="max-width: 90%">
    <iframe
      v-if="showModel"
      v-loading="loading"
      id="iframeGameID"
      style="width: 100%; min-height: 500px; border: 0 none; overflow-y: auto"
      :src="iframeUrl"
      @load="iframeLoad"
    ></iframe>
    <template #footer>
      <span class="dialog-footer">
        <el-button round type="default" @click="handleCancel">取消</el-button>
        <el-button round type="primary" @click="handleConfirm">确定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { storeToRefs } from 'pinia'
import config from '@/utils/config'
import useGlobalStore from '@/stores/global'

const emit = defineEmits<{
  (e: 'confirm', data: any): void
}>()

const globalStore = useGlobalStore()
const { mallID } = storeToRefs(globalStore)

const channelNo = ref(33)
const showModel = ref(false)
const iframeUrl = ref(`${config.local}/a/commpage/game?mallID=${mallID.value}&channelNo=${channelNo.value}`)
const title = ref('新游戏机会')
const luckDrawType = ref(0) // 不传或传0只返回新版抽奖， 传1返回所有抽奖
const seletedData: any = ref(null)
const loading = ref(true)

const handleEvent = (e: any) => {
  const { type, fromSource, searchData } = e.data
  if (type === 'mp-gamemessage') {
    const { LotteryType, LotteryTypeName, LotteryID, LotteryName, StarTime, EndTime, Url } = fromSource
    seletedData.value = {
      lotteryId: LotteryID,
      lotteryName: LotteryName,
      lotteryType: LotteryType,
      lotteryTypeName: LotteryTypeName,
      lotteryStartTime: StarTime,
      lotteryEndTime: EndTime,
      url: Url,
    }
  }
}

const handleCancel = () => {
  showModel.value = false
  window.removeEventListener('message', handleEvent)
}

const handleConfirm = () => {
  if (!seletedData.value) {
    ElMessage.error('请选择游戏')
  } else {
    emit('confirm', seletedData.value)
    handleCancel()
  }
}

const showData = () => {
  showModel.value = true
}

const iframeLoad = () => {
  window.addEventListener('message', handleEvent)
  const qyIframe = document.getElementById('iframeGameID').contentWindow
  qyIframe.postMessage(
    {
      type: `mp-pagemessage`,
      fromSource: {
        LuckDrawType: luckDrawType.value,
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
