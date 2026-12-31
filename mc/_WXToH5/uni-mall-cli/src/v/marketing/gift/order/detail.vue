<template>
  <view class="order-detail">
    <mc-head title="订单详情"></mc-head>
    <view class="grp" :style="wrapStyle">
      <view v-if="time != null" class="flm-prot font14"> <text class="uiconfont uicon-wait Sicon-time"></text>温馨提示：请您{{ time.minute }}分{{ time.second }}秒内去支付,逾时将取消订单 </view>
      <view class="grp-item" @tap="gotoDetail">
        <view class="flm-inner dis_flex">
          <view class="pic">
            <image :src="recordInfo.Thumbnail || recordInfo.Photo" mode="aspectFill"></image>
          </view>
          <view class="flm-box box_flex">
            <view class="tit font16">{{ recordInfo.GiftName }}</view>
            <view class="spgrp-pirce f_color999">
              <text class="fc_default font18" v-if="recordInfo.GiftPayType == 0 || recordInfo.RealFeeOrg > 0">{{ recordInfo.RealFee }}</text>
              <text v-if="recordInfo.GiftPayType == 0 || recordInfo.RealFeeOrg > 0">{{ jifen }}</text>
              <block v-if="recordInfo.GiftPayType == 1">
                <text v-if="recordInfo.RealFeeOrg > 0 && recordInfo.PayMoney > 0">+</text>
                <text class="fc_default font18" v-if="recordInfo.PayMoney > 0">{{ recordInfo.PayMoney }}</text> <text v-if="recordInfo.PayMoney > 0">元</text>
                <block v-if="recordInfo.RealFeeOrg == 0 && recordInfo.PayMoney == 0">
                  <text class="fc_default font18">0</text><text>元</text>
                </block>
              </block>
              <view v-if="recordInfo.Discount">
                <view v-if="recordInfo.Discount.IsVipCard" class="vipicon"></view>
              </view>
              <text v-if="recordInfo.Discount">
                <text class="fc_default font12" v-if="!recordInfo.Discount.IsVipCard && recordInfo.Discount.Name != null">{{ recordInfo.Discount.Name }}</text>
              </text>
              <text class="bt" @click.stop="refundDetail" v-if="recordInfo.refundBtStr">{{recordInfo.refundBtStr}}</text>
            </view>
          </view>
        </view>
      </view>
      <!--券码-->
      <view class="flm-con" v-if="recordInfo.ExpressType != 1 && (recordInfo.CouponList || recordInfo.GiftCoupons)">
        <view class="tit">兑换物品</view>
        <view class="groupcodebox">
          <mc-quan ref="mcquan" :customQuanData="customQuanData"></mc-quan>
        </view>
      </view>
      <view class="groupcodebox mart10" v-if="recordInfo.ExpressType == 1 && recordInfo.Status == 1">
        <view class="gitem dis_flex">
          <text class="font16 marr10">快递单号</text>
          <view class="box_flex">
            <text :class="recordInfo.ShipStatus != 2 ? 'cor-blue' : 'fc_default'">{{ recordInfo.ShipStatus != 2 ? '未寄出' : recordInfo.TrackingNumber + ' (' + recordInfo.ExpressCompany + ')' }}</text>
          </view>
        </view>
      </view>
      <!--订单明细-->
      <view class="flm-con">
        <view class="tit">兑换明细</view>
        <view class="flm-detaillist font14">
          <view v-for="(item, index) in items" :key="index" class="item" :data-index="index">
            <text class="f_color999">{{ item.name }}</text>
            <text :class="'con ' + (item.name == '失败原因' ? 'cor-red' : '')">{{ item.con }}</text>
          </view>
        </view>
      </view>
      <!--查看付款明细-->
      <view class="sp-grp mart10" v-if="mutipay && recordInfo.PayMoney > 0">
        <view class="refsuc clearfixed f_color666" :data-url="domain + 'a/pay/' + mid + '/pay/payorder?id=' + recordInfo.PayOrderId" @tap="gotoPage">查看付款明细</view>
      </view>
      <!--固底按钮-->
      <view class="dis_flex flm-footer" v-if="recordInfo.ReduceFeeStatus == 1 && recordInfo.PayStatus == 1 && recordInfo.Status != -1">
        <button class="cancel" @tap="cancelOrder">取消订单</button><button class="pay" @tap="payOrder">去支付</button>
      </view>
      <view class="dis_flex flm-footer" v-if="recordInfo.CouponList && recordInfo.CouponList.length > 0 && recordInfo.Status == 1 && recordInfo.ExpressType == 0">
        <button class="cancel" @tap='gotoGiftList'>礼品单</button>
        <button class="pay" @tap="gotoCouponList">查看券包</button>
      </view>
      <view class="dis_flex flm-footer" v-if="recordInfo.Status == 1 && recordInfo.ExpressType == 1">
        <button class="cancel" @tap='gotoGiftList'>礼品单</button>
      </view>
    </view>

    <!--mc-poppay组件-->
    <mc-poppay ref="popPay"></mc-poppay>

    <!-- 刷新重试 -->
    <mc-modal ref="mcModalTips">
      <view class="pad10">
        <view class="taC font14">{{ modal.content }}</view>
      </view>
    </mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        ispopshow: false,
        items: [],
        recordInfo: {
          Thumbnail: '',
          Photo: '',
          GiftName: '',
          RealFee: '',
          GiftPayType: 0,
          RealFeeOrg: 0,
          PayMoney: '',
          Discount: false,
          ExpressType: 0,
          CouponList: false,
          GiftCoupons: false,
          ShipStatus: 0,
          Status: 0,
          PayOrderId: 0,
          ReduceFeeStatus: 0,
          PayStatus: 0,
        },
        isSiconIime: false,
        //倒计时是否显示
        time: null,
        //倒计时时间
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        //定时器
        mutipay: false,
        //
        customQuanData: {}, //券组件数据
        null: '',
        jifen: '',
        modal: {},
      }
    },

    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'ext', 'appId']),
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.jifen = this.ext.jifen
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.intervalStarted = false
      clearInterval(this.setTimeInterval)
      this.giftOrderDetail()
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
      /**
       * 获取兑换详情
       */
      async giftOrderDetail() {
        var postData = {
          mid: this.mid,
          id: this.options.rid,
          m: this.$common.getUid(),
        }
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GiftOrderDetail',
          data: postData,
        })
        if (res.m === 1) {
          var recordInfo = res.d
          recordInfo.Photo = this.$common.formatImgUrl(recordInfo.Photo, 750, 375, 4)

          if (recordInfo.Thumbnail) {
            recordInfo.Thumbnail = this.$common.formatImgUrl(recordInfo.Thumbnail, 750, 375, 4)
          }

          recordInfo.RealFeeOrg = recordInfo.RealFee
          recordInfo.PayMoneyOrg = recordInfo.PayMoney
          recordInfo.RealFee = this.$common.numSeparateFormat(recordInfo.RealFee)
          recordInfo.PayMoney = this.$common.numSeparateFormat(recordInfo.PayMoney)
          recordInfo.AllMoney = this.$common.numSeparateFormat(recordInfo.AllMoney)
          recordInfo.DiscountMoney = this.$common.numSeparateFormat(recordInfo.DiscountMoney)

          this.handleQuanData(recordInfo)

          this.handleData(recordInfo) //綁定數據
          // 倒计时

          if (res.d.Status == 2 && res.d.PayStatus == 1 && res.d.CountdownSeconds > 0) {
            this.timeInterval()
          }
        } else {
          if (res.Code === 320) {
            const pageUrl = this.pageUrl
            this.$common.goAuthPage({ url: pageUrl })
            return false
          }
          this.$common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
        }
      },

      //处理券组件数据
      handleQuanData(data, order_status) {
        var GoodsInfos = data.GoodsInfos
        var order_status = data.Status
        if (order_status == 1) {
          if (data.CouponList && data.CouponList.length > 0) {
            this.customQuanData = {
              BusinessIDList: data.BusinessIDList,
              showCustomCode: true,
              // pageRef: this,
              pageUrl: this.pageUrl,
              maxDisplay: 2, // quanList
            }
          }
        } else {
          if (data.GiftCoupons && data.GiftCoupons.length > 0) {
            let quanList = data.GiftCoupons.map((item) => {
              return {
                ID: item.CardVoucherRealID,
                showCustomText: true,
                quanText: `X${item.Count || 1}`,
              }
            })
            this.customQuanData = {
              maxDisplay: 2,
              //最大展示条数
              quanList,
            }
          }
        }
      },

      /**
       * 取消订单
       */
      cancelOrder: function () {
        const modal_info = {
          title: '确定要取消订单吗？',
          content: '订单取消后系统会返回扣除的' + this.jifen + '！',
          cancel: 'cancelfunction',
          confirm: 'confirmfunction',
          confirmText: '确定',
          cancelText: '取消',
        }
        this.modal = Object.assign({}, this.modal, modal_info)
        this.showModalTips()
      },
      showModalTips() {
        const title = this.modal.title
        const confirmText = this.modal.confirmText
        const cancelText = this.modal.cancelText
        this.$showModal({
          name: 'mcModalTips',
          title,
          showCancel: true,
          confirmText,
          cancelText,
          success: (res) => {
            if (res.confirm) {
              this.confirmfunction()
            } else {
              this.cancelfunction()
            }
          },
        })
      },
      /**
       * 处理数据
       */
      handleData: function (recordInfo) {
        let allMoney = ''

        if (recordInfo.GiftPayType == 0 || recordInfo.RealFeeOrg > 0) {
          allMoney = recordInfo.RealFee + this.jifen
        }

        if (recordInfo.GiftPayType == 1) {
          allMoney += recordInfo.RealFeeOrg > 0 ? ' + ' : ''
          allMoney += recordInfo.AllMoney + '元'
        }

        let statusName = ''
        let isPartRefund = false //是否是部分退款
        switch (recordInfo.Status) {
          case 1:
            if (recordInfo.IsHasRefund) {
              let refundOrderInfo = recordInfo.RefundOrderInfo
              let refundCount = 0 //申请退款数量
              let isHasRefunded = false //是否有已退款
              let isAllRefunded = true //是否全部已退款
              refundOrderInfo.forEach(ele => {
                refundCount += ele.Count
                isHasRefunded = ele.Status == 60 ? true : isHasRefunded
                isAllRefunded = ele.Status != 60 ? false : isAllRefunded
              })
              if (refundCount < recordInfo.RealCount || refundOrderInfo.length > 1) {
                isPartRefund = true
                statusName = '兑换成功'
                recordInfo.refundBtStr = '退款详情'
                if (isHasRefunded) {
                  statusName += '(有退款)'
                }
                if (refundCount == recordInfo.RealCount && isAllRefunded) {
                  statusName = '已退款'
                }
              }
              if (refundCount == recordInfo.RealCount && refundOrderInfo.length == 1) {
                switch (recordInfo.RefundStatus) {
                  case 10:
                    statusName = '退款审核中'
                    recordInfo.refundBtStr = '退款详情'
                    break
                  case 20:
                    statusName = '兑换成功'
                    if (recordInfo.IsAnyTimeRefund && recordInfo.ExpressType == 1) {
                      recordInfo.refundBtStr = '申请退款'
                    }
                    if (recordInfo.RefundCount > 0) {
                      statusName += '(部分券发放失败)'
                    }
                    break
                  case 30:
                    statusName = '退款审核驳回'
                    recordInfo.refundBtStr = '退款详情'
                    break
                  case 50:
                  case 70:
                    statusName = '退款中'
                    recordInfo.refundBtStr = '退款详情'
                    break
                  case 60:
                    statusName = '已退款'
                    recordInfo.refundBtStr = '退款详情'
                    break
                }
              }
            } else {
              statusName = '兑换成功'
              if (recordInfo.IsAnyTimeRefund && recordInfo.ExpressType == 1) {
                recordInfo.refundBtStr = '申请退款'
              }
              if (recordInfo.RefundCount > 0) {
                statusName += '(部分券发放失败)'
              }
            }

            // statusName = '兑换成功'

            // if (recordInfo.RefundCount > 0) {
            //   statusName += '(部分券发放失败)'
            // }

            break

          case 2:
            if (recordInfo.GiftPayType == 0) {
              statusName = '兑换中'
            } else {
              statusName = '待支付'
            }

            break

          case -3:
            statusName = '已取消'
            break

          default:
            statusName = '兑换失败'
            break
        }

        let data = [
          {
            name: '兑换编号',
            con: recordInfo.OrderNo,
          },
          {
            name: '兑换时间',
            con: recordInfo.CreateTime,
          },
          {
            name: '兑换数量',
            con: recordInfo.RealCount,
          },
          {
            name: '总价',
            con: allMoney,
          },
          // {
          //   name: '状态',
          //   con: statusName,
          // },
        ]

        if (recordInfo.DiscountMoney > 0) {
          let discountMoney = recordInfo.DiscountMoney + '元'
          let payMoney = recordInfo.RealFeeOrg > 0 ? recordInfo.RealFee + this.jifen + ' + ' : ''
          payMoney += recordInfo.PayMoney + '元'
          data.push(
            {
              name: '抵扣金额',
              con: discountMoney,
            },
            {
              name: '支付金额',
              con: payMoney,
            }
          )
        }

        let refundOrderInfo = recordInfo.RefundOrderInfo

        if (refundOrderInfo && refundOrderInfo.length > 0 && recordInfo.RefundStatus != 20 && !isPartRefund) {
          let arr = []
          refundOrderInfo.forEach(element => {
            arr.push(element.RefundOrderType == 1 ? '随意退' : '过期自动退')
          })
          let newArr = arr.filter(function(value, index, self) {
            return self.indexOf(value) === index
          })
          let stateStr = ''
          newArr.forEach((ele, index) => {
            stateStr += index == 0 ? ele : '/' + ele
          })
          statusName += `(${stateStr})`
        }

        data.push({
          name: '状态',
          con: statusName,
        })

        if (recordInfo.Status != 1 && recordInfo.Status != 2) {
          let reduceFeeStatusName = ''

          if (recordInfo.Status == -3) {
            reduceFeeStatusName = '用户取消'
          } else if (recordInfo.ReduceFeeStatus == 4) {
            reduceFeeStatusName = this.jifen + '扣除失败'
          } else if (recordInfo.ReduceFeeStatus == 2) {
            reduceFeeStatusName = this.jifen + '扣除超时'
          } else if (recordInfo.ReduceFeeStatus == 3) {
            reduceFeeStatusName = this.jifen + '已退还'
          } else if (recordInfo.PayStatus == -2) {
            reduceFeeStatusName = '支付超时'
          } else if (recordInfo.ReduceFeeStatus == 1 && recordInfo.SendCouponStatus == 0) {
            reduceFeeStatusName = '发券失败'
          } else if (recordInfo.ReduceFeeStatus == 0 && recordInfo.SendCouponStatus == 0) {
            reduceFeeStatusName = this.jifen + '扣除失败'
          } else {
            reduceFeeStatusName = '用户取消'
          }

          if (recordInfo.RefundCount > 0) {
            if (recordInfo.RefundCount == recordInfo.RealCount) {
              reduceFeeStatusName = '券发放失败'
            }
          }

          data.push({
            name: '失败原因',
            con: reduceFeeStatusName,
          })
        }

        if (recordInfo.RefundCount > 0) {
          data.push({
            name: '已退款数量',
            con: recordInfo.RefundCount,
          })
        }

        if (recordInfo.RefundBonus > 0 || recordInfo.RefundAmount > 0) {
          let text = recordInfo.RefundBonus > 0 ? recordInfo.RefundBonus + this.jifen : ''

          if (recordInfo.RefundAmount > 0) {
            if (this.$common.isNullOrEmpty(text)) {
              text += recordInfo.RefundAmount + '元'
            } else {
              text += ' + ' + recordInfo.RefundAmount + '元'
            }
          }

          data.push({
            name: '已退款金额',
            con: text,
          })
        }

        data.push({
          name: '兑换方式',
          con: recordInfo.ExchangeMethod ? recordInfo.ExchangeMethod : recordInfo.ExpressType == 1 ? '快递' : '到店兑换',
        })

        if (recordInfo.IsShowTakePlace) {
          data.push({
            name: '兑换地址',
            con: recordInfo.TakePlace,
          })
        } else if (recordInfo.ExpressType == 1) {
          data.push({
            name: '收货地址',
            con: recordInfo.ShippingName + '\t\t\t\t' + recordInfo.ShippingMobile + '\r\n' + recordInfo.ProvincialAreas + '\r\n' + recordInfo.ShippingAddress,
          })
        }

        let time = null

        if (recordInfo.Status == 2 && recordInfo.PayStatus == 1 && recordInfo.CountdownSeconds > 0) {
          time = {
            minute: Math.floor(recordInfo.CountdownSeconds / 60).toFixed(0),
            second: recordInfo.CountdownSeconds % 60,
          }
        }

        this.items = data
        this.recordInfo = recordInfo
        this.time = time
        this.mutipay = recordInfo.Status == 1 && recordInfo.GiftPayType == 1 && recordInfo.PayStatus == 2
      },

      /**
       * 开启定时器
       */
      timeInterval: function () {
        if (this.intervalStarted) {
          return
        }

        var setTimeInterval = setInterval(() => {
          this.countdown()
        }, 1000)

        this.setTimeInterval = setTimeInterval
        this.intervalStarted = true
      },

      /**
       * 倒计时
       */
      async countdown() {
        const order = this.recordInfo
        let time = null

        if (order.Status == 2 && order.PayStatus == 1 && order.CountdownSeconds > 0) {
          order.CountdownSeconds--

          if (order.CountdownSeconds > 0) {
            time = {
              minute: Math.floor(order.CountdownSeconds / 60).toFixed(0),
              second: order.CountdownSeconds % 60,
            }
          } else {
            const res = await this.$axios({
              url: 'api/gift/giftmanager/CancelGiftOrder',
              data: {
                mid: this.mid,
                id: this.options.rid,
                m: this.$common.getUid(),
                ito: true,
              },
            })
            if (res.m === 1) {
              this.$common.showToast('您的订单已取消！', 'success')
              this.intervalStarted = false
              clearInterval(this.setTimeInterval)
              this.giftOrderDetail()
            } else {
              if (res.Code == 320) {
                const pageUrl = this.pageUrl
                this.$common.goAuthPage({ url: pageUrl })
                return false
              }
              this.$common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            }
          }
        }

        this.time = time
      },
      payOrder: function () {
        this.$refs.popPay.accquireOrderInfo(this.recordInfo.PayOrderId)
      },
      confirmfunction() {
        this.$common.throttle(async () => {
          this.$hideModal({ name: 'mcModalTips' })
          var postData = {
            mid: this.mid,
            id: this.options.rid,
            m: this.$common.getUid(),
          }
          const res = await this.$axios({
            url: 'api/gift/giftmanager/CancelGiftOrder',
            data: postData,
          })
          if (res.m === 1) {
            this.$common.showToast('您的订单已取消！', 'success')
            this.giftOrderDetail()
          } else {
            if (res.Code === 320) {
              const pageUrl = this.pageUrl
              this.$common.goAuthPage({ url: pageUrl })
              return false
            }
            this.$common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
          }
        })()
      },
      cancelfunction: function () {
        this.$common.throttle(() => {
          this.$hideModal({ name: 'mcModalTips' })
        })()
      },
      gotoCouponList: function () {
        var url = '/v/coupon/mycoupon/index'
        this.$common.goRoutePage({ url })
      },
      gotoGiftList() {
        var url = `/v/marketing/gift/giftList/index?oid=${this.options.rid}`
        this.$common.goRoutePage({ url })
      },
      gotoDetail: function () {
        this.$common.goRoutePage({
          url: 'v/marketing/gift/detail',
          query: { gid: this.recordInfo.GiftID },
        })
      },

      refundDetail() {
        console.log('refundDetail-----');
        const { recordInfo } = this
        if (recordInfo.refundBtStr == '退款详情') {
          let refundOrderInfo = recordInfo.RefundOrderInfo
          // refundOrderInfo.forEach(element => {
          //   element.imgSrc = this.data.recordInfo.Thumbnail || this.data.recordInfo.Photo
          //   element.GiftName = this.data.GiftName
          // })
          // this.setData({
          //   refundOrderInfo,
          //   isFadeIn: refundOrderInfo.length > 1,
          // })
          console.log('refundOrderInfo', refundOrderInfo);
          
          if (refundOrderInfo.length == 1) {
            // var url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/refund/detail?id=' + refundOrderInfo[0].ID

            const url = `/v/marketing/gift/refund/detail?id=${refundOrderInfo[0].ID}`
            console.log('url', url);
            
            this.$common.goRoutePage({ url })
            return
          }
          const url = `/v/marketing/gift/giftlist/index?oid=${this.options.rid}`
          // var url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/giftlist/index?oid=' + this.options.rid
          this.$common.goRoutePage({ url })
          return
        }
        // 
        const url = `/v/marketing/gift/refund/apply?id=${this.options.rid}`
        // var url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/refund/apply?id=' + this.options.rid
        this.$common.goRoutePage({ url })
      },
    },
  }
</script>
<style scoped lang="scss">
  @import '../assets/css/_gift.scss';
  page {
    background-color: #f4f4f4;
  }

  .order-detail {
    .bt {
      background: #f4f4f4;
      border: 1rpx solid rgba(5, 5, 5, 0.1);
      border-radius: 200rpx;
      padding: 5rpx 15rpx;
      font-size: 24rpx;
      color: #666;
      font-weight: 400;
      float: right;
    }
  }
  .cor-red {
    color: #fd6a5f;
  }
  .flm-prot {
    padding: 0 32rpx;
    background-color: #f5a623;
    vertical-align: middle;
    height: 76rpx;
    line-height: 76rpx;
    color: #fff;
  }
  .flm-prot .Sicon-time {
    font-size: 16px;
    margin-right: 20rpx;
    vertical-align: middle;
  }
  .flm-prot .Sicon-time:before {
    color: #fff;
  }
  .depop image {
    height: 320rpx;
  }
  .groupcodebox {
    padding: 20rpx 32rpx;
    background-color: #fff;
  }
  .pad10 {
    padding-top: 48rpx;
    padding-bottom: 64rpx;
  }
</style>
