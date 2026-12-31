<template>
  <div class="node-content">
    <div class="title">{{ getTitle(props.modelValue.targetType) }}</div>
    <div class="desc" v-if="props.modelValue.targetType === 1" v-html="getTag(props.modelValue.targetTags)"></div>
    <div
      v-if="props.modelValue.targetType === 3"
      v-html="getCondition(props.modelValue.userConditionOperator?.operator, props.modelValue.userConditionOperator?.conditions)"
    ></div>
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

const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

const typeList = reactive([
  {
    label: '按属性筛选',
    value: 3,
  },
  {
    label: '按标签筛选',
    value: 1,
  },
])

const condition = computed(() => {
  const { valTypeOperators, valTypeDate, userConditionProps, userDateProp, valTypeUserDate, marketingEvents } = marketStore.eventData
  return {
    valTypeOperators: valTypeOperators || [],
    valTypeDate: valTypeDate || [],
    userConditionProps: eventType.value === 1 || eventType.value === 3 ? userDateProp || [] : userConditionProps || [],
    valTypeUserDate: valTypeUserDate || [],
    marketingEvents: marketingEvents || [],
  }
})

const getTitle = (type) => {
  return typeList.find((item) => item.value === type)?.label || ''
}

const getCondition = (operatorData: any, conditionsData: any, sendEvent?: any) => {
  return displayUtil.getCondition(condition.value, operatorData, conditionsData, sendEvent)
}

const getTag = (tagData: any) => {
  return displayUtil.getTag(tagData)
}

</script>

<style lang="scss" scoped></style>
