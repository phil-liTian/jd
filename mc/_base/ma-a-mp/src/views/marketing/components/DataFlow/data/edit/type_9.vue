<template>
  <el-form ref="ruleformRef" :model="form" :rules="rulesform" label-width="auto" :disabled="readonly">
    <el-form-item label="节点编号：">
      <span class="text-color-regular">{{ props.data.id }}</span>
    </el-form-item>
    <el-form-item label="营销对象：">
      <div style="width: 100%">
        <div>
          <el-select style="width: 140px; margin-bottom: 10px" v-model="form.eventRule.targetType" @change="handleChange">
            <el-option v-for="(item, index) in optionsList" :key="index" :label="item.label" :value="item.value"></el-option>
          </el-select>
        </div>
        <template v-if="form.eventRule.targetType === 1">
          <div class="dis_flex text-color-secondary">
            <el-checkbox v-model="form.eventRule.reverseType">反选标签</el-checkbox>（即营销对象排除所选标签用户）
          </div>
          <Tag v-model="form.eventRule.targetTags" :disabled="readonly"></Tag>
          <el-form-item v-if="!form.eventRule?.targetTags?.length" prop="eventRule.targetTags" class="is-no-asterisk"></el-form-item>
        </template>
        <template v-if="form.eventRule.targetType === 3">
          <Condition
            ref="conditionRef"
            v-model:operator="form.eventRule.userConditionGroup.operator"
            v-model:conditions="form.eventRule.userConditionGroup.conditions"
            :prop-conditions="condition.userConditionProps"
            :prop-operators="condition.valTypeOperators"
            :prop-datevals="condition.valTypeDate"
            :sendEvent="form.eventRule.sendEvent"
            :disabled="readonly"
          ></Condition>
          <el-form-item
            v-if="!form.eventRule?.userConditionGroup?.conditions?.length"
            prop="eventRule.userConditionGroup.conditions"
            class="is-no-asterisk"
          ></el-form-item>
        </template>
        <template v-if="form.eventRule.targetType === 4">
          <div class="dis_flex text-color-secondary">
            <el-checkbox v-model="form.eventRule.reverseType">反选勋章</el-checkbox>（即营销对象排除所选勋章用户）
          </div>
          <Medal v-model="form.eventRule.targetMedals" :disabled="readonly"></Medal>
          <el-form-item v-if="!form.eventRule?.targetMedals?.length" prop="eventRule.targetMedals" class="is-no-asterisk"></el-form-item>
        </template>
      </div>
    </el-form-item>
    <el-form-item label="营销规则：">
      <div>
        <div>
          <el-select style="width: 260px; margin-bottom: 10px" v-model="form.eventRule.sendEvent" disabled filterable placeholder="请选择">
            <el-option v-for="item in optionsMarketingEvents" :key="item.code" :label="item.name" :value="item.code" />
          </el-select>
        </div>

        <div v-if="form.eventRule.sendEvent && applicationSence.includes(4)" style="line-height: 1.5;text-align: justify;width: 263px;">
          <el-text type="danger"
            >勋章 “进度型” 任务的 “进度方式、完成值” 需要在MP后台 > 勋章 > 任务编辑页配置，此处只需要配置 “单笔/单次” 规则。</el-text
          >
        </div>

        <!-- 规则 -->
        <div v-show="form.eventRule.sendEvent">
          <Rule
            v-model:operator="form.eventRule.eventRuleFiltersOp"
            v-model:conditions="form.eventRule.eventRuleFilters"
            :ruleevent="getEventData(form.eventRule.sendEvent)"
            :guid="props.data.id"
            :disabled="readonly"
            :event="form.eventRule.sendEvent"
          ></Rule>
        </div>
      </div>
    </el-form-item>
    <el-form-item label="营销条件：">
      <Condition
        ref="conditionRef1"
        v-model:operator="form.eventRule.sendEventConditionGroup.operator"
        v-model:conditions="form.eventRule.sendEventConditionGroup.conditions"
        :prop-conditions="getMarketingCondition(form.eventRule.sendEvent)"
        :prop-operators="condition.valTypeOperators"
        :prop-datevals="condition.valTypeDate"
        :sendEvent="form.eventRule.sendEvent"
        :disabled="readonly"
      ></Condition>
    </el-form-item>
    <el-form-item v-if="['11'].includes(atype)" label="营销限制：">
      <div>
        <div>
          <el-checkbox v-model="checkBox1" label="单用户次数限制" @change="handleCheckBox1"></el-checkbox>
          <div v-if="checkBox1 && form.eventRule.planLimit">
            <div class="check-box-inner">
              每人
              <el-select v-model="form.eventRule.planLimit.limitCycle" style="width: 100px"
                ><el-option v-for="(item, index) in optionsList2" :label="item.label" :value="item.value" :key="index"></el-option
              ></el-select>
              可触发 <el-input style="width: 60px" v-model.number="form.eventRule.planLimit.cycleLimitTimes" v-input.int> </el-input> 次
              <el-popover placement="bottom-start" content="单用户触发次数限制，0表示不限制">
                <template #reference><Icon style="display: inline-block; vertical-align: middle" id="icon-info"></Icon> </template>
              </el-popover>
            </div>
            <div class="check-box-inner" style="margin-top: 10px">
              每人 活动期间 可触发
              <el-input style="width: 60px" v-model.number="form.eventRule.planLimit.totalLimitTimes" v-input.int></el-input> 次
              <el-popover placement="bottom-start" content="单用户触发次数限制，0表示不限制">
                <template #reference> <Icon style="display: inline-block; vertical-align: middle" id="icon-info"></Icon> </template>
              </el-popover>
            </div>
          </div>
        </div>
      </div>
    </el-form-item>
  </el-form>
</template>

<script setup lang="ts">
import { storeToRefs } from 'pinia'
import Condition from '../../../Condition/index.vue'
import Rule from '../../../Rule/index.vue'
import Tag from '../../../Tag/index.vue'
import Medal from '../../../Medal/index.vue'
import useMarketStore from '@/stores/market'
import useGlobalStore from '@/stores/global'

const route = useRoute()
const marketStore = useMarketStore()
const globalStore = useGlobalStore()
const { isGroupProject } = storeToRefs(globalStore)

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  data: any
  modelValue: any
  isShow: boolean
}

const props = withDefaults(defineProps<Props>(), {
  data: {},
  modelValue: {},
  isShow: false,
})

const checkBox1 = ref(false)
const atype = ref(route.query.atype || 0)

const injectSendEvents = inject('sendEvents')
const sendEvents = computed(() => injectSendEvents.value)

const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const injectWorkflowDataSubmit = inject('workflowDataSubmit')
const workflowDataSubmit = computed(() => injectWorkflowDataSubmit.value)

const applicationSence = computed(() => {
  if(!['4', '6'].includes(atype.value)) return []
  const nodeItem = workflowDataSubmit.value.find((item) => item.type === 'start')
  if (nodeItem?.config) {
    return nodeItem.config?.eventPlan?.applicationSence || []
  } else {
    return []
  }
})

const ruleformRef = ref<FormInstance>()
const conditionRef = ref(null)
const conditionRef1 = ref(null)

const form = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const rulesform = reactive<FormRules<RuleForm>>({
  'eventRule.targetTags': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value?.eventRule?.targetType == 1 && !value?.length) {
          callback(new Error('请添加标签'))
        } else {
          callback()
        }
      },
    },
  ],
  'eventRule.userConditionGroup.conditions': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value?.eventRule?.targetType == 3 && !value?.length) {
          callback(new Error('请添加属性条件'))
        } else {
          callback()
        }
      },
    },
  ],
  'eventRule.targetMedals': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value?.eventRule?.targetType == 4 && !value?.length) {
          callback(new Error('请添加勋章'))
        } else {
          callback()
        }
      },
    },
  ],
})

watch(
  () => form.value.eventRule?.planLimit,
  (value) => {
    if (value?.cycleLimitTimes > 0 || value?.totalLimitTimes > 0 || checkBox1.value) {
      checkBox1.value = true
    } else {
      checkBox1.value = false
    }
  },
  {
    deep: true,
    immediate: true,
  }
)

watch(
  () => form.value?.eventRule?.targetTags,
  (value) => {
    if (form.value?.eventRule?.targetType == 1 && value?.length) {
      ruleformRef?.value?.clearValidate(['eventRule.targetTags'])
    }
  },
  {
    deep: true,
  }
)

watch(
  () => form.value?.eventRule?.userConditionGroup?.conditions,
  (value) => {
    if (form.value?.eventRule?.targetType == 3 && value?.length) {
      ruleformRef?.value?.clearValidate(['eventRule.userConditionGroup.conditions'])
    }
  },
  {
    deep: true,
  }
)

watch(
  () => form.value?.eventRule?.targetMedals,
  (value) => {
    if (form.value?.eventRule?.targetType == 4 && value?.length) {
      ruleformRef?.value?.clearValidate(['eventRule.targetMedals'])
    }
  },
  {
    deep: true,
  }
)

const condition = computed(() => {
  const { valTypeOperators, valTypeDate, userConditionProps, marketingEvents } = marketStore.eventData
  return {
    valTypeOperators: valTypeOperators || [],
    valTypeDate: valTypeDate || [],
    userConditionProps: userConditionProps || [],
    marketingEvents: marketingEvents || [],
  }
})

const type = computed(() => {
  if (sendEvents.value.length === 0) {
    return 0
  } else if (sendEvents.value.length === 1) {
    return 1
  } else {
    return 2
  }
})

// 可选择的事件类型
const optionsMarketingEvents = computed(() => {
  return condition.value.marketingEvents.filter((item) => sendEvents.value.includes(item.code))
})

const optionsList = computed(() => {
  if (eventType.value === 1) {
    return [
      {
        label: '按标签筛选',
        value: 1,
      },
    ]
  } else if (eventType.value === 2) {
    const d = [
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
    ]
    return isGroupProject.value || type.value === 2
      ? d
      : [
          ...d,
          {
            label: '按勋章筛选',
            value: 4,
          },
        ]
  } else if (eventType.value === 3) {
    return [
      {
        label: '按标签筛选',
        value: 1,
      },
      {
        label: '按属性筛选',
        value: 3,
      },
    ]
  }
})

const optionsList2 = reactive([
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

const getEventData = (sendEvent) => {
  return marketStore.eventSumUIData.find((item) => item.code === sendEvent) || {}
}

const handleCheckBox1 = (value) => {
  if (!value) {
    delete form.value.eventRule.planLimit.limitCycle
    delete form.value.eventRule.planLimit.cycleLimitTimes
    delete form.value.eventRule.planLimit.totalLimitTimes
    if (!Object.keys(form.value.eventRule.planLimit)?.length) {
      form.value.eventRule.planLimit = null
    }
  } else {
    if (!form.value.eventRule.planLimit) {
      form.value.eventRule.planLimit = {}
    }
    if (!form.value.eventRule.planLimit.limitCycle) {
      form.value.eventRule.planLimit.limitCycle = 'day'
    }
    form.value.eventRule.planLimit.cycleLimitTimes = 0
    form.value.eventRule.planLimit.totalLimitTimes = 0
  }
}

const getMarketingCondition = (code) => {
  const d = condition.value.marketingEvents?.find((item) => item.code === code)?.props || []
  return d
}

const handleChange = () => {
  form.value.eventRule.targetTags = []
  form.value.eventRule.targetMedals = []
  form.value.eventRule.reverseType = false
  form.value.eventRule.userConditionGroup = {
    conditions: [],
    operator: 'and',
  }
}

const submitForm = async (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      if (form.value.eventRule.targetType === 3) {
        const isValid = await conditionRef.value.validateForm()
        const isValid1 = await conditionRef1.value.validateForm()
        if (isValid && isValid1) {
          callback && callback()
        }
      } else {
        const isValid1 = await conditionRef1.value.validateForm()
        if (isValid1) {
          callback && callback()
        }
      }
    }
  })
}

const validateForm = (cb: any) => {
  submitForm(ruleformRef.value, cb)
}

defineExpose({
  validateForm,
})
</script>

<style lang="scss" scoped></style>
