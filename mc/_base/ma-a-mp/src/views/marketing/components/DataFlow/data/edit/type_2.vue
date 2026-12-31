<template>
  <el-form ref="ruleformRef" :model="form" :rules="rulesform" label-width="auto" :disabled="readonly">
    <el-form-item label="节点编号：">
      <span class="text-color-regular">{{ props.data.id }}</span>
    </el-form-item>
    <el-form-item label="" v-if="typeList.length > 1">
      <el-radio-group v-model="form.targetType" @change="handleChange">
        <el-radio style="margin-right: 7px" v-for="(item, index) in typeList" :key="index" :label="item.label" :value="item.value"></el-radio>
      </el-radio-group>
    </el-form-item>
    <el-form-item label="">
      <div style="width: 100%">
        <!-- 选择标签弹窗 -->
        <template v-if="form.targetType === 1">
          <Tag v-model="form.targetTags" :canSearch="false" :disabled="readonly"></Tag>
          <el-form-item v-if="!form.targetTags?.length" prop="targetTags" class="is-no-asterisk"></el-form-item>
        </template>
        <!-- 选择条件弹窗 -->
        <template v-if="form.targetType === 3">
          <Condition
            ref="conditionRef"
            v-model:operator="form.userConditionOperator.operator"
            v-model:conditions="form.userConditionOperator.conditions"
            :type="eventType === 1 || eventType === 3 ? 'dates' : 'conditions'"
            :prop-conditions="condition.userConditionProps"
            :prop-operators="condition.valTypeOperators"
            :prop-datevals="condition.valTypeDate"
            :prop-dates="condition.userDateProp"
            :prop-user-datevals="condition.valTypeUserDate"
            :disabled="readonly"
          ></Condition>
          <el-form-item v-if="!form.userConditionOperator?.conditions?.length" prop="userConditionOperator.conditions" class="is-no-asterisk"></el-form-item>
        </template>
      </div>
    </el-form-item>
  </el-form>
</template>

<script setup lang="ts">
import Tag from '../../../Tag/index.vue'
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

const form = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const ruleformRef = ref<FormInstance>()
const conditionRef = ref(null)

const rulesform = reactive<FormRules<RuleForm>>({
  targetTags: [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value.targetType == 1 && !value?.length) {
          callback(new Error('请添加标签'))
        } else {
          callback()
        }
      },
    },
  ],
  'userConditionOperator.conditions': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value.targetType == 3 && !value?.length) {
          callback(new Error('请添加属性条件'))
        } else {
          callback()
        }
      },
    },
  ],
})

watch(
  () => form.value?.targetTags,
  (value) => {
    if (form.value.targetType == 1 && value?.length) {
      ruleformRef?.value?.clearValidate(['targetTags'])
    }
  },
  {
    deep: true,
  }
)

watch(
  () => form.value?.userConditionOperator?.conditions,
  (value) => {
    if (form.value.targetType == 3 && value?.length) {
      ruleformRef?.value?.clearValidate(['userConditionOperator.conditions'])
    }
  },
  {
    deep: true,
  }
)

const typeList = computed(() => {
  if (eventType.value === 1 || eventType.value === 3) {
    return [
      {
        label: '按属性筛选',
        value: 3,
      },
    ]
  } else if (eventType.value === 2) {
    return [
      {
        label: '按属性筛选',
        value: 3,
      },
      {
        label: '按标签筛选',
        value: 1,
      },
    ]
  }
})

const condition = computed(() => {
  const { valTypeOperators, valTypeDate, valTypeUserDate, userConditionProps, userDateProp } = marketStore.eventData
  return {
    valTypeOperators: valTypeOperators || [],
    valTypeDate: valTypeDate || [],
    userConditionProps: userConditionProps || [],
    userDateProp: userDateProp || [],
    valTypeUserDate: valTypeUserDate || [],
  }
})

const handleChange = () => {
  form.value.targetTags = []
  form.value.userConditionOperator = {
    conditions: [],
    operator: 'and',
  }
}

const submitForm = async (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      if (form.value.targetType === 3) {
        const isValid = await conditionRef.value.validateForm()
        if (isValid) {
          callback && callback()
        }
      } else {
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

<style lang="scss" scoped></style>
