<template>
  <div class="pushstatistic">
    <div class="push-main">
      <!-- 推送汇总 -->
      <div class="push-chart-item">
        <chartItem :key="chartkey" :chartdata="tableData" />
      </div>
    </div>
  </div>
</template>

<script>
import chartItem from './chartItem.vue'
import { postEarlyWarningDetails } from '@/api/subscrip.js'

export default {
  name: 'pushcomp',
  props: ['currow'],
  data() {
    return {
      dateValue: [],
      isfocus: false,
      slotval: 'day',
      slotoptions: [
        { value: 'day', label: '按天' },
        { value: 'month', label: '按月' },
        { value: 'year', label: '按年' },
      ],

      tableData: null,
      chartkey: 0,
      chartData: null,
    }
  },
  components: { chartItem },
  created() {
    this.init()
    this.getBadge()
  },
  methods: {
    init() {
      const start = this.moment()
        .subtract(14, 'days')
        .format('YYYY-MM-DD')
      const end = this.moment().format('YYYY-MM-DD')
      this.dateValue = [start, end]
    },
    async getBadge() {
      const params = {
        warningID: this.currow.id,
      }
      const res = await postEarlyWarningDetails(params)
      this.initdata(res.data)
    },
    initdata(d) {
      this.tableData = d.list
      this.chartkey++
    },
    blur() {
      this.isfocus = false
    },
    focus() {
      this.isfocus = !this.isfocus
    },
    dateChange() {
      this.getBadge()
    },
    slotChange() {
      this.getBadge()
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.pushstatistic {
  height: 100%;
  .push-top {
    padding: 0 10px;
    .push-datebox {
      display: inline-block;
      position: relative;
      ::v-deep .el-date-editor {
        width: 200px;
        padding-right: 20px;
        border: 0;
        cursor: pointer;
        i {
          display: none;
        }
        .el-range-input {
          flex-shrink: 0;
          width: 75px;
          color: #adb5bd;
        }
        .el-range-separator {
          flex-shrink: 0;
          width: 20px;
          padding: 0;
          color: #adb5bd;
        }
      }
      > i {
        height: 100%;
        position: absolute;
        right: 0;
        top: 0;
        padding-top: 8px;
        color: #adb5bd;
        pointer-events: none;
        text-align: right;
        cursor: pointer;
        &.el-icon-arrow-up {
          width: 100%;
          pointer-events: auto;
        }
      }
    }
    ::v-deep .el-select {
      width: 80px;
      border: none;
      .el-input {
        input {
          height: 20px;
          line-height: 20px;
          border: none;
          text-align: right;
        }
        .el-input__inner {
          color: #adb5bd !important;
          padding-right: 25px;
        }
        .el-input__suffix {
          top: 4px;
          .el-input__icon {
            width: 15px;
          }
        }
        &.is-focus {
          .el-input__suffix {
            top: -4px;
          }
        }
      }
    }
  }
  .push-main {
    height: calc(100% - 100px);
    overflow-y: auto;
    &::-webkit-scrollbar-thumb {
      background-color: rgba(0, 0, 0, 0.2);
    }
    .push-chart-item {
      margin: 10px 20px 20px;
      padding-top: 10px;
      border: 1px solid #ebeef5;
    }
  }
}
</style>
