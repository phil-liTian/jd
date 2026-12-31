<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle" :backgroundValue="headBg"></mc-head>
    <view class="park-body" v-if="isShowPage">
      <view class="content">
        <view class="card_item-container">
          <view class="card_item wood-image">
            <view class="card_content card_item-inner">
              <view class="pn_wrap df-ic">
                <text class="pn_pre df-ic">P</text>
                <text class="pn">{{ parkName }}</text>
              </view>
              <view class="pay-info">
                <view>
                  <text class="pay-price f-bold-600">{{ needPayAmount }}</text>
                  <text>元</text>
                </view>
                <text class="f_color999">应付金额</text>
              </view>
              <view class="pay-info-extend pay-info-extend-hover">
                <!--                <view :class="'pay-info-extend' + (discountAmount * 1 > 0 ? ' pay-info-extend-hover_payed' : ' pay-info-extend-hover')">-->
                <view class="pay-info-item df-sc">
                  <text class="font14 f_color999">总金额</text>
                  <text class="font14">{{ totalAmount }}元</text>
                </view>
                <!--                <view class="pay-info-item df-sc pay-info-Ditem">-->
                <!--                  <text class="font16">优惠金额</text>-->
                <!--                  <text class="font16">-{{ discountAmount }}元</text>-->
                <!--                </view>-->
              </view>
            </view>
          </view>

          <view class="card_item">
            <view class="card_item-inner">
              <view class="card_item_tit">停车信息</view>
              <view class="info-list">
                <view class="info-item">
                  <text class="font14 f_color999">车牌号</text>
                  <text class="font14 info-item-desc">{{ plateNo }}</text>
                </view>
                <view class="info-item">
                  <text class="font14 f_color999">入场时间</text>
                  <text class="font14 info-item-desc">{{ enterTime }}</text>
                </view>
                <view class="info-item">
                  <text class="font14 f_color999">停车时长</text>
                  <text class="font14 info-item-desc">{{ parkHours || '-' }}</text>
                </view>
                <view class="info-item">
                  <text class="font14 f_color999">优惠时长</text>
                  <text class="font14 info-item-desc">{{ discountAmountHours || 0 }}小时</text>
                </view>
                <view class="info-item">
                  <text class="font14 f_color999">实际支付停车时长</text>
                  <text class="font14 info-item-desc">{{ paidHours || '-' }}</text>
                </view>
              </view>
            </view>
          </view>

          <view class="card_item" v-if="isLogin && (parkType !== '1' || (parkType === '1' && cashCoupons && cashCoupons.length > 0 && hourCoupons && hourCoupons.length > 0))">
            <view class="card_item-inner">
              <view class="card_item_tit">商场优惠</view>
              <view class="card_tit_1">线下优惠描述</view>

              <!-- 优活里普卡权益抵扣 -->
              <view v-if="gradeRights && parkType !== '1'" class="discount_item_wrap">
                <view class="discount_item_spline">
                  <view class="discount_item df-sc">
                    <view class="flex1 df-col-left">
                      <text class="discount_item_tit font32">{{ gradeRights.gradeName }}</text>
                    </view>
                    <text class="discount-info font32">-{{ gradeRights.jmHours }}小时</text>
                  </view>
                </view>
              </view>

              <!-- 停车券 -->
              <view v-if="hourCoupons && hourCoupons.length > 0" class="discount_item_wrap">
                <view class="discount_item_spline">
                  <view class="discount_item df-sc" data-type="hourCoupons" @click="showDiscountSelect">
                    <view class="flex1 df-col-left">
                      <text class="discount_item_tit font32">停车券抵扣</text>
                    </view>
                    <view class="arrowR">
                      <text v-if="hourCouponsDiscount" class="discount-info font32">-{{ hourCouponsDiscount }}小时</text>
                      <view v-else class="notice">当前账户有可用优惠券</view>
                    </view>
                  </view>
                </view>
              </view>

              <!-- 现金券 -->
              <view v-if="cashCoupons && cashCoupons.length > 0" class="discount_item_wrap">
                <view class="discount_item_spline">
                  <view class="discount_item df-sc" data-type="cashCoupons" @click="showDiscountSelect">
                    <view class="flex1 df-col-left">
                      <text class="discount_item_tit font32">现金券抵扣</text>
                    </view>
                    <view class="arrowR">
                      <text v-if="cashCouponsDiscount" class="discount-info font32">-{{ cashCouponsDiscount }}元</text>
                      <view v-else class="notice">当前账户有可用优惠券</view>
                    </view>
                  </view>
                </view>
              </view>

              <!-- 会员抵扣 -->
              <view v-if="parkType !== '1'" class="discount_item_wrap">
                <view class="discount_item_spline">
                  <view class="discount_item df-sc" style="align-items: flex-start; padding: 34rpx 0" data-type="jifen" @click="showDiscountSelect">
                    <view class="flex1 df-col-left">
                      <text class="discount_item_tit font32">会员抵扣</text>
                    </view>
                    <view class="arrowR">
                      <text v-if="memberDiscountHour" class="discount-info font32">{{ memberDiscountHour }}小时</text>
                      <view v-else class="notice">当前{{ bonus }}{{ jifen }} · 最多可抵扣{{ getMin(rulesLimit.pointRule.eachMaxHours, allowMemberDiscountHour) }}小时</view>
                    </view>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </view>

        <view class="login-lead" v-if="showParkingAuth" data-tap="gotoLoginHandler" @click="tapProxy" data-eventarg="046e76"> </view>

        <!-- 应用开发商 -->
        <view class="copyright-info">
          <view v-if="contractTel" class="phone">
            <view class="phone-inner" @click="showPhoneBox">
              <text class="uiconfont uicon-linetel"></text>
              客服电话
            </view>
          </view>
        </view>
      </view>
    </view>

    <!-- 底部按钮 -->
    <view v-if="isShowPage" class="bottom_op">
      <view class="tip_txt font12 df-ic">
        <text>请于付款后{{ remainLeaveTime }}分钟内离场，超时将加收停车费</text>
      </view>
      <view class="b_op df-ic-rev">
        <view :class="'btn_pay btnHG df-ic font16 ' + (isBtnDisWrapShow || totalAmount * 1 === 0 ? 'btn_disabled' : '')" @click.stop="payOrder">
          <view class="df-ic">
            <view class="load-container" v-if="totalAmount * 1 !== 0">
              <view class="loadbtn">
                <view class="loader"></view>
              </view>
            </view>
            <text class="loadtxt">{{ isBtnDisWrapShow ? '下单中' : orderInfo.NeedPayAmount == 0 || (orderInfo.IsShowParkZeroPay && orderInfo.ParkingFee == 0) ? '确定' : '立即付款' }}</text>
          </view>
        </view>
        <view class="font12">
          应付金额：<text class="price f-bold-600">{{ needPayAmount }}</text
          >元
        </view>
      </view>
    </view>

    <!-- 太古里优惠选择弹窗 -->
    <view @touchmove.stop.prevent="preventTouchMove" v-if="isShowModal">
      <!-- mask -->
      <view :class="'discount-pop-mask animated ' + (isShowModal ? 'fadeIn' : 'fadeOut')" disable-scroll="true" @click.stop="tapHandle"></view>

      <!-- modal -->
      <view :class="'discount-pop animated ' + (isShowModal ? 'slideInUp' : 'slideOutDown')">
        <view class="discount-pop-header" disable-scroll="true">
          <view class="discount-pop-title">{{ discountSelectType === 'cashCoupons' ? '现金券' : discountSelectType === 'jifen' ? jifen : '停车券' }}抵扣</view>
        </view>
        <view class="discount-pop-body">
          <view class="member-discount-box" v-if="discountSelectType === 'jifen'">
            <view class="hour-discount df-ic" style="justify-content: flex-end">
              <view class="button df-ic" data-type="0" @click.stop="calculateMemberDiscount">
                <view :class="'minus ' + (memberDiscountHour != 0 ? 'active' : '')"></view>
              </view>
              <view class="text">{{ memberDiscountHour }}小时</view>
              <view class="button df-ic" data-type="1" @click.stop="calculateMemberDiscount">
                <view :class="'plus ' + (memberDiscountHour != allowMemberDiscountHour && !isFullMemberDiscount ? 'active' : '')"></view>
              </view>
            </view>
            <view class="rule-desc">
              <view>{{ bonusForOneHour }}{{ jifen }}抵扣1小时</view>
              <view>当前{{ bonus }}{{ jifen }} · 最多可抵扣{{ getMin(rulesLimit.pointRule.eachMaxHours, allowMemberDiscountHour) }}小时</view>
            </view>
          </view>
          <template v-else>
            <scroll-view scroll-y class="scroll_view">
              <view class="scroll_view_inner">
                <template v-if="discountSelectType === 'cashCoupons'">
                  <view @click.stop="multiTap" :data-index="index" :class="'bar df-sc ' + (item._checked ? 'active ' : '') + (isFullDiscount ? 'disabled' : '')" :key="item.code" v-for="(item, index) in cashCoupons">
                    <text class="bar_tit font32">{{ item.typeName }}</text>
                    <view class="checkbar"></view>
                  </view>
                </template>
                <template v-else-if="discountSelectType === 'hourCoupons'">
                  <view @click.stop="multiTap" :data-index="index" :class="'bar df-sc ' + (item._checked ? 'active ' : '') + (isFullDiscount ? 'disabled' : '')" :key="item.code" v-for="(item, index) in hourCoupons">
                    <text class="bar_tit font32">{{ item.typeName }}</text>
                    <view class="checkbar"></view>
                  </view>
                </template>
              </view>
            </scroll-view>
            <!-- <view class="maskSelectWrap">
              <view class="maskSelect"></view>
              <view class="maskSelectBt"></view>
            </view> -->
          </template>
        </view>
        <view class="pop_btn_wrap">
          <view class="pop_btn btnHG font32 df-ic" @click.stop="multiConfirm">确 定</view>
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
          <text class="tit">订单车辆</text>
          <text class="val">{{ plate }}</text>
        </view>
        <view class="dis-flex ml-item" v-if="waitOrder.discount * 1 > 0">
          <text class="tit">已优惠</text>
          <text class="val">{{ waitOrder.discount }}元</text>
        </view>
        <view class="dis-flex ml-item">
          <text class="tit">待支付</text>
          <text class="val">{{ waitOrder.amount }}元</text>
        </view>
      </view>
    </mc-modal>

    <!-- 拨打电话弹窗 -->
    <mc-phonemodal :isShow.sync="isShowPhone" :phone="contractTel"></mc-phonemodal>

    <!--支付组件-->
    <mc-poppay ref="popPay" @closeCB="closepal"></mc-poppay>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import util from '../utils/index'
  import parkDefaultMixin from '../utils/mixin'
  import WxCountUp from '@/libs/utils/extra_library/countup.js'
  let countUp = null

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        showParkingAuth: false,
        headTitle: '停车信息',
        headBg: 'transparent url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat top left',
        plate: '',
        barcode: '',
        isOprate: false,
        orderInfo: {},
        waitOrder: {
          plate: '',
          discount: 0,
          amount: '',
        },
        isShowPhone: false,
        isBtnDisWrapShow: false,
        isShowPay: false,
        needPayAmount: 0,
        pid: '',
        mCOpendID: '',
        oMCOpendID: '',
        isShowModal: false,
        isShowPage: false,
        parkType: 0,
        discountAmount: 0,
        totalAmount: 0,
        plateNo: '',
        parkName: '',
        middleOrderID: 0,
        enterTime: '',
        parkHours: '',
        paidHours: '',
        discountAmountHours: '',
        cashCoupons: [],
        hourCoupons: [],
        cashCouponsSelect: [],
        hourCouponsSelect: [],
        discountSelectType: '',
        gradeRights: null,
        hourCouponsDiscount: 0,
        cashCouponsDiscount: 0,
        memberDiscountHour: 0,
        allowMemberDiscountHour: 0,
        isFullMemberDiscount: false,
        isFullDiscount: false,
        bonusForOneHour: 0,
        contractTel: '',
        bonus: 0,
        jifen: '',
        remainLeaveTime: '',
        rulesLimit: null,
      }
    },
    onLoad() {
      const { pid, plate, barcode, MCOpendID, parkType } = this.$Route.query
      this.Sa = {
        mrk: this.$Route?.meta?.mrk,
        hasRef: true,
        bussinessSrc: this.$Route?.meta?.bussinessSrc,
      }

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
      // this.dcTopHeight = 480 * ((1 / 750) * this.windowWidth) + this.navigationBarHeight
      this.parkType = parkType || 0
      this.jifen = getApp().globalData?.jifen || '积分'

      if (!this.isLogin) {
        this.checkNoMemberParking()
      }
      // 分享地址
      if (this.parkType) {
        this.shareData = Object.assign({}, this.shareData, {
          path: this.$common.getShareUrl({
            parameter: `parkType=${this.parkType}`,
          }),
        })
      }

      if (this.platform === 'mp-weixin') {
        this.getMcOpendID((mCOpendID) => {
          this.mCOpendID = mCOpendID
        })
      }

      if (!this.isShowPay) {
        this.getOrderFee()
      }
    },
    onShow() {
      this.$store.dispatch('user/addUuidInfo', { busiType: 1, query: { parkType: this.parkType } })
    },
    // onPullDownRefresh() {
    //   this.getOrderFee(true)
    // },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '停车信息',
      }
    },
    computed: {
      ...mapGetters(['mid', 'uid', 'uuid', 'lightUid', 'systemInfo', 'miniOpenId', 'platform']),
    },
    methods: {
      checkNoMemberParking() {
        this.$axios({
          url: 'api/taikooli/BI/CheckNoMemberParking',
          data: {
            MallID: this.mid,
            PlateNo: this.plate,
            uuid: this.lightUid,
          },
        })
          .then((res) => {
            if (res.d) {
              this.showParkingAuth = true
              this.setMeta(20100, 'dbbf42')
            } else {
              this.setMeta(5, 'wsk_park/ParkFee/FeeDetails')
            }
          })
          .catch(() => {
            this.setMeta(5, 'wsk_park/ParkFee/FeeDetails')
          })
      },
      setMeta(bussinessSrc, mrk) {

      },
      gotoLoginHandler() {
        const {barcode, parkType, pid,plate} = this.$Route
        this.$common.goAuthPage(`/v/park/parkFee/feeDetails?barcode=${barcode || ''}&parkType=${parkType || 0}&pid=${pid || ''}&plate=${plate}&_ops_id=10100`)
      },
      showPhoneBox() {
        this.isShowPhone = true
      },
      async getOrderFee(refresh = false) {
        uni.showLoading({
          title: '数据加载中',
        })
        if (this.$common.toNullTrim(this.plate) === '' && this.$common.toNullTrim(this.barcode) === '') {
          // if (refresh) {
          //   uni.stopPullDownRefresh()
          // }
          uni.hideLoading()
          this.gotoParkErrorPage({
            pid: this.pid,
            msg: '请输入车牌或者小票号',
            routeType: 'replace',
            paramsStr: `&parkType=${this.parkType}`,
          })
          return
        }

        this.isBtnDisWrapShow = false

        if (this.isOprate) return
        this.isOprate = true

        const res = await this.$axios({
          url: 'api/taikooli/Park/ParkOrderFee',
          data: {
            mallID: this.mid,
            parkID: this.pid,
            plateNo: this.plate,
            parkType: this.parkType,
            uuid: this.lightUid,
            isWXApp: false,
            source: this.platform === 'mp-weixin' ? 0 : 1,
          },
        })

        this.isOprate = false
        uni.hideLoading()

        if (res.m === 1 && res.d) {
          const { bonus, bonusForOneHour, cashCoupons, contractTel, discountAmount, enterTime, gradeRights, hourCoupons, middleOrderID, needPayAmount, parkHours, parkName, plateNo, remainLeaveTime, rulesLimit, totalAmount, paidHours } =
            res.d
          if (gradeRights) {
            gradeRights.jmHours = parseFloat(gradeRights.jmHours)
            this.discountAmountHours = parseFloat(gradeRights?.jmHours || 0)
          }

          this.bonus = bonus
          this.bonusForOneHour = bonusForOneHour
          this.cashCoupons = cashCoupons
          this.contractTel = contractTel
          this.discountAmount = discountAmount
          this.enterTime = enterTime
          this.hourCoupons = hourCoupons
          this.middleOrderID = middleOrderID
          this.parkHours = parkHours
          this.paidHours = paidHours
          this.parkName = parkName
          this.plateNo = plateNo
          this.remainLeaveTime = remainLeaveTime
          this.rulesLimit = rulesLimit
          this.totalAmount = totalAmount
          this.gradeRights = gradeRights

          countUp.update(needPayAmount)

          this.allowMemberDiscountHour = Math.floor(bonus / bonusForOneHour) || 0

          if (this.isLogin && this.rulesLimit) {
            this.handleIsFullDiscount()
            this.handleIsFullMemberDiscount()
          }

          this.isShowPage = true
        } else {
          this.gotoParkErrorPage({ pid: this.pid, msg: `${res?.e || '网络错误,请稍后重试'}`, routeType: 'replace', paramsStr: `&parkType=${this.parkType}` })
        }
      },
      // 计算会员抵扣
      calculateMemberDiscount(e) {
        const type = e.currentTarget.dataset.type
        if (type === '1') {
          if (this.memberDiscountHour >= this.allowMemberDiscountHour || this.isFullMemberDiscount) {
            return
          }
          // 当前金额为0时无需选择优惠
          if (this.totalAmount * 1 === 0) {
            this.showDiscount()
            return
          }
          ++this.memberDiscountHour
        } else {
          if (this.memberDiscountHour <= 0) return
          --this.memberDiscountHour
        }
        // 判断是否超过优惠规则限制
        if (this.rulesLimit?.pointRule) {
          this.handleIsFullMemberDiscount()
        }
      },
      getMin(value1, value2) {
        return Math.min(value1, value2)
      },
      // 会员抵扣是否超过优惠限制
      handleIsFullMemberDiscount() {
        if (!this.rulesLimit) return
        const maxHour = parseFloat(this.rulesLimit.carRule.eachMaxHours * 1)
        const eachMaxHour = this.rulesLimit.pointRule.eachMaxHours
        const gradeHour = (this.gradeRights && this.gradeRights.jmHours) || 0
        const hourCouponsDiscount = this.hourCouponsDiscount || 0

        this.isFullMemberDiscount = this.memberDiscountHour >= maxHour - gradeHour - hourCouponsDiscount || this.memberDiscountHour >= eachMaxHour
      },

      showDiscountSelect(e) {
        if (this.totalAmount * 1 === 0) {
          this.showDiscount()
          return
        }
        if (this.isFullDiscount) {
          this.showDiscountOver()
          return
        }

        const type = e.currentTarget.dataset.type
        this.discountSelectType = type
        this.isShowModal = true
        if (type === 'jifen') {
          this.memberDiscountHourOrigin = this.memberDiscountHour
          this.handleIsFullMemberDiscount()
        } else {
          this.handleIsFullDiscount()
        }
      },

      handleIsFullDiscount() {
        const type = this.discountSelectType
        const list = this[type]

        if (!list || !this.rulesLimit) {
          this.isFullDiscount = false
          return
        }

        let count = 0
        let amount = 0
        let isFullDiscount = false
        const maxHour = parseFloat(this.rulesLimit.carRule.eachMaxHours * 1)
        const gradeHour = (this.gradeRights && this.gradeRights.jmHours) || 0
        const memberDiscountHour = this.memberDiscountHour

        list?.forEach((item) => {
          if (item._checked) {
            count += 1
            amount += item.amount
          }
        })

        const rule = type === 'hourCoupons' ? this.rulesLimit.couponRule : this.rulesLimit.cashCouponRule
        amount = type === 'hourCoupons' ? parseFloat((amount / 60).toFixed(1)) : amount

        // 判断是否优惠有溢出
        if (type === 'hourCoupons') {
          isFullDiscount = count >= rule.eachMaxNums * 1 || amount >= parseFloat(rule.eachMaxHours * 1) || amount >= maxHour - gradeHour - memberDiscountHour
          if (amount > parseFloat(rule.eachMaxHours * 1) || amount > maxHour - gradeHour - memberDiscountHour) {
            console.log('停车券 hourCoupons over!')
            this.showDiscountOver()
          }
        } else {
          isFullDiscount = count >= rule.eachMaxNums * 1 || amount >= rule.eachMaxMoney * 1
          if (amount > rule.eachMaxMoney * 1) {
            console.log('现金券 cashCoupons over!')
            this.showDiscountOver()
          }
        }

        this.isFullDiscount = isFullDiscount
      },

      showDiscount() {
        this.$showModal({
          title: '提示',
          content: '当前选择的优惠内容已足够抵扣停车费，无需再选择额外优惠',
          showCancel: false,
          success: (res) => {},
        })
      },

      // 优惠溢出提示
      showDiscountOver: function (str = '') {
        this.$showModal({
          title: '提示',
          content: str || '当前选择的优惠抵扣已超过优惠限制，将为您按最大优惠限制抵扣',
          showCancel: false,
          success: (res) => {},
        })
      },

      // 券选择多选check
      multiTap(e) {
        const index = e.currentTarget.dataset.index
        const list = this[this.discountSelectType]

        // 判断是否超过优惠规则限制
        if (this.isFullDiscount && !list[index]._checked) {
          return false
        }

        list[index]._checked = !list[index]._checked // _checked中间态存储状态
        this.$forceUpdate()
        this.handleIsFullDiscount()
      },

      // 关闭券选择浮层
      tapHandle(e) {
        if (this.discountSelectType === 'jifen') {
          // 点击mask
          if (e) {
            this.memberDiscountHour = this.memberDiscountHourOrigin
          }
        } else {
          // 关闭浮层非确认时去除未确认勾选项
          const list = this[this.discountSelectType]
          list.forEach((item) => {
            item._checked = item.checked
          })
        }
        this.isShowModal = false
      },

      // 券选择确认
      multiConfirm() {
        if (this.discountSelectType === 'jifen') {
          this.calculateDiscountByApi()
          this.tapHandle()
        } else {
          const list = this[this.discountSelectType]
          list.forEach((item) => {
            item.checked = item._checked
          })

          this[`${this.discountSelectType}Select`] = list.filter((item) => item.checked)

          // 处理优惠信息联动会员折扣限制
          if (this.discountSelectType === 'hourCoupons') {
            this.handleIsFullMemberDiscount()
          }

          this.calculateDiscountByApi()
          this.tapHandle()
        }
      },

      // 接口计算优惠
      async calculateDiscountByApi() {
        const res = await this.$axios({
          url: 'api/taikooli/Park/ParkOrderDiscount',
          data: {
            mallID: this.mid,
            uuid: this.lightUid,
            middleOrderID: this.middleOrderID,
            bonus: this.memberDiscountHour * this.bonusForOneHour,
            cashCoupons: this.cashCouponsSelect || [],
            hourCoupons: this.hourCouponsSelect || [],
            parkType: this.parkType,
            isWXApp: false,
            source: this.platform === 'mp-weixin' ? 0 : 1,
          },
        })

        if (res.m === 1 && res.d) {
          const data = res.d

          if (data.isOptimization) {
            this.showDiscountOver(data.optimizationTips)
          }

          // 通过接口返显对应优惠抵扣
          this.totalAmount = +data.totalAmount
          this.paidHours = data.paidHours
          this.discountAmountHours = parseFloat(data.jmHours)
          this.discountAmount = data.discountAmount
          this.hourCouponsDiscount = parseFloat(data.couponJmHours)
          this.cashCouponsDiscount = parseFloat((data.cashJmMoney / 100).toFixed(2))
          this.memberDiscountHour = parseFloat(data.pointJmHours)

          countUp.update(data.needPayAmount)

          // 现金优惠券超出处理
          if (this.cashCouponsSelect && this.cashCouponsSelect.length !== (data.cashCoupons?.length || 0)) {
            this.cashCouponsSelect = data.cashCoupons
            const cashCodeList = data.cashCoupons.map((item) => item.code)
            this.cashCoupons.forEach((item) => {
              if ((item.checked && !cashCodeList.includes(item.code)) || item.checked === undefined) {
                item.checked = false
                item._checked = false
              }
            })
          }

          // 时间优惠券超出处理
          if (this.hourCouponsSelect && this.hourCouponsSelect.length !== (data.parkCoupons?.length || 0)) {
            this.hourCouponsSelect = data.parkCoupons
            const hourCodeList = data.parkCoupons.map((item) => item.code)
            this.hourCoupons.forEach((item) => {
              if ((item.checked && !hourCodeList.includes(item.code)) || item.checked === undefined) {
                item.checked = false
                item._checked = false
              }
            })
            console.log('this.hourCoupons', this.hourCoupons)
          }

          this.gradeRights.jmHours = parseFloat(data.gradeJmHours)
        } else {
          this.$common.showToast(res?.e || '网络异常,重新获取订单')
          this.resetData()
          // 优惠计算报错重新获取订单
          setTimeout(() => {
            this.getOrderFee()
          }, 1000)
        }
      },

      // 清除页面数据和状态,暂用于获取折扣计算借口失败
      resetData() {
        this.cashCouponsSelect = []
        this.hourCouponsSelect = []
        this.memberDiscountHour = 0
        this.hourCouponsDiscount = 0
        this.cashCouponsDiscount = 0
      },

      payOrder() {
        if (this.isOprate) return
        this.isOprate = true
        this.isBtnDisWrapShow = true
        this.confirmOrder()
      },

      async confirmOrder() {
        const res = await this.$axios({
          url: 'api/taikooli/ParkPay/ParkOrderPay',
          data: {
            isWXApp: false,
            source: this.platform === 'mp-weixin' ? 0 : 1,
            parkType: this.parkType,
            mallID: this.mid,
            uuid: this.lightUid,
            parkID: this.pid,
            middleOrderID: this.middleOrderID,
            bonus: this.memberDiscountHour * this.bonusForOneHour,
            cashCoupons: this.cashCouponsSelect || [],
            hourCoupons: this.hourCouponsSelect || [],
            plateNo: this.plateNo,
            callbackUrl: util.createWholeUrl(`/Order/PayResult?parkType=${this.parkType}&plateNo=${this.plateNo}&pid=${this.pid}&orderNo=`),
          },
        })

        this.isBtnDisWrapShow = false
        this.isOprate = false

        if (res.m === 1) {
          if (res.d && res.d.payOrderID && res.d.needPayAmount * 1 != 0) {
            this.paytab(res.d, res.d.payOrderID)
          } else {
            // 0元
            this.$common.goRoutePage({
              url: `/v/park/order/payResult?orderid=${res.d.orderID}&pid=${this.pid}&orderNo=${res.d.orderNo}&parkType=${this.parkType}`,
              routeType: 'replace',
            })
          }
        } else {
          this.gotoParkErrorPage({ pid: this.pid, msg: `${res?.e || '网络错误,请稍后重试'}`, routeType: 'replace', paramsStr: `&parkType=${this.parkType}` })
        }
      },
      paytab(data, payOrderId) {
        this.isBtnDisWrapShow = false
        this.isShowPay = true

        this.waitOrder = {
          discount: data.discount,
          amount: data.amount,
          orderID: data.orderID,
          orderNo: data.orderNo,
        }
        this.$refs.popPay.accquireOrderInfo(payOrderId)
      },
      closepal() {
        this.isShowPay = false
        if (this.waitOrder) {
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
                  url: `/v/park/parkFee/feeSnapShot?orderid=${this.waitOrder.orderID}&orderNo=${this.waitOrder.orderNo}&pid=${this.pid}&parkType=${this.parkType}`,
                  routeType: 'replace',
                })
                this.$hideModal({ name: 'mcModal1' })
              } else if (res.cancel) {
                // 取消订单
                this.cancelOrder()
              }
            },
          })
        }
      },
      async cancelOrder() {
        const res = await this.$axios({
          url: 'api/taikooli/ParkOrder/CancelOrder',
          data: {
            isWXApp: false,
            source: this.platform === 'mp-weixin' ? 0 : 1,
            mallID: this.mid,
            uuid: this.lightUid,
            orderID: this.waitOrder.orderID,
            parkType: this.parkType,
          },
        })

        this.$hideModal({ name: 'mcModal1' })

        if (res.m === 1) {
          this.$common.showToast('订单取消成功，请重新下单')
          setTimeout(() => {
            this.$common.goBack()
          }, 1000)
        } else {
          this.$common.showToast(res?.e || '网络异常,请重试')
        }
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import '../assets/css/reset';

  /deep/ .poppay_panel {
    .closebtn {
      left: 16rpx;
      right: auto;
    }
    .inner {
      &::before {
        content: '';
        width: 304rpx;
        height: 232rpx;
        background: transparent url(https://i1.mallcoo.cn/sp_mall/65u2e4eb-e2d4-4910-943d-eaaa73767ed1.png) no-repeat;
        background-size: cover;
        position: absolute;
        right: 0;
        top: -96rpx;
      }
    }
  }

  /deep/ .poppay_mask {
    background: rgba(var(--theme-color-rgb), 0.8);
  }

  .phone {
    // padding: 16rpx 0;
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
    position: relative;
    &::before {
      content: '';
      width: 212rpx;
      height: 226rpx;
      background: url(https://i1.mallcoo.cn/sp_mall/62u7ldd7-7e4e-4346-ae7b-d0fa1a5f064f.png) no-repeat;
      background-size: cover;
      position: absolute;
      right: 0;
      top: 84rpx;
    }
  }

  .wood-image {
    position: relative;

    &::before {
      content: '';
      width: 186rpx;
      height: 144rpx;
      background: url(https://i1.mallcoo.cn/sp_mall/68u3e736-08d2-4dc2-85ae-4a4c4c5e4ced.png) no-repeat;
      background-size: cover;
      position: absolute;
      top: 42rpx;
      right: -24rpx;
    }
  }

  .top_tips {
    opacity: 0.8;
    background: $park-top-color;
    box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.04);
    padding: 0 24rpx;
    height: 80rpx;
    line-height: 80rpx;
    color: #fff;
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
    background: rgba(214, 176, 114, 0.12);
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
    margin-top: 32rpx;
    padding-bottom: 48rpx;
    view {
      margin-bottom: 8rpx;
    }
    .pay-price {
      font-size: 64rpx;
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
      background: rgba(162, 146, 122, 0.08);
    }
  }

  .pay-info-extend {
    opacity: 1;
    backface-visibility: hidden;
    overflow: hidden;
    height: 0;
    transition: height 0.25s linear;
    .pay-info-item {
      &:last-child {
        margin-bottom: 0;
      }
    }
    &.pay-info-extend-hover {
      // height: 174rpx;
      height: 80rpx;
    }
    &.pay-info-extend-hover_payed {
      // height: 256rpx;
      height: 176rpx;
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
    background: url(https://i1.mallcoo.cn/sp_mall/67uak064-2504-4055-b68d-644d71cba516.jpg) no-repeat center center / 100% auto;
    color: #292825;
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
    // background-color: transparent;
    width: 100%;
    // padding-bottom: var(--safe-bottom);
    border: 1px solid rgba($color: #2d3945, $alpha: 0.04);
    box-shadow: 0 -20rpx 20rpx 0 rgba(0, 0, 0, 0.03);
    border-bottom: none;
  }

  .tip_txt {
    background-color: #fff7d6;
    text-align: center;
    height: 64rpx;
    line-height: 80rpx;
    // color: #c8924b;
    background-color: #eeeae3;
    color: $theme-color;
  }

  .b_op {
    height: 112rpx;
    padding: 0 32rpx;
    color: $level2-font-color;
    background-color: #fff;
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

  // 拓展样式修改

  .font32 {
    font-size: 32rpx;
  }

  .card_tit_1 {
    color: $theme-color;
    padding: 42rpx 24rpx;
  }

  .content {
    position: relative;

    &::before {
      content: '';
      width: 212rpx;
      height: 226rpx;
      background: url(https://i1.mallcoo.cn/sp_mall/62u7ldd7-7e4e-4346-ae7b-d0fa1a5f064f.png) no-repeat;
      background-size: cover;
      position: absolute;
      right: 0;
      top: 84rpx;
    }
  }

  .wood-image {
    position: relative;

    &::before {
      content: '';
      width: 186rpx;
      height: 144rpx;
      background: url(https://i1.mallcoo.cn/sp_mall/68u3e736-08d2-4dc2-85ae-4a4c4c5e4ced.png) no-repeat;
      background-size: cover;
      position: absolute;
      top: 42rpx;
      right: -24rpx;
    }
  }

  .pn_pre {
    background: rgba(214, 176, 114, 0.12);
  }

  .pay-info {
    margin-top: 32rpx;

    view {
      margin-bottom: 8rpx;
    }
  }

  .pay-info-Ditem {
    background: rgba(162, 146, 122, 0.08);
  }

  .tel {
    font-size: 26rpx;
    padding: 0;
  }

  .card_item_tit {
    background: url(https://i1.mallcoo.cn/sp_mall/67uak064-2504-4055-b68d-644d71cba516.jpg) no-repeat center center / 100% auto;
    color: #292825;
  }

  .b_op {
    height: calc(128rpx + var(--safe-bottom));
    background-color: #fff;
    border: 1px solid rgba($color: #2d3945, $alpha: 0.04);
    box-shadow: 0 -20rpx 20rpx 0 rgba(0, 0, 0, 0.03);
    border-bottom: none;
    padding-bottom: var(--safe-bottom);

    .df-ic-rev {
      margin: 24rpx 0;
    }
  }

  .tip_txt {
    background-color: #eeeae3;
    color: $theme-color;
    line-height: 80rpx;
  }

  // 新增样式
  .discount_item_wrap {
    padding: 0 24rpx;
    .discount_item_spline {
      border-top: 2rpx solid #fdc82f;
      // border-bottom: 2rpx solid #fff;
      // border-top-color: #fdc82f;
    }
    .discount_item {
      padding: 56rpx 0;

      .discount-info {
        color: $theme-color;
      }

      .notice {
        background-color: #d3714f;
        color: #fff;
        font-size: 24rpx;
        padding: 8rpx 16rpx;
        border-radius: 4rpx;
      }

      .arrowR {
        display: flex;
        justify-content: space-between;
        align-items: center;
        .discount-info,
        .notice {
          margin-right: 6rpx;
        }

        &::after {
          content: '';
          display: inline-block;
          border-top: solid 4rpx #999;
          border-right: solid 4rpx #999;
          border-left: none;
          border-bottom: none;
          transform: rotate(45deg);
          width: 12rpx;
          height: 12rpx;
          border-color: #ddd;
        }
      }
    }
  }

  // 弹窗样式
  .discount-pop-mask {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    z-index: 1000;
    background-color: rgba(162, 146, 122, 0.8);
    animation-duration: 0.3s;
  }

  .discount-pop {
    position: fixed;
    left: 0;
    bottom: 0;
    width: 100%;
    z-index: 1001;
    // overflow: hidden;
    border-radius: 24rpx 24rpx 0 0;
    box-shadow: 0 2rpx 0 0 $border-gray-color;
    animation-duration: 0.3s;
    background: #fff;
    padding-bottom: var(--safe-bottom) !important;
    &::before {
      content: '';
      width: 304rpx;
      height: 232rpx;
      background: transparent url(https://i1.mallcoo.cn/sp_mall/65u2e4eb-e2d4-4910-943d-eaaa73767ed1.png) no-repeat;
      background-size: cover;
      position: absolute;
      right: 0;
      top: -140rpx;
    }
  }

  .discount-pop-header {
    background: #fff;
    padding: 32rpx 0;
    border-bottom: 2rpx solid $border-gray-color;
    text-align: center;
    .discount-pop-title {
      line-height: 32rpx;
      font-size: 32rpx;
      color: #444;
    }
    // .discount-pop-desc {
    //   margin-top: 8rpx;
    //   font-size: 24rpx;
    //   color: #999;
    // }
  }

  .discount-pop-body {
    position: relative;
    .scroll_view {
      height: 448rpx;
    }
    .bar {
      height: 112rpx;
      padding: 40rpx 0;
      border-bottom: 2rpx solid #fdc82f;
      &.disabled {
        opacity: 0.3 !important;
      }
      &.active {
        opacity: 1 !important;
      }
    }
    .scroll_view_inner {
      padding: 0 32rpx 76rpx;
    }
    // .scroll_view_inner {
    .member-discount-box {
      .hour-discount {
        min-height: 200rpx;
        margin: 0 auto;
        width: fit-content;
        .button {
          background-color: #eeeeee;
          width: 48rpx;
          height: 48rpx;
          border-radius: 8rpx;

          .minus {
            width: 24rpx;
            height: 4rpx;
            background-color: #ffffff;
            border-radius: 2rpx;

            &.active {
              background-color: $theme-color;
            }
          }

          .plus {
            position: relative;
            width: 24rpx;
            height: 4rpx;
            background-color: #ffffff;
            border-radius: 2rpx;

            &::before {
              content: '';
              width: 4rpx;
              height: 24rpx;
              background-color: #ffffff;
              border-radius: 2rpx;
              position: absolute;
              left: 50%;
              top: 50%;
              margin-left: -2rpx;
              margin-top: -12rpx;
            }

            &.active {
              background-color: $theme-color;
            }
          }

          .active.plus::before {
            background-color: $theme-color;
          }
        }

        .text {
          color: #666666;
          font-size: 32rpx;
          padding: 0 8rpx;
          min-width: 140rpx;
          text-align: center;
        }
      }

      .rule-desc {
        background-color: #d3714f;
        font-size: 24rpx;
        color: #fff;
        margin-top: 16rpx;
        padding: 6rpx 16rpx;
        border-radius: 4rpx;
        line-height: 32rpx;
        text-align: right;
      }
    }
    // }
  }

  // .pop_tit {
  //   padding: 32rpx 0;
  //   border-bottom-color: #f4f4f4;
  // }
  .pop_btn_wrap {
    padding: 16rpx 32rpx;
  }

  // .pb-footer {
  //   padding-bottom: var(--safe-bottom) !important;
  // }

  .pop_btn {
    padding: 24rpx 0;
  }

  // .pinner {
  //   overflow: visible;

  //   &::before {
  //     content: '';
  //     width: 304rpx;
  //     height: 232rpx;
  //     background: transparent url(https://i1.mallcoo.cn/sp_mall/65u2e4eb-e2d4-4910-943d-eaaa73767ed1.png) no-repeat;
  //     background-size: cover;
  //     position: absolute;
  //     right: 0;
  //     top: -140rpx;
  //   }
  // }

  // .pop_select {
  //   background-color: rgba(162, 146, 122, 0.8);
  // }
  .active .checkbar {
    background-size: 32rpx 32rpx;
  }

  .disabled .checkbar {
    display: inline-block !important;
  }

  .btn_disabled {
    pointer-events: none;
  }
  .login-lead {
    width: 686rpx;
    margin: 100rpx auto 0;
    height: 144rpx;
    background: url('https://i1.mallcoo.cn/sp_mall/7eg6hd3b-ad35-423d-908b-9478110427fd.png') no-repeat 0 0/100%;
  }
</style>
