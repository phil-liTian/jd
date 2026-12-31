<template>
  <el-form ref="ruleformRef" :model="form" label-width="auto" :disabled="readonly">
    <el-form-item label="节点编号：">
      <span class="text-color-regular">{{ props.data.id }}</span>
    </el-form-item>
    <el-form-item label="行为事件：">
      <div>
        <div>
          <el-select class="el-select--custom" @click="showModel = true" v-model="form.eventRule.sendEvent" disabled placeholder="请选择">
            <el-option v-for="item in condition.marketingEvents" :key="item.code" :label="item.name" :value="item.code" />
          </el-select>
          &nbsp;
          <el-popover placement="bottom-start" :width="200" content="基于上一个 “ 等待 ” 节点，判断用户在等待时间段内是否做过当前节点所选的行为事件">
            <template #reference>
              <Icon style="display: inline-block; margin-bottom: 10px" id="icon-info"></Icon>
            </template>
          </el-popover>
        </div>
        <!-- 规则 -->
        <div v-show="form.eventRule.sendEvent">
          <Rule
            ref="ruleRef"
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
    <el-form-item label=" ">
      <Condition
        ref="conditionRef"
        v-model:operator="form.eventRule.sendEventConditionGroup.operator"
        v-model:conditions="form.eventRule.sendEventConditionGroup.conditions"
        :prop-conditions="getMarketingCondition(form.eventRule.sendEvent)"
        :prop-operators="condition.valTypeOperators"
        :prop-datevals="condition.valTypeDate"
        :sendEvent="form.eventRule.sendEvent"
        :disabled="readonly"
      ></Condition>
    </el-form-item>
  </el-form>

  <Event v-model="showModel" v-model:data="sendEvents" in-select @change="handleEventChange"></Event>
</template>

<script setup lang="ts">
import Event from '../../../Event/index.vue'
import Rule from '../../../Rule/index.vue'
import Condition from '../../../Condition/index.vue'
import useMarketStore from '@/stores/market'
const marketStore = useMarketStore()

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

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const ruleformRef = ref<FormInstance>()
const conditionRef = ref(null)
const ruleRef = ref(null)

const showModel = ref(false)

const condition = computed(() => {
  const { valTypeOperators, valTypeDate, userConditionProps, marketingEvents } = marketStore.eventData
  return {
    valTypeOperators: valTypeOperators || [],
    valTypeDate: valTypeDate || [],
    userConditionProps: userConditionProps || [],
    marketingEvents: marketingEvents || [],
  }
})

// 是否首次进入
const firstIn = ref(true)

const form = computed({
  get() {
    if (props.modelValue.eventRule.sendEvent === '' && firstIn.value) {
      props.modelValue.eventRule.sendEvent = condition.value.marketingEvents[0].code
    }
    firstIn.value = false
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const sendEvents = ref(form.value.eventRule.sendEvent ? [form.value.eventRule.sendEvent] : [])

const getEventData = (sendEvent) => {
  return marketStore.eventSumUIData.find((item) => item.code === sendEvent) || {}
}

const getMarketingCondition = (code) => {
  const d = condition.value.marketingEvents?.find((item) => item.code === code)?.props || []
  return d
}

const handleEventChange = () => {
  form.value.eventRule.sendEvent = sendEvents.value?.length ? sendEvents.value[0] : ''

  // 重置规则和条件数据
  form.value.eventRule.eventRuleFiltersOp = 0
  form.value.eventRule.eventRuleFilters = []

  form.value.eventRule.sendEventConditionGroup.operator = 'and'
  form.value.eventRule.sendEventConditionGroup.conditions = []
}

const submitForm = async (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      const isValid = await conditionRef.value.validateForm()
      if (isValid) {
        callback && callback()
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

<style lang="scss" scoped>
:deep(.el-select--custom) {
  width: 300px;
  margin-bottom: 10px;
  max-width: 70%;
  .el-select__wrapper.is-disabled {
    background-color: var(--el-fill-color-blank);
    border-radius: var(--el-border-radius-base);
    box-shadow: 0 0 0 1px var(--el-border-color) inset;
    cursor: pointer;
    .el-select__selected-item {
      color: var(--el-input-text-color, var(--el-text-color-regular));
    }
  }
}
</style>
