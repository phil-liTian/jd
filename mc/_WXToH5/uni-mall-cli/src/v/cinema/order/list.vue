<template>
  <view>
    <mc-head :title="pageTitle" homeurl="123" backdelta="1"></mc-head>
    <view class="orderlist" :style="wrapStyle">
      <view class="tabs dis_flex" id="tabs">
        <view data-type="0" @tap.stop="changeType" :class="'item ' + (type == 0 ? 'selected' : '')">全部</view>
        <view data-type="1" @tap.stop="changeType" :class="'item ' + (type == 1 ? 'selected' : '')">待支付</view>
        <view data-type="3" @tap.stop="changeType" :class="'item ' + (type == 3 ? 'selected' : '')">出票成功</view>
        <view data-type="4" @tap.stop="changeType" :class="'item ' + (type == 4 ? 'selected' : '')">订单关闭</view>
      </view>
      <scroll-view scroll-y v-if="isShow == 1" style="height: calc(100vh - 100rpx)" @scrolltolower="loadMore">
        <view class="list">
          <view v-for="(item, index) in list" :key="index" class="item" @tap.stop="itemTap" :data-orderno="item.OrderTradeNo">
            <view class="info clearfix">
              <image class="fl" :src="item.FilmImage"></image>
              <view class="info-r fl dis_flex">
                <view class="infobox">
                  <view class="name"
                    >{{ item.FilmName }}<text>{{ item.ShowVersionType }}</text></view
                  >
                  <view class="room">{{ item.ShopName }} {{ item.HallName }}</view>
                  <view class="time"
                    >{{ item.FilmDateStr }}
                    <text class="paybtn" v-if="item.OrderStatusDesc == '待支付'">立即支付</text>
                  </view>
                </view>
              </view> </view
            ><!-- success 出票成功 waitpay 待支付 close订单关闭-->
            <view :class="'state dis_flex ' + (item.OrderStatusDesc == '出票成功' ? 'success' : item.OrderStatusDesc == '待支付' ? 'waitpay' : item.OrderStatusDesc == '订单关闭' ? '' : 'close')">
              <view class="state-l">{{ item.OrderStatusDesc }}</view>
              <view class="time" v-if="item.OrderStatusDesc == '待支付'">{{ item.TimeDesc_New }}</view>
              <view class="time" v-else>{{ item.TimeDesc }}</view>
            </view>
          </view>
        </view>
        <!-- 加载中，加载完毕，暂无数据 -->
        <view v-if="hasLoadingText" class="loadnew">{{ loadText }}</view>
      </scroll-view>
      <view class="datanone" v-if="isShow == 2">
        <view class="inner">
          <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
          <view class="state font16">空空如也哦...</view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  const util = require('../utils/util.js')
  import { mapGetters } from 'vuex'

  export default {
    data() {
      return {
        pageTitle: '电影订单',
        list: [],
        isShow: 0,
        pageIndex: 1,
        pageSize: 10,
        type: 1,
        //类型tab
        dataNow: 0,
        //服务器当前时间
        timeDiff: 0,
        //服务器当前时间与手机当前时间差
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        loadText: '',
        hasLoadingText: false,
        wrapStyle: '',
        scrollHeight: '',
        isOver: false,
      }
    },

    components: {},
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'ext', 'uid']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      const { type } = this.$Route.query
      this.type = type || 1
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      // this.$nextTick(() => {
      //   uni
      //     .createSelectorQuery()
      //     .select('#tabs')
      //     .boundingClientRect((rect) => {
      //       if (rect != null) {
      //         this.scrollHeight = this.scrollHeight + 49 - rect.height
      //       }
      //     })
      //     .exec()
      // })

      this.pageIndex = 1
      this.list = []
      this.isShow = 0
      this.isOver = false
      this.getList()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.intervalStarted = false
      clearInterval(this.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.intervalStarted = false
      clearInterval(this.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
    methods: {
      changeType(e) {
        const type = e.currentTarget.dataset.type
        this.type = type
        this.pageIndex = 1
        this.list = []
        this.isShow = 0
        this.isOver = false
        this.getList()
      },

      loadMore() {
        this.getList()
      },

      async getList() {
        const postData = {
          MallID: this.mid,
          pageIndex: this.pageIndex,
          pageSize: this.pageSize,
          CinemaOrderStatus: this.type,
          UID: this.uid,
        }

        if (this.isSeach || this.isOver) {
          return
        }

        this.isSeach = true
        this.hasLoadingText = true
        this.loadText = '正在加载中...'
        const res = await this.$axios({
          url: 'api/cinema/CinemaOrder/GetOrderList',
          data: postData,
        })

        if (res.m == 1) {
          const data = res.d

          if (data.length > 0) {
            this.list = this.list.concat(data)
            this.isShow = 1
            this.hasLoadingText = data.length < this.pageSize
            this.isOver = data.length < this.pageSize
            this.loadText = data.length < this.pageSize ? '以上为全部' : ''
            this.pageIndex++
            this.handleInterval()
          } else {
            if (this.list.length == 0) {
              this.isShow = 2
              this.hasLoadingText = false
              this.intervalStarted = false
              clearInterval(this.setTimeInterval)
            } else {
              this.isOver = true
              this.loadText = '以上为全部'
            }
          }
        }

        this.isSeach = false
      },

      itemTap(e) {
        const orderno = e.currentTarget.dataset.orderno
        const url = '/v/cinema/order/detail'
        const query = {
          orderTradeNo: orderno,
        }
        this.$common.goRoutePage({ url, query })
      },

      //处理定时器
      handleInterval: function () {
        if (this.type == 0 || this.type == 1) {
          if (this.list == null || this.list.length == 0) {
            return
          }

          if (this.intervalStarted) {
            return
          }

          this.intervalStarted = true //todo 开启定时器

          this.timeInterval()
        } else {
          this.intervalStarted = false
          clearInterval(this.setTimeInterval)
        }
      },
      timeInterval: function () {
        this.setTimeInterval = setInterval(() => {
          this.countDown()
        }, 1000)
      },
      countDown: function () {
        const list = this.list
        let isClose = true
        if (list.length == 0) return

        for (var i in list) {
          if (list[i].CinemaOrderStatus == 1) {
            isClose = false
            const time = this.wen(list[i].TimeDesc)
            if (time.leftTime <= 0) {
              list[i].TimeDesc_New = `订单已超时`
              list[i].CinemaOrderStatus = 0
            } else {
              list[i].TimeDesc_New = `剩余支付时间 ${time.minute}分${time.second}秒`
            }
            this.$set(list, i, list[i])
          }
        }

        if (isClose) {
          this.intervalStarted = false
          clearInterval(this.setTimeInterval)
        }
      },
      zeroFill: function (str) {
        //补零方法，str为数字字符串 ，不够补零
        if (str < 10) {
          str = '0' + str
        }

        return str
      },

      wen: function (end) {
        if (typeof end === 'String' || typeof end === 'string') {
          end = end.replace(/-/g, '/')
        } else {
          return
        }

        var endD = +new Date(end)
        var now = +new Date()
        var leftTime = parseInt((endD - now) / 1000)
        var time = {}

        if (leftTime <= 0) {
          time.minute = '00'
          time.second = '00'
        } else {
          var s = leftTime % 60
          var m = parseInt((leftTime / 60) % 60)
          time.minute = this.zeroFill(m)
          time.second = this.zeroFill(s)
        }

        time.leftTime = leftTime
        return time
      },
    },
  }
</script>
<style lang="scss" scoped>
  .orderlist {
    .tabs {
      border-bottom: 1rpx solid $bg-gray-color;
      background: #fff;
      .item {
        flex: 1;
        font-size: 28rpx;
        color: #999;
        height: 96rpx;
        line-height: 96rpx;
        text-align: center;
        &:first-of-type {
          color: #000;
        }
        &.selected {
          position: relative;
          &::after {
            display: block;
            content: '';
            width: 40rpx;
            height: 6rpx;
            background: $theme-color;
            position: absolute;
            bottom: 0;
            left: 50%;
            margin-left: -20rpx;
            border-radius: 4rpx;
          }
        }
      }
    }
    .list {
      .item {
        background: #fff;
        margin-bottom: 20rpx;
        padding: 32rpx 32rpx 0;
        .info {
          image {
            width: 104rpx;
            height: 156rpx;
            background: #ccc;
          }
          .info-r {
            margin-left: 30rpx;
            width: calc(100% - 134rpx);
            height: 156rpx;
            .infobox {
              flex: 1;
              .name {
                color: #333;
                font-size: $h2-font-size;
                line-height: 54rpx;
                text {
                  color: #999;
                  font-size: $h5-font-size;
                  margin-left: 10rpx;
                }
              }
              .room {
                color: #999;
                font-size: $h4-font-size;
                margin-top: 6rpx;
              }
              .time {
                margin-top: 16rpx;
                color: $theme-color;
                font-size: $h5-font-size;
                height: 48rpx;
                line-height: 48rpx;
                .paybtn {
                  float: right;
                  height: 48rpx;
                  line-height: 48rpx;
                  padding: 0 10rpx;
                  background: rgba(214, 176, 115, 0.12);
                  border-radius: 24rpx;
                }
              }
            }
          }
        }
        .state {
          margin-top: 28rpx;
          height: 96rpx;
          border-top: 1rpx solid $bg-gray-color;
          color: #999;
          .state-l {
            flex: 1;
            font-size: 28rpx;
          }
          .time {
            font-size: 24rpx;
          }
          &.waitpay {
            .state-l {
              color: #4a90e2;
            }
            .time {
              color: $theme-color;
            }
          }
          &.success {
            .state-l {
              color: #45bb44;
            }
          }
        }
      }
    }
    .datanone {
      .inner {
        margin-top: 40%;
        .state {
          margin-top: 30rpx;
        }
      }
    }
  }
</style>
