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
      <el-radio-group v-model="form.type">
        <el-radio style="margin-right: 7px" v-for="(item, index) in typeList" :key="index" :label="item.label" :value="item.value"></el-radio>
      </el-radio-group>
    </el-form-item>
    <el-form-item label="起止时间：">
      <el-radio-group v-model="eventPlanExeType" @change="handleChangeEventPlanExeType">
        <el-radio style="margin-right: 7px" :value="1">短期计划</el-radio>
        <el-radio style="margin-right: 7px" :value="2">长期计划</el-radio>
      </el-radio-group>
    </el-form-item>
    <el-form-item label=" " prop="eventNotice.startTime" class="is-no-asterisk">
      <template v-if="eventPlanExeType === 1">
        <el-form-item prop="eventNotice.startTime" class="is-no-asterisk">
          <el-date-picker
            v-model="form.eventNotice.startTime"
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
        <el-form-item prop="eventNotice.endTime" class="is-no-asterisk">
          <el-date-picker
            v-model="form.eventNotice.endTime"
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
        <el-form-item prop="eventNotice.startTime" class="is-no-asterisk">
          <el-date-picker
            v-model="form.eventNotice.startTime"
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

    <el-form-item label="推送对象：">
      <el-radio-group v-model="form.eventNotice.pushType" @change="handleChangeType">
        <el-radio style="margin-right: 7px" :value="1">手机号</el-radio>
        <el-radio style="margin-right: 7px" :value="2">电子邮箱</el-radio>
      </el-radio-group>
    </el-form-item>
    <el-form-item v-if="form.eventNotice.pushType === 1" prop="eventNotice.mobiles" label=" " class="is-no-asterisk">
      <div style="width: 100%">
        <div v-if="form.eventNotice.mobiles?.length">
          <ul class="tag-ul">
            <li class="tag-li" v-for="(item, index) in form.eventNotice.mobiles" :key="index">
              {{ item }}
              <span @click="handleDelete(index)">删除</span>
            </li>
          </ul>
        </div>
        <div>
          <el-input v-model.trim="inputValue" placeholder="请输入手机号" clearable @change="handleInputChange" style="width: 175px" />
          <el-popover
            placement="bottom-start"
            width="200"
            content="若通过短信通知，必须填写运营人员手机号，若通过微信模板消息通知，首先必须关注商场微信公众号，同时填写对应的手机号。"
          >
            <template #reference>
              <el-button size="default" link circle>
                <Icon id="icon-info" :size="16" />
              </el-button>
            </template>
          </el-popover>
        </div>
      </div>
    </el-form-item>
    <el-form-item v-if="form.eventNotice.pushType === 2" prop="eventNotice.emails" label=" " class="is-no-asterisk">
      <div style="width: 100%">
        <div v-if="form.eventNotice.emails?.length">
          <ul class="tag-ul">
            <li class="tag-li" v-for="(item, index) in form.eventNotice.emails" :key="index">
              {{ item }}
              <span @click="handleDelete(index)">删除</span>
            </li>
          </ul>
        </div>
        <div>
          <el-input v-model.trim="inputValue" placeholder="请输入电子邮箱地址" clearable @change="handleInputChange" style="width: 175px" />
          <el-popover placement="bottom-start" width="200" content="若通过邮件通知，则必须填写用户电子邮箱地址。">
            <template #reference>
              <el-button size="default" link circle>
                <Icon id="icon-info" :size="16" />
              </el-button>
            </template>
          </el-popover>
        </div>
      </div>
    </el-form-item>
  </el-form>
</template>

<script setup lang="ts">
import dayjs from 'dayjs'
const route = useRoute()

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
const inputValue = ref('')

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const planID = ref(+route.query.planID || 0)
const lastStartTime = ref('') // 上一次设置的开始时间
const eventPlanExeType = ref(0) // 事件触发类型

const ruleformRef = ref<FormInstance>()
const rulesform = reactive<FormRules<RuleForm>>({
  name: [{ required: true, message: '请输入计划名称', trigger: 'blur' }],
  'eventNotice.mobiles': [
    {
      type: 'array',
      required: true,
      message: '请添加手机号',
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value.eventNotice.pushType === 1 && !value.length) {
          callback(new Error(rule.message))
        } else {
          callback()
        }
      },
    },
  ],
  'eventNotice.emails': [
    {
      type: 'array',
      required: true,
      message: '请添加电子邮箱地址',
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value.eventNotice.pushType === 2 && !value.length) {
          callback(new Error(rule.message))
        } else {
          callback()
        }
      },
    },
  ],
  'eventNotice.startTime': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (!value) {
          callback(new Error('请选择开始时间'))
        } else {
          if (form.value.eventNotice.endTime) {
            if (dayjs(form.value.eventNotice.endTime).isBefore(dayjs(value))) {
              ruleformRef.value?.validateField(['eventNotice.endTime'])
            }
          }
          callback()
        }
      },
    },
  ],
  'eventNotice.endTime': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (!value && eventPlanExeType.value === 1) {
          callback(new Error('请选择结束时间'))
        } else {
          if (form.value.eventNotice.startTime) {
            if (dayjs(value).isBefore(dayjs(form.value.eventNotice.startTime))) {
              callback(new Error('结束时间不能早于开始时间'))
            } else if (dayjs(value).isSame(dayjs(form.value.eventNotice.startTime))) {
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

const typeList = reactive([
  {
    label: '事件触发',
    desc: '自动实时营销',
    value: 2,
  },
])

const form = computed({
  get() {
    if (props.modelValue.name !== '') {
      ruleformRef.value?.clearValidate(['name'])
    }

    // 更新事件触发类型
    if (props.modelValue?.type === 2) {
      if (!eventPlanExeType.value) {
        if (props.modelValue?.eventNotice?.startTime && props.modelValue?.eventNotice?.endTime) {
          eventPlanExeType.value = 1
        } else if (props.modelValue?.eventNotice?.startTime) {
          eventPlanExeType.value = 2
        }
      }
    }

    // 已创建项目，暂存上一次设置的开始时间，用于计算
    if (planID.value > 0 && !lastStartTime.value) {
      if (props.modelValue?.type === 2) {
        lastStartTime.value = props.modelValue.eventNotice.startTime || ''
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

const handleChangeEventPlanExeType = (e) => {
  if (e === 2) {
    form.value.eventNotice.endTime = ''
  }
}

const handleInput = (value) => {
  props.data.title = value
}

function isValidPhoneNumber(phoneNumber) {
  const regex = /^1[3-9]\d{9}$/
  return regex.test(phoneNumber)
}

function isValidEmail(email) {
  const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
  return regex.test(email)
}

const handleInputChange = (value: any) => {
  if (form.value.eventNotice.pushType === 1) {
    if (isValidPhoneNumber(value)) {
      if (form.value.eventNotice.mobiles.includes(value)) {
        ElMessage.error('手机号不能重复添加')
        return
      }
      form.value.eventNotice.mobiles.push(value)
      inputValue.value = ''
    } else {
      ElMessage.error('手机号格式有误')
    }
  } else if (form.value.eventNotice.pushType === 2) {
    if (isValidEmail(value)) {
      if (form.value.eventNotice.emails.includes(value)) {
        ElMessage.error('电子邮箱地址不能重复添加')
        return
      }
      form.value.eventNotice.emails.push(value)
      inputValue.value = ''
    } else {
      ElMessage.error('电子邮箱地址格式有误')
    }
  }
}

const handleDelete = (index) => {
  if (readonly.value) return
  if (form.value.eventNotice.pushType === 1) {
    form.value.eventNotice.mobiles.splice(index, 1)
  } else if (form.value.eventNotice.pushType === 2) {
    form.value.eventNotice.emails.splice(index, 1)
  }
}

const handleChangeType = (e: any) => {
  if (e === 1 && form.value.eventNotice.emails.length) {
    form.value.eventNotice.emails = []
  }
  if (e === 2 && form.value.eventNotice.mobiles.length) {
    form.value.eventNotice.mobiles = []
  }
}

const submitForm = async (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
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
.tag-ul {
  display: inline-flex;
  flex-wrap: wrap;
  .tag-li {
    min-width: 90px;
    max-width: 100%;
    line-height: 28px;
    border-radius: 20px;
    background: #e9f3ff;
    border: 1px solid #cdd6e1;
    font-size: 14px;
    color: #666;
    position: relative;
    margin-bottom: 10px;
    margin-right: 10px;
    padding: 0 8px;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    cursor: pointer;
    text-align: center;
    &:hover {
      > span {
        visibility: visible;
      }
    }
    > span {
      display: flex;
      align-items: center;
      justify-content: center;
      visibility: hidden;
      position: absolute;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      line-height: 32px;
      -moz-border-radius: 30px;
      border-radius: 30px;
      background: #929daa;
      border: 1px solid #929daa;
      color: #fff;
      i {
        margin: 0 5px;
      }
    }
  }
}
</style>
