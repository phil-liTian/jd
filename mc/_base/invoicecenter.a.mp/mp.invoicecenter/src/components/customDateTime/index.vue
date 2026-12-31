<template>
  <el-date-picker
    format="YYYY-MM-DD HH:mm:ss"
    v-model="datebeginend"
    @change="datetimeChange"
    type="datetimerange"
    range-separator="至"
    start-placeholder="开始日期"
    end-placeholder="结束日期"
    :style="`width:${width}`"
  >
  </el-date-picker>
</template>

<script>
import { parseTime } from '@/utils'
export default {
  name: 'custom-datetime',
  data() {
    return {
      datebeginend: null,
    }
  },
  computed: {
    datebeginendv2() {
      if (this.data) {
        if (this.data[this.beginKey]) {
          this.datebeginend = [this.data[this.beginKey], this.data[this.endKey]]
        } else {
          this.datebeginend = []
        }
        return [this.data[this.beginKey], this.data[this.endKey]]
      }
      return []
    },
  },
  watch: {
    datebeginendv2(newval, oldval) {},
    deep: true,
    immediate: true,
  },
  props: {
    data: {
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
        return 400
      },
    },
  },
  methods: {
    datetimeChange(val) {
      if (val) {
        this.data[this.beginKey] = parseTime(val[0])
        this.data[this.endKey] = parseTime(val[1])
      } else {
        this.data[this.beginKey] = null
        this.data[this.endKey] = null
      }
    },
    setVal(val) {
      this.datebeginend = val
    },
  },
}
</script>
<style scoped lang="scss">
.el-date-editor--datetimerange.el-input,
.el-date-editor--datetimerange.el-input__inner {
  width: auto !important;
}

:deep(.el-date-editor) {
  .el-range-input {
    font-size: 13px;
  }
  .el-range-separator {
    font-size: 13px !important;
    width: 4%;
  }
}
</style>
