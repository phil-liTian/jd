<template>
  <el-form ref="ruleformRef" :rules="rulesform" :model="form" label-width="auto" :disabled="readonly">
    <el-form-item label="节点编号：">
      <span class="text-color-regular">{{ props.data.id }}</span>
    </el-form-item>
    <el-form-item label="检测时长：">
      <el-radio-group v-model="form.waitTimeSet.type" @change="handleChange">
        <el-radio :value="1" style="margin-right: 7px">等待时长 </el-radio>
        <el-radio :value="2" style="margin-right: 7px">指定时间 </el-radio>
        <el-radio :value="3" style="margin-right: 7px">等待下一个时间点</el-radio>
      </el-radio-group>
    </el-form-item>
    <el-form-item v-if="form.waitTimeSet.type === 1" label=" ">
      <el-form-item prop="waitTimeSet.cycleValue" class="is-no-asterisk">
        <el-input v-model.number="form.waitTimeSet.cycleValue" v-input.int style="width: 80px" clearable @input="handleInputCycleValue"></el-input>&nbsp;
      </el-form-item>
      <el-form-item>
        <el-select v-model="form.waitTimeSet.cycle" style="width: 100px">
          <el-option v-for="(item, index) in radioList" :label="item.label" :value="item.value" :key="index"></el-option>
        </el-select>
      </el-form-item>
    </el-form-item>
    <el-form-item v-if="form.waitTimeSet.type === 1" label=" ">
      <div v-if="[2, 3].includes(eventType)" class="text-color-regular" style="line-height: 1.4">
        营销计划“启用”状态下，“等待”节点后的营销动作不受营销计划“起止时间”限制。
      </div>
      <div v-if="[1].includes(eventType)" class="text-color-regular" style="line-height: 1.4">单次执行的营销计划，“等待” 时长不超过7*24小时。</div>
    </el-form-item>
    <el-form-item v-if="form.waitTimeSet.type === 2" label=" " prop="waitTimeSet.time" class="is-no-asterisk">
      <el-date-picker
        v-model="form.waitTimeSet.time"
        type="datetime"
        placeholder="请选择时间"
        format="YYYY-MM-DD HH:mm:ss"
        value-format="YYYY-MM-DD HH:mm:ss"
        :prefix-icon="customPrefix"
        :editable="false"
        style="width: 200px"
      />
    </el-form-item>
    <el-form-item v-if="form.waitTimeSet.type === 3" label=" " prop="waitTimeSet.nextTime" class="is-no-asterisk">
      <el-time-picker
        v-model="form.waitTimeSet.nextTime"
        placeholder="请选择时间点"
        format="HH:mm:ss"
        value-format="HH:mm:ss"
        :prefix-icon="customPrefix"
        style="width: 130px"
      />
      <el-popover width="300px">
        <template #reference>
          <Icon id="icon-info" size="18" style="line-height: 28px; margin-left: 5px"></Icon>
        </template>
        <div style="word-wrap: break-word; word-break: break-all">
          若用户当天进入该节点的时间早于此处设置的时间，则将等待到当天此时间点通过；<br />
          若用户当天进入该节点的时间晚于此处设置的时间，则将等待到明天同一时间通过。
        </div>
      </el-popover>
    </el-form-item>
  </el-form>
</template>

<script setup lang="ts">
import { emitter } from '@/utils/eventBus'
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

const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const ruleformRef = ref<FormInstance>()

const rulesform = reactive<FormRules<RuleForm>>({
  'waitTimeSet.cycleValue': [
    {
      required: true,
      trigger: 'blur',
      validator: (rule, value, callback) => {
        if (form.value?.waitTimeSet?.type === 1 && value === '') {
          callback(new Error('请输入时长'))
        } else {
          callback()
        }
      },
    },
  ],
  'waitTimeSet.time': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value?.waitTimeSet?.type === 2 && !value) {
          callback(new Error('请选择时间'))
        } else {
          callback()
        }
      },
    },
  ],
  'waitTimeSet.nextTime': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value?.waitTimeSet?.type === 3 && !value) {
          callback(new Error('请选择时间'))
        } else {
          callback()
        }
      },
    },
  ],
})

const form = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

watch(
  () => form.value.waitTimeSet,
  (value) => {
    // 触发修改
    emitter.emit('change', {
      event: 'updateMonitorTimeSet',
      data: {
        guid: props.data.id,
        configData: value,
      },
    })
  },
  {
    deep: true,
  }
)

const customPrefix = shallowRef({
  render() {
    return ''
  },
})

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

const handleChange = () => {
  form.value.waitTimeSet.time = ''
  form.value.waitTimeSet.nextTime = ''
  form.value.waitTimeSet.cycle = ''
  form.value.waitTimeSet.cycleValue = ''
}

const handleInputCycleValue = (e) => {
  function setNewVal(day) {
    if (form.value.waitTimeSet.cycle === 'minute') {
      if (form.value.waitTimeSet.cycleValue > day * 24 * 60) {
        form.value.waitTimeSet.cycleValue = day * 24 * 60
      }
    } else if (form.value.waitTimeSet.cycle === 'hour') {
      if (form.value.waitTimeSet.cycleValue > day * 24) {
        form.value.waitTimeSet.cycleValue = day * 24
      }
    } else if (form.value.waitTimeSet.cycle === 'day') {
      if (form.value.waitTimeSet.cycleValue > day) {
        form.value.waitTimeSet.cycleValue = day
      }
    }
  }
  if (!isNaN(form.value.waitTimeSet.cycleValue)) {
    if ([1, 3].includes(eventType.value)) {
      setNewVal(7)
    } else if ([2].includes(eventType.value)) {
      setNewVal(30)
    }
  }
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

<style lang="scss" scoped></style>
