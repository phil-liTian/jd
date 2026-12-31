<template>
  <div class="time-range-selector">
    <!-- 商品上下架时间 -->
    <h3>上下架时间</h3>
    <el-divider />
    
    <el-form-item label="上架时间：">
      <el-date-picker
        v-model="putawayTimeRange"
        type="datetimerange"
        value-format="YYYY-MM-DD HH:mm:ss"
        format="YYYY-MM-DD HH:mm:ss"
        range-separator="至"
        start-placeholder="开始时间"
        end-placeholder="结束时间"
        style="max-width: 400px"
        :disabled="disabled"
      />
      <el-col>
        <el-text type="info">设置商品上架时间，未设置则立即上架</el-text>
      </el-col>
    </el-form-item>
    
    <!-- 商品展示时间 -->
    <el-form-item label="展示时间：">
      <el-date-picker
        v-model="showTimeRange"
        type="datetimerange"
        value-format="YYYY-MM-DD HH:mm:ss"
        format="YYYY-MM-DD HH:mm:ss"
        range-separator="至"
        start-placeholder="开始时间"
        end-placeholder="结束时间"
        style="max-width: 400px"
        :disabled="disabled"
      />
      <el-col>
        <el-text type="info">设置商品在C端的展示时间，未设置则与上架时间一致</el-text>
      </el-col>
    </el-form-item>
    
    <!-- 抖音商品时间 -->
    <template v-if="isDouYin">
      <h3>抖音商品时间</h3>
      <el-divider />
      
      <el-form-item label="抖音商品时间类型：">
        <el-radio-group :model-value="tiktokTimeType" @update:model-value="emit('update:tiktokTimeType', $event)">
          <el-radio :value="1">永久有效</el-radio>
          <el-radio :value="2">指定时间段</el-radio>
        </el-radio-group>
      </el-form-item>
      
      <template v-if="tiktokTimeType === 2">
        <el-form-item label="开始时间：">
          <el-date-picker
            v-model="tiktokStartTime"
            type="datetime"
            value-format="YYYY-MM-DD HH:mm:ss"
            format="YYYY-MM-DD HH:mm:ss"
            placeholder="请选择开始时间"
            style="max-width: 400px"
            :disabled="disabled"
          />
        </el-form-item>
        
        <el-form-item label="结束时间：">
          <el-date-picker
            v-model="tiktokEndTime"
            type="datetime"
            value-format="YYYY-MM-DD HH:mm:ss"
            format="YYYY-MM-DD HH:mm:ss"
            placeholder="请选择结束时间"
            style="max-width: 400px"
            :disabled="disabled"
          />
        </el-form-item>
        
        <el-form-item label="有效天数：">
          <el-input-number 
            v-model="tiktokValidDay" 
            :min="0" 
            :precision="0"
            style="width: 200px"
            :disabled="disabled"
          />
          <el-col>
            <el-text type="info">设置抖音商品的有效天数</el-text>
          </el-col>
        </el-form-item>
      </template>
    </template>
  </div>
</template>

<script lang="ts" setup>
import { ref, watch, onMounted } from 'vue'
import dayjs from 'dayjs'

interface TimeRange {
  startTime: string
  endTime: string
}

interface Props {
  putawayTime?: TimeRange
  showTime?: TimeRange
  tiktokTimeType?: number
  tiktokStartTime?: string
  tiktokEndTime?: string
  tiktokValidDay?: number
  isDouYin?: boolean
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  tiktokTimeType: 1,
  isDouYin: false,
  disabled: false
})

const emit = defineEmits<{
  'update:putawayTime': [value: TimeRange]
  'update:showTime': [value: TimeRange]
  'update:tiktokTimeType': [value: number]
  'update:tiktokStartTime': [value: string]
  'update:tiktokEndTime': [value: string]
  'update:tiktokValidDay': [value: number]
}>()

const putawayTimeRange = ref<[Date, Date] | null>(null)
const showTimeRange = ref<[Date, Date] | null>(null)
const tiktokStartTime = ref<Date | null>(null)
const tiktokEndTime = ref<Date | null>(null)
const tiktokValidDay = ref<number | undefined>(undefined)

// 监听props变化
watch(() => props.putawayTime, (newVal) => {
  if (newVal && newVal.startTime && newVal.endTime) {
    putawayTimeRange.value = [dayjs(newVal.startTime).toDate(), dayjs(newVal.endTime).toDate()]
  }
}, { immediate: true })

watch(() => props.showTime, (newVal) => {
  if (newVal && newVal.startTime && newVal.endTime) {
    showTimeRange.value = [dayjs(newVal.startTime).toDate(), dayjs(newVal.endTime).toDate()]
  }
}, { immediate: true })

watch(() => props.tiktokStartTime, (newVal) => {
  if (newVal) {
    tiktokStartTime.value = dayjs(newVal).toDate()
  }
}, { immediate: true })

watch(() => props.tiktokEndTime, (newVal) => {
  if (newVal) {
    tiktokEndTime.value = dayjs(newVal).toDate()
  }
}, { immediate: true })

watch(() => props.tiktokValidDay, (newVal) => {
  tiktokValidDay.value = newVal
}, { immediate: true })

// 监听内部状态变化,触发更新事件
watch(putawayTimeRange, (newVal) => {
  if (newVal && newVal.length === 2) {
    emit('update:putawayTime', {
      startTime: dayjs(newVal[0]).format('YYYY-MM-DD HH:mm:ss'),
      endTime: dayjs(newVal[1]).format('YYYY-MM-DD HH:mm:ss')
    })
  }
})

watch(showTimeRange, (newVal) => {
  if (newVal && newVal.length === 2) {
    emit('update:showTime', {
      startTime: dayjs(newVal[0]).format('YYYY-MM-DD HH:mm:ss'),
      endTime: dayjs(newVal[1]).format('YYYY-MM-DD HH:mm:ss')
    })
  }
})

watch(tiktokStartTime, (newVal) => {
  if (newVal) {
    emit('update:tiktokStartTime', dayjs(newVal).format('YYYY-MM-DD HH:mm:ss'))
  }
})

watch(tiktokEndTime, (newVal) => {
  if (newVal) {
    emit('update:tiktokEndTime', dayjs(newVal).format('YYYY-MM-DD HH:mm:ss'))
  }
})

watch(tiktokValidDay, (newVal) => {
  emit('update:tiktokValidDay', newVal)
})

onMounted(() => {
  // 设置默认最小时间为当前时间
  const now = dayjs().format('YYYY-MM-DD HH:mm:ss')
})
</script>

<style scoped lang="scss">
.time-range-selector {
  h3 {
    font-size: 16px;
    font-weight: 600;
    margin: 20px 0 10px;
  }
}
</style>