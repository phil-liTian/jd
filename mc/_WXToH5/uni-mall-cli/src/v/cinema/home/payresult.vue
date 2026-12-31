<template>
  <view>
    <mc-head :title="pageTitle" homeurl="123" backdelta="1"></mc-head>
    <view :style="wrapStyle">
      <view class="payresult pagebottomS2">
        <view class="item movieInfo">
          <view class="info clearfix">
            <view class="name"
              >{{ info.FilmName }}<text>{{ info.ShowVersionType }}</text></view
            >
            <view class="room">{{ info.ShopName }} {{ info.HallName }}</view>
            <view class="time">{{ info.FilmDateStr }}</view>
          </view>
          <view class="seat">
            <view class="seats">{{ info.Seat }}</view>
          </view>
          <view class="success">
            <image src="https://i1.mallcoo.cn/mc/6bc6ne5a-0dfd-47f5-b803-4639ee827aa1_800x1_3_0_0.png"></image>
            <view class="font18 f_color333">支付成功，正在出票…</view>
            <view class="tips font14 f_color999">预计1-15分钟内出票，若遇到影院系统异常导致出票失败，系统将自动为您退单</view>
          </view>
          <view class="btn" @tap.stop="tapLook"
            >查看订单<text>({{ sec }}s)</text></view
          >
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
        secD: 10,
        pageTitle: '',
        info: {
          FilmName: '',
          ShowVersionType: '',
          HallName: '',
          ShopName: '',
          FilmDateStr: '',
          Seat: '',
        },
        sec: '',
        wrapStyle: '',
      }
    },
    components: {},
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'ext']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {},

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      const { OID } = this.$Route.query
      this.OID = OID || 0
      this.getDetail()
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
      async getDetail() {
        const postData = {
          MallID: this.mid,
          OID: this.OID,
        }
        const res = await this.$axios({
          url: 'api/cinema/CinemaOrder/GetOrderDetail',
          data: postData,
        })

        const data = res.d
        this.orderno = data.OrderTradeNo

        if (data.CinemaOrderStatus == 3 && (data.CinemaTicketStatus == 2 || data.CinemaTicketStatus == 3)) {
          this.gotoDetail()
        } else {
          this.info = data
          this.sec = this.secD
          this.setRedirect()
        }
      },

      setRedirect() {
        if (this.intervalStarted) {
          return
        }
        this.intervalStarted = true //todo 开启定时器
        this.setTimeInterval = setInterval(() => {
          this.count()
        }, 1000)
      },

      count() {
        if (this.sec == 0) {
          this.gotoDetail()
        } else {
          this.sec = --this.sec
        }
      },

      gotoDetail() {
        clearInterval(this.setTimeInterval)
        const url = '/v/cinema/order/detail'
        const query = {
          orderTradeNo: this.orderno,
        }
        this.$common.goRoutePage({ url, query })
      },

      tapLook(e) {
        this.gotoDetail()
      },
    },
  }
</script>
<style lang="scss" scoped>
  .payresult {
    padding-top: 32rpx;
    padding-left: 32rpx;
    padding-right: 32rpx;
    > .item {
      padding: 32rpx 28rpx;
      background: #fff;
      border-radius: 16rpx;
    }
    .movieInfo {
      .info {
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
        }
      }
      .seat {
        margin-top: 20rpx;
        font-size: 28rpx;
        color: #999;
      }
    }
    .success {
      margin-top: 30rpx;
      padding: 50rpx 0 30rpx;
      border-top: 1rpx solid $bg-gray-color;
      text-align: center;
      image {
        width: 224rpx;
        height: 224rpx;
        background: #ccc;
        border-radius: 224rpx;
        margin: 0 auto 30rpx;
      }
      .tips {
        margin-top: 30rpx;
      }
    }
    .btn {
      height: 80rpx;
      line-height: 80rpx;
      border-radius: 40rpx;
      text-align: center;
      font-size: 32rpx;
      color: #fff;
      background: $btn-bg;
      margin-top: 40rpx;
      text {
        font-size: 24rpx;
        margin-left: 10rpx;
      }
    }
  }
</style>
