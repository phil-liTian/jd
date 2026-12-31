<template>
  <div class="datatimebox">
    <el-popover
      popper-class="datatime-popover thmemBottomMenu"
      placement="bottom-start"
      width="550"
      trigger="click"
      v-model:visible="datatimevisible"
      @before-enter="beforeshowDataTime"
    >
      <!-- 时间类型 -->
      <el-select class="selectModel" popper-class="thmemBottomMenu" :teleported="false" v-model="currenttime.mode" placeholder="请选择" @change="changeModel">
        <el-option v-for="item in dataOptions" :key="item.value" :label="item.label" :value="item.value"></el-option>
      </el-select>
      <!-- 固定时间 -->
      <absolutetime
        v-if="currenttime.mode == 'Absolute'"
        :currenttime="currenttime"
        :maxInterval="maxInterval"
        @timechange="timechange"
        @timecancel="timecancel"
        @timesubmit="timesubmit"
      />
      <!-- 相对时间 -->
      <relativetime
        v-if="currenttime.mode == 'Relative'"
        :currenttime="currenttime"
        :maxInterval="maxInterval"
        @timechange="timechange"
        @timecancel="timecancel"
        @timesubmit="timesubmit"
      />
      <!-- 节假日时间 -->
      <festivaltime
        v-if="['CustomFestival', 'StatutoryFestival'].includes(currenttime.mode)"
        :key="currenttime.mode"
        :currenttime="currenttime"
        @timechange="timechange"
      />

      <template #reference>
        <!-- 显示时间 -->
        <el-button v-if="proptimeidx > -1 && !showType" class="el-pop-btn" @click="timeClick" link :disabled="isdisabled">
          <span @mouseenter="datehover">{{ showdata }}</span>
          <i class="el-icon-arrow-down"></i>
          <div class="hoverTime" v-show="!ismobile && !datatimevisible && allFestivalName.length > 0">
            其中包括：
            <div v-for="(desc, descidx) in allFestivalName" :key="descidx" class="descitem">
              {{ desc.label }}
              <span>({{ desc.description }})</span>
            </div>
          </div>
        </el-button>
        <el-button
          v-if="proptimeidx == -1 || showType"
          class="all-time-btn"
          :disabled="isdisabled"
          :style="`width:${width}px`"
          style="min-width: 250px; justify-content: left"
          size="default"
        >
          <i class="iconfont iconriqi"></i>
          {{ showdata }}
          <i v-if="undefault" class="cleartimebtn iconfont iconguanbi" style="font-size: 14px" @click.stop="clearTime"></i>
        </el-button>
      </template>
    </el-popover>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted, onBeforeUnmount, inject } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import storGlobal from '@/stores/global'
import datejson from './datejson.js'
import datejs from './datetimejs.js'
import absolutetime from './absolutetime.vue'
import relativetime from './relativetime.vue'
import festivaltime from './festivaltime.vue'
const dayjs = inject('dayjs')
const globalStore = storGlobal()
const basicInfo = computed(() => globalStore.basicInfo)

const props = defineProps<{
  proptimeidx?: any
  propDate?: any
  datetype?: any
  datetypes?: any
  maxInterval?: any
  dateLimit?: any
  isdisabled?: any
  ismobile?: any
  showType?: any // 显示类型 0：没用icon 边框，1：有icon边框， 默认 0
  width?: any // 宽度
  undefault?: any // 没有默认值
}>()
const emit = defineEmits(['changeitem', 'timechange'])

const proptimeidx = computed(() => props.proptimeidx)

const datatimevisible = ref(false)
const showdata = ref('')
const currenttime = ref('')
const allFestivalName = ref('')
const dataOptions = ref([])

const init = () => {
  if (proptimeidx.value >= 0) {
    const copy = JSON.parse(JSON.stringify(props.propDate))
    if (copy.length) {
      currenttime.value = copy[proptimeidx.value]
      showdata.value = datejs.getshowdata({ dayjs, currenttime: currenttime.value })
    } else {
      showdata.value = '选择时间'
    }
  } else {
    if (!props.undefault) {
      currenttime.value = {
        dates: [],
        isCustomDatePeriod: false,
        mode: 'Absolute',
        unit: 'Week',
        value: 1,
      }
      let date = dayjs().subtract(14, 'days').format('YYYY-MM-DD') + ' ~ ' + dayjs().format('YYYY-MM-DD')
      showdata.value = date
    } else {
      showdata.value = ''
    }
  }
}
const beforeshowDataTime = () => {
  if (!props.propDate.length) {
    currenttime.value = {
      dates: [],
      isCustomDatePeriod: false,
      mode: 'Absolute',
      unit: 'Week',
      value: 1,
    }
  }
}
const changeitem = (i, item) => {
  emit('changeitem', i, item)
}
const timeClick = () => {
  changeModel(currenttime.value.mode)
}
const datehover = () => {
  if (!allFestivalName.value) {
    datejs.getDescription({ dayjs, currenttime: currenttime.value, allFestivalName: allFestivalName.value })
  }
}
const changeModel = (item) => {
  currenttime.value.mode = item
}
const timechange = (t) => {
  const getshowdate = datejs.getshowdata({ dayjs, currenttime: currenttime.value })
  let dates = [currenttime.value.start, currenttime.value.end]
  if (!datejs.checkInterval({ dayjs, maxInterval: props.maxInterval, dates })) {
    return
  }
  if (props.dateLimit && !isMonthLimit()) return
  showdata.value = getshowdate
  datatimevisible.value = false
  emit('timechange', t)
}
const timecancel = () => {
  datatimevisible.value = false
}
const timesubmit = () => {
  let getshowdate = datejs.getshowdata({ dayjs, currenttime: currenttime.value })
  if (props.dateLimit && !isMonthLimit()) return
  if (!getshowdate) {
    ElMessageBox.confirm('时间区间无效。', '提示', {
      confirmButtonText: '确定',
      showCancelButton: false,
      showClose: false,
      type: 'warning',
    })
      .then(() => {
        datatimevisible.value = true
      })
      .catch(() => {})
    return
  }
  if (!((currenttime.value && currenttime.value.start) || currenttime.value.mode == 'Relative')) {
    return
  }
  let dates = [currenttime.value.start, currenttime.value.end]
  if (!datejs.checkInterval({ dayjs, maxInterval: props.maxInterval, dates })) {
    return
  }
  showdata.value = getshowdate
  datejs.formattime(emit, currenttime.value)
  datatimevisible.value = false
}
const clearTime = () => {
  showdata.value = '选择时间'
  emit('timechange', '')
}

// 时间限制 dateLimit 时间是否在当前选择日期范围之前
const isMonthLimit = () => {
  const limitDate = dayjs().subtract(props.dateLimit, 'days').format('YYYY-MM-DD')
  const startdate = currenttime.value.start
  const isLimit = dayjs(limitDate).isSameOrBefore(dayjs(startdate))
  if (!isLimit) {
    ElMessage({
      message: `超出日期限制范围！当前模板限制距今不超过 ${props.dateLimit} 天`,
      type: 'error',
    })
  }
  return isLimit
}

onMounted(() => {
  dataOptions.value = props.datetype == 2 ? datejson.dataTypes2 : datejson.dataTypes1
  if (props.datetypes) {
    dataOptions.value = datejson.dataTypes1.filter((x) => props.datetypes.includes(x.value))
  }
  init()
})
defineExpose({ clearTime, timesubmit })
</script>
