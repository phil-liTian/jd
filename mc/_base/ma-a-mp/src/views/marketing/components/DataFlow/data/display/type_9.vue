<template>
  <div class="node-content">
    <template v-if="props.modelValue.eventRule.targetType">
      <div class="title">营销对象{{ props.modelValue.eventRule.targetType ? ' (' + getTypeName(props.modelValue.eventRule.targetType) + ')' : '' }}</div>
      <div class="desc" v-if="props.modelValue.eventRule.targetType === 1" v-html="getTag(props.modelValue.eventRule.targetTags)"></div>
      <div
        v-if="props.modelValue.eventRule.targetType === 3"
        v-html="getCondition(props.modelValue.eventRule.userConditionGroup.operator, props.modelValue.eventRule.userConditionGroup.conditions)"
      ></div>
      <div class="desc" v-if="props.modelValue.eventRule.targetType === 4" v-html="getMedal(props.modelValue.eventRule.targetMedals)"></div>
    </template>
    <template v-if="props.modelValue.eventRule.eventRuleFilters?.length">
      <div class="title">营销规则</div>
      <div
        v-html="getRule(props.modelValue.eventRule.eventRuleFiltersOp, props.modelValue.eventRule.eventRuleFilters, props.modelValue.eventRule.sendEvent)"
      ></div>
    </template>
    <template v-if="props.modelValue.eventRule.sendEventConditionGroup?.conditions?.length">
      <div class="title">营销条件</div>
      <div
        v-html="
          getCondition(
            props.modelValue.eventRule.sendEventConditionGroup?.operator,
            props.modelValue.eventRule.sendEventConditionGroup?.conditions,
            props.modelValue.eventRule.sendEvent
          )
        "
      ></div>
    </template>
    <template v-if="props.modelValue.eventRule.planLimit?.cycleLimitTimes > 0 || props.modelValue.eventRule.planLimit?.totalLimitTimes > 0">
      <div class="title">营销限制</div>
      <template v-if="props.modelValue.eventRule.planLimit?.cycleLimitTimes > 0 || props.modelValue.eventRule.planLimit?.totalLimitTimes > 0">
        <div class="desc" v-if="props.modelValue.eventRule.planLimit?.cycleLimitTimes > 0">
          每人 <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.eventRule.planLimit?.limitCycle) }}</span> 可触发
          <span style="color: #e6a23c">{{ props.modelValue.eventRule.planLimit?.cycleLimitTimes }}</span> 次
        </div>
        <div class="desc" v-if="props.modelValue.eventRule.planLimit?.totalLimitTimes > 0">
          每人 <span style="color: #45a697">活动期间</span> 可触发
          <span style="color: #e6a23c">{{ props.modelValue.eventRule.planLimit?.totalLimitTimes }}</span> 次
        </div>
      </template>
    </template>
  </div>
</template>

<script setup lang="ts">
import displayUtil from '../../utils/displayUtil';
import useMarketStore from '@/stores/market'
const marketStore = useMarketStore()

interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const optionsList = reactive([
  {
    label: '全部用户',
    value: 2,
  },
  {
    label: '按标签筛选',
    value: 1,
  },
  {
    label: '按属性筛选',
    value: 3,
  },
  {
    label: '按勋章筛选',
    value: 4,
  },
])

const optionsLimitCycle = reactive([
  {
    label: '每日',
    value: 'day',
  },
  {
    label: '每周',
    value: 'week',
  },
  {
    label: '每月',
    value: 'month',
  },
  {
    label: '每季度',
    value: 'season',
  },
  {
    label: '每年',
    value: 'year',
  },
])

const condition = computed(() => {
  const { valTypeOperators, valTypeDate, userConditionProps, marketingEvents, valTypeUserDate } = marketStore.eventData
  return {
    valTypeOperators: valTypeOperators || [],
    valTypeDate: valTypeDate || [],
    userConditionProps: userConditionProps || [],
    marketingEvents: marketingEvents || [],
    valTypeUserDate: valTypeUserDate || [],
  }
})

const getTypeName = (value) => {
  return optionsList.find((item) => item.value === value)?.label
}

const getLimitCycleName = (value) => {
  return optionsLimitCycle.find((item) => item.value === value)?.label
}

const getRule = (operatorData: any, conditionsData: any, codeData: any) => {
  return displayUtil.getRule(marketStore.eventSumUIData, operatorData, conditionsData, codeData)
}

const getCondition = (operatorData: any, conditionsData: any, sendEvent?: any) => {
  return displayUtil.getCondition(condition.value, operatorData, conditionsData, sendEvent)
}

const getTag = (tagData: any) => {
  return displayUtil.getTag(tagData)
}

const getMedal = (medalData: any) => {
  return displayUtil.getMedal(medalData)
}

</script>

<style lang="scss" scoped>
.node-event-list {
  .node-event-item {
    margin-top: 15px;
  }
}
</style>
