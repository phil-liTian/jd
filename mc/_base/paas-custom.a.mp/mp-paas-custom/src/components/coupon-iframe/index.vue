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
import config from '@/utils/config'

interface Props {
  selectData: any
}

const props = withDefaults(defineProps<Props>(), {
  selectData: [],
})

const emit = defineEmits<{
  (e: 'confirm', data: any): void
}>()

const showModel = ref(false)
const iframeUrl = ref(``)
const title = ref('选择券')
const seletedData: any = ref(null)
const loading = ref(true)

const handleCancel = () => {
  showModel.value = false
  window.removeEventListener('message', handleEvent)
}

const showData = (mallId) => {
  iframeUrl.value = `${config.coupon}/CVRuleTemp/SelCVRule/ListWhole?mallid=${mallId}&platformsToShow="1,3"&Verification=3&type=1&isOnlyValidData=false&orgurl=${document.location.origin}`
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
  const { returnItem } = e.data
  console.log('处理券组件选券之后的回调：', returnItem)
  if (returnItem) {
    const { ID, RuleNo, Name, Type, TypeName, StoreOverCount, Desc, 
    YXQ, MallOrShopName,Deductible,ReduceMoney} = returnItem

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
      deductible:Deductible,
      reduceMoney:ReduceMoney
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