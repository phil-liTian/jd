<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle" :showBack="false"></mc-head>
    <view class="park-body">
      <template v-if="statu == 1">
        <view class="wrap_content">
          <view class="park-leave-tips">
            <text class="uiconfont uicon-message message-icon"></text>
            请在{{ orderInfo.DelayTime }}分钟内驶离{{ orderInfo.ParkName }}
          </view>

          <view class="park-result-content">
            <image src="https://i1.mallcoo.cn/mc/6471r43b-96cd-494e-9f6e-7e64106b8f3f.png"></image>
            <text class="result_tip">缴费成功</text>
            <view class="price f-bold-600">
              <text>{{ orderInfo.OrderPrice }}</text>
              <view class="unit">
                元
                <view v-if="orderInfo.Deduction > 0" class="discount_box">
                  <view class="triangle"></view>
                  <view class="discount_wrap">已优惠{{ orderInfo.Deduction }}元</view>
                </view>
              </view>
            </view>
          </view>

          <view v-if="bindShow" class="card_box animated fadeIn" :data-url="pageLinkConfig.addBindCar" @click="gotoPage">
            <view class="card_title">
              <text class="title">绑定车牌享优惠</text>
              <view>
                <view v-for="(item, index) in authChannels" :key="index" :class="'paricon ' + item"></view>
                <text class="tit_desc">免密支付</text>
              </view>
            </view>
            <view class="card_wrap">
              <view class="wrap_left">
                <view class="title">享受停车优惠</view>
                <view class="title">体验极速离场</view>
              </view>
              <view class="bind_btn btnHigh f-bold-600">一步绑定</view>
            </view>
          </view>

          <view class="list_item_wrap">
            <view v-if="orderInfo.OrderPrice > 0 && isOpenInvoice" class="list_item" @click="openInvoice">
              <view class="title">开发票</view>
              <view class="right_arrow"></view>
            </view>
            <view class="list_item" :data-url="pageLinkConfig.orderDetail" @click="gotoPage">
              <view class="title">订单详情</view>
              <view class="right_arrow"></view>
            </view>
            <view v-if="placeInfo.space" class="list_item" :data-url="placeInfo.url" @click="gotoPage">
              <view class="title">车位信息</view>
              <view class="right_arrow">
                <text class="bind_plate_num">{{ placeInfo.space }}</text>
              </view>
            </view>
          </view>

          <view v-if="adv.img" class="adv_place" :data-url="adv.url" @click="gotoPage">
            <view class="adv_img" :style="'background-image:url(' + adv.img + ')'"></view>
          </view>
        </view>
        <view class="phone" v-if="orderInfo.ParkTel">
          <view class="phone-inner" @click="showPhoneBox"><text class="uiconfont uicon-linetel"></text>客服电话</view></view
        >
      </template>

      <template v-if="statu == 2">
        <view class="fail_box">
          <image src="https://i1.mallcoo.cn/mc/657dyfd0-1f24-4b52-aa63-54f558df53ee.png"></image>
          <view class="title">缴费失败</view>
          <view class="fail_wrap">{{ failInfo.reason }}</view>
          <view class="fail_tip" v-if="failInfo.tip">{{ failInfo.tip }}</view>
          <view class="btn_box" v-if="failInfo.hasBtn">
            <view class="btn btn_cancel" data-routetype="replace" :data-url="pageLinkConfig.parkIndex" @click="gotoPage">返回停车首页</view>
            <view class="btn btn_main btnHigh f-bold-600" data-routetype="replace" :data-url="pageLinkConfig.feeDetails" @click="gotoPage">再试一次</view>
          </view>
        </view>
      </template>
    </view>

    <!-- 定制开票按钮 -->
    <mc-park-invoice :isShow.sync="invoiceShow" @confirm="openInvoice"></mc-park-invoice>

    <!-- 查询缴费结果弹框 -->
    <mc-park-orderresult :isShow="orShow" :minu="minu" :move="orMove"> </mc-park-orderresult>

    <!-- 拨打客服电话 -->
    <mc-phonemodal :isShow.sync="isShowPhone" @close="closePhoneBox" :phone="orderInfo.ParkTel"></mc-phonemodal>

    <!-- 弹框 -->
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import util from '../utils/index'

  import parkInvoiceMixin from '../utils/invoice-mixin'
  import parkDefaultMixin from '../utils/mixin'
  import mcParkOrderresult from '../components/mc-park-orderresult/mc-park-orderresult'
  import mcParkInvoice from '../components/mc-park-invoice/mc-park-invoice'

  export default {
    mixins: [parkDefaultMixin, parkInvoiceMixin],
    data() {
      return {
        headTitle: '缴费结果',
        isShowPhone: false,
        orderInfo: {},
        adv: {
          url: '',
          img: '',
        },
        placeInfo: {
          url: '',
          space: '',
        },
        statu: 0,
        failInfo: {
          reason: '',
          tip: '',
          hasBtn: true,
        },
        orShow: false,
        minu: 0,
        orMove: false,
        isOper: false,
        orderTradeNo: '',
        payCenterCount_F: 5,
        payCenterCount: 5,
        payCenterInterval: null,
        isSuc: false,
        payCenterTime: 1200,
        bindCarGet: false,
        isOpenInvoice: false,
        authChannels: [],
        bindShow: false,
        pid: '',
        orderid: '',
        orderID: '',
        loading: false,
        isPark: 0,
        invoiceShow: false, //定制开票控制
      }
    },
    components: {
      mcParkOrderresult,
      mcParkInvoice,
    },
    onLoad() {
      const { pid, orderid } = this.$Route.query

      this.pid = pid || 0
      this.orderid = orderid

      this.getAdv()
      this.getOrderDetail()
      this.getInvocieSet()
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '缴费结果',
      }
    },
    computed: {
      pageLinkConfig() {
        return {
          addBindCar: `/v/park/bindCar/addBindCar?plate=${encodeURIComponent(this.orderInfo.PlateNo)}&carInputType=${this.orderInfo.CarInputType}`,
          orderDetail: `/v/park/order/details?orderid=${this.orderid}&pid=${this.pid}`,
          parkIndex: `/v/park/index/index?pid=${this.pid}`,
          feeDetails: `/v/park/parkFee/feeDetails?pid=${this.pid}&plate=${encodeURIComponent(this.orderInfo.PlateNo)}&barcode=${encodeURIComponent(this.orderInfo.Barcode)}&carInputType=${this.orderInfo.CarInputType}`,
        }
      },
      ...mapGetters(['mid', 'uid', 'domain', 'platform']),
    },
    methods: {
      async getAdv() {
        const res = await this.$axios({
          url: 'api/content/Recommend/GetRecommend',
          data: {
            RefID: 0,
            MallID: this.mid,
            ModuleID: 2, //车场
            SubModuleID: 21, //车场缴费详情
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          if (result.Photo) {
            this.adv.img = this.$common.formatImgUrl(result.Photo, 750, 240, 3, 80, '_raw')
          }
          this.adv.url = result.ResUrl
        }
      },
      async getOrderDetail() {
        this.orShow = true

        const res = await this.$axios({
          url: 'api/park/ParkFee/GetParkFeeOrderDetailV3',
          data: {
            MallID: this.mid,
            OrderID: this.orderid,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          this.orMove = true
          this.minu = result.DelayTime
          this.pid = result.ParkID
          this.orderID = result.ID
          this.orderTradeNo = result.OrderTradeNo

          result.Deduction = this.$common.priceToYuan(result.ParkingFee - result.OrderPrice + result.ChargeAmount)
          result.OrderPrice = parseFloat(this.$common.priceToYuan(result.OrderPrice))
          let statu = result.OrderStatus ? 1 : 0

          if ((result.PayChannel === '线上缴费' && (result.ParkOrderStatus == 4 || result.ParkOrderStatus == 3)) || (['无感停车', '线下缴费'].includes(result.PayChannel) && result.ParkOrderStatus == 3)) {
            if (result.ParkOrderStatus == 4) {
              const { reasonStr, tipStr } = this.getReasonAndTip(4)

              let reason = reasonStr
              let tip = tipStr
              let hasBtnBool = true

              if (result.ExternCallStatus == 0) {
                const { reasonStr, tipStr } = this.getReasonAndTip(1)
                reason = reasonStr
                tip = tipStr
              } else if (result.ExternCallStatus == -1 && (result.PayOrderID == null || result.PayOrderID == '')) {
                const { reasonStr, tipStr } = this.getReasonAndTip(2)
                reason = reasonStr
                tip = tipStr
                hasBtnBool = false
              }

              statu = 2

              this.failInfo = {
                reason: reason,
                tip: tip,
                hasBtn: hasBtnBool,
              }
            }

            this.loadingMoveHide()
          } else {
            this.openGetPay()
          }

          this.orderInfo = result
          this.statu = statu

          if (result.OrderStatus) {
            this.bindCarContent()
            // 获取定制开票配置
            this.getInvoiceSetting()
          }

          this.getCarLocation()
        }
      },
      getTempName(id) {
        let temp = ''

        switch (id) {
          case 1:
            temp = 'zfbicon'
            break

          case 2:
          case 7:
            temp = 'wxicon'
            break

          case 4:
            temp = 'zsicon'
            break

          case 5:
            temp = 'yhkicon'
            break

          case 6:
            temp = 'jdicon'
            break

          default:
        }
        return temp
      },
      getReasonAndTip(id) {
        let reasonStr = ''
        let tipStr = ''

        switch (id) {
          case 1:
            reasonStr = '抱歉，通知停车场失败，请再次尝试缴费，如再次失败请线下查缴停车费或联系服务台'
            tipStr = '如本订单使用了优惠或已进行支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉'
            break
          case 2:
            reasonStr = '抱歉，支付下单失败，请在线下查缴停车费，如有疑问请联系车场或商场服务台'
            tipStr = ''
            break
          case 3:
            reasonStr = '抱歉，支付结果查询失败，请在线下查缴停车费，如有疑问请联系车场或商场服务台'
            tipStr = '如本订单使用了优惠或已进行支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉'
            break
          case 4:
            reasonStr = '抱歉，订单已关闭，请重新缴费并尽快完成支付，如有疑问请联系车场或商场服务台'
            tipStr = '如您使用了会员权益或进行了支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉'
            break
          default:
            reasonStr = ''
            tipStr = ''
        }

        return {
          reasonStr,
          tipStr,
        }
      },
      async bindCarContent() {
        if (this.bindCarGet) return
        this.bindCarGet = true

        if (this.orderInfo.PlateNo !== '') {
          const res = await this.$axios({
            url: 'api/park/BindCar/GetBindCarCondition',
            data: {
              MallID: this.mid,
              UID: this.uid,
            },
          })

          if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
            const { BindCarInfo, AuthChannels, IsSupportNoPwdPay, IsSupportRightsPay } = res.d

            let isBind = false
            if (this.uid > 0 && BindCarInfo?.length) {
              isBind = BindCarInfo.some((item) => item.PlateNo == this.orderInfo.PlateNo)
            }

            this.authChannels = AuthChannels.map((item) => this.getTempName(item))
            this.bindShow = !isBind && (IsSupportRightsPay || (IsSupportNoPwdPay && AuthChannels.length)) && this.orderInfo.CarInputType !== 1
          }
        }
      },
      stateShow(statu, errorId = '', hasBtnBool = false) {
        const { reasonStr, tipStr } = this.getReasonAndTip(errorId)

        if (statu == 1) {
          this.bindCarContent()
          this.orderInfo.ParkOrderStatus = 3
          // 获取定制开票配置
          this.getInvoiceSetting()
        }

        this.statu = statu
        this.failInfo = {
          reason: reasonStr,
          tip: tipStr,
          hasBtn: hasBtnBool,
        }
      },
      openGetPay() {
        clearInterval(this.payCenterInterval)
        this.payCenterInterval = setInterval(() => {
          if (!this.isOper && this.payCenterCount > 0 && !this.isSuc) {
            this.getPayCenter()
            return
          }

          if (this.payCenterCount < 1) {
            //失败
            clearInterval(this.payCenterInterval)
          }
        }, this.payCenterTime)
      },
      async getPayCenter() {
        if (this.isOper) return
        this.isOper = true

        const res = await this.$axios({
          url: 'api/park/ParkFee/GetPayCenterOrderState_New',
          data: {
            OrderTradeNo: this.orderTradeNo,
            Count: this.payCenterCount_F - this.payCenterCount + 1,
          },
        })

        this.isOper = false

        if (res.m) {
          if (res.m === 1) {
            if (!this.$common.isNullOrEmpty(res.d)) {
              const result = res.d
              this.payCenterCount--
              clearInterval(this.payCenterInterval)

              if (result.PayOrderState == 3 || result.PayOrderState == 5) {
                this.stateShow(1)
              } else {
                this.stateShow(2, 3)
              }

              this.isSuc = true
              this.loadingMoveHide()
            }
          } else {
            if (!this.$common.isNullOrEmpty(res.d)) {
              const result = res.d
              if (result.ExternCallStatus !== 2) {
                this.payCenterCount--

                if (result.ExternCallStatus !== -1) {
                  clearInterval(this.payCenterInterval)
                  if (result.ExternCallStatus === 1) {
                    this.stateShow(1)
                  } else {
                    this.stateShow(2, 1, true)
                  }
                  this.isSuc = true
                  this.loadingMoveHide()
                }
              } else if (result.ParkOrderStatus != 1 && result.ParkOrderStatus != 0) {
                clearInterval(this.payCenterInterval)
                switch (result.ParkOrderStatus) {
                  case 2:
                  case 3:
                    this.stateShow(1)
                    break

                  case 4:
                    this.stateShow(2, 4, true)
                    break
                  default:
                }
                this.isSuc = true
                this.loadingMoveHide()
              }
            }
          }
        } else {
          this.payCenterCount--
        }
      },
      async getCarLocation() {
        const res = await this.$axios({
          url: 'api/park/Park/ParkBaseInfoWithoutDesc',
          data: {
            ParkID: this.pid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d

          if (result.IsShowParkLocation) {
            this.placeInfo.url = result.CarLocationUrl ? result.CarLocationUrl.replace('{0}', this.orderInfo.PlateNo) : ''
            this.getCarLocationNotCheck()
          }
        }
      },
      async getCarLocationNotCheck() {
        const res = await this.$axios({
          url: 'api/park/Park/GetCarLocationNotCheck',
          data: {
            MallID: this.mid,
            ParkID: this.pid,
            PlateNo: this.orderInfo.PlateNo,
            pageIndex: 1,
            pageSize: 1,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d) && res.d.length) {
          const result = res.d[0]

          if (result.SpaceNo != null) {
            this.placeInfo.space = result.SpaceNo
          }
        }
      },
      async getInvocieSet() {
        const res = await this.$axios({
          url: 'api/park/Invoice/InvoiceSet',
          data: {
            MallID: this.mid,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.InvoiceType === 1) {
            this.isPark = res.d.IsParkInvoice || 0
            this.isOpenInvoice = true
          }
        }
      },
      async gotoInvoice() {
        if (this.loading || this.orderID === '') return
        this.loading = true

        const res = await this.$axios({
          url: 'api/park/Invoice/Apply',
          data: {
            MallID: this.mid,
            OrderIDs: [this.orderID],
            ReturnUrl: `${this.domain}v/park/order/list?mid=${this.mid}&pid=${this.pid}`,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })

        this.loading = false

        if (res.m) {
          if (res.m === 1) {
            const url = util.createWholeUrl(`/Invoice/Details?msg=${res.e}`)
            this.$common.goRoutePage({ url })
          } else {
            this.gotoParkErrorPage({
              msg: res.e || '',
            })
          }
        } else {
          this.$common.showToast('开票失败')
        }
      },
      async gotoInvoiceCenter() {
        if (this.loading || this.orderID === '') return
        this.loading = true

        const res = await this.$axios({
          url: 'api/park/Invoice/ApplyIC',
          data: {
            UID: this.uid || 0,
            MallID: this.mid,
            OrderIDs: [this.orderID],
            ReturnUrl: `${this.domain}v/park/order/list?mid=${this.mid}&pid=${this.pid}`,
            IsPark: this.isPark,
            PkIds: [this.pid],
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })

        this.loading = false

        if (res.m) {
          if (res.m === 1) {
            const result = res.d
            if (!this.$common.isNullOrEmpty(result.ReturnUrl)) {
              this.$common.goRoutePage({ url: result.ReturnUrl })
            } else if (!this.$common.isNullOrEmpty(result.InvoiceOrderNo)) {
              this.$common.goRoutePage({
                url: `/v/invoicecenter/apply?orderno=${result.InvoiceOrderNo}`,
              })
            }
          } else {
            this.$showModal({
              showCancel: false,
              content: res.e || '',
            })
          }
        } else {
          this.$common.showToast('开票失败')
        }
      },
      loadingMoveHide() {
        this.orShow = false
        this.orMove = false
      },
      closePhoneBox() {
        this.isShowPhone = false
      },
      showPhoneBox() {
        this.isShowPhone = true
      },
    },
  }
</script>

<style>
  page {
    min-height: 100vh;
    background-color: #fff;
  }
</style>

<style lang="scss" scoped>
  @import '../assets/css/reset';
  .park-page {
    position: relative;
    min-height: 100vh;
    padding-bottom: 110rpx;
  }
  .animated {
    animation-duration: 2s;
  }
  .phone {
    position: absolute;
    left: 50%;
    transform: translateX(-50%);
    bottom: 0;
    padding: 24rpx 0 48rpx;
    text-align: center;
    .phone-inner {
      display: inline-block;
      vertical-align: middle;
      line-height: 26rpx;
      font-size: 26rpx;
      color: #5970a0;
      .uicon-linetel {
        &::before {
          font-size: 24rpx;
          margin-right: 4px;
        }
      }
    }
  }
  .park-leave-tips {
    display: flex;
    align-items: center;
    min-height: 80rpx;
    padding: 24rpx 32rpx;
    font-size: 28rpx;
    color: $theme-color;
    background-color: #fff8ee;
    .message-icon {
      align-self: flex-start;
      margin-right: 4px;
    }
  }

  .park-result-content {
    position: relative;
    display: flex;
    flex-direction: column;
    align-items: center;
    height: 416rpx;
    image {
      width: 128rpx;
      height: 128rpx;
      margin-top: 64rpx;
    }
    .result_tip {
      margin-top: 32rpx;
      font-size: 32rpx;
      color: #45bb44;
      text-align: center;
      line-height: 32rpx;
    }
    .price {
      display: flex;
      align-items: flex-end;
      margin-top: 32rpx;
      font-size: 64rpx;
      color: $level1-font-color;
      text-align: center;
      line-height: 64rpx;
    }
    .unit {
      position: relative;
      font-size: 24rpx;
      color: $level2-font-color;
      line-height: 24rpx;
    }
  }

  .discount_box {
    position: absolute;
    left: 16rpx;
    top: -30rpx;
    display: flex;
    align-items: center;
    height: 48rpx;
    .triangle {
      width: 0;
      height: 0;
      border-width: 25rpx;
      border-style: solid;
      border-color: transparent rgba(#f76a49, 0.08) transparent transparent;
    }
    .discount_wrap {
      display: flex;
      align-items: center;
      min-width: 150rpx;
      height: 48rpx;
      padding: 0 16rpx 0 16rpx;
      font-size: 28rpx;
      color: #f76a49;
      text-align: center;
      white-space: nowrap;
      border: 1px solid transparent;
      border-radius: 0 4rpx 4rpx 0;
      background-color: rgba(#f76a49, 0.08);
    }
  }

  .card_box {
    width: 686rpx;
    height: 240rpx;
    margin: 0 auto;
    box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.04);
    border-radius: 16rpx;
    .card_title {
      display: flex;
      align-items: center;
      justify-content: space-between;
      height: 80rpx;
      padding: 0 24rpx;
      background-color: $theme-opacity-color;
      border-radius: 16rpx 16rpx 0px 0px;
      .title {
        font-size: 30rpx;
        color: $theme-color;
        line-height: 28rpx;
      }
      .tit_desc {
        font-size: 20rpx;
        color: $level2-font-color;
        line-height: 20rpx;
      }
      .weixin {
        font-size: 20rpx;
        color: $level2-font-color;
        line-height: 20rpx;
        background: url('https://i1.mallcoo.cn/mc/6277re11-ad2f-4c5c-b325-be1750a0b00f_800x1_3_0_0.png') no-repeat 0 center;
        background-size: 20rpx 20rpx;
        padding-left: 32rpx;
      }
    }
  }

  .card_wrap {
    display: flex;
    align-items: center;
    justify-content: space-between;
    height: 160rpx;
    padding: 0 24rpx;
    border-radius: 0px 0px 16rpx 16rpx;
    .wrap_left {
      display: flex;
      flex-direction: column;
      .title {
        display: flex;
        align-items: center;
        font-size: 28rpx;
        color: $level1-font-color;
        line-height: 50rpx;
        &::before {
          content: '';
          width: 10rpx;
          height: 10rpx;
          margin-right: 16rpx;
          border: 2rpx solid $theme-color;
          border-radius: 50%;
        }
      }
    }
    .bind_btn {
      display: flex;
      align-items: center;
      justify-content: center;
      width: 176rpx;
      height: 64rpx;
      font-size: 28rpx;
      line-height: 28rpx;
      border-radius: 32px;
    }
  }

  .list_item_wrap {
    padding: 0 32rpx;
    .list_item {
      display: flex;
      align-items: center;
      justify-content: space-between;
      width: 100%;
      height: 120rpx;
      &:not(:last-child) {
        border-bottom: 2rpx solid $border-gray-color;
      }
      .title {
        font-size: 32rpx;
        color: $level1-font-color;
        line-height: 32px;
      }
    }
  }

  .bind_plate_num {
    position: relative;
    padding: 4rpx 16rpx;
    font-size: 24rpx;
    color: $theme-color;
    border-radius: 20rpx;
    background-color: #f8f8f8;
    &::before {
      content: '\e610';
      font-family: 'uiconfont';
      font-size: 16rpx;
      color: currentColor;
      margin-right: 4rpx;
    }
  }

  .fail_box {
    position: relative;
    padding: 64rpx 96rpx 0;

    image {
      display: block;
      width: 128rpx;
      height: 128rpx;
      margin: 0 auto;
    }

    .title {
      margin-top: 64rpx;
      font-size: 36rpx;
      color: $level1-font-color;
      text-align: center;
      line-height: 36rpx;
    }

    .fail_wrap {
      font-size: 28rpx;
      color: $level2-font-color;
      text-align: center;
      line-height: 40rpx;
      margin-top: 32rpx;
    }

    .fail_tip {
      width: 558rpx;
      margin-top: 32rpx;
      padding: 16rpx 32rpx 16rpx 64rpx;
      font-size: 24rpx;
      color: $level2-font-color;
      line-height: 32rpx;
      background: url('data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAA7ZJREFUWAm9l71rU1EYxvPRJhiXCg62Sdp8tODgYHGw1KU4FlEcHHXu6qIWoWDBUvwLOooOLk4iLoJ0sVRF6mbBJk2bpAERLAiVpE3i74n31tvbe5LcCD1w+r73Pe/zvE/OPR+3gcB/tHw+/1b9PygCwV7Bm5ubA41G46fwoVDoTDqd3u2FK9QLyCp6KB4Bh75fvp4FDA8P/6LYd3XL91u7lX9MAFN7nj7ViS0YDB7EYrEL6vI75YtT3J3yAiyqr7lcrkmf7ZjcZYK4xCluN6TPHeDXvGg2m4+ILwAoZzKZZ84cxkJbW1sT9Xp9gtwhjRHbCYfDqyMjI6vEGs58OO4wvqCYuJ1j8o8JYDXPo/Y0Y/cAHE4ZJJFCoTDDNM7inxMYK9NqCAowVqEvplKpJbA1DYjDynsi7r/Z//4aV2+pVErE4/EyBM1yuZysVquvILpoke7hLzNW0DN+Cn8KG7PGv0Sj0evgi8SC4OOJRKKkMXczCrATreIfIBqkyC52PhKJLCWTyd92jmyxWDxVq9VmyJkjZwBbQcRliXDmuf22AiCKMKUqrl++QeFpCn9zkzifETKGkDfERhGxxrRrrbRehzPP9o9tQ3tAVu9cxSHY7aa4MBKoXGHAjotDcVMzCgAcore2Ina+0y93FlCuMIphH9CNdYLaJuRds5LzbLuHqK+jfJKV/R5/r7+//yykR9658ts1rYn9/f0fFI+xRa+wM1bww9R7DGfGwr7uI6g9GrfJKPwUf137XDHGl/0WF04YtvMy7rTFtQL3GM/34cS02qTOgZtcJlf1yECORbMuH5VDSsQW9NxLE9biaB1Y4mYGbhHPio/b9F1fNpv9hK9+Io1X/NJZyLg4UL6jRGzKCfDj21ibywtrFKCzXQCma0oLygvcLiaMsMqxubzyjQKsi6WC+phOOC9wu5gwwiKiIi5TrlEAwAZ9UUDsnE44E4k7rlxhLOyiuNw59nM3R/Eqv2QcwMkfxSivcaHcwFYQMMrB8pG9fddrTSimMeUoVxgLa7wHNAttZ0AJaj1cx2sq3ukmFHdXApTIa2h9kGB1tg8q5m761fQjHyTuHPdz1wJsIMV9fZLZOJP1LYDvwUuc7RkvQvZ7ni332WvMFPMlgIU2yv5u+0HCt8AYF9GGqaA77ksA0x/lC+k51nMGeP/5dDp9G1t1FzI9+xLgJJGY7e3t1jXOf0b6eO26qJOnJwEqzrWag8j+jihxy2nv+xZhPIqdKj38A4qV7Ti+bs6O/57Z+U77B1ZwF8UH6QY6AAAAAElFTkSuQmCC')
        no-repeat 16rpx 16rpx;
      background-size: 32rpx 32rpx;
      background-color: #f8f8f8;
    }

    .btn_box {
      height: 96rpx;
      margin-top: 64rpx;
      display: flex;
      justify-content: space-between;
      .btn {
        display: flex;
        align-items: center;
        justify-content: center;
        flex: 1;
        border-radius: 48rpx;
        font-size: 36rpx;
        &:nth-child(2) {
          margin-left: 32rpx;
        }
        &.btn_cancel {
          background: #f8f8f8;
          border: 2rpx solid rgba(5, 5, 5, 0.1);
          color: #333;
          margin-right: 20rpx;
        }
        &.btn_main {
          box-shadow: none;
        }
      }
    }
  }

  .adv_place {
    padding: 0 32rpx;
    margin-top: 32rpx;
  }

  .adv_img {
    height: 220rpx;
    border-radius: 16rpx;
    background-size: cover;
    background-repeat: no-repeat;
    background-position: center center;
  }
  .paricon {
    display: inline-block;
    margin-right: 5px;
  }

  .wxicon,
  .zfbicon,
  .yhkicon,
  .zsicon,
  .jdicon {
    width: 12px;
    height: 12px;
    vertical-align: middle;
  }
  .wxicon {
    background: url(https://i1.mallcoo.cn/sp_mall/64h3s78e-0a85-4120-aa6a-c798aded3818.png) no-repeat;
    background-size: 100% 100%;
  }
  .zfbicon {
    background: url(https://i1.mallcoo.cn/sp_mall/64hes5e8-b90c-4c8a-a100-22e7f55e5a58.png) no-repeat;
    background-size: 100% 100%;
  }
  .yhkicon {
    width: 16px;
    background: url(https://i1.mallcoo.cn/sp_mall/69h3s0d0-a7df-4b7c-88de-136541a47654.png) no-repeat;
    background-size: 100% 100%;
  }
  .zsicon {
    background: url(https://i1.mallcoo.cn/sp_mall/67h0s305-642a-49c4-9be5-0e39a0021fa2.png) no-repeat;
    background-size: 100% 100%;
  }
  .jdicon {
    background-size: 100% 100%;
  }
</style>
