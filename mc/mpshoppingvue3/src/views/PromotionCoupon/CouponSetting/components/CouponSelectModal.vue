<template>
  <el-dialog
    v-model="visible"
    title="优惠券选择"
    width="99%"
    :fullscreen="true"
    destroy-on-close
  >
    <div class="coupon-iframe-container">
      <iframe
        ref="iframeRef"
        :src="iframeUrl"
        frameborder="0"
        class="coupon-iframe"
      />
    </div>
    <template #footer>
      <el-button @click="handleCancel">取消</el-button>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed, watch } from 'vue'
import { useStore } from 'vuex'

interface Props {
  modelValue: boolean
  mallId: number
}

const props = defineProps<Props>()
const emit = defineEmits<{
  'update:modelValue': [value: boolean]
  'confirm': [coupon: any]
}>()

const store = useStore()
const iframeRef = ref<HTMLIFrameElement>()

// 计算属性
const visible = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

const iframeUrl = computed(() => {
  return `/ShopProduct/SelectCouponIframe?mallID=${props.mallId}&type=1,2&platformsToShow=1`
})

// 监听弹窗关闭，清空选择
watch(visible, (val) => {
  if (!val) {
    // 弹窗关闭时的处理
  }
})

// 取消
const handleCancel = () => {
  visible.value = false
}

// 确定
const handleConfirm = () => {
  try {
    // 调用 iframe 内部的方法
    const iframe = iframeRef.value
    if (iframe && iframe.contentWindow) {
      const selectedCoupon = (iframe.contentWindow as any).confirmOn?.()
      if (selectedCoupon) {
        emit('confirm', selectedCoupon)
        visible.value = false
      } else {
        emit('confirm', null)
      }
    }
  } catch (error) {
    console.error('获取选中优惠券失败:', error)
  }
}

// 暴露给父组件的方法
defineExpose({
  getSelectedCoupon: () => {
    const iframe = iframeRef.value
    if (iframe && iframe.contentWindow) {
      return (iframe.contentWindow as any).confirmOn?.()
    }
    return null
  }
})
</script>

<style scoped lang="scss">
.coupon-iframe-container {
  height: 70vh;
  display: flex;
  flex-direction: column;
}

.coupon-iframe {
  width: 100%;
  height: 100%;
  border: none;
}
</style>