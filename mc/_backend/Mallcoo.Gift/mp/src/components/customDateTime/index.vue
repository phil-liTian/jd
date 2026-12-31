<template>
  <div>
    <el-date-picker v-model="datebeginend" :value-format="cFormat" :type="cType" range-separator="至"
      start-placeholder="开始日期" end-placeholder="结束日期" :shortcuts="shortcuts" @change="datetimeChange"> </el-date-picker>
  </div>
</template>

<script setup>
import { ref, computed, watch, onMounted } from 'vue'
import { useAttrs } from 'vue'
import moment from 'moment'

const props = defineProps({
  modelValue: {
    type: Object,
    default: null,
  },
  beginKey: {
    type: String,
    default: null,
  },
  endKey: {
    type: String,
    default: null,
  },
  width: {
    type: Number,
    default: () => {
      return 280
    },
  },
  disabled: {
    type: Boolean,
    default: false,
  },
  cType: {
    type: String,
    default: 'daterange',
  },
  cFormat: {
    type: String,
    default: 'YYYY-MM-DD',
  },
  checkTime: {  //是否验证时间，默认验证一年
    type: Boolean,
    default: false,
  },
})

const attrs = useAttrs()

const emit = defineEmits(['update:modelValue'])

const datebeginend = ref([])
const shortcuts = ref([
  {
    text: '今天',
    value: () => {
      const end = new Date()
      const start = new Date()
      end.setTime(end.getTime() + 3600 * 1000 * 24)
      return [start, end]
    },
  },
  {
    text: '昨天',
    value: () => {
      const end = new Date()
      const start = new Date()
      start.setTime(start.getTime() - 3600 * 1000 * 24)
      return [start, end]
    },
  },
  {
    text: '近7天',
    value: () => {
      const end = new Date()
      const start = new Date()
      start.setTime(start.getTime() - 3600 * 1000 * 24 * 7)
      return [start, end]
    },
  },
  {
    text: '近30天',
    value: () => {
      const end = new Date()
      const start = new Date()
      start.setTime(start.getTime() - 3600 * 1000 * 24 * 30)
      return [start, end]
    },
  },
])

const datetimeChange = (val) => {
  console.log(props, "props")
  if (val) {
    if (Array.isArray(val)) {
      if (props.cFormat == 'YYYY-MM-DD') {
        if (props.checkTime) {
          console.log(val[0])
            console.log(val[1])
          if ((moment(val[1]).add(1, 'day')).isAfter(moment(val[0]).add(1, 'year'))) {
            ElMessage.error('开始时间和结束时间的时间差不能大于1年')
            val[0]=moment(val[1]).subtract(1, 'year').add(1, 'day').format('YYYY-MM-DD')
            console.log(val[0])
            datebeginend.value = [val[0], val[1]]
          }
        }
        if (val[0]) {
          props.modelValue[props.beginKey] = val[0] + " 00:00:00"
        }
        if (val[1]) {
          props.modelValue[props.endKey] = val[1] + " 00:00:00"
        }
      }
    } else {
      props.modelValue[props.beginKey] = val
      props.modelValue[props.endKey] = val
    }
  } else {
    props.modelValue[props.beginKey] = null
    props.modelValue[props.endKey] = null
  }
  emit('update:modelValue', props.modelValue)
}

onMounted(() => {
  if (props.modelValue && props.beginKey && props.endKey) {
    datetimeChange([props.modelValue[props.beginKey], props.modelValue[props.endKey]])
    datebeginend.value = [props.modelValue[props.beginKey], props.modelValue[props.endKey]]
  }
})
</script>

<style scoped lang="scss">
::v-deep .el-picker_custom {
  .el-picker-panel__body {
    height: 150px;
  }

  .el-range-separator {
    font-size: 13px !important;
    width: 4%;
  }
}
</style>
