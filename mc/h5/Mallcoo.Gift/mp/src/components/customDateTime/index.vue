<template>
  <div>
    <el-date-picker v-model="searchTime" :value-format="cFormat" :type="cType" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期" :shortcuts="shortcuts"> </el-date-picker>
  </div>
</template>

<script setup>
const props = defineProps({
  start: {
    type: String,
    default: '',
  },
  end: {
    type: String,
    default: '',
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
})

const emit = defineEmits(['update:start', 'update:end'])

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

const searchTime = computed({
  get() {
    if (props.start && props.end) {
      return [props.start, props.end]
    } else {
      return []
    }
  },
  set(value) {
    if (value?.length) {
      if (props.cFormat === 'YYYY-MM-DD') {
        emit('update:start', value[0] + ' 00:00:00')
        emit('update:end', value[1] + ' 00:00:00')
      } else {
        emit('update:start', value[0])
        emit('update:end', value[1])
      }
    } else {
      emit('update:start', '')
      emit('update:end', '')
    }
  },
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
