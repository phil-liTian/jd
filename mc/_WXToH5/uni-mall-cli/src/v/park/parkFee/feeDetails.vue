<template>
  <view class="park-page">
    <view class="park-body" v-if="orderInfo.isShow">
      <view class="content" :class="{ content_top: (!orderInfo.IsShowParkZeroPay && orderInfo.NeedPayAmount_Wait <= 0) || !orderInfo.IsUseRights }">
        <view v-if="!orderInfo.IsShowParkZeroPay && orderInfo.NeedPayAmount_Wait <= 0" class="top_tips df-ic-ai">
          <text class="uiconfont uicon-message tips_1"></text>
          <text class="ellipsis">尚未进入计费时间范畴，请直接开车离场</text>
        </view>

        <view v-if="!orderInfo.IsUseRights" class="top_tips df-sc">
          <view class="df-ic-ai">
            <text class="uiconfont uicon-message tips_1"></text>
            <text class="ellipsis">绑定车辆后享受商场权益抵扣</text>
          </view>
          <text class="bind_btn df-ic font12" data-routetype="replace" :data-url="pageLinkConfig.addBindCar" @click="gotoPage">去绑定</text>
        </view>

        <view class="card_item-container">
          <view class="card_item">
            <view class="card_content card_item-inner">
              <view class="pn_wrap df-ic">
                <text class="pn_pre df-ic">P</text>
                <text class="pn">{{ orderInfo.ParkName }}</text>
              </view>
              <view class="pay-info">
                <view>
                  <text class="pay-price font32 f-bold-600">{{ needPayAmount }}</text>
                  <text>元</text>
                </view>
                <text class="f_color999">应付金额</text>
              </view>
              <view :class="'pay-info-extend' + (orderInfo.ChargeAmount > 0 || orderInfo.Deduction > 0 ? ' pay-info-extend--open' : '')">
                <view class="pay-info-item df-sc">
                  <text class="font14 f_color999">总金额</text>
                  <text class="font14">{{ orderInfo.ParkingTotalFee }}元</text>
                </view>
                <view class="pay-info-item df-sc" v-if="orderInfo.PaidAmount > 0">
                  <text class="font14 f_color999">已付金额</text>
                  <text class="font14">-{{ orderInfo.PaidAmount }}元</text>
                </view>
                <view class="pay-info-item df-sc" v-if="orderInfo.ChargeAmount > 0">
                  <text class="font14 f_color999">加购服务</text>
                  <text class="font14">+{{ orderInfo.ChargeAmount }}元</text>
                </view>
                <view class="pay-info-item df-sc pay-info-Ditem" v-if="orderInfo.Deduction > 0">
                  <text class="font16">优惠金额</text>
                  <text class="font16">-{{ orderInfo.Deduction }}元</text>
                </view>
              </view>
            </view>
          </view>

          <view class="card_item">
            <!-- 优惠核心组件 -->
            <mc-discount ref="discountModal" :topHeight="dcTopHeight" :extraData="extraData" :refreshData="refreshData" @RefreshEvent="discountRefresh" @end="discountEnd"></mc-discount>
          </view>

          <view class="card_item">
            <view class="card_item-inner">
              <view class="card_item_tit">停车信息</view>
              <view class="info-list">
                <view class="info-item">
                  <text class="font14 f_color999">{{ orderInfo.PlateNo == '' ? '小票号' : '车牌号' }}</text>
                  <text class="font14 info-item-desc">{{ orderInfo.PlateNo == '' ? orderInfo.Barcode : orderInfo.PlateNo }}</text>
                </view>
                <view class="info-item">
                  <text class="font14 f_color999">入场时间</text>
                  <text class="font14 info-item-desc">{{ orderInfo.EntryTime }}</text>
                </view>
                <view class="info-item">
                  <text class="font14 f_color999">停车时长</text>
                  <text class="font14 info-item-desc">{{ orderInfo.ParkingTimeToDay }}</text>
                </view>
              </view>
            </view>
          </view>
        </view>

        <!-- 应用开发商 -->
        <view class="copyright-info">
          <view class="copyright">本服务由{{ orderInfo.MallName }}提供，猫酷提供技术支持</view>
          <view v-if="orderInfo.ParkTel.length" class="phone">
            <view class="phone-inner" @click="showPhoneBox">
              <text class="uiconfont uicon-linetel"></text>
              客服电话
            </view>
          </view>
        </view>
      </view>
    </view>

    <!-- 底部按钮 -->
    <view v-if="orderInfo.IsShowParkZeroPay || (orderInfo.isShow && orderInfo.NeedPayAmount_Wait > 0)" class="bottom_op">
      <view class="tip_txt font12 df-ic">
        <text>请于付款后{{ orderInfo.DelayTime }}分钟内离场，超时将加收停车费</text>
      </view>
      <view class="b_op df-ic-rev">
        <view :class="'btn_pay btnHG df-ic font16 ' + (isBtnDisWrapShow || feeLoading ? 'btn_disabled' : '')" data-tap="payOrder" @click.stop="tapProxy">
          <view class="df-ic">
            <view class="load-container">
              <view class="loadbtn">
                <view class="loader"></view>
              </view>
            </view>
            <text class="loadtxt" v-if="feeLoading">计算中</text>
            <text class="loadtxt" v-else-if="isBtnDisWrapShow">下单中</text>
            <text class="loadtxt" v-else-if="orderInfo.NeedPayAmount == 0 || (orderInfo.IsShowParkZeroPay && orderInfo.ParkingFee == 0)">确定</text>
            <text class="loadtxt" v-else>立即付款</text>
          </view>
        </view>
        <view class="font12">
          应付金额：<text class="price f-bold-600">{{ needPay }}</text
          >元
        </view>
      </view>
    </view>

    <!-- 下单遮罩蒙层 -->
    <view class="loadon_mask" v-if="isBtnDisWrapShow"></view>

    <!-- 弹框 -->
    <mc-modal ref="mcModal"></mc-modal>

    <!-- 待支付提示弹窗  -->
    <mc-modal ref="mcModal1">
      <view class="ml-list font16">
        <view class="dis-flex ml-item">
          <text class="tit">{{ waitOrder.PlateNo == '' ? '小票号' : '订单车辆' }}</text>
          <text class="val">{{ waitOrder.PlateNo == '' ? waitOrder.Barcode : waitOrder.PlateNo }}</text>
        </view>
        <view class="dis-flex ml-item" v-if="waitOrder.FreeAmount > 0">
          <text class="tit">已优惠</text>
          <text class="val">{{ waitOrder.FreeAmount }}元</text>
        </view>
        <view class="dis-flex ml-item">
          <text class="tit">待支付</text>
          <text class="val">{{ waitOrder.ParkingFee }}元</text>
        </view>
      </view>
    </mc-modal>

    <!-- 拨打电话弹窗 -->
    <mc-phonemodal :isShow.sync="isShowPhone" :phone="orderInfo.ParkTel"></mc-phonemodal>

    <!--支付组件-->
    <mc-poppay ref="popPay" @closeCB="closepal"></mc-poppay>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import parkDefaultMixin from '../utils/mixin'
  import WxCountUp from '@/libs/utils/extra_library/countup.js'
  import { executeRiskCheck } from '@/libs/utils/util/risk_helper'

  let countUp = null

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '停车信息',
        plate: '',
        barcode: '',
        isOprate: false,
        orderInfo: {},
        waitOrder: {
          PlateNo: '',
          Barcode: '',
          FreeAmount: '',
          ParkingFee: '',
        },
        needPay: 0,
        waitId: 0,
        isShowPhone: false,
        isBtnDisWrapShow: false,
        feeLoading: true,
        isShowPay: false,
        needPayAmount: 0,
        extraData: {},
        refreshData: {},
        pid: '',
        mCOpendID: '',
        oMCOpendID: '',
        msgApplyId: '',
        subscribeMessageConfig: [
          {
            msgkey: 300,
            template: null,
          },
        ],
        dcTopHeight: 0,
        carInputType: 0,
      }
    },
    onLoad() {
      const { pid, plate, barcode, MCOpendID, carInputType } = this.$Route.query

      countUp = new WxCountUp(
        'needPayAmount',
        0,
        {
          decimalPlaces: 2,
          duration: 0.5,
        },
        this
      )

      this.pid = pid || 0
      this.plate = decodeURIComponent(plate || '')
      this.barcode = decodeURIComponent(barcode || '')
      this.oMCOpendID = MCOpendID || ''
      this.carInputType = carInputType || 0

      if (this.openMcOpenID) {
        this.getMcOpendID((mCOpendID) => {
          this.mCOpendID = mCOpendID
        })
      }

      if (!this.isShowPay) {
        this.getParkFeeInit()
      }

      this.updateTopHeightLayout()
      // #ifdef MP-WEIXIN || H5
      uni.onWindowResize(this.updateTopHeightLayout)
      // #endif
    },
    onUnload() {
      // #ifdef MP-WEIXIN || H5
      this.updateTopHeightLayout && uni.offWindowResize(this.updateTopHeightLayout)
      // #endif
    },
    onShow() {
      this.$store.dispatch('user/addUuidInfo', { busiType: 1 })
    },
    onPullDownRefresh() {
      this._pullRefresh(true)
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '停车信息',
      }
    },
    computed: {
      pageLinkConfig() {
        return {
          addBindCar: `/v/park/bindCar/addBindCar?plate=${encodeURIComponent(this.orderInfo.PlateNo)}&carInputType=${this.carInputType}`,
        }
      },
      ...mapGetters(['mid', 'uid', 'systemInfo', 'miniOpenId', 'wxOpenId', 'platform', 'domain']),
    },
    methods: {
      updateTopHeightLayout() {
        this.dcTopHeight = this.calcTopHeight(486)
      },
      calcTopHeight(w) {
        const res = uni.getSystemInfoSync()
        const rpxValue = w * (res.windowWidth / 750)
        const totalHeight = rpxValue
        return totalHeight
      },
      showPhoneBox() {
        this.isShowPhone = true
      },
      async getParkFeeInit(refresh = false) {
        if (this.$common.toNullTrim(this.plate) === '' && this.$common.toNullTrim(this.barcode) === '') {
          if (refresh) {
            uni.stopPullDownRefresh()
          }
          this.gotoParkErrorPage({
            pid: this.pid,
            msg: '请输入车牌或者小票号',
            routeType: 'replace',
          })
          return
        }

        this.isBtnDisWrapShow = false
        this.feeLoading = true

        if (this.isOprate) return
        this.isOprate = true

        const res = await this.$axios({
          url: 'api/park/ParkFee/GetParkFeeInit',
          data: {
            UID: this.uid,
            MallID: this.mid,
            ParkID: this.pid,
            PlateNo: this.plate,
            Barcode: this.barcode,
            IsVerifyWaitPay: true,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })

        this.isOprate = false

        if (refresh) {
          uni.stopPullDownRefresh()
        }

        if (res.m != null) {
          if (!this.$common.isNullOrEmpty(res.d) && (res.m === 1 || (res.m === -1 && res.d.MallName != null))) {
            //是否支持0元
            if (res.d.IsShowParkZeroPay || res.d.NeedPayAmount > 0) {
              const tempData = {
                MallID: this.mid,
                BusiID: this.pid,
                UID: this.uid,
                PlateNo: this.plate,
                Barcode: this.barcode,
                NeedPayAmount: res.d.NeedPayAmount,
                ParkingMinutes: res.d.ParkingMinutes,
                _OfflineDeduction: res.d.OfflineDeduction || '',
                FeeId: res.d.FeeId || '',
                canUse: res.d.IsUseRights,
                mType: 0,
                ExtendFields: JSON.stringify({
                  PlateNo: this.plate,
                  Barcode: this.barcode,
                  FeeId: res.d.FeeId || '',
                  UUID: await this.$store.dispatch('user/getLightUid'),
                  HasFirstDis: res.d.FreeAmount > 0,
                  Ext: res.d.Ext || '',
                }), //获取优惠信息
                timetip: new Date().valueOf(),
              }

              // 初始化优惠核心组件数据
              this.extraData = tempData
            }

            // 初始化信息
            this.init(res.d)
            //历史车牌添加
            this.addHistorty()
          } else if (res.m === 1129) {
            //有一笔待支付缴费订单
            const barcodeT = res.d.Barcode || ''

            this.$showModal({
              name: 'mcModal1',
              title: '您有一笔待支付缴费订单',
              cancelText: '取消订单',
              confirmText: '查看订单',
              cancelAutoClose: false,
              success: (res) => {
                if (res.confirm) {
                  //跳去订单快照页
                  this.$common.goRoutePage({
                    url: `/v/park/parkFee/feeSnapShot?orderid=${this.waitId}&pid=${this.pid}`,
                    routeType: 'replace',
                  })
                } else if (res.cancel) {
                  // 取消订单
                  this.cancelOrder()
                }
              },
            })

            this.waitOrder = {
              PlateNo: res.d.PlateNo || '',
              Barcode: barcodeT.length > 12 ? barcodeT.substring(0, 4) + '......' + barcodeT.substring(barcodeT.length - 4) : barcodeT,
              FreeAmount: this.$common.priceToYuan(res.d.FreeAmount),
              ParkingFee: this.$common.priceToYuan(res.d.ParkingFee),
            }
            this.waitId = res.d.WaitPayOrderId
          } else {
            let msg = res.e || '查询结果：向停车场查询到该车牌的停车信息无响应'
            if (msg.indexOf('查询结果：') === -1) {
              msg = '查询结果：' + msg
            }
            this.gotoParkErrorPage({ pid: this.pid, msg, routeType: 'replace' })
          }
        } else {
          this.gotoParkErrorPage({
            pid: this.pid,
            msg: '查询结果：向停车场查询该车牌的停车信息无响应',
            routeType: 'replace',
          })
        }
      },
      init(result, callback) {
        if (!this.$common.isNullOrEmpty(result)) {
          result.ParkingTotalFee = this.$common.priceToYuan(result.ParkingTotalFee)
          result.Deduction = this.$common.priceToYuan(result.ParkingFee - result.NeedPayAmount)
          result.ParkingFee = this.$common.priceToYuan(result.ParkingFee)
          result.NeedPayAmount = this.$common.priceToYuan(result.NeedPayAmount)
          result.PaidAmount = this.$common.priceToYuan(result.PaidAmount)

          result.NeedPayAmount_Wait = result.NeedPayAmount
          result.IsShowParkZeroPay = result.IsShowParkZeroPay || false

          this.needPay = result.NeedPayAmount

          this.orderInfo = {
            isShow: true,
            IsShowParkZeroPay: result.IsShowParkZeroPay,
            NeedPayAmount_Wait: result.NeedPayAmount_Wait,
            IsUseRights: result.IsUseRights,
            PlateNo: result.PlateNo,
            Barcode: result.Barcode,
            MallName: result.MallName,
            ParkName: result.ParkName,
            Deduction: result.Deduction,
            PaidAmount: result.PaidAmount,
            ParkingTotalFee: result.ParkingTotalFee,
            OfflineDeduction: result.OfflineDeduction,
            EntryTime: result.EntryTime,
            ParkingTimeToDay: result.ParkingSeconds ? this.$common.formatSecondsToDay(result.ParkingSeconds) : this.$common.formatMinutesToDay(result.ParkingMinutes),
            ParkTel: result.ParkTel,
            DelayTime: result.DelayTime,
          }

          this.$nextTick(() => {
            if (this.isIos) {
              countUp.update(result.NeedPayAmount)
              this.orderInfo.NeedPayAmount = result.NeedPayAmount
            } else {
              setTimeout(() => {
                countUp.update(result.NeedPayAmount)
                this.orderInfo.NeedPayAmount = result.NeedPayAmount
              }, 200)
            }
          })

          if (callback) {
            callback()
          }
        }
      },
      //任务形式查询费用
      async getParkFeeTask(data, callback) {
        const { Minutes, Amount } = data

        const url = 'api/park/ParkFee/GetParkFeeV3'

        this.$common.cancelToken({ url })

        const res = await this.$axios({
          url,
          data: {
            UID: this.uid,
            MallID: this.mid,
            ParkID: this.pid,
            PlateNo: this.plate,
            Barcode: this.barcode,
            FreeMinutes: Minutes,
            FreeAmount: Amount,
            timetip: new Date().getTime(),
          },
        })

        if (res.m === 1) {
          this.refreshPageData(res.d, callback)
        } else if (res.m === 1157) {
          const msg = res.e || '请求失败'
          //车场特殊错误弹窗处理
          this.$showModal({
            content: msg,
            showCancel: false,
            confirmText: '确认',
            success: (res) => {
              if (res.confirm) {
                this.getParkFeeInit()
              }
            },
          })
        } else if (res.m === 1129) {
          //有一笔待支付缴费订单
          this.$common.goRoutePage({
            url: `/v/park/parkFee/feeSnapShot?orderid=${res.d.WaitPayOrderId}&pid=${this.pid}`,
            routeType: 'replace',
          })
          this.waitId = res.d.WaitPayOrderId
        } else {
          const msg = res.e || '请求失败'
          this.gotoParkErrorPage({ pid: this.pid, msg, routeType: 'replace' })
        }
      },
      refreshPageData(result, callback) {
        if (!this.$common.isNullOrEmpty(result)) {
          this.orderInfo.ParkingTotalFee = result.ParkingTotalFee > 0 ? this.$common.priceToYuan(result.ParkingTotalFee) : 0
          this.orderInfo.ParkingFee = this.$common.priceToYuan(result.ParkingFee)

          const d = this.$refs.discountModal.getRightsModelList()
          const chargeAmount = d.freeData.ChargeAmount

          // 应付金额
          if (result.NeedPayAmount > 0) {
            this.orderInfo.NeedPayAmount = this.$common.priceToYuan(chargeAmount > 0 ? chargeAmount + result.NeedPayAmount : result.NeedPayAmount)
          } else {
            this.orderInfo.NeedPayAmount = chargeAmount > 0 ? this.$common.priceToYuan(chargeAmount) : 0
          }

          // 其他费用
          if (chargeAmount > 0) {
            this.orderInfo.ChargeAmount = this.$common.priceToYuan(chargeAmount)
          } else {
            this.orderInfo.ChargeAmount = 0
          }

          this.refreshData = {
            needFresh: true,
            data: result.NeedPayAmount,
            timetip: new Date().valueOf(),
          }
          this.orderInfo.PaidAmount = this.$common.priceToYuan(result.PaidAmount)

          // 优惠金额
          this.orderInfo.Deduction = this.$common.priceToYuan(result.ParkingFee - (result.NeedPayAmount > 0 ? result.NeedPayAmount : 0))

          this.needPay = this.orderInfo.NeedPayAmount
          this.deductionCN = this.orderInfo.Deduction > 0 ? this.deductionCN_S : this.deductionCN_h

          countUp.update(this.orderInfo.NeedPayAmount) //0元进入
        }
        callback && callback()
      },
      async addHistorty() {
        if (this.plate == '') return

        await this.$axios({
          url: 'api/park/ParkFee/AddCommonPlateNo',
          data: {
            MallID: this.mid,
            ParkID: this.pid,
            PlateNo: this.plate,
            OpenId: this.miniOpenId || this.wxOpenId,
            UID: this.uid,
            UUID: await this.$store.dispatch('user/getLightUid'),
            CarInputType: this.carInputType,
          },
        })
      },
      changeData() {
        this.getParkFeeInit()
      },
      _pullRefresh(refresh) {
        this.isShowPay = false
        this.getParkFeeInit(refresh)
      },
      async confirmOrder() {
        const result = this.$refs.discountModal.getRightsModelList()
        const OrderPrice = this.$common.signFigures(parseFloat(this.orderInfo.NeedPayAmount) * 100.0)
        const UUID = await this.$store.dispatch('user/getLightUid')

        const res = await executeRiskCheck({
          bizType: 'PARK',
          sendRequest: (tdHeader, riskVerifyData) => {
            this.isOprate = true
            this.isBtnDisWrapShow = true
            return this.$axios({
              url: 'api/park/ParkFee/PayFeeV31En', // PayFeeV31EnFK
              header: tdHeader,
              data: {
                Data: this.$common.encryptJson({
                  MallID: this.mid,
                  ParkID: this.pid,
                  UID: this.uid || 0,
                  OpenId: this.miniOpenId || this.wxOpenId,
                  MCOpenId: this.mCOpendID,
                  PlateNo: this.orderInfo.PlateNo,
                  Barcode: this.orderInfo.Barcode,
                  FreeMinutes: result.freeData.Minutes,
                  FreeAmount: result.freeData.Amount,
                  ChargeAmount: result.freeData.ChargeAmount,
                  OrderPrice: OrderPrice,
                  RightsModelList: result.list,
                  ReturnUrl: `${this.domain}v/park/order/payResult?mid=${this.mid}&orderid=`,
                  UUID,
                  AuthApplyId: this.msgApplyId || '',
                  CarInputType: this.carInputType,
                  ...riskVerifyData,
                }),
              },
            })
          },
        })

        this.isOprate = false
        this.isBtnDisWrapShow = false

        if (res.m === 352 || res.m === 353) {
          return
        }

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            if (!this.$common.isNullOrEmpty(res.d.PayOrderId)) {
              this.paytab(res.d.PayOrderId) //打开收银台
            } else {
              // 跳转支付结果页
              this.$common.goRoutePage({
                url: `/v/park/order/payResult?orderid=${res.d.OrderID}&pid=${this.pid}`,
                routeType: 'replace',
              })
            }
          }
        } else if (res.m === 1125) {
          //支付价格已过期请取消订单重新下单
          this.$showModal({
            title: '停车费已变动',
            content: '抱歉，停车费已变动，请重新确认订单后尽快付款',
            showCancel: false,
            confirmText: '确认',
            success: (res) => {
              if (res.confirm) {
                this.getParkFeeInit()
              }
            },
          })
        } else if (res.m === 1134) {
          //支付预下单失败
          this.$common.goRoutePage({
            url: `/v/park/order/payResult?orderid=${res.d.OrderID}&pid=${this.pid}`,
            routeType: 'replace',
          })
        } else if (res.m === 1166) {
          //0元停车费
          this.getParkFeeInit()
        } else {
          if (res?.errMsg?.indexOf('abort') > -1 || res?.errMsg?.indexOf('fail timeout') > -1) {
            this.$showModal({
              title: '核对停车费用失败',
              content: '向停车场核对停车费用无响应，请重试',
              showCancel: false,
              confirmText: '确认',
              success: (res) => {
                if (res.confirm) {
                  this.getParkFeeInit()
                }
              },
            })
          } else {
            this.gotoParkErrorPage({ pid: this.pid, msg: res.e || '', routeType: 'replace' })
          }
        }
      },
      async payOrder() {
        if (this.isOprate || this.feeLoading) return
        this.isOprate = true
        this.isBtnDisWrapShow = true

        const result = this.$refs.discountModal.getRightsModelList()
        const OrderPrice = this.$common.signFigures(parseFloat(this.orderInfo.NeedPayAmount) * 100.0)

        if (OrderPrice >= 100 && result.freeData.Amount == 0 && result.freeData.Minutes == 0 && result.hasDiscount) {
          if (!this.orderInfo.IsUseRights) {
            this.$showModal({
              title: '您有优惠尚未使用',
              content: '您需要绑定该车牌后，才能使用优惠抵扣停车费',
              cancelText: '继续缴费',
              confirmText: '去绑定车牌',
              success: async (res) => {
                if (res.confirm) {
                  this.isOprate = false
                  this.isBtnDisWrapShow = false
                  // 跳转绑定车辆页面
                  this.$common.goRoutePage({
                    url: this.pageLinkConfig.addBindCar,
                    routeType: 'replace',
                  })
                } else if (res.cancel) {
                  // #ifdef MP-WEIXIN
                  const { applyId } = await this.$common.requestSubscribeMessage({ subscribeMessageConfig: this.subscribeMessageConfig, msgkey: 300 })
                  this.msgApplyId = applyId
                  // #endif
                  this.confirmOrder()
                }
              },
            })
            return
          }
          this.$showModal({
            title: '尚有优惠未使用',
            content: '建议您选择使用优惠以抵扣停车费',
            cancelText: '继续缴费',
            confirmText: '去选优惠',
            success: async (res) => {
              if (res.confirm) {
                this.isOprate = false
                this.isBtnDisWrapShow = false
              } else if (res.cancel) {
                // #ifdef MP-WEIXIN
                const { applyId } = await this.$common.requestSubscribeMessage({ subscribeMessageConfig: this.subscribeMessageConfig, msgkey: 300 })
                this.msgApplyId = applyId
                // #endif
                this.confirmOrder()
              }
            },
          })
        } else {
          // #ifdef MP-WEIXIN
          const { applyId } = await this.$common.requestSubscribeMessage({ subscribeMessageConfig: this.subscribeMessageConfig, msgkey: 300 })
          this.msgApplyId = applyId
          // #endif
          this.confirmOrder()
        }
      },
      async cancelOrder() {
        const res = await this.$axios({
          url: 'api/park/ParkFee/CancelOrderV3',
          data: {
            MallID: this.mid,
            OrderID: this.waitId,
            UID: this.uid,
          },
        })

        this.$hideModal({ name: 'mcModal1' })

        if (res.m) {
          if (res.m === 1) {
            this.$showModal({
              content: '订单取消成功，请重新下单',
              showCancel: false,
              confirmText: '确认',
              success: (res) => {
                if (res.confirm) {
                  this.getParkFeeInit()
                }
              },
            })
          } else {
            this.$showModal({
              content: (res.e || '请求失败') + '，请重新下单',
              showCancel: false,
              confirmText: '确认',
              success: (res) => {
                if (res.confirm) {
                  this.getParkFeeInit()
                }
              },
            })
          }
        }
      },
      paytab(payOrderId) {
        this.isBtnDisWrapShow = false
        this.isShowPay = true
        this.$refs.popPay.accquireOrderInfo(payOrderId)
      },
      closepal() {
        this.isShowPay = false
        this.getParkFeeInit()
      },
      discountRefresh(e) {
        const { data, type } = e.detail
        this.feeLoading = true
        if (type == 0) {
          this.getParkFeeTask(data, () => {
            setTimeout(() => {
              this.feeLoading = false
            }, 500)
          })
        } else {
          setTimeout(() => {
            this.feeLoading = false
          }, 500)
        }
      },
      discountEnd() {
        setTimeout(() => {
          this.feeLoading = false
        }, 500)
      },
    },
  }
</script>

<style lang="scss">
  page {
    background-color: $bg-gray-color;
  }
</style>

<style lang="scss" scoped>
  @import '../assets/css/reset';

  .phone {
    padding: 16rpx 0;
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
          margin-right: 10rpx;
        }
      }
    }
  }

  .loadon_mask {
    position: fixed;
    top: 0;
    left: 0;
    z-index: 3;
    width: 100%;
    height: 100%;
    background-color: transparent;
  }

  .park-body {
    padding-bottom: calc(176rpx + var(--safe-bottom)) !important;
  }

  .content {
    &.content_top {
      padding-top: 80rpx;
    }
  }

  .top_tips {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    opacity: 0.8;
    background: $park-top-color;
    box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.04);
    padding: 0 24rpx;
    height: 80rpx;
    line-height: 80rpx;
    color: #fff;
    z-index: 2;
    .tips_1 {
      font-size: 24rpx;
      color: #fff;
      margin-right: 11rpx;
    }

    .bind_btn {
      border: 2rpx solid #fff;
      border-radius: 24rpx;
      height: 48rpx;
      width: 112rpx;
    }
  }

  .card_item-container {
    padding: 24rpx 32rpx 0;
  }

  .card_item {
    & + .card_item {
      margin-top: 32rpx;
    }
    .card_item-inner {
      background-color: #fff;
      border-radius: 16rpx;
      box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.04);
    }
    .card_content {
      padding: 54rpx 0 0 0;
    }
  }

  .pn_pre {
    background: $theme-opacity-color;
    border-radius: 50%;
    width: 40rpx;
    height: 40rpx;
    margin-right: 16rpx;
    font-size: 24rpx;
    transform: scale(0.8);
    color: $theme-color;
  }

  .pn {
    font-size: 28rpx;
    line-height: 28rpx;
    color: $level2-font-color;
  }

  .pay-info {
    text-align: center;
    margin-top: 38rpx;
    padding-bottom: 48rpx;
    .pay-price {
      color: $level1-font-color;
    }
  }

  .pay-info-item {
    height: 80rpx;
    padding: 0 24rpx;
    &.pay-info-Ditem {
      border-radius: 0 0 16rpx 16rpx;
      color: $theme-color;
      overflow: hidden;
      height: 96rpx;
      background: $theme-opacity-color;
    }
  }

  .pay-info-extend {
    opacity: 1;
    backface-visibility: hidden;
    overflow: hidden;
    max-height: 0;
    transition: max-height 0.25s linear;
    .pay-info-item {
      &:last-child {
        margin-bottom: 0;
      }
    }
    &--open {
      max-height: 432rpx;
    }
  }

  .card_item_tit {
    padding: 0 24rpx;
    height: 80rpx;
    line-height: 80rpx;
    border-radius: 16rpx 16rpx 0 0;
    font-size: 28rpx;
    color: $level2-font-color;
    background: #f8f8f8;
  }

  .info-list {
    padding: 0 24rpx 40rpx;
    .info-item {
      display: flex;
      margin-top: 40rpx;
      .info-item-desc {
        flex: 1;
        min-width: 0;
        margin-left: 20rpx;
        text-align: right;
        word-break: break-all;
      }
    }
  }

  .copyright-info {
    padding: 48rpx $padlr_normal 24rpx;
    .copyright {
      font-size: 26rpx;
      color: $level2-font-color;
      text-align: center;
    }
    .tel {
      text-align: center;
    }
  }

  .ml-list {
    padding: 0 $padlr_normal 64rpx $padlr_normal;
    text-align: center;
    .ml-item {
      &:not(:first-child) {
        margin-top: 32rpx;
      }
    }
    .tit {
      color: $level2-font-color;
      text-align: right;
      flex: 1;
    }
    .val {
      padding-left: 32rpx;
      color: $theme-color;
      text-align: left;
      flex: 1;
      min-width: 0;
      word-break: break-all;
    }
  }

  .bottom_op {
    position: fixed;
    left: 0;
    bottom: 0;
    background-color: #fff;
    width: 100%;
    padding-bottom: var(--safe-bottom);
  }

  .tip_txt {
    background-color: #fff7d6;
    text-align: center;
    height: 64rpx;
    color: #c8924b;
  }

  .b_op {
    height: 112rpx;
    padding: 0 32rpx;
    color: $level2-font-color;
    .price {
      font-size: 44rpx;
      color: $theme-color;
    }
  }

  .btn_pay {
    width: 224rpx;
    height: 80rpx;
    margin-left: 16rpx;
  }
</style>
