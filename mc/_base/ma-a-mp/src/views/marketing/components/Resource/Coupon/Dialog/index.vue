<template>
  <el-dialog v-model="showModel" :title="title" width="95%" :before-close="handleCancel">
    <iframe
      v-if="showModel"
      v-loading="loading"
      style="width: 100%; min-height: 900px; border: 0 none; overflow-y: auto"
      :src="iframeUrl"
      @load="iframeLoad"
    ></iframe>
  </el-dialog>
</template>

<script lang="ts" setup>
import { storeToRefs } from 'pinia'
import config from '@/utils/config'
import useGlobalStore from '@/stores/global'

interface Props {
  selectData: any
}

const props = withDefaults(defineProps<Props>(), {
  selectData: [],
})

const emit = defineEmits<{
  (e: 'confirm', data: any): void
}>()

const globalStore = useGlobalStore()
const { mallID, baseInfo, isGroupProject } = storeToRefs(globalStore)

const showModel = ref(false)
const iframeUrl = ref(
  `${config.coupon}/CVRuleTemp/SelCVRule/ListWhole?mallid=${mallID.value}${
    isGroupProject.value ? '&mgroupID=' + baseInfo.value?.project?.groupMallID : ''
  }&platformsToShow="1,3"&orgurl=${document.location.origin}`
)
const title = ref('选择券')
const seletedData: any = ref(null)
const loading = ref(true)

const handleCancel = () => {
  showModel.value = false
  window.removeEventListener('message', handleEvent)
}

const showData = () => {
  showModel.value = true
}

const iframeLoad = () => {
  window.addEventListener('message', handleEvent)
  loading.value = false
}

onBeforeUnmount(() => {
  window.removeEventListener('message', handleEvent)
})

const handleEvent = (e: any) => {
  console.log('处理券组件选券之后的回调：', e)
  const { returnItem } = e.data
  if (returnItem) {
    const { ID, RuleNo, Name, Type, TypeName, StoreOverCount, Desc, YXQ, MallOrShopName } = returnItem

    if (props.selectData.includes(ID)) {
      ElMessage.error('当前券已选择!')
      return
    }

    seletedData.value = {
      id: ID,
      ruleNo: RuleNo,
      name: Name,
      type: Type,
      typeName: TypeName,
      storeOverCount: StoreOverCount,
      desc: Desc,
      validity: YXQ,
      mallOrShopName: MallOrShopName,
    }

    emit('confirm', seletedData.value)
    handleCancel()
  }
}

defineExpose({
  showData,
})
</script>

<style lang="scss" scoped></style>
