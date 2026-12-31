<template>
  <div class="date-range-picker">
    <el-date-picker
      v-model="localDateRange"
      type="daterange"
      range-separator="至"
      start-placeholder="开始日期"
      end-placeholder="结束日期"
      format="yyyy-MM-dd"
      value-format="yyyy-MM-dd"
      :picker-options="pickerOptions"
      style="width: 100%"
      @change="handleDateChange"
    />
  </div>
</template>

<script>
import { 
  getDefaultDateRange, 
  getRecent7DaysRange, 
  validateDateRange,
  autoCorrectDateRange,
  getDateRangeDescription
} from '@/utils/dateRange'

export default {
  name: 'DateRangePicker',
  props: {
    value: {
      type: Array,
      default: () => []
    },
    // 是否显示快速选择按钮
    showQuickSelect: {
      type: Boolean,
      default: true
    },
    // 默认时间范围类型：'month' (1个月) | 'week' (7天)
    defaultType: {
      type: String,
      default: 'month',
      validator: value => ['month', 'week'].includes(value)
    },
    // 是否自动修正超出限制的时间范围
    autoCorrect: {
      type: Boolean,
      default: true
    }
  },
  data() {
    return {
      localDateRange: [],
      quickSelectOptions: [
        { label: '最近7天', value: 'week', handler: getRecent7DaysRange },
        { label: '最近1个月', value: 'month', handler: getDefaultDateRange }
      ],
      pickerOptions: {
        disabledDate: (time) => {
          // 禁止选择未来的日期
          return time.getTime() > Date.now()
        },
        shortcuts: [
          {
            text: '最近7天',
            onClick(picker) {
              const end = new Date()
              const start = new Date()
              start.setDate(start.getDate() - 7)
              picker.$emit('pick', [start, end])
            }
          },
          {
            text: '最近1个月',
            onClick(picker) {
              const end = new Date()
              const start = new Date()
              start.setMonth(start.getMonth() - 1)
              picker.$emit('pick', [start, end])
            }
          },
        ]
      }
    }
  },
  watch: {
    value: {
      immediate: true,
      handler(newVal) {
        if (newVal && newVal.length === 2) {
          this.localDateRange = [...newVal]
        } else {
          this.initDefaultDateRange()
        }
      }
    }
  },
  mounted() {
    this.initDefaultDateRange()
  },
  methods: {
    /**
     * 初始化默认时间范围
     */
    initDefaultDateRange() {
 
      this.localDateRange = getDefaultDateRange()
      this.emitChange(this.localDateRange)
    },

    /**
     * 处理日期变化
     */
    handleDateChange(dateRange) {
      if (!dateRange || dateRange.length !== 2) {
        return
      }
      
      // 验证时间范围
      if (!validateDateRange(dateRange)) {
        this.$message.warning('时间范围不能超过2个月，已自动调整为默认范围')
        
        if (this.autoCorrect) {
          const correctedRange = autoCorrectDateRange(dateRange)
          this.localDateRange = correctedRange
          this.emitChange(correctedRange)
          return
        }
      }
      
      this.emitChange(dateRange)
    },

    /**
     * 处理快速选择
     */
    handleQuickSelect(item) {
      const dateRange = item.handler()
      this.localDateRange = dateRange
      this.emitChange(dateRange)
    },

    /**
     * 触发变更事件
     */
    emitChange(dateRange) {
      this.$emit('input', dateRange)
      this.$emit('change', dateRange)
      
      // 提供描述信息
      const description = getDateRangeDescription(dateRange)
      this.$emit('description-change', description)
    },

    /**
     * 获取时间范围参数（用于API请求）
     * 兼容现有API格式
     */
    getDateRangeParams(options = {}) {
      return getDateRangeParams(this.localDateRange, options)
    },

    /**
     * 验证当前时间范围
     */
    validate() {
      return validateDateRange(this.localDateRange)
    },

    /**
     * 重置为默认时间范围
     */
    reset() {
      this.initDefaultDateRange()
    }
  }
}
</script>

<style lang="scss" scoped>
.date-range-picker {
  .quick-select-buttons {
    margin-top: 8px;
    display: flex;
    gap: 12px;
    
    .el-button {
      padding: 0;
      font-size: 12px;
    }
  }
}
</style>