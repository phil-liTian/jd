<template>
  <el-form ref="childForm" :model="form" :rules="formRules" :disabled="props.disabled" style="width: 100%">
    <andor-box
      v-if="conditions.length && conditionsData.length"
      :value="operator === 'and' ? 0 : 1"
      :show-root="conditions.length > 1"
      :disabled="props.disabled"
      margin="14"
      @change="andSwitch"
    >
      <template #content>
        <div class="condition-container">
          <div class="rowitem" :ref="setItemRef(index)" v-show="conditions.length > 0" v-for="(item, index) in conditions" :key="index">
            <div class="rowitem-inner">
              <el-form-item
                :prop="'conditions.' + index + '.code'"
                :rules="[
                  {
                    required: true,
                    message: '请选择',
                    trigger: 'change',
                  },
                ]"
              >
                <el-select class="auto-width" v-model="item.code" placeholder="请选择" @change="(code) => changProp(code, index)">
                  <el-option v-for="item2 in conditionsData" :key="item2.code" :label="item2.name" :value="item2.code" />
                </el-select>
              </el-form-item>
              <template v-if="getDataType(item) === 'double'">
                <double-filter :inBI="isBI(item)" :operators="getOperators(item)" :index="index" :disabled="props.disabled" v-model="conditions[index]">
                  <template #operate>
                    <span class="rowitem-unit text-color-regular" v-if="getUnit(item)" style="margin-left: 10px">{{ getUnit(item) }}</span>
                  </template>
                </double-filter>
              </template>
              <template v-if="getDataType(item) === 'string'">
                <string-filter
                  :sendEvent="props.sendEvent"
                  :inBI="isBI(item)"
                  :operators="getOperators(item)"
                  :index="index"
                  :disabled="props.disabled"
                  v-model="conditions[index]"
                >
                  <template #operate>
                    <span class="rowitem-unit text-color-regular" v-if="getUnit(item)" style="margin-left: 10px">{{ getUnit(item) }}</span>
                  </template>
                </string-filter>
              </template>
              <template v-if="getDataType(item) === 'bool'">
                <bool-filter :operators="getOperators(item)" :index="index" v-model="conditions[index]" :disabled="props.disabled">
                  <template #operate>
                    <span class="rowitem-unit text-color-regular" v-if="getUnit(item)" style="margin-left: 10px">{{ getUnit(item) }}</span>
                  </template>
                </bool-filter>
              </template>
              <template v-if="getDataType(item) === 'int'">
                <int-filter
                  :sendEvent="props.sendEvent"
                  :inBI="isBI(item)"
                  :operators="getOperators(item)"
                  :index="index"
                  :disabled="props.disabled"
                  v-model="conditions[index]"
                >
                  <template #operate>
                    <span class="rowitem-unit text-color-regular" v-if="getUnit(item)" style="margin-left: 10px">{{ getUnit(item) }}</span>
                  </template>
                </int-filter>
              </template>
              <template v-if="getDataType(item) === 'date'">
                <date-filter
                  :operators="getOperators(item)"
                  :dateOptions="getDateOptions(item)"
                  :userDateOptions="getUserDateOptions(item)"
                  :index="index"
                  :disabled="props.disabled"
                  v-model="conditions[index]"
                >
                  <template #operate>
                    <span class="rowitem-unit" v-if="getUnit(item)" style="margin-left: 10px">{{ getUnit(item) }}</span>
                  </template>
                </date-filter>
              </template>
              <!-- 操作按钮 -->
              <div class="rowitem-btns">
                <el-popover v-if="getHint(item)" :width="300">
                  <template #reference>
                    <span class="rowitem-btn">?</span>
                  </template>
                  <div style="word-wrap: break-word; word-break: break-all; white-space: pre-wrap" v-html="formatText(getHint(item))"></div>
                </el-popover>
                <span class="rowitem-btn-line" v-if="getHint(item)"></span>
                <el-icon class="rowitem-btn" @click="delFilter(index)"><Close></Close></el-icon>
              </div>
            </div>
          </div>
        </div>
      </template>
    </andor-box>
    <el-button v-if="conditionsData.length" type="primary" link @click="addFilters">+ 添加条件</el-button>
  </el-form>
</template>

<script setup lang="ts">
import stringFilter from './components/stringFilter.vue'
import boolFilter from './components/boolFilter.vue'
import intFilter from './components/intFilter.vue'
import dateFilter from './components/dateFilter.vue'
import doubleFilter from './components/doubleFilter.vue'
import andorBox from '../AndOrBox/index.vue'

interface Props {
  type?: string
  propDates?: any
  propConditions: any
  propOperators: any
  propDatevals: any
  propUserDatevals?: any
  conditions: any
  operator: any
  sendEvent?: string
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  type: 'conditions',
  propDates: [],
  propConditions: [],
  propOperators: [],
  propDatevals: [],
  propUserDatevals: [],
  conditions: [],
  operator: 'and',
  sendEvent: '',
  disabled: false,
})

const emit = defineEmits<{
  (e: 'update:operator', data: any): void
  (e: 'update:conditions', data: any): void
  (e: 'registerValidation', data: any): void
}>()

const refList = ref([])
const childForm = ref(null)

const form = reactive({
  conditions: [],
})

const formRules = ref([])

//赋值ref
const setItemRef = (index) => {
  return (el) => {
    if (el) {
      refList.value[index] = el
    }
  }
}

// 营销类型
const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

// 根据类型返回筛选项
const conditionsData = computed(() => {
  let data = []
  if (props.type === 'dates') {
    data = props.propDates
  } else if (props.type === 'conditions') {
    data = props.propConditions
  }
  if (eventType.value === 2) {
    // 事件营销需要排除的下拉项
    const excludeItems = []
    return data.filter((item) => !excludeItems.includes(item.code))
  } else {
    return data
  }
})

const getDataType = (item) => {
  const findProp = conditionsData.value.find((item2) => item2.code === item.code)
  return findProp?.valType || ''
}

const isBI = (item) => {
  const findProp = conditionsData.value.find((item2) => item2.code === item.code)
  return findProp?.optionsInBI || false
}

const getOperators = (item) => {
  const findProp = conditionsData.value.find((item2) => item2.code === item.code)
  let operators = getOperatorsList(findProp?.valType, item.code)
  return operators
}

const getHint = (item) => {
  // 生日区间特殊处理
  if (item.code === '_birthday' && item.operator === 'relativeLater') {
    return '如果今天是1月1日，“3天内”指的是1月1日到1月3日'
  } else if (item.code === 'eventHoliday') {
    return `
    法定节假日：由国家法律规定的节假日以及连续的假期，如：端午（3天）、五一（5天）、国庆（7天）；
    非法定节假日：即法定节假日以外的休息日，如：周六、周日（不含调休日，如2023/10/7（周六）本应是休息日，实际调整为工作日）；
    非节假日：即工作日，如：周一至周五（不含调休日，如2023/9/29（周五）原本是工作日，实际调整为休息日）。
    `
  } else {
    const findProp = conditionsData.value.find((item2) => item2.code === item.code)
    return findProp?.hint || ''
  }
}

const getUnit = (item) => {
  const findProp = conditionsData.value.find((item2) => item2.code === item.code)
  return findProp?.unit || ''
}

const getDateOptions = (item) => {
  let d = props.propDatevals.filter((item2) => item2.showIn.includes(item.code))
  return d
}

const getUserDateOptions = (item) => {
  let d = props.propUserDatevals.filter((item2) => item2.showIn.includes(item.code))
  return d
}

const operator = computed({
  get() {
    return props.operator
  },
  set(value) {
    emit('update:operator', value)
  },
})

const conditions = computed({
  get() {
    return props.conditions
  },
  set(value) {
    emit('update:conditions', value)
  },
})

watch(
  () => conditions.value,
  () => {
    // 初始表单和表单校验
    form.conditions = props.conditions
    const rules = {}
    props.conditions.forEach((item, index) => {
      rules[`conditions.${index}.code`] = [
        {
          required: true,
          message: '请选择',
          trigger: 'change',
        },
      ]
      rules[`conditions.${index}.operator`] = [
        {
          required: true,
          message: '请选择',
          trigger: 'change',
        },
      ]
      rules[`conditions.${index}.values`] = [
        {
          type: 'array',
          required: true,
          message: ['relativeLater', 'inrange'].includes(item.operator) ? '请输入' : '请选择',
          trigger: ['change', 'blur'],
          validator: (rule, value, callback) => {
            if ((!value?.length || value.every((item) => item === '')) && ['date', 'int', 'string'].includes(getDataType(item))) {
              callback(new Error(rule.message))
            } else {
              callback()
            }
          },
        },
      ]
    })
    formRules.value = rules
  },
  {
    immediate: true,
    deep: true,
  }
)

const getItem = (findProp: any) => {
  let operators = getOperatorsList(findProp.valType, findProp.code)
  return {
    code: findProp.code,
    operator: operators[0] && operators[0].code,
    values: [],
    cycle: findProp.cycle || '',
    relativeState: findProp.relativeState || '',
  }
}

const addFilters = () => {
  let findProp = conditionsData.value[0]
  // 如果配置了第一项默认则每次新增取第一项,没有配置第一项则取下拉框的第一项
  if (conditions.value.length) {
    const tItem = conditionsData.value.find((item) => item.code === conditions.value[0].code)
    if (tItem) {
      findProp = tItem
    }
  }
  if (findProp) {
    conditions.value.push(getItem(findProp))
  } else {
    ElMessage.error('当前事件没有可选属性！')
  }
}

const changProp = (code: any, index: number) => {
  const findProp = conditionsData.value.find((item2) => item2.code === code)
  conditions.value[index] = getItem(findProp)
}

const delFilter = (index: number) => {
  if (props.disabled) return
  conditions.value.splice(index, 1)
}

const andSwitch = (command: string | number | object) => {
  if (props.disabled) return
  operator.value = command === 0 ? 'and' : 'or'
}

const getOperatorsList = (valType, code) => {
  if (props.type === 'dates') {
    return props.propOperators.filter((item) =>
      valType === 'date' ? item.valType === valType && item.code === 'relativedate' : item.valType === valType && (!item.showIn || item.showIn.includes(code))
    )
  } else if (props.type === 'conditions') {
    return props.propOperators.filter((item) => item.valType === valType && (!item.showIn || item.showIn.includes(code)))
  }
}

const validateForm = () => {
  return new Promise(async (resolve) => {
    try {
      const valid = await childForm.value?.validate()
      resolve(valid)
    } catch (e) {
      resolve(false)
    }
  })
}

const formatText = (text) => {
  if (text === '') return ''

  // 使用空格或制表符分隔文本
  const paragraphs = text.split(/[\t\s]+/)

  // 去除每个元素的前后空白，并包装在 <p> 标签中
  const formattedParagraphs = paragraphs.map((paragraph) => {
    return `<p>${paragraph.trim()}</p>`
  })

  // 将所有段落连接起来
  const formattedText = formattedParagraphs.join('')

  return formattedText
}

defineExpose({
  addFilters,
  validateForm,
})
</script>

<style lang="scss" scoped>
:deep(.condition-container) {
  .auto-width {
    min-width: 88px;
    width: auto !important;
    input {
      position: absolute;
    }
    .el-select__selection {
      gap: 0;
    }
    .el-select__selected-item {
      position: relative;
      top: initial;
      transform: none;
      line-height: 1;
    }
  }
  .rowitem {
    position: relative;
    &:not(:last-child) {
      padding-bottom: 5px;
    }
    .rowitem-inner {
      display: flex;
      flex-wrap: wrap;
      padding: 14px 14px 0;
      border-radius: 6px;
      &:hover {
        background: #f8f8f8;
        .rowitem-btns {
          display: flex;
        }
      }
    }
    .rowitem-btns {
      display: none;
      align-items: center;
      position: absolute;
      height: 20px;
      top: -10px;
      right: -10px;
      border: 1px solid #d9d9d9;
      border-radius: 10px;
      background: #fff;
      color: #999;
      font-size: 14px;
      white-space: nowrap;
      .rowitem-btn-line {
        height: 10px;
        width: 1px;
        background: #eee;
      }
      .rowitem-btn {
        min-width: 18px;
        line-height: 1;
        text-align: center;
        font-size: 12px;
        margin: 0;
        cursor: pointer;
      }
    }
    .el-form-item {
      &:not(:last-child) {
        margin-right: 10px;
      }
      margin-bottom: 15px;
    }
    > .el-icon {
      height: 32px;
      line-height: 32px;
      font-size: 16px;
      margin-left: 2px;
      cursor: pointer;
      display: inline-flex;
      align-items: center;
      color: var(--el-color-primary);
    }
  }
  .rowitem-unit {
    line-height: 32px;
    font-size: 14px;
  }
  .tag-ul {
    .tag-li {
      display: inline-block;
      vertical-align: top;
      min-width: 90px;
      max-width: 100%;
      line-height: 28px;
      min-height: 30px;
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
}

</style>