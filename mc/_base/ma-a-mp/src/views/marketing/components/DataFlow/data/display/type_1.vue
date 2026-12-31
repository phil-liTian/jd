<template>
  <div class="node-content">
    <div class="title">{{ getTitle(props.modelValue.targetType) }}</div>
    <div class="desc" v-if="props.modelValue.targetType === 1" v-html="getTag(props.modelValue.targetTags)"></div>
    <div
      v-if="props.modelValue.targetType === 3"
      v-html="getCondition(props.modelValue.userConditionOperator?.operator, props.modelValue.userConditionOperator?.conditions)"
    ></div>
    <div class="desc" v-if="props.modelValue.targetType === 5">
      {{ props.modelValue.targetSegment?.name }}
    </div>
    <!-- 黑名单 -->
    <BlackList v-if="props.modelValue.openBlackList"></BlackList>
  </div>
</template>

<script setup lang="ts">
import displayUtil from '../../utils/displayUtil'
import useMarketStore from '@/stores/market'
import BlackList from '../../../BlackList/display.vue'

const marketStore = useMarketStore()

interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const typeList = reactive([
  {
    label: '按属性筛选',
    value: 3,
  },
  {
    label: '按标签筛选',
    value: 1,
  },
  {
    label: '按分群筛选',
    value: 5,
  },
])

const condition = computed(() => {
  const { valTypeOperators, valTypeDate, userConditionProps, valTypeUserDate, marketingEvents } = marketStore.eventData
  return {
    valTypeOperators: valTypeOperators || [],
    valTypeDate: valTypeDate || [],
    userConditionProps: userConditionProps || [],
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
