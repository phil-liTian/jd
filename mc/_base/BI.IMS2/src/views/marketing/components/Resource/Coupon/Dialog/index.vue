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
  `${config.coupon}/CVRuleTemp/SelCVRule/ListMultipleWhole?mallid=${mallID.value}${
    isGroupProject.value ? `&mgroupID=${baseInfo.value?.project?.groupMallID}` : ''
  }&platformsToShow="1,3"&orgurl=${document.location.origin}`
)
const title = ref('选择券')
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
    // 多选模式：returnItem 是数组
    const selectedItems = Array.isArray(returnItem) ? returnItem : [returnItem]
    
    // 检查是否有已选中的券
    const duplicateItems = selectedItems.filter((item: any) => props.selectData.includes(item.ID))
    if (duplicateItems.length > 0) {
      ElMessage.error('存在已选中的券，请取消勾选后重试')
      return
    }

    // 转换为数组格式返回
    const result = selectedItems.map((item: any) => ({
      id: item.ID,
      ruleNo: item.RuleNo,
      name: item.Name,
      type: item.Type,
      typeName: item.TypeName,
      storeOverCount: item.StoreOverCount,
      desc: item.Desc,
      validity: item.YXQ,
      mallOrShopName: item.MallOrShopName,
    }))

    emit('confirm', result)
    handleCancel()
  }
}

defineExpose({
  showData,
})
</script>

<style lang="scss" scoped></style>
