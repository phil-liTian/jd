<template>
  <view>
    <mc-head :title="pageTitle" homeurl="123" backdelta="1"></mc-head>
    <view :style="wrapStyle">
      <view class="waitpay-tips" v-if="isTipShow">{{ info.TimeDesc_New }}</view>
      <view class="orderdetail pagebottomS2">
        <view class="item movieInfo">
          <view class="info dis_flex">
            <image :src="info.FilmImage"></image>
            <view class="info-r dis_flex box_flex">
              <view class="infobox box_flex">
                <view class="name"
                  >{{ info.FilmName }}<text>{{ info.ShowVersionType }}</text></view
                >
                <view class="room">{{ info.ShopName }} {{ info.HallName }}</view>
                <view class="time">
                  <text>{{ info.FilmDateStr }}</text>
                  <text :class="'ticket-status ' + status.sClass">{{ status.sText }}</text>
                  <!-- <text class='waitpay' wx:if='{{info.CinemaOrderStatus == 1}}'>待支付</text>
              <text class="{{info.CinemaTicketStatus == 1 ? 'inticket' : (info.CinemaTicketStatus == 2  || info.CinemaTicketStatus == 3 ? 'success':'')}}" wx:if='{{info.CinemaOrderStatus != 1}}'>{{info.CinemaTicketStatus == 1 ? '出票中' : (info.CinemaTicketStatus == 2  || info.CinemaTicketStatus == 3 ? '出票成功':'')}}</text> -->
                  <!-- success 出票成功 inticket 出票中 waitpay 待支付-->
                </view>
              </view>
            </view>
          </view>
          <view class="seat">
            <text class="room">{{ info.HallName }}</text>
            <text class="seats">{{ info.Seat }}</text>
          </view>
          <view v-for="(item, index) in info.TicketList" :key="index" class="code" v-if="info.TicketList.length > 0">
            {{ item.Text }}<text>{{ item.Value }}</text>
          </view>
          <view class="ticket-rule-list">
            <view class="ticket-rule-item"><text class="uiconfont uicon-close"></text><text class="rule-item-name">不支持退票</text></view>
            <view class="ticket-rule-item"><text class="uiconfont uicon-close"></text><text class="rule-item-name">不支持改签</text></view>
          </view>
        </view>

        <view class="item-h2">订单明细</view>
        <view class="item detailed">
          <view class="list">
            <view class="list-item dis_flex">
              <view class="item-l">订单号</view>
              <text>{{ info.OrderTradeNo }}</text>
            </view>
            <view class="list-item dis_flex">
              <view class="item-l">下单时间</view>
              <text>{{ info.CreateTimeDesc }}</text>
            </view>
            <view class="list-item dis_flex">
              <view class="item-l">手机号</view>
              <text>{{ info.Telphone }}</text>
            </view>
            <view class="list-item dis_flex">
              <view class="item-l">数量</view>
              <text>{{ info.BuyCount }}</text>
            </view>
            <view class="list-item dis_flex">
              <view class="item-l">总价</view>
              <text>{{ info.TotalPrice / 100.0 }}元</text>
            </view>
          </view>
        </view>
        <block v-if="info.DeductionDetails.length > 0">
          <view class="item-h2">优惠明细</view>
          <view class="item detailed">
            <view class="list">
              <view v-for="(item, index) in info.DeductionDetails" :key="index" class="list-item dis_flex">
                <view class="item-l">{{ item.RightsName }}</view>
                <text>-{{ item.Amount / 100.0 }}元</text>
              </view>
              <view class="list-item dis_flex">
                <view class="item-l">总优惠金额</view>
                <text>{{ (info.TotalPrice - info.OrderPrice) / 100.0 }}元</text>
              </view>
              <view class="list-item dis_flex">
                <view class="item-l">实际需支付金额</view>
                <text>{{ info.OrderPrice / 100.0 }}元</text>
              </view>
            </view>
          </view>
        </block>
        <view class="customTel" @tap="openPhoneModal" v-if="info.Telphone_1 != ''">客服电话</view>
      </view>
    </view>
    <view class="fixb_btn paybtn" v-if="isRefreshShow" @tap.stop="refreshStatus"
      ><button :class="'btn2 ' + (isRefreshOprate ? 'paying' : '')"
        ><view class="loadbtn"><view class="loader"></view></view>{{ isRefreshOprate ? '获取状态中' : '刷新状态' }}</button
      ></view
    >
    <view class="fixb_btn dis_flex paybtn" v-if="info.CinemaOrderStatus == 1">
      <view class="paymoney"
        >应付金额：<text>{{ info.OrderPrice / 100.0 }}</text> 元</view
      >
      <button style="flex: none" :class="'btn2 ' + (isOprate ? 'paying' : '')" @tap.stop="tapPay"
        ><view class="loadbtn"><view class="loader"></view></view>{{ isOprate ? '下单中' : '立即付款' }}</button
      >
    </view>

    <!-- 提示框 -->
    <mc-modal ref="mcModal"></mc-modal>
    <!-- <mc-confirm @confirmCallBack="confirmCallBack" @cancelCallBack="cancelCallBack" :isShow="isShow" :title="cTitle" :cancelText="cBtnCancel" :confirmText="cBtnCon" :isShowTitle="isShowTitle" :content="content" :btnType="btnType">
    </mc-confirm> -->
    <!--mc-poppay组件-->
    <mc-poppay ref="popPay" :isShow="isShow_Pay" @closeCB="closepal"></mc-poppay>
    <!-- 客服电话 -->
    <mc-phonemodal :isShow="isShowPhoneModal" :phone="info.Telphone_1" @close="closePhoneModal"></mc-phonemodal>
  </view>
</template>

<script>
  const util = require('../utils/util.js')
  import { mapGetters } from 'vuex'

  export default {
    data() {
      return {
        info: {
          TimeDesc_New: '',
          FilmImage: '',
          FilmName: '',
          ShowVersionType: '',
          HallName: '',
          ShopName: '',
          FilmDateStr: '',
          Seat: '',
          TicketList: [],
          OrderTradeNo: '',
          CreateTimeDesc: '',
          Telphone: '',
          BuyCount: '',
          TotalPrice: 0,
          DeductionDetails: [],
          OrderPrice: 0,
          Telphone_1: '',
          CinemaOrderStatus: 0,
        },
        isShowPhoneModal: false,
        isTipShow: false,
        intervalStarted: false,
        isShow_Pay: false,
        needRefresh: false,
        // isShow: false,
        isShowTitle: false,
        cTitle: '',
        content: '',
        cBtnCancel: '取消',
        cBtnCon: '确定',
        // btnType: 1,
        pageTitle: '',
        status: {
          sText: '',
          sClass: '',
        },
        wrapStyle: '',
        isRefreshOprate: false,
        isRefreshShow: false,
        isOprate: false,
        orderTradeNo: '',
        OID: '',
        waitId_Pay: '',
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
      const { orderTradeNo, OID } = this.$Route.query
      this.orderTradeNo = orderTradeNo || ''
      this.OID = OID || ''
      this.needRefresh = false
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
    methods: {
      showModalTips() {
        this.$showModal({
          name: 'mcModal',
          title: this.cTitle,
          content: this.content,
          cancelText: this.cBtnCancel,
          confirmText: this.cBtnCon,
          success: (res) => {
            if (res.confirm) {
              this.confirmCallBack()
            } else if (res.cancel) {
              this.cancelCallBack()
            }
          },
        })
      },
      hideModalTips() {
        this.$hideModal({ name: 'mcModal' })
      },
      openPhoneModal(e) {
        this.isShowPhoneModal = true
      },

      closePhoneModal(e) {
        this.isShowPhoneModal = false
      },

      async getDetail() {
        const postData = {
          MallID: this.mid,
          OrderTradeNo: this.orderTradeNo,
          OID: this.OID,
        }
        const res = await this.$axios({
          url: 'api/cinema/CinemaOrder/GetOrderDetail',
          data: postData,
        })

        if (res.m == 1) {
          const data = res.d
          data.Telphone_1 = data.Telphone_1 ? data.Telphone_1 : ''
          const status = {
            sClass: '',
            sText: '',
          }
          this.isTipShow = false
          this.isRefreshShow = false

          if (data.CinemaOrderStatus == 1) {
            this.isTipShow = true
            status.sText = '待支付'
            status.sClass = 'waitpay'
          } else if (data.CinemaOrderStatus == 3) {
            if (data.CinemaTicketStatus == 1) {
              status.sText = '出票中'
              status.sClass = 'inticket'
              this.isRefreshShow = true
            } else if (data.CinemaTicketStatus == 2) {
              status.sText = '出票成功'
              status.sClass = 'success'
            } else if (data.CinemaTicketStatus == -2) {
              status.sText = '出票失败'
              status.sClass = 'closeorder'
            }
          } else if (data.CinemaOrderStatus == 4) {
            status.sText = '订单关闭'
            status.sClass = 'closeorder'
          }

          data.TicketList.forEach((item, i) => {
            item.Value = util.formatVCode(item.Value)
          })
          this.info = data
          this.status = status
          this.OID = data.ID
          this.handleInterval()
        }
      },

      async refreshStatus() {
        const status = {
          sClass: '',
          sText: '状态获取中...',
        }

        if (this.isOprate_ZT) {
          return
        }

        this.isOprate_ZT = true
        uni.showLoading({
          title: '状态刷新...',
        })
        this.isRefreshOprate = true
        this.status = status
        const postData = {
          MallID: this.mid,
          OrderTradeNo: this.orderTradeNo,
          OID: this.OID,
        }
        const res = await this.$axios({
          url: 'api/cinema/CinemaOrder/GetOrderDetail',
          data: postData,
        })
        if (res.d) {
          uni.hideLoading()
          this.isOprate_ZT = false
          const data = res.d
          const opt = {}
          const status = {
            sClass: '',
            sText: '',
          }
          opt.isRefreshShow = false

          if (data.CinemaOrderStatus == 1) {
            status.sText = '待支付'
            status.sClass = 'waitpay'
          } else if (data.CinemaOrderStatus == 3) {
            if (data.CinemaTicketStatus == 1) {
              status.sText = '出票中'
              status.sClass = 'inticket'
              opt.isRefreshShow = true
            } else if (data.CinemaTicketStatus != 4) {
              status.sText = '出票成功'
              status.sClass = 'success'
            }
          } else if (data.CinemaOrderStatus == 4) {
            status.sText = '订单关闭'
            status.sClass = 'closeorder'
          }

          opt.status = status
          data.TicketList.forEach((item, i) => {
            item.Value = util.formatVCode(item.Value)
          })
          this.status = status
          this.info.TicketList = data.TicketList
          this.isRefreshShow = opt.isRefreshShow
          this.isRefreshOprate = false
        } else {
          uni.hideLoading()
          this.isOprate_ZT = false
          this.isRefreshOprate = false
        }
      },

      async tapPay() {
        if (this.isOprate) {
          return
        }
        this.isOprate = true
        const postData = {
          MallID: this.mid,
          OrderID: this.OID,
          ReturnUrl: `/v/cinema/home/payresult?orderid=`,
        }
        const [err, res] = await this.$axios({
          url: 'api/cinema/CinemaOrder/OrderPay',
          data: postData,
        })
          .then((res) => [null, res])
          .catch((err) => [err, null])
        if (res) {
          //console.log(res);
          this.isOprate = false
          this.OrderID = res.d.OrderID

          if (this.$common.isNullOrEmpty(res.d.PayOrderId)) {
            const url = '/v/cinema/home/payresult'
            const query = {
              OID: res.d.OrderID,
            }
            this.$common.goRoutePage({ url, query })
            return
          } else {
            this.$refs.popPay.accquireOrderInfo(res.d.PayOrderId)
            this.paytab(res.d.OrderID)
          }
        }
        if (err) {
          this.isOprate = false
          // this.isShow = true
          this.isShowTitle = true
          this.cTitle = `提示`
          this.content = `${res.e || ''}`
          // this.bttype = 1
          this.confirmText = `确认`
          this.showModalTips()
        }
      },

      //处理定时器
      handleInterval: function () {
        if (this.info.CinemaOrderStatus != 1) {
          return
        }

        if (this.intervalStarted) {
          return
        }

        this.intervalStarted = true //todo 开启定时器

        this.timeInterval()
      },
      timeInterval: function () {
        this.setTimeInterval = setInterval(() => {
          this.countDown()
        }, 1000)
      },
      countDown: function () {
        const info = this.info

        if (info.CinemaOrderStatus == 1) {
          const time = this.wen(info.TimeDesc)

          if (time.leftTime <= 0) {
            info.TimeDesc_New = `订单超时,请重新下单`
            info.CinemaOrderStatus = 0
            // this.isShow = true
            this.isShowTitle = false
            this.cTitle = ``
            this.content = `订单已关闭，请您重新下单`
            // this.bttype = 1
            this.confirmText = `确认`
            this.isShow_Pay = false
            this.needRefresh = true
            this.showModalTips()
          } else {
            info.TimeDesc_New = `温馨提示：请您${time.minute}分${time.second}秒内去支付，逾时将取消订单`
          }
          this.info = Object.assign({}, info)
        } else {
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

      async cancelOrder() {
        if (this.isOprate_C) {
          return
        }
        this.isOprate_C = true
        const postData = {
          MallID: this.mid,
          OrderID: this.OID,
          UID: this.uid,
        }
        const res = await this.$axios({
          url: 'api/cinema/CinemaOrder/CancelOrder',
          data: postData,
        })
        if (res) {
          //console.log(res);
          this.isOprate_C = false
          this.OrderID = res.d.OrderID
        } else {
          this.isOprate_C = false
          const opt = {
            // isShow: true,
            isShowTitle: true,
            cTitle: `提示`,
            content: `${res.e || ''}`,
            // bttype: 1,
            confirmText: `确认`,
          }
          this.opt = opt
          this.showModalTips()
        }
      },

      confirmCallBack(e) {
        // this.isShow = false
        this.hideModalTips()
        if (this.needRefresh) {
          const status = {
            sClass: 'closeorder',
            sText: '订单关闭',
          }
          this['status'] = status
          const url = '/v/cinema/order/list'
          this.$common.goRoutePage({ url })
          return
        }
      },

      cancelCallBack(e) {
        // this.isShow = false
        this.hideModalTips()
      },

      //弹框
      paytab: function (waitId) {
        this.isShow_Pay = true
        this.waitId_Pay = waitId
      },
      //
      closepal: function (e) {
        this.isShow_Pay = false
        return
      },
    },
  }
</script>
<style lang="scss" scoped>
  .waitpay-tips {
    height: 80rpx;
    background: $theme-color;
    line-height: 80rpx;
    color: #fff;
    font-size: 28rpx;
    padding: 0 $padlr_normal;
  }

  .orderdetail {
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
        image {
          min-width: 0;
          width: 104rpx;
          height: 156rpx;
          background: #ccc;
        }
        .info-r {
          min-height: 156rpx;
          margin-left: 30rpx;
          .infobox {
            .name {
              color: #333;
              font-size: $h2-font-size;
              text {
                color: #999;
                font-size: $h5-font-size;
                margin-left: 10rpx;
              }
            }
            .room {
              color: #999;
              font-size: $h5-font-size;
              margin-top: 20rpx;
            }
            .time {
              display: flex;
              margin-top: 16rpx;
              color: $theme-color;
              font-size: $h5-font-size;
              .ticket-status {
                font-size: $h4-font-size;
                margin-left: auto;
                &.success {
                  color: #45bb44;
                }
                &.inticket {
                  color: #4a90e2;
                }
                &.waitpay {
                  color: #4a90e2;
                }
                &.closeorder {
                  color: #444;
                }
              }
            }
          }
        }
      }
      .seat {
        margin-top: 36rpx;
        font-size: 28rpx;
        color: #999;
        .room {
          min-width: 114rpx;
          padding-left: 6rpx;
        }
        .seats {
          padding-left: 20rpx;
        }
      }
      .code {
        margin-top: 20rpx;
        height: 84rpx;
        background: #f5f5f5;
        border-radius: 8rpx;
        color: #444;
        font-size: 32rpx;
        text-align: center;
        line-height: 84rpx;
        text {
          margin-left: 20rpx;
        }
      }
      .ticket-rule-list {
        margin-top: 32rpx;
        .ticket-rule-item {
          display: inline-block;
          .uiconfont {
            color: #f56c6c;
            font-size: 25rpx;
            font-weight: bold;
            margin-right: 9rpx;
          }
          .rule-item-name {
            font-size: $h5-font-size;
            color: 444;
          }
          &:not(:last-child) {
            margin-right: 40rpx;
          }
        }
      }
    }
    .item-h2 {
      height: 84rpx;
      line-height: 84rpx;
      font-size: 28rpx;
      color: #999;
    }
    .detailed {
      padding: 16rpx 28rpx;
      .list {
        .list-item {
          line-height: 56rpx;
          .item-l {
            flex: 1;
            color: #999;
            font-size: 28rpx;
          }
          text {
            font-size: 28rpx;
            color: #444;
          }
        }
      }
    }
    .customTel {
      color: #5970a0;
      font-size: 26rpx;
      text-align: center;
      margin: 30rpx 0;
    }
  }
  .paybtn {
    .paymoney {
      flex: 1;
      text-align: right;
      margin-right: 20rpx;
      font-size: 24rpx;
      text {
        color: $theme-color;
        font-size: 40rpx;
      }
    }
    button {
      width: auto;
      min-width: 224rpx;
      font-size: 32rpx;
      &.paying {
        background: $gray-100;
        .loadbtn {
          display: inline-block;
        }
      }
    }
  }

  .loadbtn {
    display: none;
    vertical-align: top;
    margin: 18rpx 20rpx 0 0;
  }
  .loader {
    border-radius: 50%;
    color: #fff;
    font-size: 22rpx;
    text-indent: -99999em;
    position: relative;
    width: 48rpx;
    height: 48rpx;
    box-shadow: inset 0 0 0 5rpx;
    transform: translateZ(0);
    &::before {
      border-radius: 50%;
      position: absolute;
      content: '';
      background: #222;
      width: 24rpx;
      height: 48rpx;
      background: $gray-100 !important;
      border-radius: 48rpx 0 0 48rpx;
      top: -1rpx;
      left: -1rpx;
      transform-origin: 24rpx 24rpx;
      animation: loadbtn 2s infinite ease 1.5s;
    }
    &::after {
      border-radius: 50%;
      position: absolute;
      content: '';
      background: #222;
      width: 24rpx;
      height: 48rpx;
      background: $gray-100 !important;
      border-radius: 0 48rpx 48rpx 0;
      top: -1px;
      left: 24rpx;
      transform-origin: 0px 24rpx;
      animation: loadbtn 2s infinite ease;
    }
  }
  @-webkit-keyframes loadbtn {
    0% {
      transform: rotate(0deg);
    }

    100% {
      transform: rotate(360deg);
    }
  }

  @keyframes loadbtn {
    0% {
      transform: rotate(0deg);
    }

    100% {
      transform: rotate(360deg);
    }
  }
</style>
