<template>
  <div class="relative-list" v-if="isRange">
    <div class="item" :class="{ active: activeItem === index }" v-for="(item, index) in relativeDicts" @click="checkItem(item, index)">{{ item.label }}</div>
  </div>
  <div class="pass-item">
    <div class="pass-item-radio">
      <el-radio v-model="activeItem" :value="21" />
      <div>
        <div class="form-item" v-for="formItem in reForm1">
          <el-input v-model.number="formItem.unitValue" type="number" @input="changeRadioInput(21, formItem)" @blur="changeRadioInput(21, formItem)" :min="1" :max="999999" :maxlength="6" />
          <el-select v-model="formItem.dateType" placeholder="请选择" @change="changeRadio(21, formItem)">
            <el-option value="year" label="年" />
            <el-option value="month" label="月" />
            <el-option value="week" label="周" />
            <el-option value="day" label="日" />
            <!-- <el-option value="hour" label="小时" />
            <el-option value="minute" label="分钟" /> -->
          </el-select>
          <el-select v-model="formItem.type" placeholder="请选择" @change="changeRadio(21)">
            <el-option v-if="isPassTimeSelect" :value="-1" label="前" />
            <el-option :value="1" label="后" />
          </el-select>
          <span class="span-tip" v-if="['day', 'week', 'month', 'year'].includes(formItem.dateType)">的</span>
          <template v-if="formItem.dateType == 'day'">
            <el-time-picker v-model="formItem.specifyTime" format="HH:mm:ss" value-format="HH:mm:ss" disabled placeholder="任意时间点" @change="changeRadio(21)" />
          </template>
          <template v-if="formItem.dateType == 'week'">
            <el-select v-model="formItem.value" placeholder="请选择" @change="changeRadio(21)">
              <el-option v-for="item in weekDicts" :value="item.value" :label="item.label" />
            </el-select>
            <el-time-picker v-model="formItem.specifyTime" format="HH:mm:ss" value-format="HH:mm:ss" disabled placeholder="任意时间点" @change="changeRadio(21)" />
          </template>
          <template v-if="formItem.dateType == 'month'">
            <el-select v-model="formItem.value" placeholder="请选择" @change="changeRadio(21)" style="width: 100px">
              <el-option v-for="item in dayDicts" :value="item.value" :label="item.label" />
            </el-select>
            <el-time-picker v-model="formItem.specifyTime" format="HH:mm:ss" value-format="HH:mm:ss" disabled placeholder="任意时间点" @change="changeRadio(21)" />
          </template>
          <template v-if="formItem.dateType == 'year'">
            <el-select v-model="formItem.monthValue" placeholder="请选择" @change="changeRadio(21)">
              <el-option v-for="item in monthDicts" :value="item.value" :label="item.label" />
            </el-select>
            <el-select v-model="formItem.dayValue" placeholder="请选择" @change="changeRadio(21)" style="width: 100px">
              <el-option v-for="item in dayDicts" :value="item.value" :label="item.label" />
            </el-select>
            <el-time-picker v-model="formItem.specifyTime" format="HH:mm:ss" value-format="HH:mm:ss" disabled placeholder="任意时间点" @change="changeRadio(21)" />
          </template>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import relativeJS from './relativejs'
import staticdata from '../staticdata'

let props = defineProps<{
  opt?: object
  propItem?: any
}>()
const emit = defineEmits('change-datetime')

const isRange = props.opt?.isRange
const dateTimeType = props.opt?.dateTimeType
const isPassTimeSelect = props.opt?.isPassTimeSelect
const effectiveType = props.opt?.effectiveType

const hourMins = effectiveType == 'end' ? '23:59:59' : '00:00:00'

const relativeDicts = staticdata.relativeDicts.filter((x) => (isPassTimeSelect ? x : x.value >= 0))
const weekDicts = staticdata.weekDicts
const dayDicts = staticdata.dayDicts
const monthDicts = staticdata.monthDicts

const dateTimeValue = ref('')
const activeItem = ref(21)
const checkItem = (item, idx) => {
  activeItem.value = idx
  // dateTimeValue.value = relativeJS.getDateTimeValue({ item, dateTimeType })
  // emit('change-datetime', dateTimeValue.value)
}
const changeRadio = (idx, item?: any) => {
  activeItem.value = idx
  if (item && ['hour', 'minute'].includes(item.dateType)) {
    item.specifyTime = ''
  } else if (item && ['month', 'week'].includes(item.dateType)) {
    item.specifyTime = hourMins
    item.value = 0
  } else if (item && ['year'].includes(item.dateType)) {
    item.specifyTime = hourMins
    item.monthValue = 0
    item.dayValue = 0
  } else if (item && ['day'].includes(item.dateType)) {
    item.value = ''
  }
}
const changeRadioInput = (idx, item?: any) => {
  activeItem.value = idx
  if (item) {
    let v = Number(item.unitValue)
    if (isNaN(v) || v < 1) v = 1
    if (v > 999999) v = 999999
    item.unitValue = v
  }
}

const reForm1 = ref([
  {
    type: 1,
    unitValue: 1,
    dateType: 'day',
    value: '',
    monthValue: '',
    dayValue: '',
    specifyTime: hourMins
  }
])
if (isRange) {
  reForm1.value.push({
    type: 1,
    unitValue: 1,
    dateType: 'day',
    value: '',
    monthValue: '',
    dayValue: '',
    specifyTime: hourMins
  })
}

const init = () => {
  if (props.propItem) {
    const finddefine = props.propItem.defines && props.propItem.defines[0][0]
    if (finddefine && finddefine.specifyTime) {
      activeItem.value = 21

      props.propItem.defines[0].forEach((define, i) => {
        reForm1.value[i].type = define.unitValue > 0 ? 1 : -1
        reForm1.value[i].unitValue = define.unitValue > 0 ? define.unitValue : -define.unitValue

        if (define.unit == 'year') {
          if (define.value) {
            const splitarr = define.value.split('~')
            reForm1.value[i].monthValue = splitarr[0] || 0
            reForm1.value[i].dayValue = splitarr[1] || 0

            reForm1.value[i].dateType = define.unit || 'day'
            reForm1.value[i].specifyTime = define.specifyTime || hourMins
          } else {
          }
        } else {
          reForm1.value[i].value = typeof define.value == 'string' ? Number(define.value) : null
          reForm1.value[i].dateType = define.unit || 'day'
          reForm1.value[i].specifyTime = define.specifyTime || hourMins
        }
      })
    } else if (finddefine && !finddefine.specifyTime) {
      activeItem.value = relativeDicts.findIndex((item) => item.type == finddefine.unit && item.value == Math.abs(finddefine.unitValue)) || 0
      reForm1.value.forEach((x) => {
        x.unitValue = finddefine.unitValue || 1
        x.value = finddefine.value ?? null
        x.dateType = finddefine.unit || 'day'
      })
    }
  }
}

const exportParam = () => {
  if (activeItem.value < 20) {
    const findFastItem = relativeDicts[activeItem.value]
    const defines = [
      [
        {
          unit: findFastItem.type,
          unitValue: findFastItem.value
        }
      ]
    ]
    return defines
  } else {
    const defines = reForm1.value.map((x) => {
      let newvalue = x.value ?? null
      if (x.dateType == 'year') {
        newvalue = `${x.monthValue}~${x.dayValue}`
      }
      return [
        {
          unit: x.dateType,
          unitValue: x.type > 0 ? x.unitValue : -x.unitValue,
          value: newvalue,
          specifyTime: x.specifyTime ?? null
        }
      ]
    })
    return defines
  }
}

onMounted(() => {
  init()
})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.relative-list {
  display: flex;
  flex-wrap: wrap;
  .item {
    width: 100px;
    margin: 5px 5px;
    padding: 5px 0;
    border-radius: 3px;
    background: #f7f8fa;
    text-align: center;
    cursor: pointer;
    &.active,
    &:hover {
      background: #e4f2fd;
    }
  }
}
.pass-item {
  display: flex;
  .pass-item-radio {
    display: flex;
    margin: 10px 0;
    align-items: center;
    .el-radio {
      display: block;
      margin-right: 0;
      line-height: 30px;
    }
    .form-item {
      &:nth-of-type(2) {
        margin-top: 10px;
      }
    }
  }
  :deep(.el-select) {
    width: 76px;
    margin-right: 10px;
    .el-select__wrapper {
      padding: 4px 6px;
    }
  }
  :deep(.el-input) {
    width: 80px;
    margin-right: 10px;
    &.el-date-editor.el-date-editor--time {
      width: 140px !important;
    }
  }
  .span-tip {
    margin-right: 10px;
  }
}
</style>
