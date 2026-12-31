<template>
  <div class="node-content">
    <div class="desc"><span>执行方式：</span>{{ getTypeName(props.modelValue.type) }}</div>

    <template v-if="props.modelValue.type === 1">
      <div class="desc desc-flex">
        <span>执行时间：</span
        ><span
          ><template v-if="props.modelValue.oncePlan?.exeType === 1">立即执行</template
          ><template v-if="props.modelValue.oncePlan?.exeType === 2">{{ props.modelValue.oncePlan?.executeTime }}</template>
        </span>
      </div>
    </template>

    <template v-if="props.modelValue.type === 2">
      <div class="desc desc-flex">
        <span>起止时间：</span
        ><span
          ><template v-if="props.modelValue.eventPlan?.startTime && props.modelValue.eventPlan?.endTime"
            >{{ props.modelValue.eventPlan?.startTime + ' 至 ' }}<br />{{ props.modelValue.eventPlan?.endTime }} </template
          ><template v-else-if="props.modelValue.eventPlan?.startTime">从{{ props.modelValue.eventPlan?.startTime }}开始</template></span
        >
      </div>
    </template>

    <template v-if="props.modelValue.type === 3">
      <div class="desc desc-flex">
        <span>执行时间：</span
        ><span
          >{{ getSendCycleName(props.modelValue.cyclePlan?.sendCycle)
          }}{{ getSendCycleValueName(props.modelValue.cyclePlan?.sendCycle, props.modelValue.cyclePlan?.sendCycleValue)
          }}{{ props.modelValue.cyclePlan?.sendCycleHour ? ' ' + props.modelValue.cyclePlan.sendCycleHour + ':00' : '' }}</span
        >
      </div>
      <div class="desc desc-flex">
        <span>起止时间：</span
        ><span
          ><template v-if="props.modelValue.cyclePlan?.startTime && props.modelValue.cyclePlan?.endTime"
            >{{ props.modelValue.cyclePlan?.startTime + ' 至 ' }}<br />{{ props.modelValue.cyclePlan?.endTime }} </template
          ><template v-else-if="props.modelValue.cyclePlan?.startTime">从{{ props.modelValue.cyclePlan?.startTime }}开始</template></span
        >
      </div>
    </template>
    <!-- 规则引擎 -->
    <template v-if="['4', '6'].includes(atype)">
      <div class="desc desc-flex" v-if="applicationSenceNames.length">
        <span>应用场景：</span>
        <span>{{ applicationSenceNames.join('、') }}</span>
      </div>
      <template v-if="showRollBack">
        <div class="desc">
          <span>回滚通知：</span>
          <span>{{ props.modelValue.eventPlan.rollback ? '开启' : '关闭' }}</span>
        </div>
      </template>
    </template>
  </div>
</template>

<script setup lang="ts">
interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const route = useRoute()
const atype = ref(route.query.atype)

const injectPlanSettingData = inject('planSettingData')
const planSettingData = computed(() => injectPlanSettingData.value)

const typeList = reactive([
  {
    label: '事件触发',
    desc: '自动实时营销',
    value: 2,
  },
  {
    label: '单次执行',
    desc: '主动营销',
    value: 1,
  },
  {
    label: '周期执行',
    desc: '自动定时',
    value: 3,
  },
])

const sendCycleList = reactive([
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
    value: 'quarter',
  },
])

const sendCycleValueList = reactive([
  {
    label: '一',
    value: 1,
  },
  {
    label: '二',
    value: 2,
  },
  {
    label: '三',
    value: 3,
  },
  {
    label: '四',
    value: 4,
  },
  {
    label: '五',
    value: 5,
  },
  {
    label: '六',
    value: 6,
  },
  {
    label: '日',
    value: 7,
  },
])

const applicationSenceNames = computed(() => {
  return planSettingData.value.basicDictData?.filter((item) => props.modelValue.eventPlan.applicationSence.includes(item.value)).map((item) => item.label) || []
})

const showRollBack = computed(() => {
  return props.modelValue.eventPlan.applicationSence.includes(8)
})

const getTypeName = (value) => {
  return typeList.find((item) => item.value === value)?.label || ''
}

const getSendCycleName = (value) => {
  return sendCycleList.find((item) => item.value === value)?.label || ''
}

const getSendCycleValueName = (type, value) => {
  if (type === 'week') {
    return sendCycleValueList.find((item) => item.value === value)?.label || ''
  } else if (type === 'month') {
    return value ? value + '号' : ''
  } else if (type === 'quarter') {
    return value ? `第${value}天` : ''
  } else {
    return ''
  }
}
</script>

<style lang="scss" scoped></style>
