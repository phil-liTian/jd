<template>
  <el-dialog v-model="showModel" :title="title" width="95%" :before-close="handleCancel">
    <iframe
      v-loading="loading"
      id="iframeCouponID"
      style="width: 100%; min-height: 900px; border: 0 none; overflow-y: auto"
      :src="iframeUrl"
      @load="iframeLoad"
    ></iframe>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, onBeforeUnmount } from 'vue'
import { useRoute } from 'vue-router'
import config from '@/utils/config'

const emit = defineEmits<{
  (e: 'confirm', data: any): void
}>()

const showModel = ref(false)
const route = useRoute()
const mallID = ref(route.query.mallID || 0)
const iframeUrl = ref(
  `${config.couponDomain}/CVRuleTemp/SelCVRule/ListWhole?mallid=${mallID.value}&platformsToShow="1,3"&orgurl=${document.location.origin}`
)
const title = ref('选择券')
const seletedData: any = ref(null)
const loading = ref(true)

const handleEvent = (e: any) => {
  const { returnItem } = e.data
  if (returnItem) {
    const { ID, RuleNo, Name, Type, TypeName, StoreOverCount, Desc, YXQ } = returnItem

    seletedData.value = {
      id: ID,
      ruleNo: RuleNo,
      name: Name,
      type: Type,
      typeName: TypeName,
      storeOverCount: StoreOverCount,
      desc: Desc,
      validity: YXQ
    }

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
