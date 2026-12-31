<template>
  <div class="timeList">
    <ul class="dis_flex">
      <li v-for="item in datejson.absoluteListData" @click="changekList(item)" :class="{ current: currentidx == item.value }" :key="item.value">
        <div class="passTime" v-if="item.value == 9">
          {{ item.label }}
          <el-input size="small" v-model.number="passVal" @change="passValChange"></el-input>
          <el-select class="thmemBottomMenu" v-model="timeunit" :teleported="false" size="small" placeholder="请选择" @change="passUnitChange">
            <el-option v-for="m in datejson.timeunits" :key="m.value" :label="m.label" :value="m.value"></el-option>
          </el-select>
        </div>
        <div class="date-editor dis_flex_center" v-else-if="item.value == 11">
          <label>自定义</label>
          <el-date-picker
            v-model="customtime[0]"
            type="date"
            placeholder="开始日期"
            value-format="YYYY-MM-DD"
            :picker-options="pickerOption[0]"
            :teleported="false"
            @change="customtimechange"
          ></el-date-picker>
          <span>-</span>
          <el-date-picker
            v-model="customtime[1]"
            type="date"
            placeholder="结束日期"
            value-format="YYYY-MM-DD"
            :picker-options="pickerOption[1]"
            :teleported="false"
            @change="customtimechange"
          ></el-date-picker>
        </div>
        <div v-else>{{ item.label }}</div>
      </li>
    </ul>
    <div class="foot-btns" v-show="currentidx == 9 || currentidx == 11">
      <el-button class="cancel" @click="cancel">取消</el-button>
      <el-button type="primary" @click="submitTime">确定</el-button>
    </div>
  </div>
</template>
<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted, onBeforeUnmount, inject } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import datejson from './datejson'
import datejs from './datetimejs.js'
const dayjs = inject('dayjs')

const props = defineProps<{
  currenttime?: any
  maxInterval?: any
}>()
const emit = defineEmits(['changeitem', 'timecancel', 'timesubmit'])
const currenttime = computed(() => props.currenttime)

const currentidx = ref()
const timeunit = ref('Day')
const passVal = ref(1)
const passCustom = ref('Year')
const customtime: any = ref([])
const pickerOption: any = ref([])

const init = () => {
  customtime.value = [currenttime.value.start, currenttime.value.end]
  pickerOption.value = [
    {
      disabledDate(time) {
        return time.getTime() >= new Date(customtime.value[1]).getTime()
      },
    },
    {
      disabledDate(time) {
        return time.getTime() < new Date(customtime.value[0]).getTime() - 24 * 60 * 60 * 1000
      },
    },
  ]
}
const changekList = (item) => {
  currentidx.value = item.value
  datejs.checkList({
    emit,
    dayjs,
    currentidx: currentidx.value,
    currenttime: currenttime.value,
    customtime: customtime.value,
    timeunit: timeunit.value,
    passVal: passVal.value,
    item,
  })
}
const changeitem = (i, item) => {
  emit('changeitem', i, item)
}
const passValChange = () => {
  datejs.getPassData({ dayjs, timeunit: timeunit.value, passVal: passVal.value, currenttime: currenttime.value })
}
const passUnitChange = () => {
  currentidx.value = 9
  datejs.getPassData({ dayjs, timeunit: timeunit.value, passVal: passVal.value, currenttime: currenttime.value })
}

const customtimechange = () => {
  currenttime.value.start = customtime.value[0]
  currenttime.value.end = customtime.value[1]
}

const cancel = () => {
  emit('timecancel')
}
const submitTime = () => {
  if (currenttime.value.mode === 'Absolute' && (!currenttime.value.start || !currenttime.value.end)) {
    ElMessage({
      message: '时间区间不完整',
      type: 'error',
    })
    return
  }
  emit('timesubmit')
}

onMounted(() => {
  init()
})
</script>
