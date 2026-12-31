<template>
  <div v-if="customFirst[0]">
    <span>从</span>
    <el-date-picker
      v-model="customFirst[0].datetimeval"
      type="date"
      size="small"
      :teleported="false"
      placeholder="开始日期"
      value-format="YYYY-MM-DD"
      @change="customtimechange"
    ></el-date-picker>
    <span>至</span>
    <el-select popper-class="thmemBottomMenu" v-model="dateType" size="small" :teleported="false" placeholder="请选择" @change="customFirstChange">
      <el-option v-for="m in customFirst[1].passcustomopts" :key="m.value" :label="m.label" :value="m.value"></el-option>
    </el-select>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted, onBeforeUnmount, inject } from 'vue'
import datejson from '../datejson'
const dayjs = inject('dayjs')

const props = defineProps<{
  currenttime?: any
}>()
const emit = defineEmits(['changeitem', 'timecancel', 'timesubmit'])
const currenttime = computed(() => props.currenttime)
const dateType = ref('Day')
const customFirst = ref([])

const init = () => {
  const relative = currenttime.value.relative
  // 初始化 是否回显
  if (!relative || (relative.mode && relative.mode !== 'FromPastDayToLast') || relative.defines.length == 1) {
    customFirst.value = [
      {
        datetimeval: dayjs().subtract(14, 'days').format('YYYY-MM-DD'),
      },
      {
        passcustomopts: datejson.customDateSize,
      },
    ]
  } else {
    // 若是回显
    dateType.value = relative.unit
    if (relative.defines.length == 2) {
      customFirst.value = [
        {
          datetimeval: relative.defines[0].value,
        },
        {
          passcustomopts: datejson.customDateSize,
        },
      ]
      getCustomRelative()
    }
  }
}
const customtimechange = () => {
  exportcurrenttime()
}
// 第一种自定义
const customFirstChange = (item) => {
  exportcurrenttime()
}
const getCustomTime = () => {
  let relative = {
    mode: 'FromPastDayToLast',
    unit: dateType.value,
    defines: [
      {
        value: customFirst.value[0].datetimeval,
      },
      {
        unitValue: -1,
      },
    ],
  }
  currenttime.value.relative = relative
}
const getCustomRelative = () => {
  currenttime.value.unit = dateType.value
  currenttime.value.start = customFirst.value[0].datetimeval
  if (dateType.value === 'Year') {
    const lastdate = dayjs().subtract(1, 'year').format('YYYY') + '-12-31'
    currenttime.value.end = lastdate
  }
  if (dateType.value === 'Month') {
    const lastdate = dayjs().subtract(1, 'months').endOf('month').format('YYYY-MM-DD')
    currenttime.value.end = lastdate
  }
  if (dateType.value === 'Week') {
    const lastdate = dayjs().weekday(0).format('YYYY-MM-DD')

    currenttime.value.end = lastdate
  }
  if (dateType.value === 'Day') {
    const lastdate = dayjs().subtract(1, 'days').format('YYYY-MM-DD')
    currenttime.value.end = lastdate
  }
}

const exportcurrenttime = () => {
  getCustomRelative()
  getCustomTime()
}

onMounted(() => {
  init()
})
defineExpose({ exportcurrenttime })
</script>

<style lang="scss" scoped></style>
