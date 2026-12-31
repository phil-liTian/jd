<template>
  <el-form-item :prop="'conditions.' + props.index + '.operator'">
    <el-select class="auto-width" v-model="showrow.operator" @change="handleChange" placeholder="请选择">
      <el-option v-for="ope in filterOperators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
    </el-select>
  </el-form-item>
  <!-- 生日、开卡时间、付费会员注册时间、付费会员到期时间 - 区间 -->
  <template v-if="['relativeLater'].includes(showrow.operator)">
    <el-form-item>
      <span class="custom-el-input-text"
        >在<template v-if="['_card_time', '_member_plus_apply_time'].includes(showrow.code) && eventType === 2">过去</template
        ><template v-if="['_member_plus_expire_time'].includes(showrow.code) && eventType === 2">未来</template></span
      >
      <el-form-item :prop="'conditions.' + props.index + '.values'" style="margin-bottom: 0; margin-right: 0">
        <el-input v-model.number="showrow.values[0]" v-input.int style="width: 88px" placeholder="请输入" clearable />
      </el-form-item>
      <span class="custom-el-input-text">天内</span>
      <slot name="operate"></slot>
    </el-form-item>
  </template>
  <!-- 消费日期（固定）- 区间 -->
  <template v-else-if="['derange'].includes(showrow.operator)">
    <el-form-item :prop="'conditions.' + props.index + '.values'">
      <div style="width: 270px">
        <el-date-picker
          class="el-date-picker--custom"
          v-model="timeRange"
          type="daterange"
          range-separator="~"
          start-placeholder="开始时间"
          end-placeholder="结束时间"
          format="YYYY-MM-DD"
          value-format="YYYY-MM-DD"
          :editable="false"
          style="width: 100%"
        />
      </div>
      <slot name="operate"></slot>
    </el-form-item>
  </template>
  <!-- 其他（用户判断节点： 单次、周期） -->
  <template v-else>
    <!-- 本日、本周、本月、本年、几（年，月，周，天）(前， 后）-->
    <el-dropdown
      trigger="click"
      ref="dateDropRef"
      @command="handleSelect"
      :hide-on-click="false"
      :popper-options="{
        modifiers: [
          {
            name: 'computeStyles',
            options: { gpuAcceleration: false, adaptive: false },
          },
        ],
      }"
    >
      <span class="el-dropdown-link">
        <el-form-item :prop="'conditions.' + props.index + '.values'">
          <el-input style="width: 88px" v-model="dateDisplayValue" readonly></el-input>
          <slot name="operate"></slot>
        </el-form-item>
      </span>
      <template #dropdown>
        <el-dropdown-menu>
          <el-dropdown-item :class="{ selected: stageCode === item.code }" v-for="(item, index) in props.dateOptions" :key="index" :command="item.code">
            <div style="padding: 3px 0">{{ item.name }}</div>
          </el-dropdown-item>
          <el-dropdown-item
            style="margin-top: 7px"
            :class="{ selected: stageCode === 'custom' }"
            v-if="props.userDateOptions?.length"
            :command="'custom'"
            @click="stageCode = 'custom'"
          >
            <div style="padding: 3px 0">
              <el-input v-model.number="dropdownObj.code" v-input.int style="width: 70px; margin-right: 10px" clearable></el-input>
              <el-select style="width: 70px; margin-right: 10px" v-model="dropdownObj.cycle" placeholder="">
                <el-option v-for="(item2, index2) in typeList" :key="index2" :label="item2.label" :value="item2.value" @click="handleNativeChange"></el-option>
              </el-select>
              <el-select style="width: 70px" v-model="dropdownObj.relativeState" placeholder="">
                <el-option
                  v-for="(item2, index2) in props.userDateOptions"
                  :key="index2"
                  :label="item2.name"
                  :value="item2.code"
                  @click="handleNativeChange"
                ></el-option>
              </el-select>
              <el-popover placement="bottom-start" :width="200">
                <template #reference>
                  <Icon style="display: inline-block; margin-left: 10px" id="icon-info"></Icon>
                </template>
                <template #default>
                  <div v-if="dropdownObj.relativeState === 'before'" style="font-size: 12px">举例：如果今天是1月10日，“3日前”指的是1月7日。</div>
                  <div v-if="dropdownObj.relativeState === 'after'" style="font-size: 12px">举例：如果今天是1月1日，“3日后”指的是1月4日。</div>
                </template>
              </el-popover>
            </div>
          </el-dropdown-item>
          <div class="dis_flex" style="padding: 10px">
            <el-button style="margin-left: auto" round @click="handleCancel">取消</el-button>
            <el-button round type="primary" @click="handleConfirm">确定</el-button>
          </div>
        </el-dropdown-menu>
      </template>
    </el-dropdown>
  </template>
</template>

<script setup lang="ts">
const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  operators: any
  dateOptions: any
  userDateOptions: any
  modelValue: any
  index: number
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  operators: [],
  dateOptions: [],
  userDateOptions: [],
  modelValue: {},
  index: 0,
  disabled: false,
})

const dateDropRef = ref(null)

const dropdownObj = reactive({
  code: '',
  cycle: '',
  relativeState: '',
})

const stageCode = ref('')

const typeList = reactive([
  {
    label: '日',
    value: 'day',
  },
  {
    label: '周',
    value: 'week',
  },
  {
    label: '月',
    value: 'month',
  },
  {
    label: '年',
    value: 'year',
  },
])

const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

const showrow = computed({
  get() {
    // 设置初始值
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const filterOperators = computed(() => {
  const arr = props.operators || []
  if (![1, 2].includes(eventType.value) && ['_card_time', '_member_plus_apply_time', '_member_plus_expire_time'].includes(showrow.value.code)) {
    return arr.filter((item: any) => item.code !== 'relativeLater')
  } else {
    return arr
  }
})

const timeRange: any = computed({
  get() {
    if (showrow.value.values?.length && showrow.value.values[0] && showrow.value.values[1]) {
      return [showrow.value.values[0], showrow.value.values[1]]
    } else {
      return []
    }
  },
  set(value: any) {
    if (value?.length) {
      showrow.value.values[0] = value[0]
      showrow.value.values[1] = value[1]
    } else {
      showrow.value.values = []
    }
  },
})

watch(
  () => showrow.value,
  (value) => {
    if (value.cycle) {
      stageCode.value = 'custom'
      dropdownObj.code = value.values.length ? value.values[0] : ''
      dropdownObj.cycle = value.cycle
    } else {
      stageCode.value = value.values.length ? value.values[0] : ''
      dropdownObj.code = ''
      dropdownObj.cycle = 'day'
    }
    dropdownObj.relativeState = value.relativeState || props.userDateOptions[0]?.code || ''
  },
  {
    deep: true,
    immediate: true,
  }
)

const handleChange = (e) => {
  showrow.value.cycle = ''
  showrow.value.values = []
  if ([1, 2].includes(eventType.value) && e === 'relativeLater') {
    if (['_card_time', '_member_plus_apply_time'].includes(showrow.value.code)) {
      showrow.value.relativeState = 'before'
    } else if (['_member_plus_expire_time'].includes(showrow.value.code)) {
      showrow.value.relativeState = 'after'
    } else {
      showrow.value.relativeState = ''
    }
  } else {
    showrow.value.relativeState = ''
  }
}

const getCircleName = (value) => {
  return typeList.find((item) => item.value === value)?.label || ''
}

const getRelativeState = (value) => {
  return props.userDateOptions.find((item) => item.code === value)?.name || ''
}

const getValueName = (value) => {
  return props.dateOptions.find((item) => item.code === value)?.name || ''
}

const dateDisplayValue = computed(() => {
  if (showrow.value.cycle) {
    return `${showrow.value.values.length ? showrow.value.values[0] : ''}${getCircleName(showrow.value.cycle)}${getRelativeState(showrow.value.relativeState)}`
  } else {
    return `${showrow.value.values.length ? getValueName(showrow.value.values[0]) : ''}`
  }
})

const handleSelect = (value) => {
  if (value) {
    stageCode.value = value
  }
}

const handleCancel = () => {
  dateDropRef.value?.handleClose()
}

const handleConfirm = () => {
  if (stageCode.value === 'custom') {
    if (dropdownObj.code === '' || dropdownObj.cycle === '') {
      ElMessage.error('填写值不能为空')
      return
    }
    showrow.value.values[0] = dropdownObj.code
    showrow.value.cycle = dropdownObj.cycle
    showrow.value.relativeState = dropdownObj.relativeState
  } else {
    showrow.value.values[0] = stageCode.value
    showrow.value.cycle = ''
    showrow.value.relativeState = ''
  }
  dateDropRef.value?.handleClose()
}

const handleNativeChange = () => {
  dateDropRef.value?.handleOpen()
}
</script>

<style lang="scss">
.el-dropdown-menu__item {
  &.selected {
    background-color: #f5f7fa;
    color: #409eff;
  }
}
</style>
