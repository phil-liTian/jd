<template>
  <view>
    <mc-head backdelta="1" homeurl="123" backgroundValue="rgba(255,255,255,0)" capsuletype="tint"></mc-head>
    <view :style="wrapStyle">
      <view class="infor" id="box1">
        <view class="infor-tit"> 推广收益</view>
        <view class="infor-income"> <view class="infor-money">￥</view>{{ allIncome }} </view>
        <view class="infor-infor">推广收入不代表最终结算收益，取决于订单退款、售后等因素</view>
      </view>
      <view class="bgbox" id="box">
        <view class="selectbox">
          <picker mode="date" fields="month" :end="endtime" @change="changedate" :value="timedata.timeDes">
            <view class="timepicker">{{ timedata.timeDesName }}</view>
          </picker>
          <view class="arrow"></view>
        </view>
        <view class="income"
          >收入<view class="money1">￥</view><view class="money">{{ totalIncome }}</view></view
        >
      </view>
      <scroll-view id="box2" scroll-y="true" :style="'height:' + scrollDataHeight + 'px;'" class="income-list" @scrolltolower="loadMore">
        <view v-for="(item, index) in listdata" :key="index" class="item">
          <view class="time">{{ item.CreateTimeNew }}</view>
          <view class="detailbox">
            <view class="income-status income-status--fail" v-if="item.DOrderDetailType === 2">-{{ item.Amount }}</view>
            <view class="inforfail income-status--fail font10" v-if="item.DOrderDetailType === 2">用户退款</view>
            <view class="income-status income-status--suc" v-if="item.DOrderDetailType === 1">+{{ item.Amount }}</view>
          </view>
        </view>

        <view class="loadnew" id="loadmsg">
          {{ loadmsg }}
        </view>
        <view class="datanone" :style="'display:' + dataNone + ';'">
          <view class="inner">
            <image src="https://i1.mallcoo.cn/sp_mall/66r5l602-ced3-4af4-a48e-4c576a9d6717.png" style="width: 160rpx; height: 160rpx"></image>
            <view class="state font16">暂无收入</view>
          </view>
        </view>
      </scroll-view>
    </view>
  </view>
</template>
<script>
  export default {
    data() {
      return {
        endtime: '',
        timedata: {
          timeDesName: '',
          timeDes: '',
        },
        listdata: [],
        pi: 1,
        ps: 10,
        loadmsg: '加载中',
        loading: false,
        //加载状态
        dataNone: 'none',
        m_loadlist: true,
        //是否加载列表，如果列表已到达尾部，不需要再加载
        totalIncome: 0,
        //总收入
        allIncome: 0,
        scrollDataHeight: 0,
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const nowdata = new Date()
      const months = nowdata.getMonth() + 1
      this.timedata = {
        year: nowdata.getFullYear(),
        month: months,
        timeDesName: `${nowdata.getFullYear()}年${months}月`,
        timeDes: `${nowdata.getFullYear()}-${months}`,
      }
      this.endtime = this.timedata.timeDesName
      this.getlist(true)
      this.getListHeight()
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return this.shareData
    },
    methods: {
      changedate(e) {
        const value = e.detail.value
        const years = value.split('-')[0]
        const months = value.split('-')[1]
        this.timedata.timeDesName = `${years}年${months}月`
        this.timedata.timeDes = `${years}-${months}`
        this.timedata.year = years
        this.timedata.month = months
        if (!this.$common.isNullOrEmpty(value)) {
          this.pi = 1
          this.listdata = []
          this.loadmsg = '加载中'
          this.loading = false
          //加载状态
          this.dataNone = 'none'
          this.m_loadlist = true
          this.getlist(true)
        }
      },
      getListHeight() {
        uni
          .createSelectorQuery()
          .in(this)
          .select('#box')
          .boundingClientRect((rect) => {
            this.scrollDataHeight = this.scrollDataHeight - (rect.top + rect.height)
          })
          .exec()
      },

      async getlist(first) {
        //first:是否初次加载
        if (!this.m_loadlist) {
          return
        }
        const postData = {
          _mid: this.$store.getters.mid,
          pi: this.pi,
          ps: this.ps,
          year: this.timedata.year,
          month: this.timedata.month,
        }
        this.loading = true
        const res = await this.$axios({ url: `api/shopping/Distribution/DOrderDetailList?_mid=${this.$store.getters.mid}&pi=${this.pi}&ps=${this.ps}&year=${this.timedata.year}&month=${this.timedata.month}`, data: postData })
        if (res.m === 1) {
          let list = [] //订单List
          if (res?.d) list = res.d.DisOrderDetails
          this.totalIncome = res.d.PeriodTotalIncome
          this.allIncome = res.d.TotalIncome
          if (list?.length < 1) {
            let loadmsg
            let dataNone = 'none'
            if (first) {
              loadmsg = ''
              dataNone = 'display'
            } else {
              loadmsg = '以上为全部'
            }
            this.m_loadlist = false
            this.loadmsg = loadmsg
            this.dataNone = dataNone
          } else {
            let loadmsg
            let dataNone = 'none'
            if (list.length == 0) {
              if (first) {
                loadmsg = ''
                dataNone = 'display'
              } else {
                loadmsg = '以上为全部'
              }
              this.loadmsg = loadmsg
              this.dataNone = dataNone
            } else {
              if (list.length < this.ps) {
                this.m_loadlist = false
                this.loadmsg = '以上为全部'
              }
              this.pi += 1
              this.handel(list)
            }
          }
          this.loading = false
        } else {
          this.$common.showToast(res?.e || '请求失败')
          this.loadmsg = ''
          this.dataNone = 'display'
          this.m_loadlist = false
        }
      },
      handel(data) {
        const list = this.listdata
        const itemlist = data
        itemlist.forEach((item) => {
          item.CreateTime = this.$common.isNullOrEmpty(item.CreateTime) ? '' : item.CreateTime.substring(0, 18)
          item.CreateTimeNew = this.$common.dateFormat(item.CreateTime, 'MM月dd日 HH:mm')
          list.push(item)
        })
        this.listdata = list
      },
      loadMore: function () {
        this.getlist(false)
      },
    },
  }
</script>
<style lang="scss" scoped>
  page {
    background-image: $btn-bg;
  }
</style>
<style lang="scss" scoped>
  .infor {
    display: flex;
    flex-direction: column;
    text-align: center;
    margin-top: 32rpx;
    .infor-tit {
      font-size: 26rpx;
      color: #fff;
      opacity: 0.9;
    }
    .infor-income {
      color: #fff;
      font-size: 80rpx;
      display: flex;
      justify-content: center;
      .infor-money {
        font-size: 48rpx;
        margin-top: 10rpx;
      }
    }
    .infor-infor {
      font-size: 24rpx;
      color: #fff;
      margin-top: 32rpx;
      opacity: 0.5;
    }
  }

  .bgbox {
    background: #f8f8f8;
    border-radius: 24px 24px 0 0;
    height: 128rpx;
    display: flex;
    justify-content: space-between;
    margin-top: 48rpx;
    padding: 0 32rpx;
    align-items: center;
    align-items: center;
    .selectbox {
      color: #444;
      font-size: 32rpx;
      display: flex;
      .arrow {
        width: 15rpx;
        height: 15rpx;
        border: #999 solid;
        border-width: 2rpx 2rpx 0 0;
        display: inline-block;
        margin-left: 10rpx;
        margin-top: 10rpx;
        transform: rotate(135deg);
      }
    }
    .income {
      color: #444;
      font-size: 32rpx;
      display: flex;
      align-items: center;

      .money1 {
        font-size: 28rpx;
        line-height: 28rpx;
        margin-left: 5rpx;
        font-weight: bold;
      }
      .money {
        font-size: 36rpx;
        line-height: 36rpx;
        font-weight: bold;
      }
    }
  }
  .income-list {
    background: #fff;
    .item {
      border-bottom: 1px solid $border-gray-color;
      display: flex;
      justify-content: space-between;
      height: 50px;
      align-items: center;
      .time {
        font-size: 14px;
        color: #606266;
        padding-left: 15px;
      }
      .detailbox {
        display: flex;
        flex-direction: column;
        font-size: 16px;
        padding-right: 15px;
        font-weight: bold;
        .income-status {
          text-align: right;
          &--fail {
            color: $redtip-color;
          }
        }
        .inforfail {
          padding-top: 3px;
          color: $redtip-color;
          font-weight: normal;
        }
      }
    }
  }
</style>
