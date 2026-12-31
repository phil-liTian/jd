<template>
  <div class="absolute-list" v-if="isRange">
    <div class="item" :class="{ active: activeItem === index }" v-for="(item, index) in absoluteDicts" @click="checkItem(item, index)">{{ item.label }}</div>
  </div>
  <!-- 日期时间选择 -->
  <div class="date-box">
    <label>自定义：</label>
    <el-date-picker v-if="dateTimeType == 'date' && !isRange" v-model="dateTimeValue" type="date" placeholder="选择日期" format="YYYY-MM-DD" value-format="YYYY-MM-DD" @change="changedate" :disabled-date="disabledDate"> </el-date-picker>
    <el-date-picker
      v-if="dateTimeType == 'date' && isRange"
      v-model="dateTimeValue"
      type="daterange"
      range-separator="至"
      start-placeholder="开始日期"
      end-placeholder="结束日期"
      format="YYYY-MM-DD"
      value-format="YYYY-MM-DD"
      @change="changedate"
      :disabled-date="disabledDate"
    >
    </el-date-picker>
    <el-date-picker
      v-if="dateTimeType == 'datetime' && !isRange"
      v-model="dateTimeValue"
      type="datetime"
      placeholder="选择日期时间"
      format="YYYY-MM-DD HH:mm:ss"
      value-format="YYYY-MM-DD HH:mm:ss"
      @change="changedate"
      :disabled-date="disabledDate"
      :default-time="getDefaultTime()"
    ></el-date-picker>
    <el-date-picker
      v-if="dateTimeType == 'datetime' && isRange"
      v-model="dateTimeValue"
      type="datetimerange"
      range-separator="至"
      start-placeholder="开始日期"
      end-placeholder="结束日期"
      format="YYYY-MM-DD HH:mm:ss"
      value-format="YYYY-MM-DD HH:mm:ss"
      @change="changedate"
      :disabled-date="disabledDate"
      :default-time="getDefaultTimeRange()"
    ></el-date-picker>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import absoluteJS from './absolutejs'
import staticdata from '../staticdata'

let props = defineProps<{
  propItem?: any
  opt?: object
}>()
const emit = defineEmits('change-datetime')

const isRange = props.opt?.isRange
const dateTimeType = props.opt?.dateTimeType
const isPassTimeSelect = props.opt?.isPassTimeSelect
const effectiveType = props.opt?.effectiveType

const absoluteDicts = staticdata.absoluteDicts.filter((x) => (isPassTimeSelect ? x : x.value >= 0))

// 根据 effectiveType 获取默认时间
const getDefaultTime = () => {
  if (effectiveType === 'end') {
    return new Date(2000, 1, 1, 23, 59, 59) // 23:59:59，与相对分支保持一致
  }
  return new Date(2000, 1, 1, 0, 0, 0) // 00:00:00
}

// 根据 effectiveType 获取默认时间范围
const getDefaultTimeRange = () => {
  const endTime = new Date(2000, 1, 1, 23, 59, 59) // 23:59:59，与相对分支保持一致
  const startTime = new Date(2000, 1, 1, 0, 0, 0) // 00:00:00

  if (effectiveType === 'end') {
    return [endTime, endTime]
  }
  return [startTime, startTime]
}

const dateTimeValue = ref('')
const init = () => {
  if (props.propItem) {
    dateTimeValue.value = props.propItem
  }
}

// 禁用过去日期的函数
const disabledDate = (date) => {
  if (!isPassTimeSelect) {
    // 禁止选择过去的时间
    return date.getTime() < new Date().getTime() - 24 * 60 * 60 * 1000
  }
  return false
}

const activeItem = ref('')
const checkItem = (item, idx) => {
  activeItem.value = idx
  dateTimeValue.value = absoluteJS.getDateTimeValue({ item, dateTimeType })
  // emit('change-datetime', dateTimeValue.value)
}
const changedate = (item) => {
  // emit('change-datetime', item)
}

const exportParam = () => {
  return dateTimeValue.value
}

onMounted(() => {
  init()
})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.absolute-list {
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
.date-box {
  margin-top: 10px;
}
</style>
