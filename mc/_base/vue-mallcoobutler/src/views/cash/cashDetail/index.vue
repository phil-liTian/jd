<template>
  <div class="salelist">
    <div class="topview"></div>
    <div class="saleitem firstmargin">
      <div class="jj-cellsnow jj-cells_form">
        <div class="jj-cell">
          <div class="jj-cell__hd topbar">
            <div class="imageicon">
              <img class="img" :src="ChannelAccountInfor.ChannelIcon" alt="" />
            </div>
            <label class="title1" :class="{ 'error-color': false }">{{ ChannelAccountInfor.ChannelName }}资金明细导出</label>
            <label class="title2" :class="{ 'error-color': false }">({{ ChannelAccountInfor.MchNo }})</label>
          </div>
        </div>
      </div>
      <div class="jj-cell">
        <div class="jj-cell__hd">
          <label class="jj-label font14">导出时间范围</label>
        </div>
        <div class="jj-cell__bd flexdis box_flex" @click="handleSelectTimeCategory">
          <div class="jj-text text-right box_flex">
            {{ timeCategoryName }}
          </div>
          <div class="jj-cell__arrow-right"></div>
        </div>
      </div>
      <div class="jj-cell" v-if="showTimeCategory">
        <div class="jj-cell__hd">
          <label class="jj-label font14">起始日期</label>
        </div>
        <div class="jj-cell__bd flexdis box_flex">
          <div
            id="datePickerStart"
            @click="handleSelectStartTime"
            class="jj-input text-right box_flex"
            :class="{
              placeholder: selectStartTime === ''
            }"
          >
            {{ selectStartTime ? selectStartTime : "请选择起始日期" }}
          </div>
          <div class="jj-cell__arrow-right"></div>
        </div>
      </div>
      <div class="jj-cell" v-if="showTimeCategory">
        <div class="jj-cell__hd">
          <label class="jj-label font14">结束日期</label>
        </div>
        <div class="jj-cell__bd flexdis box_flex">
          <div
            id="datePickerEnd"
            @click="handleSelectEndTime"
            class="jj-input text-right box_flex"
            :class="{
              placeholder: selectEndTime === ''
            }"
          >
            {{ selectEndTime ? selectEndTime : "请选择截止日期" }}
          </div>
          <div class="jj-cell__arrow-right"></div>
        </div>
      </div>
      <div class="jj-cellsnow jj-cells_form">
        <div class="jj-cell">
          <div class="jj-cell__hd">
            <label class="jj-label font14" :class="{ 'error-color': false }">接收邮箱</label>
          </div>
          <div class="jj-cell__bd box_flex">
            <input v-model.trim="email" placeholder="请填写交易明细接收邮箱" class="jj-input text-right box_flex" type="text" />
          </div>
        </div>
      </div>
      <div class="withdraw-info" v-if="ChannelAccountInfor.Extension">
        <div class="policy-rules-ul">
          <div class="policy-rules-li" v-for="(item, index) in ChannelAccountInfor.Extension" :key="index">
            {{ item }}
          </div>
        </div>
      </div>
      <div class="bottomBtn " :class="{ 'bottomBtn--gray': email == '' }" @click="createTradeExport">
        确认获取
      </div>
    </div>
    <div class="saleitem">
      <div class="detiallist">
        <div class="title">获取记录</div>
        <div class="listitem" v-for="(item, index) in recordeList" :key="index">
          <div class="topbox">
            <div class="timebox">
              <div class="dot"></div>
              <div class="time">{{ item.CreateTime }}</div>
            </div>

            <div class="status">{{ item.statusName }}</div>
          </div>
          <div class="detailbox">{{ item.Title }} 的资金明细</div>
          <div class="emailbox">接收邮箱 {{ item.Email }}</div>
        </div>

        <div class="loading-text" v-if="hasMore">加载中...</div>
        <div class="no-data-text" v-if="noData">暂无数据</div>
        <div class="no-more-text" v-if="isOver">—— 以上为全部 ——</div>
      </div>
    </div>
    <data-picker :range="timeCategory" rangeKey="name" @change="columnchange" :value="dataPickerValue" ref="timeCategoryPicker"></data-picker>
  </div>
</template>

<script>
import { showToast } from '@nutui/nutui'
import mixin from "../utils/mixin"
import DataPicker from "@/components/data-picker.vue"

import "weui"
import weui from "weui.js"

export default {
  mixins: [mixin],
  components: {
    "data-picker": DataPicker
  },
  data() {
    return {
      timeCategory: [],
      timeCategoryName: "",
      startTime: "",
      endTime: "",
      email: "",
      cid: "",
      ChannelAccountInfor: {},
      recordeList: [],
      showTimeCategory: false,
      selectStartTime: "",
      selectEndTime: "",
      seltectType: 2,
      listheight: "",
      dataPickerValue: [0],
      searchData: {
        PageIndex: 1,
        PageSize: 10
      },
      isLoading: true,
      hasMore: true,
      noData: false,
      isOver: false
    }
  },

  created() {
    this.cid = this.$route.query.cid
    this.email = isNullOrEmpty(getCookie("_withdrawlEmali")) ? "" : getCookie("_withdrawlEmali")
    this.getAccount()
    this.getTradeBillRecord()
  },
  destroyed() {
    window.removeEventListener("scroll", this.onReachBottom)
  },
  mounted() {
    window.addEventListener("scroll", this.onReachBottom, false)
  },
  methods: {
    handleSelectStartTime() {
      let { startTime, endTime, selectStartTime } = this
      weui.datePicker({
        start: startTime,
        end: endTime,
        defaultValue: selectStartTime.split("-"),
        onConfirm: (result) => {
          this.selectStartTime = result[0].value + "-" + formatNumber(result[1].value) + "-" + formatNumber(result[2].value)
        },
        id: "datePickerStart"
      })
    },
    handleSelectEndTime() {
      let { startTime, endTime, selectEndTime } = this
      weui.datePicker({
        start: startTime,
        end: endTime,
        defaultValue: selectEndTime.split("-"),
        onConfirm: (result) => {
          this.selectEndTime = result[0].value + "-" + formatNumber(result[1].value) + "-" + formatNumber(result[2].value)
        },
        id: "datePickerEnd"
      })
    },
    columnchange(e) {
      if (!e) return
      let { value } = e.detail
      this.dataPickerValue = value
      if (value && value.length > 0) {
        this.timeCategoryName = this.timeCategory[value[0]] ? this.timeCategory[value[0]].name : ""
        if (value[0] == this.timeCategory.length - 1) {
          this.showTimeCategory = true
          this.seltectType = 1
        } else {
          this.showTimeCategory = false
          this.seltectType = 2
        }
      } else {
        this.showTimeCategory = false
        this.seltectType = 2
        this.timeCategoryName = this.timeCategory[this.timeCategory.length - 2].name
      }
    },
    handleSelectTimeCategory() {
      setTimeout(() => {
        this.$refs.timeCategoryPicker.show()
      }, 300)
    },
    async getAccount() {
      let res = await channelAccountInfoQuery({
        Channel: this.$route.query.cid
      })
      if (res.Code == 1) {
        const result = res.Data
        result.ChannelAccountData.forEach((item) => {
          item.ChannelIcon = formatImgUrl(item.IconUrl, 60, 60, 1, 100, "_raw")
        })
        this.serverTime = result.ServiceTimestamp
        this.ChannelAccountInfor = result.ChannelAccountData[0]
        //为当前服务器时间 减一个月1天
        var dateArray = []
        for (var i = 12; i > 0; i--) {
          const pushdate = dateFormat(
            this.addDate(dateFormat(this.addDate(result.ServiceTimestamp * 1000, -1, 0), "yyyy-MM-dd"), -i, 1),
            "yyyy-MM"
          )
          if (this.dateComparare(pushdate, "2020-08")) {
            dateArray.push({ name: pushdate })
          }
        }
        const timecnow = dateFormat(this.addDate(dateFormat(this.addDate(result.ServiceTimestamp * 1000, -1, 0), "yyyy-MM-dd"), -1, 1), "yyyy-MM")
        // 起始日期为当前时间 减去 一年 再减去2天
        this.startTime = dateFormat(
          this.addDate(dateFormat(this.addDate(result.ServiceTimestamp * 1000, -1, 2), "yyyy-MM-dd"), -2, 0),
          "yyyy-MM-dd"
        )
        this.endTime = dateFormat(this.addDate(result.ServiceTimestamp * 1000, -2, 0), "yyyy-MM-dd")
        this.startTime = this.dateComparare(this.startTime, "2020-08-01") ? this.startTime : "2020-08-01"
        // this.timeCategory.push({ name: timecnow })
        this.timeCategory = dateArray
        this.timeCategory.push({ name: "自定义时间段" })
        this.timeCategoryName = this.timeCategory[this.timeCategory.length - 2].name
        this.dataPickerValue = [this.timeCategory.length - 2]
        this.selectStartTime = this.dateComparare(this.startTime, "2020-08-01") ? this.startTime : "2020-08-01"
        this.selectEndTime = this.endTime
      }
    },

    async getTradeBillRecord(first = true) {
      if (first) {
        this.searchData.PageIndex = 1
        this.recordeList = []
        this.hasMore = true
        this.noData = false
        this.isOver = false
      }

      let res = await getBillAcquireRecord(
        {
          Channel: this.$route.query.cid,
          PageIndex: this.searchData.PageIndex,
          PageSize: this.searchData.PageSize
        }
       )

      if (res.Code == 1) {
        this.isLoading = false
        let result = res.Data
        if (isNullOrEmpty(result.BillAcquireRecords) && this.searchData.PageIndex == 1) {
          this.hasMore = false
          this.noData = true
          return
        }
        if (!isNullOrEmpty(result.BillAcquireRecords)) {
          result.BillAcquireRecords.forEach((item) => {
            item.CreateTime = dateFormat(item.CreateTime, "yyyy-MM-dd HH:mm")
            item.statusName = item.Status == 3 ? "已发送" : "发送中"
          })
          this.recordeList = this.recordeList.concat(result.BillAcquireRecords)
          if (result.BillAcquireRecords.length < this.searchData.PageSize) {
            this.hasMore = false
            this.isOver = true
          } else {
            this.hasMore = true
            this.searchData.PageIndex++
          }
        } else {
          this.hasMore = false
          this.isOver = true
        }
      } else {
        if (isNullOrEmpty(this.recordeList) && this.searchData.PageIndex == 1) {
          this.noData = true
          this.hasMore = false
        }
      }
    },

    async createTradeExport() {
      if (isNullOrEmpty(this.email)) {
        showToast.test("请填写资金明细接收邮箱")
        return
      }
      if (!isEmail(this.email)) {
        showToast.test("请填写正确的资金明细接收邮箱")
        return
      }
      const dataParameters = {
        Channel: this.cid,
        TimeRangeType: this.seltectType,
        Email: this.email,
        Type: 2 // 新增类型
      }
      setCookie("_withdrawlEmali", this.email)
      if (this.seltectType == 1) {
        if (this.dateComparare(this.selectStartTime, this.selectEndTime)) {
          showToast.test("起始时期须小于结束时期")
          return
        }
        dataParameters.BeginTime = this.selectStartTime
        dataParameters.EndTime = this.selectEndTime
      } else {
        dataParameters.MonthTime = this.timeCategoryName
      }

      let res = await createBillExportTask(dataParameters)
      if (res.Code == 1) {
        showToast.test("获取成功")
        this.getTradeBillRecord()
      } else {
        showToast.test(res.Message)
      }
    },

    addDate(date, days, type) {
      // type = 0 为天 =1 为月 =2 为年
      const d = new Date(date)
      let m = 0
      let y = 0
      let day = 0
      if (type == 0) {
        d.setDate(d.getDate() + days)
      } else if (type == 1) {
        d.setMonth(d.getMonth() + days)
      } else {
        d.setFullYear(d.getFullYear() + days)
      }
      y = d.getFullYear()
      m = d.getMonth() + 1
      day = d.getDate()

      return `${y}-${m}-${day}`
    },
    dateComparare(dateStr, compareDate) {
      const nowdate = new Date(dateStr).getTime()
      const limitdate = new Date(compareDate).getTime()
      if (nowdate >= limitdate) {
        return true
      } else {
        return false
      }
    },
    onReachBottom() {
      onReachBottom(() => {
        if (this.hasMore && !this.isLoading) {
          this.isLoading = true
          this.getTradeBillRecord(false)
        }
      })
    }
  }
}
</script>

<style lang="scss" scoped>
.imageicon {
  width: 26px;
  height: 26px;
  border-radius: 4px;
  .img {
    height: 100%;
    object-fit: contain;
  }
}
.salelist {
  background: #fff;
  .topview {
    background: $btn-bg;
    height: 64px;
  }
  .saleitem {
    border-radius: 10px;
    background: #fff;
    box-shadow: 0 0 20px 0 rgba(204, 204, 204, 0.3);
    margin: 0px 10px 12px 10px;
    display: flex;
    flex-direction: column;
    .withdraw-info {
      font-size: 12px;
      padding: 0 12px 12px;
      .policy-rules-ul {
        padding: 7px 8px;
        border-radius: 8px;
        color: #999999;
        background: rgba(#f8f8f8, 1);
        margin-top: 10px;
        line-height: 1.5;
        .policy-rules-li {
          &:before {
            content: "·";
            font-size: 12px;
            font-weight: 1000;
            color: #999;
          }
        }
      }
    }
    .detiallist {
      .title {
        color: #333;
        font-size: 16px;
        padding: 18px 0 15px 15px;
        font-weight: bold;
      }
      .listitem {
        position: relative;
        padding: 11px 0 11px 15px;
        display: flex;
        flex-direction: column;
        &::before {
          content: "";
          position: absolute;
          top: 0;
          left: 15px;
          right: 15px;
          height: 1px;
          background-color: rgba(0, 0, 0, 0.1);
          -webkit-transform-origin: 0 0;
          transform-origin: 0 0;
          -webkit-transform: scaleY(0.5);
          transform: scaleY(0.5);
          z-index: 2;
        }
        .topbox {
          padding-right: 11px;
          line-height: 22px;
          display: flex;
          justify-content: space-between;
          .timebox {
            display: flex;
            .dot {
              background: #409eff;
              width: 6px;
              height: 6px;
              border-radius: 3px;
              margin-top: 8px;
              margin-right: 6px;
            }
            .time {
              color: #534e4e;
              font-size: 12px;
            }
          }
          .status {
            font-size: 12px;
            color: #3aa0ff;
          }
        }
        .detailbox {
          font-size: 14px;
          color: #534e4e;
          line-height: 20px;
          margin-left: 10px;
        }
        .emailbox {
          font-size: 12px;
          color: #534e4e;
          line-height: 20px;
          margin-left: 10px;
        }
      }
    }
  }
  .firstmargin {
    margin-top: -32px;
  }
  .bottomBtn {
    background: $btn-bg;
    display: flex;
    height: 40px;
    width: 90%;
    border-radius: 40px;
    justify-content: center;
    font-size: 14px;
    color: #fff;
    line-height: 40px;
    &--gray {
      background: #dcdfe6;
    }

    margin: 14px;
  }
  .topbar {
    display: flex;
    justify-content: flex-start;
  }
  .flexdis {
    display: flex;
  }
  .title1 {
    margin-left: 12px;
    font: 14px;
    color: #333;
    padding-top: 4px;
  }
  .title2 {
    margin-left: 12px;
    font: 12px;
    color: #999;
    padding-top: 4px;
  }
  .jj-cellsnow {
    position: relative;
    line-height: 1.41176471;
    overflow: hidden;
    font-size: 14px;
  }
  .jj-cells_form .jj-cell__bd {
    display: flex;
  }
  .jj-cell {
    position: relative;
    display: flex;
    align-items: center;
    padding: 15px 12px;
    &::before {
      content: "";
      position: absolute;
      top: 0;
      left: 0;
      right: 0;
      height: 1px;
      background-color: rgba(#000, 0.1);
      transform-origin: 0 0;
      transform: scaleY(0.5);
      z-index: 2;
    }
    &.bt0 {
      &::before {
        display: none;
      }
    }
  }
  .font14 {
    font-size: 14px;
  }
  .jj-input {
    background-color: transparent;
    font-size: inherit;
    height: 1.41176471em;
    line-height: 1.41176471;
    border: 0;
    outline: 0 none;
  }
  .text-right {
    text-align: right;
  }
  .jj-cell__arrow-right {
    width: 8px;
    height: 8px;
    border-width: 1px 1px 0 0;
    border-style: solid;
    border-color: #555;
    transform: rotate(45deg);
    align-self: center;
    margin-left: 5px;
  }
}
</style>
