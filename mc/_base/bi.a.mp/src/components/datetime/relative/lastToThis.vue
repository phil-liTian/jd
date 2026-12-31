<template>
  <div v-if="customThird.length > 0">
    <div class="passcustom-item" v-for="(pass, passidx) in customThird" :key="passidx">
      <el-select class="thmemBottomMenu" v-model="passCustom" size="small" :teleported="false" placeholder="请选择" @change="passCustomChange">
        <el-option v-for="m in pass.passcustomopts" :key="m.value" :label="m.label" :value="m.value"></el-option>
      </el-select>
      <el-select
        class="thmemBottomMenu"
        v-model="pass.monthVal"
        v-if="passCustom == 'Year'"
        size="small"
        :teleported="false"
        placeholder="请选择"
        @change="passMonthChange(passidx)"
      >
        <el-option v-for="m in pass.months" :key="m.value" :label="m.label" :value="m.value"></el-option>
      </el-select>
      <el-select
        class="thmemBottomMenu"
        v-model="pass.dayVal"
        size="small"
        :teleported="false"
        placeholder="请选择"
        @change="passDayChange"
        :class="{ daoshu: pass.dayVal < 0 }"
      >
        <el-option v-for="m in pass.days" :key="m.value" :label="m.label" :value="m.value"></el-option>
      </el-select>
      <span v-if="passidx == 0">至</span>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted, onBeforeUnmount, inject } from 'vue'
import datejson from '../datejson'
import datejs from '../datetimejs.js'
const dayjs = inject('dayjs')

const props = defineProps<{
  currenttime?: any
}>()
const emit = defineEmits(['changeitem', 'timecancel', 'timesubmit'])
const currenttime = computed(() => props.currenttime)
const passCustom = ref('Year')
const customThird = ref([])

const init = () => {
  const relative = currenttime.value.relative
  let months = Array.apply(null, Array(12)).map((item, i) => {
    return {
      value: i + 1 + '',
      label: i + 1 + '月',
    }
  })
  let lastCurMon = dayjs().subtract(1, 'year').format('YYYY') + '-01'
  let curMon = dayjs().format('YYYY') + '-01'
  let lastCurDays = datejs.getMonDays({ dayjs, passCustom: passCustom.value, mon: lastCurMon })
  let curDays = datejs.getMonDays({ dayjs, passCustom: passCustom.value, mon: curMon })
  // 初始化 是否回显
  if (!relative || (relative.mode && relative.mode !== 'FromLastToThis') || relative.defines.length == 1) {
    customThird.value = [
      {
        passcustomopts: datejson.passcustomopts1,
        monthVal: '1',
        months: months,
        dayVal: '1',
        days: lastCurDays,
      },
      {
        passcustomopts: datejson.passcustomopts2,
        monthVal: '1',
        months: months,
        dayVal: '1',
        days: curDays,
      },
    ]
  } else {
    // 若是回显
    passCustom.value = relative.unit
    if (relative.defines.length == 2) {
      relative.defines.forEach((x) => {
        if (relative.unit == 'Year') {
          let valueSplit = x.value.split('-')
          let list = {
            monthVal: parseInt(valueSplit[0]),
            dayVal: parseInt(valueSplit[1]),
          }
          customThird.value.push(list)
        }
        if (['Month', 'Week'].includes(relative.unit)) {
          let list = {
            dayVal: x.value,
          }
          customThird.value.push(list)
        }
      })
      getCustomRelative()
    }
  }
}
const passCustomChange = (item) => {
  passCustom.value = item
  getCustomRelative('change')
  getCustomTime()
}
const passMonthChange = (idx) => {
  //切换月份 更新每月天数
  let monthval = customThird.value[idx].monthVal
  monthval = monthval >= 10 ? monthval : '0' + monthval
  let mon = ''
  if (idx == 0) {
    mon = dayjs().subtract(1, 'year').format('YYYY') + '-' + monthval
  } else {
    mon = dayjs().format('YYYY') + '-' + monthval
  }
  const dayslist = datejs.getMonDays({ dayjs, passCustom: passCustom.value, mon: mon })
  customThird.value[idx]['days'] = dayslist
  getCustomTime()
}
const passDayChange = () => {
  getCustomTime()
}
const getCustomTime = () => {
  let lastDayVal = String(customThird.value[0].dayVal)
  let curDayVal = String(customThird.value[1].dayVal)
  let relative = {
    mode: 'FromLastToThis',
    unit: passCustom.value == 'Day' ? 'Year' : passCustom.value,
  }
  if (passCustom.value == 'Year') {
    let curMon = String(customThird.value[0].monthVal)
    let lastMon = String(customThird.value[1].monthVal)

    lastDayVal = Number(lastDayVal) < 10 ? '0' + lastDayVal : lastDayVal
    curDayVal = Number(curDayVal) < 10 ? '0' + curDayVal : curDayVal
    curMon = curMon < 10 ? '0' + curMon : curMon
    lastMon = lastMon < 10 ? '0' + lastMon : lastMon
    relative.defines = [
      {
        unitValue: -1,
        value: curMon + '-' + lastDayVal,
      },
      {
        unitValue: 0,
        value: lastMon + '-' + curDayVal,
      },
    ]
  }
  if (passCustom.value == 'Month') {
    relative.defines = [
      {
        unitValue: -1,
        value: lastDayVal,
      },
      {
        unitValue: 0,
        value: curDayVal,
      },
    ]
  }
  if (passCustom.value == 'Week') {
    relative.defines = [
      {
        unitValue: -1,
        value: lastDayVal,
      },
      {
        unitValue: 0,
        value: curDayVal,
      },
    ]
  }
  if (passCustom.value == 'Day') {
    passCustom.value = 'Year'
    currenttime.value['unit'] = 'Year'
    relative.defines = [
      {
        unitValue: -1,
        value: '01-01',
      },
      {
        unitValue: 0,
        value: '01-01',
      },
    ]
  }
  currenttime.value.relative = relative
}
const getCustomRelative = (ischange?: any) => {
  currenttime.value.unit = passCustom.value
  currenttime.value.value = 0
  let time = datejs.getshowdata({ dayjs, currenttime: currenttime.value, nofrom: 'nofrom' }).split('~')
  if (passCustom.value == 'Year') {
    let months = Array.apply(null, Array(12)).map(function (item, i) {
      return {
        value: i + 1 + '',
        label: i + 1 + '月',
      }
    })
    let lastCurMon = dayjs().subtract(1, 'year').format('YYYY') + '-01'
    let curMon = dayjs().format('YYYY') + '-01'
    let lastCurDays = datejs.getMonDays({ dayjs, passCustom: passCustom.value, mon: lastCurMon })
    let curDays = datejs.getMonDays({ dayjs, passCustom: passCustom.value, mon: curMon })
    if (customThird.value.length == 2) {
      customThird.value = [
        {
          passcustomopts: datejson.passcustomopts1,
          monthVal: ischange ? '1' : String(customThird.value[0].monthVal),
          months: months,
          dayVal: ischange ? '1' : String(customThird.value[0].dayVal),
          days: lastCurDays,
        },
        {
          passcustomopts: datejson.passcustomopts2,
          monthVal: ischange ? '1' : String(customThird.value[1].monthVal),
          months: months,
          dayVal: ischange ? '1' : String(customThird.value[1].dayVal),
          days: curDays,
        },
      ]
    } else {
      customThird.value = [
        {
          passcustomopts: datejson.passcustomopts1,
          monthVal: '1',
          months: months,
          dayVal: '1',
          days: lastCurDays,
        },
        {
          passcustomopts: datejson.passcustomopts2,
          monthVal: '1',
          months: months,
          dayVal: '1',
          days: curDays,
        },
      ]
    }
    currenttime.value.start = ischange ? lastCurMon + '-01' : time[0]
    currenttime.value.end = ischange ? curMon + '-01' : time[1]
  } else if (passCustom.value == 'Month') {
    let curMon = dayjs().format('YYYY-MM')
    let lastCurMon = dayjs().subtract(1, 'months').format('YYYY-MM')
    let curDays = datejs.getMonDays({ dayjs, passCustom: passCustom.value, mon: curMon })
    let lastCurDays = datejs.getMonDays({ dayjs, passCustom: passCustom.value, mon: lastCurMon })
    if (customThird.value.length == 2) {
      customThird.value = [
        {
          passcustomopts: datejson.passcustomopts1,
          dayVal: ischange ? '1' : String(customThird.value[0].dayVal),
          days: lastCurDays,
        },
        {
          passcustomopts: datejson.passcustomopts2,
          dayVal: ischange ? '1' : String(customThird.value[1].dayVal),
          days: curDays,
        },
      ]
    }
    currenttime.value.start = lastCurMon + '-01'
    currenttime.value.end = curMon + '-01'
  } else if (passCustom.value == 'Week') {
    let nubs = ['一', '二', '三', '四', '五', '六']
    let weeks = Array.apply(null, Array(6)).map(function (item, i) {
      return {
        value: i + 1 + '',
        label: '周' + nubs[i],
      }
    })
    const sunday = { value: 0, label: '周日' }
    weeks.push(sunday)
    if (customThird.value.length == 2) {
      customThird.value = [
        {
          passcustomopts: datejson.passcustomopts1,
          dayVal: ischange ? '1' : String(customThird.value[0].dayVal),
          days: weeks,
        },
        {
          passcustomopts: datejson.passcustomopts2,
          dayVal: ischange ? '1' : String(customThird.value[1].dayVal),
          days: weeks,
        },
      ]
    }
    let lastCurDay = dayjs().weekday(-6).format('YYYY-MM-DD')
    let curDay = dayjs().weekday(1).format('YYYY-MM-DD')
    currenttime.value.start = ischange ? lastCurDay : time[0]
    currenttime.value.end = ischange ? curDay : time[1]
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
