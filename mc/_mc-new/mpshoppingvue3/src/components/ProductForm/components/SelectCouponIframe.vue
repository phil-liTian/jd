<template>
  <div id="divCoupon" style="overflow-x: hidden"></div>
</template>

<script lang="ts" setup>
import { ref, onMounted, watch } from 'vue'

interface Props {
  show?: boolean
  mallID?: number | string
  shopID?: number | string
  type?: string
  platformsToShow?: string
  mgroupID?: number | string
  couponControlUrl?: string
}

const props = withDefaults(defineProps<Props>(), {
  show: false,
  mallID: 0,
  shopID: 0,
  type: '',
  platformsToShow: '',
  mgroupID: 0,
  couponControlUrl: ''
})

const emit = defineEmits(['update:show'])

// 构建优惠券选择页面URL
const getCouponUrl = () => {
  let url = `${props.couponControlUrl}CVRuleTemp/SelCVRule/List?mallid=${props.mallID}&mgroupID=${props.mgroupID}`
  
  if (props.type?.trim()) {
    url += `&type=${props.type}`
  }
  
  if (props.platformsToShow?.trim()) {
    url += `&platformsToShow=${props.platformsToShow}`
  }
  
  if (Number(props.shopID) > 0) {
    // 需要展示商家券，而不是商场券
    url += `&shopID=${props.shopID}&blevelType=5`
  }
  
  return url
}

// 加载优惠券选择页面
const loadCouponPage = async () => {
  try {
    const url = getCouponUrl()
    // 这里可以使用iframe或者直接加载HTML内容
    // 原始实现是通过AJAX加载HTML内容
    // 在Vue3中可以使用ref和iframe组件
    console.log('加载优惠券页面:', url)
  } catch (error) {
    console.error('加载优惠券页面失败:', error)
  }
}

// 监听show变化
watch(() => props.show, (newVal) => {
  if (newVal) {
    loadCouponPage()
  }
})

onMounted(() => {
  if (props.show) {
    loadCouponPage()
  }
})
</script>

<style scoped lang="scss">
#divCoupon {
  width: 100%;
  min-height: 400px;
}
</style>