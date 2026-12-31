<template>
  <div class="node-content">
    <div class="desc">
      {{ content }}
    </div>
    <template v-if="!['4', '5', '6', '11'].includes(atype) && props.modelValue.sendEvents?.length === 1">
      <div v-if="refundHtml" class="desc" v-html="refundHtml"></div>
    </template>
  </div>
</template>

<script setup lang="ts">
import displayUtil from '../../utils/displayUtil'
import useMarketStore from '@/stores/market'
const marketStore = useMarketStore()

interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const route = useRoute()
const atype = ref(route.query.atype)

const getSendEventName = (id) => {
  return marketStore.sendEvents.find((item) => item.id === id)?.name
}

const content = computed(() => props.modelValue.sendEvents.map((item) => getSendEventName(item)).join('，'))

const refundHtml = computed(() => {
  if (props.modelValue.sendEvents?.includes('GroupBuy')) {
    return displayUtil.renderHtml('是否退货退权益', '#45A697') + '等于' + displayUtil.renderHtml(props.modelValue.refund ? '是' : '否', '#E6A23C')
  } else if (props.modelValue.sendEvents?.includes('ConsumeBonus')) {
    return displayUtil.renderHtml('是否退货退积分退还权益', '#45A697') + '等于' + displayUtil.renderHtml(props.modelValue.refund ? '是' : '否', '#E6A23C')
  } else {
    return ''
  }
})
</script>

<style lang="scss" scoped></style>
