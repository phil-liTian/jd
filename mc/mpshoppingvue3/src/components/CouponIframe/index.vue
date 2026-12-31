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
    /** 券类型：1-代金券 2-折扣券 3-兑换券 4-优惠券 5-停车券 7-入场券，支持多个用逗号分隔如 "1,2" */
    coupontype?: string | number
    /** 额外查询参数，传了会以 & 拼接到 iframeUrl 末尾，如 "foo=bar&baz=qux" */
    extraQuery?: string
  }>(),
  { multiple: true }
)

const emit = defineEmits<{
  (e: 'confirm', data: any): void
}>()

const showModel = ref(false)
const route = useRoute()
const mallID = ref(store.getters.mallId)

const iframeUrl = computed(() => {
  const typeParam = props.coupontype ? `&type=${props.coupontype}` : ''
  const extraParam = props.extraQuery ? `&${props.extraQuery}` : ''
  const base = props.multiple
    ? `${config.coupon}/CVRuleTemp/SelCVRule/ListMultipleWhole?mallid=${mallID.value}&platformsToShow=1&orgurl=${document.location.origin}${typeParam}`
    : `${config.coupon}/CVRuleTemp/SelCVRule/ListWhole?mallid=${mallID.value}&platformsToShow=1&orgurl=${document.location.origin}${typeParam}`
  return `${base}${extraParam}`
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
