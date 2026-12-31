<template>
  <el-form ref="ruleformRef" :model="form" :rules="rulesform" label-width="auto" :disabled="readonly">
    <el-form-item label="节点编号：">
      <span class="text-color-regular">{{ props.data.id }}</span>
    </el-form-item>
    <el-form-item label="计划名称：" prop="name">
      <el-input
        v-model.trim="form.name"
        maxlength="30"
        placeholder="30字以内"
        clearable
        style="width: 290px; max-width: 85%"
        @input="handleInput"
        :disabled="planID > 0"
      ></el-input>
      <el-popover width="300px" content="营销计划创建后，计划名称不允许修改。">
        <template #reference>
          <Icon id="icon-info" size="18" style="line-height: 28px; margin-left: 5px"></Icon>
        </template>
      </el-popover>
    </el-form-item>
    <el-form-item label="执行方式：">
      <el-radio-group v-model="form.type" :disabled="workflowDataSubmit.length > 2 || planID > 0" @change="handleChange">
        <el-radio style="margin-right: 7px" v-for="(item, index) in typeList" :key="index" :label="item.label" :value="item.value"></el-radio>
      </el-radio-group>
    </el-form-item>
    <template v-if="form.type === 1 && form.oncePlan">
      <el-form-item label="执行时间：">
        <el-radio-group v-model="form.oncePlan.exeType" @change="handleChangeOncePlanExeType">
          <el-radio style="margin-right: 7px" :value="1">立即执行 </el-radio>
          <el-radio style="margin-right: 7px" :value="2">定时执行</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label=" ">
        <div v-if="form.oncePlan.exeType === 1" class="text-color-regular">营销计划保存后，操作栏点击"立即推送"</div>
        <template v-if="form.oncePlan.exeType === 2">
          <el-form-item prop="oncePlan.executeTime" class="is-no-asterisk">
            <el-date-picker
              v-model="form.oncePlan.executeTime"
              type="datetime"
              placeholder="请选择时间"
              format="YYYY-MM-DD HH:mm:ss"
              value-format="YYYY-MM-DD HH:mm:ss"
              :prefix-icon="customPrefix"
              :disabled-date="disabledBeforeNowEnd"
              :editable="false"
              :disabled="disabledStartTime"
              style="width: 175px"
            />
          </el-form-item>
        </template>
      </el-form-item>
    </template>

    <template v-if="form.type === 2 && form.eventPlan">
      <el-form-item label="起止时间：">
        <el-radio-group v-model="eventPlanExeType" @change="handleChangeEventPlanExeType">
          <el-radio style="margin-right: 7px" :value="1">短期计划</el-radio>
          <el-radio style="margin-right: 7px" :value="2">长期计划</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label=" " style="margin-bottom: 20px">
        <template v-if="eventPlanExeType === 1">
          <el-form-item prop="eventPlan.startTime" class="is-no-asterisk">
            <el-date-picker
              v-model="form.eventPlan.startTime"
              type="datetime"
              placeholder="开始时间"
              format="YYYY-MM-DD HH:mm:ss"
              value-format="YYYY-MM-DD HH:mm:ss"
              :prefix-icon="customPrefix"
              :editable="false"
              :disabled-date="disabledBeforeNow"
              :disabled="disabledStartTime"
              style="width: 175px"
            />
          </el-form-item>
          ～
          <el-form-item prop="eventPlan.endTime" class="is-no-asterisk">
            <el-date-picker
              v-model="form.eventPlan.endTime"
              type="datetime"
              placeholder="结束时间"
              format="YYYY-MM-DD HH:mm:ss"
              value-format="YYYY-MM-DD HH:mm:ss"
              :prefix-icon="customPrefix"
              :editable="false"
              :disabled-date="disabledBeforeNowEnd"
              :default-time="new Date(0, 0, 0, 23, 59, 59)"
              style="width: 175px"
            />
          </el-form-item>
        </template>
        <template v-if="eventPlanExeType === 2">
          从&nbsp;
          <el-form-item prop="eventPlan.startTime" class="is-no-asterisk">
            <el-date-picker
              v-model="form.eventPlan.startTime"
              type="datetime"
              placeholder="请选择时间"
              format="YYYY-MM-DD HH:mm:ss"
              value-format="YYYY-MM-DD HH:mm:ss"
              :prefix-icon="customPrefix"
              :editable="false"
              :disabled-date="disabledBeforeNow"
              :disabled="disabledStartTime"
              style="width: 175px"
            /> </el-form-item
          >&nbsp;开始
        </template>
      </el-form-item>
    </template>

    <template v-if="form.type === 3 && form.cyclePlan">
      <el-form-item label="执行时间：" style="margin-bottom: 20px">
        <el-form-item prop="cyclePlan.sendCycle" class="is-no-asterisk" style="margin-bottom: 20px">
          <el-select v-model="form.cyclePlan.sendCycle" style="width: 90px; margin-right: 10px" @change="handleChangeLevel1">
            <el-option v-for="(item, index) in sendCycleList" :key="index" :label="item.label" :value="item.value"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item prop="cyclePlan.sendCycleValue" class="is-no-asterisk" style="margin-bottom: 20px" :key="form.cyclePlan.sendCycle">
          <el-select v-if="form.cyclePlan?.sendCycle === 'week'" v-model="form.cyclePlan.sendCycleValue" style="width: 90px; margin-right: 10px" clearable>
            <el-option v-for="(item, index) in sendCycleValueList" :key="index" :label="item.label" :value="item.value"></el-option>
          </el-select>
          <el-select v-if="form.cyclePlan?.sendCycle === 'month'" v-model="form.cyclePlan.sendCycleValue" style="width: 90px; margin-right: 10px" clearable>
            <el-option v-for="item in 31" :label="item + '号'" :value="item" :key="item"></el-option>
          </el-select>
          <el-select v-if="form.cyclePlan?.sendCycle === 'quarter'" v-model="form.cyclePlan.sendCycleValue" style="width: 90px; margin-right: 10px" clearable>
            <el-option v-for="item in 90" :label="'第' + item + '天'" :value="item" :key="item"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item prop="cyclePlan.sendCycleHour" class="is-no-asterisk" style="margin-bottom: 20px" :key="form.cyclePlan.sendCycle">
          <el-select v-model="form.cyclePlan.sendCycleHour" clearable style="width: 90px; margin-right: 10px">
            <el-option
              v-for="(item, index) in [8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21]"
              :label="item + ':00'"
              :value="item"
              :key="index"
            ></el-option>
          </el-select>
        </el-form-item>
      </el-form-item>
      <el-form-item label="起止时间：">
        <el-radio-group v-model="cyclePlanExeType" @change="handleChangeCyclePlanExeType">
          <el-radio style="margin-right: 7px" :value="1">短期计划</el-radio>
          <el-radio style="margin-right: 7px" :value="2">永久有效</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label=" " class="is-no-asterisk" style="margin-bottom: 20px">
        <template v-if="cyclePlanExeType === 1">
          <el-form-item prop="cyclePlan.startTime" class="is-no-asterisk">
            <el-date-picker
              v-model="form.cyclePlan.startTime"
              type="datetime"
              placeholder="开始时间"
              format="YYYY-MM-DD HH:mm:ss"
              value-format="YYYY-MM-DD HH:mm:ss"
              :prefix-icon="customPrefix"
              :editable="false"
              :disabled-date="disabledBeforeNow"
              :disabled="disabledStartTime"
              style="width: 175px"
            />
          </el-form-item>
          ～
          <el-form-item prop="cyclePlan.endTime" class="is-no-asterisk">
            <el-date-picker
              v-model="form.cyclePlan.endTime"
              type="datetime"
              placeholder="结束时间"
              format="YYYY-MM-DD HH:mm:ss"
              value-format="YYYY-MM-DD HH:mm:ss"
              :prefix-icon="customPrefix"
              :editable="false"
              :disabled-date="disabledBeforeNowEnd"
              :default-time="new Date(0, 0, 0, 23, 59, 59)"
              style="width: 175px"
            />
          </el-form-item>
        </template>
        <template v-if="cyclePlanExeType === 2">
          从&nbsp;
          <el-form-item prop="cyclePlan.startTime" class="is-no-asterisk">
            <el-date-picker
              v-model="form.cyclePlan.startTime"
              type="datetime"
              placeholder="请选择时间"
              format="YYYY-MM-DD HH:mm:ss"
              value-format="YYYY-MM-DD HH:mm:ss"
              :prefix-icon="customPrefix"
              :disabled-date="disabledBeforeNow"
              :editable="false"
              :disabled="disabledStartTime"
              style="width: 175px"
            /> </el-form-item
          >&nbsp;开始
        </template>
      </el-form-item>
    </template>

    <!-- 规则引擎 -->
    <template v-if="['4', '6'].includes(atype)">
      <el-form-item label="应用场景：">
        <el-select clearable multiple v-model="form.eventPlan.applicationSence" style="width: 290px">
          <el-option v-for="(item, index) in planSettingData.basicDictData" :key="index" :label="item.label" :value="item.value"></el-option> </el-select
        ><el-popover width="300px" content="即当前营销规则的应用场景，以方便业务侧基于指定的 “ 应用场景 ” 订阅并消费营销订阅信息，非必选项。">
          <template #reference>
            <Icon id="icon-info" size="18" style="line-height: 28px; margin-left: 5px"></Icon>
          </template>
        </el-popover>
      </el-form-item>
      <el-form-item v-if="showRollBack" label="回滚通知：">
        <el-switch v-model="form.eventPlan.rollback"></el-switch>
        <el-popover width="300px">
          <template #reference>
            <Icon id="icon-info" size="18" style="line-height: 28px; margin-left: 5px"></Icon>
          </template>
          <div style="word-wrap: break-word; word-break: break-all">
            1）开启后，若业务发生数据修正（如退货退积分），系统则会根据修正后的数据重新计算是否满足营销规则，若不满足则会实时发布回滚订阅通知；<br />
            2）回滚数据的事件发生时间必须发生在营销规则有效期内，且营销规则必须是开启状态。
          </div>
        </el-popover>
      </el-form-item>
    </template>
  </el-form>
</template>

<script setup lang="ts">
import dayjs from 'dayjs'
import { emitter } from '@/utils/eventBus'
import Icon from '@/components/Icon.vue'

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

const customPrefix = shallowRef({
  render() {
    return ''
  },
})

const route = useRoute()
const atype = ref(route.query.atype)

const scene = ref(Number(route.query.scene) || 0) // 1: 营销插件  2.节点配置说明
const planID = ref(+route.query.planID || 0)

const injectPlanSettingData = inject('planSettingData')
const planSettingData = computed(() => injectPlanSettingData.value)

const injectWorkflowDataSubmit = inject('workflowDataSubmit')
const workflowDataSubmit = computed(() => injectWorkflowDataSubmit.value)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const startTime = inject('startTime')
const endTime = inject('endTime')
const lastStartTime = ref('') // 上一次设置的开始时间
const eventPlanExeType = ref(0) // 事件触发类型
const cyclePlanExeType = ref(0) // 周期执行类型

const ruleformRef = ref<FormInstance>()
const rulesform = reactive<FormRules<RuleForm>>({
  name: [{ required: true, message: '请输入计划名称', trigger: 'blur' }],
  'oncePlan.executeTime': [
    {
      required: true,
      trigger: 'blur',
      validator: (rule, value, callback) => {
        if (form.value.type === 1 && form.value?.oncePlan?.exeType === 2 && !value) {
          callback(new Error('请选择执行时间'))
        } else {
          callback()
        }
      },
    },
  ],
  'eventPlan.startTime': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value.type === 2 && !value) {
          callback(new Error('请选择开始时间'))
        } else {
          if (form.value.eventPlan.endTime) {
            if (dayjs(form.value.eventPlan.endTime).isBefore(dayjs(value))) {
              ruleformRef.value?.validateField(['eventPlan.endTime'])
            }
          }
          callback()
        }
      },
    },
  ],
  'eventPlan.endTime': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value.type === 2 && !value && eventPlanExeType.value === 1) {
          callback(new Error('请选择结束时间'))
        } else {
          if (form.value.eventPlan.startTime) {
            if (dayjs(value).isBefore(dayjs(form.value.eventPlan.startTime))) {
              callback(new Error('结束时间不能早于开始时间'))
            } else if (dayjs(value).isSame(dayjs(form.value.eventPlan.startTime))) {
              callback(new Error('结束时间不能等于开始时间'))
            } else {
              callback()
            }
          } else {
            callback()
          }
        }
      },
    },
  ],
  'cyclePlan.sendCycle': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value.type === 3 && !value) {
          callback(new Error('请选择执行时间'))
        } else {
          callback()
        }
      },
    },
  ],
  'cyclePlan.sendCycleValue': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value.type === 3 && ['week', 'month'].includes(form.value.cyclePlan.sendCycle) && !value && value !== 0) {
          callback(new Error('请选择执行时间'))
        } else {
          callback()
        }
      },
    },
  ],
  'cyclePlan.sendCycleHour': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value.type === 3 && !value) {
          callback(new Error('请选择执行时间'))
        } else {
          callback()
        }
      },
    },
  ],
  'cyclePlan.startTime': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value.type === 3 && !value) {
          callback(new Error('请选择开始时间'))
        } else {
          if (form.value.cyclePlan.endTime) {
            if (dayjs(form.value.cyclePlan.endTime).isBefore(dayjs(value))) {
              ruleformRef.value?.validateField(['cyclePlan.endTime'])
            }
          }
          callback()
        }
      },
    },
  ],
  'cyclePlan.endTime': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value.type === 3 && !value && cyclePlanExeType.value === 1) {
          callback(new Error('请选择结束时间'))
        } else {
          if (form.value.cyclePlan.startTime) {
            if (dayjs(value).isBefore(dayjs(form.value.cyclePlan.startTime))) {
              callback(new Error('结束时间不能早于开始时间'))
            } else if (dayjs(value).isSame(dayjs(form.value.cyclePlan.startTime))) {
              callback(new Error('结束时间不能等于开始时间'))
            } else {
              callback()
            }
          } else {
            callback()
          }
        }
      },
    },
  ],
})

const showRollBack = computed(() => {
  return form.value.eventPlan.applicationSence.includes(8)
})

// 过滤事件类型
const getTypeList = () => {
  const { defaultType, defaultType_xk } = $commonJS.getPlanType(scene.value)
  if (['4', '6'].includes(atype.value)) {
    // 规则引擎|营销规则插件
    return defaultType.filter((item) => item.value === 2)
  } else if (['5'].includes(atype.value)) {
    // 营销计划插件
    return defaultType.filter((item) => [2, 3].includes(item.value))
  } else {
    // 营销计划
    return defaultType_xk
  }
}

const typeList = reactive(getTypeList())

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

const form = computed({
  get() {
    if (props.modelValue.name !== '') {
      ruleformRef.value?.clearValidate(['name'])
    }
    if (props.modelValue?.type === 2) {
      if (!eventPlanExeType.value) {
        if (props.modelValue?.eventPlan?.startTime && props.modelValue?.eventPlan?.endTime) {
          eventPlanExeType.value = 1
        } else if (props.modelValue?.eventPlan?.startTime) {
          eventPlanExeType.value = 2
        }
      }
    }
    if (props.modelValue?.type === 3) {
      if (!cyclePlanExeType.value) {
        if (props.modelValue?.cyclePlan?.startTime && props.modelValue?.cyclePlan?.endTime) {
          cyclePlanExeType.value = 1
        } else if (props.modelValue?.cyclePlan?.startTime) {
          cyclePlanExeType.value = 2
        }
      }
    }
    // 已创建项目，暂存上一次设置的开始时间，用于计算
    if (planID.value > 0 && !lastStartTime.value) {
      if (props.modelValue?.type === 1) {
        lastStartTime.value = props.modelValue.oncePlan.executeTime || ''
      } else if (props.modelValue?.type === 2) {
        lastStartTime.value = props.modelValue.eventPlan.startTime || ''
      } else if (props.modelValue?.type === 3) {
        lastStartTime.value = props.modelValue.cyclePlan.startTime || ''
      }
    }
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

// 禁用当前之前的时间
const disabledBeforeNow = (time) => {
  return time.getTime() < Date.now()
}

// 禁用当前时间之前的所有时间点
const disabledBeforeNowEnd = (time) => {
  return time.getTime() < Date.now() - 1000 * 60 * 60 * 24 // 减去一天确保当天可选
}

// 计算是否禁用开始时间
const disabledStartTime = computed(() => {
  if (!lastStartTime.value) return false
  const now = dayjs()
  const initialStartTime = dayjs(lastStartTime.value)
  if (now.isSame(initialStartTime) || now.isAfter(initialStartTime)) {
    return true
  } else {
    return false
  }
})

const handleChangeOncePlanExeType = (e) => {
  if (e === 1) {
    form.value.oncePlan.executeTime = ''
  }
}

const handleChangeEventPlanExeType = (e) => {
  if (e === 2) {
    form.value.eventPlan.endTime = ''
  }
}

const handleChangeCyclePlanExeType = (e) => {
  if (e === 2) {
    form.value.cyclePlan.endTime = ''
  }
}

const handleChangeLevel1 = () => {
  form.value.cyclePlan.sendCycleValue = ''
  form.value.cyclePlan.sendCycleHour = ''
}

const handleInput = (value) => {
  props.data.title = value
}

const handleChange = (value) => {
  if (value === 1) {
    form.value.cyclePlan = null
    form.value.eventPlan = null
    form.value.oncePlan = {
      exeType: 1,
      executeTime: null,
      status: 1, //执行状态 0 未提交(草稿状态) 1 待发送 2 发送中 3 已发送  5 发送失败可重新推送
    }
  } else if (value === 2) {
    form.value.oncePlan = null
    form.value.cyclePlan = null
    form.value.eventPlan = {
      applicationSence: [],
      businessActivityID: '',
      businessType: '',
      endTime: endTime,
      multiEventValidDays: 0,
      rollback: true,
      sendEvents: [],
      startTime: startTime,
      status: 2,
      type: ['4', '5', '6'].includes(atype.value) ? +atype.value : 1,
      refund: false,
    }
  } else if (value === 3) {
    form.value.oncePlan = null
    form.value.eventPlan = null
    form.value.cyclePlan = {
      endTime: endTime,
      isRunning: false,
      sendCycle: 'day',
      sendCycleHour: '',
      sendCycleValue: '',
      startTime: startTime,
      status: 2,
      timingPlanLastExeDate: '',
      type: ['5', '6'].includes(atype.value) ? +atype.value : 1,
    }
  }
  emitter.emit('change', { data: { type: value }, event: 'changeType' })
}

const submitForm = async (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      formEl.clearValidate()
      callback && callback()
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
:deep(.el-date-picker--custom) {
  .el-range__icon {
    display: none;
  }
  .el-range-separator {
    max-width: 40px;
    padding: 0;
  }
  .el-range-input {
    width: 45%;
    font-size: 13px;
  }
}
:deep(.el-input__prefix) {
  display: none;
}
</style>
