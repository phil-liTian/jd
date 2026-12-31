<template>
  <el-form ref="ruleformRef" :model="form" :rules="rulesform" label-width="auto" :disabled="readonly">
    <el-form-item label="节点编号：">
      <span class="text-color-regular">{{ props.data.id }}</span>
    </el-form-item>
    <el-form-item label="用户人群：">
      <el-radio-group v-if="typeList.length" v-model="form.targetType" @change="handleChange">
        <template v-for="(item, index) in typeList" :key="index">
          <el-radio :value="item.value"
            >{{ item.label
            }}<el-popover v-if="item.desc" :width="200" :content="item.desc">
              <template #reference>
                <Icon style="margin-left: 5px; vertical-align: text-top; color: #606266" id="icon-info"></Icon>
              </template> </el-popover
          ></el-radio>
        </template>
      </el-radio-group>
    </el-form-item>
    <el-form-item label=" ">
      <div style="width: 100%">
        <!-- 选择标签弹窗 -->
        <template v-if="form.targetType === 1">
          <Tag v-model="form.targetTags" :disabled="readonly"></Tag>
          <el-form-item v-if="!form.targetTags?.length" prop="targetTags" class="is-no-asterisk"></el-form-item>
        </template>
        <!-- 选择条件弹窗 -->
        <template v-if="form.targetType === 3">
          <Condition
            ref="conditionRef"
            v-model:operator="form.userConditionOperator.operator"
            v-model:conditions="form.userConditionOperator.conditions"
            :prop-conditions="condition.userConditionProps"
            :prop-operators="condition.valTypeOperators"
            :prop-datevals="condition.valTypeDate"
            :disabled="readonly"
          ></Condition>
          <el-form-item v-if="!form.userConditionOperator?.conditions?.length" prop="userConditionOperator.conditions" class="is-no-asterisk"></el-form-item>
        </template>
        <!-- 按分群筛选 -->
        <template v-if="form.targetType === 5">
          <Segment v-model="form.targetSegment" :disabled="readonly"></Segment>
          <el-form-item v-if="!form.targetSegment?.segmentID" prop="targetSegment" class="is-no-asterisk"></el-form-item>
        </template>
      </div>
    </el-form-item>
    <!-- 黑名单 -->
    <BlackList v-if="isShowBlackList" v-model="form.openBlackList"></BlackList>
  </el-form>
</template>

<script setup lang="ts">
import Icon from '@/components/Icon.vue'
import Tag from '../../../Tag/index.vue'
import Condition from '../../../Condition/index.vue'
import Segment from '../../../Segment/index.vue'
import BlackList from '../../../BlackList/edit.vue'
import useMarketStore from '@/stores/market'
const marketStore = useMarketStore()
const route = useRoute()

const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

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
    // 初始化数据(特殊处理)
    if (props.modelValue.targetType === 5 && !props.modelValue.targetSegment) {
      props.modelValue.targetSegment = {
        name: '',
        segmentID: '',
      }
    }
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const projectID = ref(+route.query.projectID)

const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

const injectPlanSettingData = inject('planSettingData')
const planSettingData = computed(() => injectPlanSettingData.value)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const ruleformRef = ref<FormInstance>()
const conditionRef = ref(null)
const isShowBlackList = ref(true)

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
  targetSegment: [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value.targetType == 5 && !value?.segmentID) {
          callback(new Error('请添加分群'))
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

watchEffect(() => {
  const customProjects = $commonJS.getCustomTag()
  const projectIDs = customProjects.map((item: any) => item.projectID)
  /**
   * 1.周期营销 用户人群节点 按属性筛选 黑名单隐藏
   * 2.单次营销 用户人群节点 按分群筛选 黑名单隐藏
   * */
  const isMatch1 = eventType.value === 3 && form.value.targetType === 3 && projectIDs.includes(projectID.value)
  const isMatch2 = eventType.value === 1 && form.value.targetType === 5 && projectIDs.includes(projectID.value)
  if (isMatch1 || isMatch2) {
    form.value.openBlackList = false
    isShowBlackList.value = false
  } else {
    isShowBlackList.value = true
  }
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
  () => form.value?.targetSegment,
  (value) => {
    if (form.value.targetType == 5 && value?.segmentID) {
      ruleformRef?.value?.clearValidate(['targetSegment'])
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
  if (eventType.value === 1) {
    if (planSettingData.value?.supportSegment) {
      return [
        {
          label: '按标签筛选',
          value: 1,
        },
        {
          label: '按分群筛选',
          value: 5,
          desc: '即通过 BI 分群分析模型创建的 “ 用户分群 ” 选择营销对象',
        },
      ]
    } else {
      return [
        {
          label: '按标签筛选',
          value: 1,
        },
      ]
    }
  } else {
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

const condition = computed(() => {
  const { valTypeOperators, valTypeDate, userConditionProps } = marketStore.eventData
  return {
    valTypeOperators: valTypeOperators || [],
    valTypeDate: valTypeDate || [],
    userConditionProps: userConditionProps || [],
  }
})

const handleChange = (value) => {
  form.value.targetTags = []
  form.value.userConditionOperator = {
    conditions: [],
    operator: 'and',
  }
  if (value === 1 || value === 3) {
    form.value.targetSegment = null
  } else if (value === 5) {
    form.value.targetSegment = {
      name: '',
      segmentID: '',
    }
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
