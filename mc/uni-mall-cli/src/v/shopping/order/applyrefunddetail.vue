<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="退款详情"></mc-head>
    <view class="refunddetail" :style="wrapStyle">
      <view class="refund-head">
        <view class="box">
          <view class="tit">
            <view class="left">{{ refunddata.titleTips }}</view>
            <text>{{ refunddata.dealtime }}</text>
          </view>
          <view class="tips">{{ refunddata.tipsinfor }}</view>
          <view class="fillinfo" v-if="refunddata.ReturnOrderStatus == 2" @tap="gotoPage" :data-url="refunddata.urlApplyRefund">重新申请退款</view>
          <view class="info-box" v-if="refunddata.ReturnOrderStatus == 6 && refunddata.OrderStatus > 2">
            <view class="fillinfo" v-if="refunddata.WriteLogistics" @tap="showfillinboxf">填写物流信息</view>
            <view class="refund-address" @tap="checkRefundAddress" v-if="!!refunddata.ShopContactName">查看退货地址</view>
          </view>
          <view class="lookup" v-if="refunddata.DeliverType != 1 && refunddata.ReturnOrderStatus == 7" @tap="gotoPage" :data-url="refunddata.urlExpressList">查看物流></view>
        </view>
      </view>
      <view class="refund-speed dis_flex">
        <!-- speedIdx为当前状态数值 大于索引 -->
        <view v-for="(item, index) in speed" :key="index" :class="'item ' + (speedIdx > index ? 'complete' : '')">
          <view class="line"></view>
          <view class="box">
            <view :class="'circle ' + (speedIdx - 1 == index ? 'current' : '')">{{ index + 1 }}</view>
            <text>{{ item }}</text>
          </view>
        </view>
      </view>
      <!-- 退还总计 -->
      <view class="return dis_flex">
        <view class="left">退还总计</view>
        <view class="money dis_flex">
          <text> {{ refunddata.priceAndPointDesc }}</text>
          <view class="moneytips" v-if="refunddata.DeliverType == 2 && refunddata.OrderStatus == 2 && refunddata.BackPostFee > 0">(含运费)</view>
        </view>
      </view>
      <!-- 退款详情 -->
      <view class="refundinfo">
        <view class="tit">退款详情</view>
        <view class="list">
          <block v-for="(item, index) in refundinfo" :key="index">
            <view class="item">
              <view class="name">{{ item.name }}</view>
              <view class="value">{{ item.value }}<text v-if="!item.value">--</text></view>
            </view>
          </block>
        </view>
      </view>
      <view class="concact" v-if="tel != ''" @tap="openPhoneModal"><text>联系客服</text></view>
      <mc-phonemodal :isShow="isShowPhoneModal" :phone="tel" @close="closePhoneModal"></mc-phonemodal>
    </view>

    <view class="fixb_btn" v-if="refunddata.ReturnOrderStatus == 1 || refunddata.ReturnOrderStatus == 2">
      <button @tap="cancelReturnOrder" class="btn2">取消退款</button>
    </view>

    <!-- 填写物流信息 -->
    <view class="fillinbox" v-if="showfillinbox" @tap="hidefillinbox">
      <view class="main" @tap.stop="catchtapfuc">
        <view class="title">更多信息</view>
        <view class="list">
          <view class="item dis_flex">
            <view class="left">物流公司</view>
            <view class="right" @tap="showExpress">{{ currentExpress.CompanyName }}<text v-if="!currentExpress">请选择</text></view>
          </view>
          <view class="item dis_flex">
            <view class="left">物流单号</view>
            <input class="right" type="text" @blur="inputexpress" placeholder-class="placeholderclass" placeholder="请输入订单编号" />
          </view>
        </view>
        <view class="submitbtn">
          <button :class="!currentExpress ? 'disabled' : ''" @tap="submitExpress">提交</button>
        </view>
      </view>
    </view>

    <!-- 选择物流 -->
    <view class="choiceExpress" v-if="isshowExpress" @tap="hideExpress">
      <view class="main" @tap.stop="catchtapfuc">
        <view class="btns dis_flex">
          <view class="cancal" @tap="hideExpress">取消</view>
          <view class="title">选择物流公司</view>
          <view class="confirm" @tap="expressConfirm">确定</view>
        </view>
        <picker-view indicator-class="indicator" :value="expressValue" @change="changeExpress">
          <picker-view-column>
            <view v-for="(item, index) in expressArr" :key="index" class="item">{{ item.CompanyName }}</view>
          </picker-view-column>
        </picker-view>
      </view>
    </view>
    <!-- 删除提示框 -->
    <mc-modal ref="mcModal"></mc-modal>
    <mc-modal ref="mcModalToast">
      <view class="refund-addresspop">
        <view class="infortitle">请将货品发快递至以下地址，给您带来不便敬请谅解。</view>
        <view class="list">
          <view class="item">
            <view class="left">收货人</view>
            <input type="text" class="right" maxlength="30" :value="refunddata.ShopContactName" />
          </view>
          <view class="item">
            <view class="left">联系方式</view>
            <input type="text" class="right" maxlength="30" :value="refunddata.ShopContactNumber" />
          </view>
          <view class="item">
            <view class="left">收货地址</view>
            <view class="right-box">
              <view class="right">{{ refunddata.ShopReceiveAddress }}</view>
              <view class="copy" :data-textcopy="refunddata.ShopReceiveAddress" @tap="copyAddress">复制地址</view>
            </view>
          </view>
        </view>
      </view>
    </mc-modal>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        orderId: '',
        returnOrderId: '',
        orderDetailId: '',
        speed: ['申请', '审核', '退货', '退款'],
        speedIdx: 2,
        refunddata: {},
        refundinfo: [
          {
            name: '订单编号',
            value: '',
          },
          {
            name: '店铺名称',
            value: '',
          },
          {
            name: '申请时间',
            value: '',
          },
          {
            name: '退款原因',
            value: '',
          },
          {
            name: '退款说明',
            value: '',
          },
        ],
        isShowPhoneModal: false,
        tel: '',
        showfillinbox: false,
        expressArr: [],
        isshowExpress: false,
        expressValue: [1],
        currentExpress: '',
        inputexpressinfor: '',
        // 弹框类型 1 取消订单 2.确认收货
        isapplyrefund: '',
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const options = this.$Route.query
      this.orderId = options.orderId
      this.returnOrderId = options.returnOrderId
      this.orderDetailId = options.orderDetailId
      this.isapplyrefund = !this.$common.isNullOrEmpty(options.isapplyrefund)
      this.getdata()
      this.getShop(options.shopid)
      this.getexpressdata()
    },
    methods: {
      //复制功能地址
      copyAddress: function (e) {
        var text = e.currentTarget.dataset.textcopy
        uni.setClipboardData({
          data: text,
          success: (res) => {
            uni.getClipboardData({
              success: (res) => {
                this.$common.showToast('地址已复制')
              },
            })
          },
        })
      },
      //查看退货地址
      checkRefundAddress: function () {
        this.$showModal({
          name: 'mcModalToast',
          title: '',
          content: '',
          showCancel: 'false',
          confirmText: '关闭',
          success: (res1) => {},
        })
      },
      //获取快递消息
      async getexpressdata() {
        const res = await this.$axios({ url: `api/shopping/Express/GetCompanys?_mid=${this.$store.getters.mid}`, data: {} })
        if (res.m === 1 && res?.d) {
          this.expressArr = res.d
        }
      },
      async getdata() {
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        const res = await this.$axios({ url: `api/shopping/Order/GetApplyReturnOrderDetail?_mid=${this.$store.getters.mid}&orderId=${this.orderId}&returnOrderId=${this.returnOrderId}`, data: {} })
        if (res.m === 1 && res?.d) {
          uni.hideLoading()
          const data = res.d
          data.ApplyReturnTime = this.$common.isNullOrEmpty(data.ApplyReturnTime) ? '' : this.$common.dateFormat(data.ApplyReturnTime, 'yyyy-MM-dd HH:mm:ss')
          data.CheckReturnTime = this.$common.isNullOrEmpty(data.CheckReturnTime) ? '' : this.$common.dateFormat(data.CheckReturnTime, 'yyyy-MM-dd HH:mm:ss')
          data.priceAndPointDesc = this.getPriceDesc(data.PayType, data.MemberPay, data.ReturnAmount, data.ReturnBonus)
          const refundinfo = this.refundinfo
          refundinfo[0].value = data.OrderNo
          refundinfo[1].value = data.ShopName
          refundinfo[2].value = data.ApplyReturnTime
          refundinfo[3].value = data.ReturnReason
          refundinfo[4].value = this.$common.isNullOrEmpty(data.ReturnNote) ? '--' : data.ReturnNote
          let speedIdx = 1
          let titleTips = ''
          let tipsinfor = ''
          let userDeliveryTimeDesc = ''
          let returnedTimeDesc = ''
          let userCancelTimeDesc = ''
          if (!this.$common.isNullOrEmpty(data.ReturnedTime)) {
            returnedTimeDesc = this.$common.dateFormat(new Date(data.ReturnedTime), 'yyyy-MM-dd') + ' ' + this.$common.dateFormat(new Date(data.ReturnedTime), 'HH:mm')
          }
          if (!this.$common.isNullOrEmpty(data.UserDeliveryTime)) {
            userDeliveryTimeDesc = this.$common.dateFormat(new Date(data.UserDeliveryTime), 'yyyy-MM-dd') + ' ' + this.$common.dateFormat(new Date(data.UserDeliveryTime), 'HH:mm')
          }
          if (!this.$common.isNullOrEmpty(data.UserCancelTime)) {
            userCancelTimeDesc = this.$common.dateFormat(new Date(data.UserCancelTime), 'yyyy-MM-dd') + ' ' + this.$common.dateFormat(new Date(data.UserCancelTime), 'HH:mm')
          }
          let dealtime = data.ApplyReturnTime
          if (data.ReturnOrderStatus == 1) {
            titleTips = '提交退款申请'
            speedIdx = 1
            tipsinfor = '我们将在3个工作日（少量商品需要额外3个工作日）内，审核您的退款申请。'
          } else if (data.ReturnOrderStatus == 2) {
            //退款驳回
            titleTips = '退款审核失败'
            speedIdx = 2
            tipsinfor = '退款失败如有疑问请联系客服或重新申请退款'
            dealtime = data.CheckReturnTime
            data.urlApplyRefund = `/v/shopping/order/applyrefund?orderId=${this.orderId}&orderDetailId=${this.orderDetailId}&orderStatus=${data.OrderStatus}`
          } else if (data.ReturnOrderStatus == 3) {
            titleTips = '退款中'
            speedIdx = 4
            tipsinfor = '正在退款中'
          } else if (data.ReturnOrderStatus == 4) {
            //退款失败 退回用户过成功接口返回失败
            titleTips = '已经退款'
            speedIdx = 4
            tipsinfor = '退款已退至您的账户，请注意查收，若还未收到该笔款，请联系您的原支付平台进行核实'
            dealtime = returnedTimeDesc
          } else if (data.ReturnOrderStatus == 5) {
            //退款失败 退回用户过成功接口返回失败
            titleTips = '退款失败'
            speedIdx = 4
            tipsinfor = '失败原因：' + data.RejectReason
            dealtime = returnedTimeDesc
          } else if (data.ReturnOrderStatus == 6) {
            //审核通过
            speedIdx = 2
            dealtime = data.CheckReturnTime
            if (data.OrderStatus > 2) {
              //退款退货
              titleTips = '商家处理退货申请'
              tipsinfor = '审核通过后请将物品发回商家'
            } else {
              //只退款
              titleTips = '商家处理退款申请'
              tipsinfor = '审核成功后系统将会为您处理退款'
            }
            if (!data.WriteLogistics) {
              tipsinfor = '审核通过后即可自动退款，再次期待您的惠顾'
            }
          } else if (data.ReturnOrderStatus == 7) {
            //退货中
            titleTips = '买家退货给商家'
            speedIdx = 3
            tipsinfor = '已发货给商家等待商家确认收货'
            dealtime = userDeliveryTimeDesc
          } else if (data.ReturnOrderStatus == 8) {
            //取消退款
            titleTips = '已取消退款'
            speedIdx = 4
            tipsinfor = '您已经取消退款，请重新发起'
            dealtime = userCancelTimeDesc
          }
          // 享库存商品
          if (!data.WriteLogistics) {
            this.speed.splice(2, 1)
          }
          data.titleTips = titleTips
          data.tipsinfor = tipsinfor
          data.dealtime = dealtime
          if (data.DeliverType != 1 && data.ReturnOrderStatus == 7) {
            data.urlExpressList = `/v/shopping/order/logistics?orderId=${this.orderId}&returnOrderId=${this.returnOrderId}&eCompany=${data.ECompnay}&eNumber=${data.ENumber}`
          }
          this.refundinfo = refundinfo
          this.speedIdx = speedIdx
          this.refunddata = data
        } else {
          uni.hideLoading()
          this.$common.showToast(res?.e || '请求失败，请重试')
        }
      },
      //获取商户信息
      async getShop(shopid) {
        const res = await this.$axios({ url: `api/shopping/shop/GetShop?_mid=${this.$store.getters.mid}&sid=${shopid}`, data: {} })
        if (res.m === 1 && res?.d?.Telphone) {
          this.tel = res.d.Telphone
        }
      },
      //取消订单跟确认收货弹框
      async handleModal(modalData) {
        let url = `api/shopping/Order/UserDelivered?_mid=${this.$store.getters.mid}&eCompany=${this.currentExpress.ID}&returnOrderId=${this.returnOrderId}&eNumber=${this.inputexpressinfor}`
        let err = '请求失败请重试！'
        if (modalData.type === 'cancle') {
          url = `api/shopping/Order/CancelReturnOrder?_mid=${this.$store.getters.mid}&returnOrderId=${this.returnOrderId}`
          err = '取消失败请重试！'
        }
        const res = await this.$axios({ url, data: {} })
        if (res.m === 1) {
          if (modalData.type === 'confirm') {
            this.showfillinbox = false
            this.getdata()
          } else {
            uni.showToast({
              title: '取消成功',
              icon: '',
              image: '',
              duration: 10,
              mask: true,
              success: (res) => {
                let delta = 1
                if (this.isapplyrefund) {
                  delta = 2
                }
                uni.navigateBack({
                  delta: delta,
                })
              },
            })
          }
        } else {
          this.$common.showToast(res?.e || err)
        }
      },
      //取消退款
      cancelReturnOrder: function (e) {
        this.$showModal({
          name: 'mcModal',
          title: '提示',
          content: '确定要取消退款申请吗？',
          success: (res1) => {
            if (res1.confirm) {
              this.handleModal({ type: 'cancle' })
            }
          },
        })
      },
      //填写物流单号
      inputexpress: function (e) {
        this.inputexpressinfor = e.detail.value
      },
      //提交物流信息
      async submitExpress() {
        const expressCompan = this.currentExpress.CompanyName
        if (this.$common.isNullOrEmpty(expressCompan)) {
          this.$common.showToast('请选择物流公司')
          return
        }
        const inputexpressNum = this.inputexpressinfor
        if (this.$common.isNullOrEmpty(inputexpressNum)) {
          this.$common.showToast('请选填写物流单号')
          return
        }
        this.$showModal({
          name: 'mcModal',
          title: '提示',
          content: '确认已经发货了吗？',
          success: (res1) => {
            if (res1.confirm) {
              this.handleModal({ type: 'confirm' })
            }
          },
        })
      },
      // 打开电话弹窗
      openPhoneModal: function () {
        this.isShowPhoneModal = true
      },
      // 关闭电话弹窗
      closePhoneModal: function () {
        this.isShowPhoneModal = false
      },

      // 显示弹框
      showfillinboxf() {
        this.showfillinbox = true
      },

      // 隐藏弹框
      hidefillinbox() {
        this.showfillinbox = false
      },

      catchtapfuc() {},

      bindPickerChange() {},

      showExpress() {
        this.isshowExpress = true
      },

      // 隐藏弹框
      hideExpress() {
        this.isshowExpress = false
      },

      changeExpress(e) {
        this.expressValue = e.detail.value
      },

      expressConfirm() {
        this.currentExpress = this.expressArr[this.expressValue]
        this.isshowExpress = false
      },
      //获取 “总计描述”
      getPriceDesc: function (payType, memberPay, price, bonus) {
        price = parseFloat(price).toFixed(2)
        bonus = parseFloat(bonus).toFixed(2)
        let priceDesc = '' //积分支付
        if (bonus > 0) {
          priceDesc += bonus + this.$store.getters.ext.jifen
        } //xx元+xx积分 混合支付
        if (bonus > 0 && price > 0) {
          priceDesc += '+'
        } //金额支付
        if ((bonus > 0 && price > 0) || (bonus <= 0 && price >= 0)) {
          priceDesc += price + '元'
        }
        return priceDesc
      },
    },
  }
</script>
<style lang="scss" scoped>
  .refunddetail {
    .refund-head {
      padding: 50rpx 32rpx 0;
      background: #fff;
      .box {
        padding: 32rpx;
        box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
        border-radius: 16rpx;
        .tit {
          display: flex;
          .left {
            flex: 1;
            color: $theme-color;
            font-size: 40rpx;
            font-weight: bold;
          }
          text {
            font-size: 24rpx;
            color: #999;
          }
        }
        .tips {
          margin-top: 20rpx;
          color: #666;
          font-size: 24rpx;
          line-height: 32rpx;
        }
        .info-box {
          display: flex;
          align-items: center;
        }
        .fillinfo {
          display: inline-block;
          height: 56rpx;
          line-height: 56rpx;
          font-size: 28rpx;
          color: #fff;
          padding: 0 28rpx;
          margin: 20rpx 0;
          border-radius: 30rpx;
          background: $btn-bg;
        }
        .refund-address {
          font-size: 26rpx;
          color: #5970a0;
          line-height: 26rpx;
          padding: 24rpx;
        }
        .timeinfor {
          font-size: 22rpx;
          color: #f76a49;
          line-height: 30rpx;
        }
        .lookup {
          margin: 20rpx 0;
          color: #5970a0;
          font-size: 28rpx;
        }
      }
    }
    .refund-speed {
      margin: 0 0 20rpx;
      padding: 50rpx 70rpx 40rpx;
      background: #fff;
      .item {
        display: flex;
        position: relative;
        &:first-of-type {
          .line {
            display: none;
          }
        }
        .line {
          width: 136rpx;
          height: 2rpx;
          background: #ddd;
          margin-top: 12rpx;
        }
        .box {
          text-align: center;
          width: 50rpx;
          .circle {
            width: 32rpx;
            height: 32rpx;
            line-height: 32rpx;
            border-radius: 30rpx;
            background: #ddd;
            margin: 0 auto;
            color: #fff;
            &.current {
              width: 48rpx;
              height: 48rpx;
              border: 8rpx solid #ddd;
            }
          }
          text {
            color: #999;
            display: block;
            font-size: 22rpx;
            margin-top: 15rpx;
          }
        }
        &.complete {
          .line {
            background: #ddd;
          }
          .box {
            .circle {
              background: #666;
            }
            text {
              color: #666;
            }
          }
        }

        .confirmtime {
          position: absolute;
          bottom: -70rpx;
          left: 50rpx;
          padding: 0 16rpx;
          line-height: 50rpx;
          background: #fff7d6;
          white-space: nowrap;
          color: $theme-color;
          font-size: 20rpx;
        }
      }
    }
    .return {
      height: 112rpx;
      line-height: 112rpx;
      padding: 0 32rpx;
      background: #fff;
      .left {
        font-size: 32rpx;
        color: #444;
      }
      .money {
        margin-left: 30rpx;
        font-size: 32rpx;
        color: $theme-color;
        position: relative;
        .moneytips {
          bottom: -32rpx;
          color: #999;
          word-break: keep-all;
          white-space: nowrap;
          font-size: 22rpx;
        }
      }
    }
    .refundinfo {
      font-size: 28rpx;
      .tit {
        height: 80rpx;
        line-height: 80rpx;
        padding: 0 32rpx;
        color: #999;
      }
      .list {
        padding: 20rpx 32rpx;
        background: #fff;
        .item {
          padding: 12rpx 0;
          display: flex;
          .name {
            width: 120rpx;
            color: #999;
          }
          .value {
            margin-left: 40rpx;
            width: 526rpx;
            color: #444;
          }
        }
      }
    }
    .concact {
      padding: 30rpx;
      text-align: center;
      text {
        color: #5970a0;
        font-size: 26rpx;
      }
    }
  }

  .fixb_btn {
    button {
      border: 1rpx solid rgba(5, 5, 5, 0.1);
      background: #fff;
      color: #444;
      &.btn2 {
        color: #fff;
        background: $btn-bg;
      }
    }
  }

  .fillinbox {
    position: fixed;
    top: 0;
    left: 0;
    z-index: 99;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.6);
    .main {
      width: 100%;
      position: absolute;
      left: 0;
      bottom: -100%;
      padding: 32rpx 0 0;
      background: #ffffff;
      border-radius: 24rpx 24rpx 0 0;
      animation: movetop 0.5s forwards;
      .title {
        text-align: center;
        font-size: 32rpx;
        color: #444;
        padding-bottom: 32rpx;
        border-bottom: 1rpx solid $border-gray-color;
      }
      .list {
        padding: 0 32rpx;
        .item {
          padding: 32rpx 0;
          border-bottom: 1rpx solid $border-gray-color;
          &:last-of-type {
            border-bottom: none;
          }
          .left {
            width: 140rpx;
            font-size: 32rpx;
            color: #444;
          }
          .right {
            flex: 1;
            width: 516rpx;
            font-size: 32rpx;
            margin-left: 30rpx;
            text {
              color: #ccc;
            }
          }
          .placeholderclass {
            color: $gray-200;
          }
        }
      }
    }
    .submitbtn {
      padding: 16rpx 32rpx;
      background: #fff;
      color: #fff;
      button {
        width: 100%;
        line-height: 80rpx;
        background-image: $btn-bg;
        border-radius: 88rpx;
        color: $white;

        &.disabled {
          background: #ddd;
        }
      }
    }
  }
  .choiceExpress {
    position: fixed;
    top: 0;
    left: 0;
    z-index: 99;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.6);
    .main {
      width: 100%;
      position: absolute;
      left: 0;
      bottom: -100%;
      padding: 32rpx 0 0;
      background: #ffffff;
      border-radius: 24rpx 24rpx 0 0;
      animation: movetop 0.5s forwards;
      .btns {
        padding-bottom: 30rpx;
        border-bottom: 1rpx solid $border-gray-color;
        font-size: 32rpx;
        .cancal {
          color: #999;
          padding: 0 32rpx;
        }
        .title {
          flex: 1;
          text-align: center;
          color: #444;
        }
        .confirm {
          color: $theme-color;
          padding: 0 32rpx;
        }
      }
      picker-view {
        height: 400rpx;
        picker-view-column {
          .item {
            text-align: center;
            font-size: 32rpx;
            color: #000;
            line-height: 80rpx;
          }
        }
        .indicator {
          height: 80rpx;
          line-height: 80rpx;
        }
      }
    }
  }
  .refund-addresspop {
    height: 85%;
    .infortitle {
      background: #fff7d6;
      color: #c8924b;
      font-weight: bold;
      font-size: 24rpx;
      text-align: center;
      height: 64rpx;
      line-height: 64rpx;
      border-radius: 16rpx 16rpx 0 0;
    }
    .list {
      padding: 0 32rpx;
      .item {
        padding: 40rpx 0;
        display: flex;
        border-bottom: 1rpx solid $border-gray-color;

        .left {
          width: 140rpx;
          font-size: 32rpx;
          color: #444;
          white-space: nowrap;
        }
        .right-box {
          display: flex;
          flex-direction: column;
        }
        .right {
          font-size: 32rpx;
          margin-left: 30rpx;
          color: #444;
          font-weight: bold;
          line-height: 45rpx;
        }
        .copy {
          font-size: 26rpx;
          color: #5970a0;
          line-height: 26rpx;
          padding: 20rpx 20rpx 20rpx 0;
          margin-left: 30rpx;
        }
      }
    }
  }
  @keyframes movetop {
    0% {
      bottom: -100%;
    }
    100% {
      bottom: 0;
    }
  }
</style>
