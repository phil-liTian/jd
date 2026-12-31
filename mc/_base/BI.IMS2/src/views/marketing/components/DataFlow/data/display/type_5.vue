<template>
  <div class="node-content">
    <div class="desc" v-if="props.modelValue.eventRule.sendEvent">
      <!-- 存量数据 -->
      <template v-if="checkIsOldData">
        <template v-if="props.modelValue.eventRule?.monitorTimeSet?.type === 1">
          <span style="color: #45a697"
            >未来{{ props.modelValue.eventRule.monitorTimeSet.cycleValue }}{{ getTimeTypeName(props.modelValue.eventRule.monitorTimeSet.cycle) }}内</span
          >
          做过 <span style="color: #e6a23c">{{ getSendEventName(props.modelValue.eventRule.sendEvent) }}</span>
        </template>
        <template v-if="props.modelValue.eventRule?.monitorTimeSet?.type === 2">
          截止 <span style="color: #45a697">{{ props.modelValue.eventRule.monitorTimeSet.time }}</span> 做过
          <span style="color: #e6a23c">{{ getSendEventName(props.modelValue.eventRule.sendEvent) }}</span>
        </template>
      </template>
      <!-- 新数据 -->
      <template v-else>
        <span style="color: #45a697">等待时间段内</span> 做过 <span style="color: #e6a23c">{{ getSendEventName(props.modelValue.eventRule.sendEvent) }}</span>
      </template>
    </div>
    <template v-if="props.modelValue.eventRule?.eventRuleFilters?.length">
      <div class="title">规则</div>
      <div
        v-html="getRule(props.modelValue.eventRule.eventRuleFiltersOp, props.modelValue.eventRule.eventRuleFilters, props.modelValue.eventRule.sendEvent)"
      ></div>
    </template>
    <template v-if="props.modelValue.eventRule?.sendEventConditionGroup?.conditions?.length">
      <div class="title">条件</div>
      <div
        v-html="
          getCondition(
            props.modelValue.eventRule.sendEventConditionGroup.operator,
            props.modelValue.eventRule.sendEventConditionGroup.conditions,
            props.modelValue.eventRule.sendEvent
          )
        "
      ></div>
    </template>
  </div>
</template>

<script setup lang="ts">
import displayUtil from '../../utils/displayUtil'
import useMarketStore from '@/stores/market'
const marketStore = useMarketStore()

interface Props {
  data: any
  modelValue: any
}

const radioList = reactive([
  {
    label: '分钟',
    value: 'minute',
  },
  {
    label: '小时',
    value: 'hour',
  },
  {
    label: '天',
    value: 'day',
  },
])

const props = withDefaults(defineProps<Props>(), {
  data: {},
  modelValue: {},
})

const injectWorkflowDataSubmit = inject('workflowDataSubmit')
const workflowDataSubmit = computed(() => injectWorkflowDataSubmit.value)

// 检测是否是存量数据
const checkIsOldData = computed(() => {
  const targetItem = workflowDataSubmit.value.find((item) => item.id === props.data.parentId[0])
  const config = targetItem.config
  const { type, cycle, cycleValue, time, nextTime } = config.waitTimeSet
  const config2 = props.modelValue.eventRule.monitorTimeSet
  if (config2.type !== type) return true
  if (config2.type === 1 && (config2.cycle !== cycle || config2.cycleValue !== cycleValue)) return true
  if (config2.type === 2 && config2.time !== time) return true
  if (config2.type === 3 && config2.nextTime !== nextTime) return true
  return false
})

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

const getSendEventName = (id) => {
  return marketStore.sendEvents.find((item) => item.id === id)?.name
}
const getTimeTypeName = (value) => {
  return radioList.find((item) => item.value === value)?.label
}

const getRule = (operatorData: any, conditionsData: any, codeData: any) => {
  return displayUtil.getRule(marketStore.eventSumUIData, operatorData, conditionsData, codeData)
}

const getCondition = (operatorData: any, conditionsData: any, sendEvent?: any) => {
  return displayUtil.getCondition(condition.value, operatorData, conditionsData, sendEvent)
}

</script>

<style lang="scss" scoped></style>
