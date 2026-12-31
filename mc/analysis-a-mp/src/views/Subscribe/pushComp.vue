<template>
  <div class="pushstatistic">
    <div class="push-top">
      <div class="push-datebox">
        <el-date-picker
          ref="datepickerref"
          v-model="dateValue"
          type="daterange"
          range-separator="-"
          prefix-icon=" "
          :editable="false"
          :clearable="false"
          size="small"
          format="yyyy-MM-dd"
          value-format="yyyy-MM-dd"
          start-placeholder="开始日期"
          end-placeholder="结束日期"
          @focus="focus"
          @blur="blur"
          @change="dateChange"
        >
        </el-date-picker>
        <i :class="{ 'el-icon-arrow-down': !isfocus, 'el-icon-arrow-up': isfocus }"></i>
      </div>
      <el-select v-model="slotval" popper-class="thmemBottomMenu" size="mini" @change="slotChange">
        <el-option v-for="t in slotoptions" :key="t.value" :label="t.label" :value="t.value"></el-option>
      </el-select>
    </div>
    <div class="push-main">
      <!-- 推送汇总 -->
      <div v-if="tableData" class="push-chart-item">
        <chartItem :key="chartkey" charttype="table" :chartdata="tableData" @refresh="refresh('table')" />
      </div>
      <!-- 短信 -->
      <div v-if="mobileData && mobileData.length > 0" class="push-chart-item">
        <chartItem :key="chartkey" charttype="mobile" :chartdata="mobileData" @refresh="refresh('mobile')" />
      </div>
      <!-- 邮箱 -->
      <div v-if="emailData && emailData.length > 0" class="push-chart-item">
        <chartItem :key="chartkey" charttype="email" :chartdata="emailData" @refresh="refresh('email')" />
      </div>
      <!-- 微信模板消息 -->
      <div v-if="weChatData && weChatData.length > 0" class="push-chart-item">
        <chartItem :key="chartkey" charttype="weChat" :chartdata="weChatData" @refresh="refresh('weChat')" />
      </div>
    </div>
  </div>
</template>

<script>
import chartItem from './chartItem.vue'
import { postSubscriptionbadge } from '@/api/subscrip.js'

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

      mobileData: [],
      emailData: [],
      weChatData: [],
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
        start: this.dateValue[0],
        end: this.dateValue[1],
        planID: this.currow.planID,
        group: this.slotval,
      }
      const res = await postSubscriptionbadge(params)
      this.initdata(res.data)
    },
    initdata(d) {
      this.tableData = d.summaries

      const mobile = d.pushResults.find(x => x.channel == 'Mobile')
      const email = d.pushResults.find(x => x.channel == 'Email')
      const weChat = d.pushResults.find(x => x.channel == 'WeChat')
      this.mobileData = mobile && mobile.pushResults
      this.emailData = email && email.pushResults
      this.weChatData = weChat && weChat.pushResults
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
    async refresh(item) {
      const params = {
        start: this.dateValue[0],
        end: this.dateValue[1],
        planID: this.currow.planID,
        group: this.slotval,
      }
      const res = await postSubscriptionbadge(params)
      const d = res.data
      if (item == 'table') {
        this.tableData = d.summaries
      }
      if (item == 'mobile') {
        const mobile = d.pushResults.find(x => x.channel == 'Mobile')
        this.mobileData = mobile && mobile.pushResults
      }
      if (item == 'email') {
        const email = d.pushResults.find(x => x.channel == 'Email')
        this.emailData = email && email.pushResults
      }
      if (item == 'weChat') {
        const weChat = d.pushResults.find(x => x.channel == 'WeChat')
        this.weChatData = weChat && weChat.pushResults
      }
      this.chartkey++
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
          color: #7b829e !important;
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
      height: 250px;
      border: 1px solid #e8ecf6;
    }
  }
}
</style>
