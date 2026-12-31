<template>
  <view>
    <mc-head title="确认订单"></mc-head>
    <view class="grp" :style="wrapStyle">
      <view class="grp-item">
        <view class="flm-inner dis_flex" @tap="gotoPage" :data-url="orderData.Tuan.datahref">
          <view class="pic">
            <image :src="orderData.Tuan.imgSrc" mode="widthFix"></image>
          </view>
          <view class="flm-box box_flex">
            <view class="tit font16">{{ orderData.Tuan.Name }}</view>
            <view class="spgrp-pirce">
              <template v-if="orderData.Tuan.IsAllowScoreDeduct && !orderData.Tuan.IsAllowDynamicDeduct">
                <view class="fr fc_default font18" v-if="!discountData"
                  >{{ orderData.Tuan.amountPayBase > 0 ? '¥' + orderData.Tuan.amountPayBase : '' }}
                  <text class="fc_default" v-if="(isOn || !orderData.Tuan.IsAllowDynamicDeduct) && orderData.Tuan.scorePayBase > 0">{{ orderData.Tuan.amountPayBase > 0 ? '+' : '' }}{{ orderData.Tuan.scorePayBase }}{{ jifen }}</text></view
                >
                <view class="fr fc_default font18" v-if="discountData"
                  >{{ discountData.PayAmount > 0 ? '¥' + discountData.PayAmount : '' }}
                  <text class="fc_default" v-if="(isOn || !orderData.Tuan.IsAllowDynamicDeduct) && discountData.PayScore > 0">{{ discountData.PayAmount > 0 ? '+' : '' }}{{ discountData.PayScore }}{{ jifen }}</text></view
                >
              </template>
              <template v-else>
                <text class="font18 fc_default" v-if="!discountData">￥{{ orderData.Tuan ? orderData.Tuan.showPrice : '' }}</text>
                <text class="font18 fc_default" v-if="discountData">￥{{ discountData.Price }}</text>
              </template>
            </view>
          </view>
        </view>
      </view>
      <view class="flm-con mart10">
        <view class="flm-list flm-pay-type">
          <view class="sbar">
            <view class="numchose"
              >数量
              <text v-if="limitStr" class="font12 f_color999 marl10">（{{ limitStr }}）</text>
              <view class="fr">
                <mc-count :v="minLimit>1?minLimit:1" :min="minLimit" :max="maxLimit" @callback="callbackA" :isTrue="islimite"></mc-count>
              </view>
            </view>
          </view>
          <view class="posminus dis_flex" v-if="orderData.Tuan.IsAllowScoreDeduct && !orderData.Tuan.IsCompatFullScore">
            <view class="box_flex">
              <view class="ptit">使用{{ jifen }}抵扣</view>
              <view class="font12 f_color999" v-if="orderData.TotalScore < orderData.Tuan.MinDeductScore">共{{ orderData.TotalScore }}{{ jifen }},满{{ orderData.Tuan.scoreInfo }}{{ jifen }}可用</view>
              <view class="font12 f_color999" v-if="orderData.TotalScore >= orderData.Tuan.MinDeductScore"
                >共{{ orderData.TotalScore }}{{ jifen }},可用{{ orderData.Tuan.scoreInfo }}{{ jifen }} <text class="fc_default">抵扣¥{{ orderData.Tuan.amountInfo }}</text></view
              >
            </view>
            <view v-if="orderData.Tuan.IsAllowScoreDeduct" :class="'track ' + (isOn ? '' : 'track-gray')" @tap="switchOn">
              <view :class="'indicator fr ' + (isOn ? 'switch-on' : 'switch-off')"></view>
            </view>
          </view>
          <view class="posminus dis_flex" v-if="orderData.Tuan.IsAllowScoreDeduct && orderData.Tuan.IsCompatFullScore && orderData.Tuan.scorePayBase > 0">
            <view class="box_flex">
              <view class="ptit">{{ jifen }}抵扣</view>
              <view class="font12 f_color999" v-if="orderData.Tuan.IsAllowDynamicDeduct"
                >共{{ orderData.TotalScore }}{{ jifen }}<template v-if="orderData.TotalScore < orderData.Tuan.MinDeductScore">,满{{ orderData.Tuan.MinDeductScore }}{{ jifen }}可用</template>
                <template v-if="isOn">, 已选{{ orderData.Tuan.scorePay }}{{ jifen }} <text class="fc_default" @tap="mAdjust">手动调节</text></template>
              </view>
              <view class="font12 f_color999" v-if="!orderData.Tuan.IsAllowDynamicDeduct"
                >共{{ orderData.TotalScore }}{{ jifen }}<template v-if="orderData.TotalScore < orderData.Tuan.MinDeductScore">,满{{ orderData.Tuan.MinDeductScore }}{{ jifen }}可用</template>
                <template v-if="orderData.Tuan.scorePay <= orderData.TotalScore">, 已选{{ orderData.Tuan.scorePay }}{{ jifen }} </template>
              </view>
            </view>
            <view v-if="orderData.Tuan.IsAllowDynamicDeduct" :class="'track ' + (isOn ? '' : 'track-gray')" @tap="switchOn">
              <view :class="'indicator fr ' + (isOn ? 'switch-on' : 'switch-off')"></view>
            </view>
            <view v-if="!orderData.Tuan.IsAllowDynamicDeduct" class="font12 f_color999">不支持调节积分</view>
          </view>
          <template v-if="discountData">
            <view class="sitem" v-if="orderData.Tuan.IsAllowScoreDeduct && !orderData.Tuan.IsAllowDynamicDeduct"
              >小计<view class="fr f_color999"
                >{{ discountSubTotal > 0 ? '¥' + discountSubTotal : '' }}
                <text class="f_color999" v-if="(isOn || !orderData.Tuan.IsAllowDynamicDeduct) && orderData.Tuan.scorePayBase > 0">{{ orderData.Tuan.amountPayBase > 0 ? '+' : '' }}{{ orderData.Tuan.scorePayBase * buyCount }}{{ jifen }}</text></view
              >
            </view>
            <view class="sitem" v-else>小计<view class="fr f_color999">¥{{ discountSubTotal }}</view></view>
          </template>
          <view v-if="discountData && discountPrice" class="sitem"
            >会员优惠{{ isVipCard ? '(付费会员)' : '' }}<view class="fr f_color999">{{ discountPrice }}</view>
          </view>
          <view v-if="discountData && orderData.Tuan.IsAllowDynamicDeduct && isOn" class="sitem"
            >积分抵扣<view class="fr fc_default">{{ discountScore }}</view>
          </view>
          <view class="sitem" v-if="!orderData.Tuan.IsCompatFullScore"
            >{{ discountData ? '合计' : '总价' }}<view class="fr fc_default font18">{{ allPrice > 0 ? '¥' + allPrice : '' }}</view>
          </view>
          <view class="sitem" v-if="orderData.Tuan.IsCompatFullScore"
            >{{ discountData ? '合计' : '总价' }}<view class="fr fc_default font18"
              >{{ allPrice > 0 ? '¥' + allPrice : '' }}
              <text class="fc_default" v-if="(isOn || !orderData.Tuan.IsAllowDynamicDeduct) && orderData.Tuan.scorePay > 0">{{ allPrice > 0 ? '+' : '' }}{{ orderData.Tuan.scorePay }}{{ jifen }}</text></view
            >
          </view>
        </view>
      </view>
      <view class="flm-con" v-if="orderData.IsOpenBuyerMsg">
        <view class="tit">{{ orderData.Tuan.BuyerMsgTitle }}</view>
        <view class="grp-mardo">
          <textarea @blur="textarea" style="height: 100%" :enableNative="false" placeholder-class="place-holder" :placeholder="orderData.Tuan.BuyerMsgTip" v-if="showMask && !isShowpop" :value="buyerMsg"></textarea>
          <text v-if="isShowpop" :class="'textarea-text ' + (buyerMsg != '' ? '' : 'holder')">{{ buyerMsg != '' ? buyerMsg : orderData.Tuan.BuyerMsgTip }}</text>
        </view>
      </view>
      <view class="fixb_btn">
        <button @tap="tapProxy" data-tap="createOrder" :data-msgkey="type == 2 ? 102 : ''" :disabled="payButtonStatus" :class="payButtonStatus ? 'disabled' : 'btn2'">{{ payButtonTitle }}</button>
      </view>
      <mc-modal ref="captchkeyModal" :class="'dis_flex ' + (hiddenmodalput ? 'hide' : '')">
        <view :class="'veribox dis_flex ' + (hiddenmodalput ? 'hide' : '')">
          <view class="inner">
            <input type="text" @input="CaptchTextarea" placeholder="右侧验证符" auto-focus />
            <image @tap="refreshCaptch" :src="captch" mode="widthFix"></image>
          </view>
        </view>
      </mc-modal>
    </view>

    <!--滑动弹框-->
    <view :class="'mask ' + (isShowpop ? 'dis_block' : 'dis_none')" @touchmove.stop.prevent="preventTouchMove"></view>
    <view :class="'slidepop ' + (isShowpop ? 'dis_block' : 'dis_none')" @touchmove.stop.prevent="preventTouchMove">
      <view class="tit">滑动组件调节抵扣积分值</view>
      <view class="con">
        <slider
          id="progress1"
          :step="orderData.Tuan.MinDeductScore"
          min="0"
          :max="orderData.Tuan.maxScorePay"
          :value="orderData.Tuan.scorePayTemp"
          backgroundColor="#eee"
          activeColor="#ff9f5a"
          block-size="15"
          handle-size="15"
          block-color="#fff"
          show-value
          @change="sliding"
        ></slider>
        <view class="total"
          ><text class="lt">商品总价：</text
          ><text class="fc_default"
            ><text class="font18" v-if="orderData.Tuan.amountPayTemp > 0">¥{{ orderData.Tuan.amountPayTemp }}</text
            ><text class="add" v-if="orderData.Tuan.amountPayTemp > 0"> +</text><text class="font18">{{ orderData.Tuan.scorePayTemp }}</text> {{ jifen }}</text
          ></view
        >
        <view class="btns">
          <view class="cancel" @tap="cancelact">取消</view>
          <view class="confirm" @tap="confirmact">确定</view>
        </view>
      </view>
    </view>

    <!--mc-poppay组件-->
    <mc-poppay @closeCB="closepal" ref="popPay"></mc-poppay>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        tid: 0,
        //团购id
        payTypeDict: {},
        //支付类型
        btnCommit: false,
        //是否提交了订单
        maxLimit: 100,
        minLimit: 1,
        limitStr: '',
        r: this.$common.createUuid(),
        //订单生成码
        orderData: {
          Tuan: {
            showPrice: '',
          },
          IsLimit: false,
          TotalScore: '',
        },
        //订单数据
        orderPostData: {},
        version: 0,
        buyCount: 0,
        allPrice: '',
        //总价
        captchkey: '',
        inputText: '',
        //用户输入的验证码
        showCaptchkey: false,
        captch: '',
        buyerMsg: '',
        payButtonStatus: false,
        //按钮状态
        payButtonTitle: '确认下单',
        orderId: '',
        //生成订单号
        islimite: false,
        showMask: true,
        isOn: false,
        //开关
        isShowpop: false,
        //显示手动调节弹框
        isScroeLack: false, //是否积分不够最小积分抵扣
        jifen: '',
        hiddenmodalput: false,
        type: '',
        gid: '',
        subscribeMessageConfig: [
          {
            msgkey: 102,
            template: null,
          },
        ],
        cardId: '',
        isVipCard: false,
        discountData: null,
        discountPrice: '',
        discountScore: '-¥0',
        discountSubTotal: '',
        discountScoreTemp: 0,
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (option) {
      this.options = this.$Route.query
      if (this.options.type) {
        this.type = this.options.type || ''
        this.gid = this.options.gid || ''
      }
      this.tid = this.options.tid || 0
      this.cardId = this.options.cardId ? this.options.cardId : null
      this.isVipCard = this.options.IsVipCard == 'true'
      this.jifen = this.$store.getters.ext.jifen
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getdata()
      this.payButtonStatus = false
      this.btnCommit = false
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
    methods: {
      mAdjust: function () {
        this.isShowpop = true
      },
      cancelact: function () {
        this.orderData.Tuan.amountPayTemp = this.orderData.Tuan.amountPay
        this.orderData.Tuan.scorePayTemp = this.orderData.Tuan.scorePay
        this.isShowpop = false
      },
      confirmact: function () {
        this.orderData.Tuan.amountPay = this.orderData.Tuan.amountPayTemp
        this.orderData.Tuan.scorePay = this.orderData.Tuan.scorePayTemp
        if (this.orderData.Tuan && this.cardId && this.orderData.Tuan.MemberCardDiscountParams && this.orderData.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
          this.discountScore =
            this.orderData.Tuan.scorePayTemp > 0 ? `-¥${((this.orderData.Tuan.scorePayTemp / this.orderData.Tuan.MinDeductScore) * this.orderData.Tuan.MinDeductAmount).toFixed(2)} (${this.orderData.Tuan.scorePayTemp}${this.jifen})` : '-¥0'
        }
        this.isShowpop = false
        this.allPrice = this.orderData.Tuan.amountPay
      },
      //开关
      switchOn: function () {
        if (this.isScroeLack) {
          return
        }
        if (this.orderData.Tuan.IsCompatFullScore) {
          if (this.orderData.TotalScore == 0) {
            return
          }

          var price = Object.keys(this.orderData).length > 0 ? (this.type == 2 ? (this.orderData.Tuan.isHaveGMPrice ? this.orderData.Tuan.GroupMasterPrice : this.orderData.Tuan.GroupPrice) : this.orderData.Tuan.Price) : ''
          const orderData = this.orderData
          const discountData = this.discountData
          if (orderData.Tuan && this.cardId && orderData.Tuan.MemberCardDiscountParams && orderData.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
            price = orderData.Tuan.IsAllowScoreDeduct && !orderData.Tuan.IsAllowDynamicDeduct ? discountData.PayAmount : discountData.Price
          }
          var total = (this.buyCount * price).toFixed(2)
          this.isOn = !this.isOn

          let discountScore = '-¥0'
          if (this.isOn) {
            total = this.orderData.Tuan.amountPay
            if (orderData.Tuan && this.cardId && orderData.Tuan.MemberCardDiscountParams && orderData.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
              discountScore = orderData.Tuan.scorePay > 0 ? `-¥${((orderData.Tuan.scorePay / orderData.Tuan.MinDeductScore) * orderData.Tuan.MinDeductAmount).toFixed(2)} (${orderData.Tuan.scorePay}${this.jifen})` : '-¥0'
            }
          }

          this.allPrice = total
          this.discountScore = discountScore
        } else {
          if (this.orderData.TotalScore >= this.orderData.Tuan.MinDeductScore) {
            this.isOn = !this.isOn
          }
          this.calculate(this.buyCount)
        }
      },
      async getdata() {
        const self = this
        var postData = {
          MallID: self.$store.getters.mid,
          TuanId: self.tid,
          DataSource: self.$store.getters.tuanDataSource,
        }

        if (this.type == 2) {
          postData.IsGroupOrder = true

          if (self.gid == 0) {
            postData.IsMasterGroupOrder = true
          }
        }
        self.maxLimit = 100
        const res = await this.$axios({ url: `api/tuan/Tuan/DetailConfirm`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const data = res.d
          self.version = res.d.Tuan.Version
          var imgSrc = ''
          if (!self.$common.isNullOrEmpty(data.Tuan.SmallImage)) {
            imgSrc = self.$common.formatImgUrl(data.Tuan.SmallImage, 160, 160, 1)
          } else {
            imgSrc = self.$common.formatImgUrl(data.Tuan.BigImage, 160, 160, 1)
          }
          data.Tuan.imgSrc = imgSrc
          data.Tuan.Price = data.Tuan.Price.toFixed(2)
          if (!(data.Tuan.BuyerMsgTitle != null && data.Tuan.BuyerMsgTitle != '')) {
            data.Tuan.BuyerMsgTitle = '买家留言'
          }
          if (!(data.Tuan.BuyerMsgTip != null && data.Tuan.BuyerMsgTip != '')) {
            data.Tuan.BuyerMsgTip = '请输入您想要留言的消息'
          }
          data.Tuan.datahref = `v/marketing/tuan/detail?tid=${data.Tuan.Id}&_st_rid=${data.Tuan.Id}`
          const bLiParams = data.Tuan.BuyLimitParams
          if (bLiParams.IsOpenLimit) {
            if (data.IsBuyChanceLimit) {
              const max = data.CanUseBuyChance < bLiParams.BuyableQuantity ? data.CanUseBuyChance : bLiParams.BuyableQuantity
              self.maxLimit = max > 100 ? 100 : max
            } else {
              self.maxLimit = bLiParams.BuyableQuantity > 100 ? 100 : bLiParams.BuyableQuantity
            }
            let limitStr = bLiParams.DayBuyLimit > 0 ? '每日限购' + bLiParams.DayBuyLimit + '件' : ''
            limitStr = bLiParams.WeekBuyLimit > 0 ? '每周限购' + bLiParams.WeekBuyLimit + '件' : limitStr
            limitStr = bLiParams.MonthBuyLimit > 0 ? '每月限购' + bLiParams.MonthBuyLimit + '件' : limitStr
            limitStr += bLiParams.SingleBuyLimit > 0 ? (limitStr ? '，单笔限购' + bLiParams.SingleBuyLimit + '件' : '单笔限购' + bLiParams.SingleBuyLimit + '件') : ''
            const max = '最多可购买' + bLiParams.GeneralBuyLimit + '件'
            limitStr += bLiParams.GeneralBuyLimit > 0 ? (limitStr ? '，' + max : max) : ''
            self.limitStr = limitStr
          } else if (bLiParams.GeneralBuyLimit == 0) {
            self.maxLimit = data.IsBuyChanceLimit ? (data.CanUseBuyChance > 100 ? 100 : data.CanUseBuyChance) : 100
            self.limitStr = data.IsBuyChanceLimit ? '最多可购买' + self.maxLimit + '件' : ''
          }

          if (self.cardId && data.Tuan.MemberCardDiscountParams && data.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
            const discountList = self.isVipCard ? data.Tuan.MemberCardDiscountParams.PaidMemberCardDiscount : data.Tuan.MemberCardDiscountParams.MallCardDiscount
            let discountData = null
            discountList.forEach((element) => {
              discountData = element.Id == self.cardId ? element : discountData
            })
            self.discountData = discountData
          }

          const minLimit = data.Tuan.BuyMinLimit
          let isScroeLack = false

          if (data.TotalScore < data.Tuan.MinDeductScore) {
            isScroeLack = true
          } //console.log(self);

          if (data.Tuan.IsAllowScoreDeduct && !data.Tuan.IsCompatFullScore) {
            if (data.TotalScore < data.Tuan.MinDeductScore) {
              data.Tuan.scoreInfo = data.Tuan.MinDeductScore
            } else {
              if (data.TotalScore >= data.Tuan.MaxDeductScore) {
                data.Tuan.scoreInfo = data.Tuan.MaxDeductScore
                data.Tuan.amountInfo = data.Tuan.MaxDeductAmount.toFixed(2)
                data.Tuan.scoreNum = data.Tuan.MaxDeductScore
                data.Tuan.amountNum = data.Tuan.amountInfo
              } else {
                const num = parseInt(data.TotalScore / data.Tuan.MinDeductScore)
                data.Tuan.scoreInfo = data.Tuan.MinDeductScore * num
                data.Tuan.amountInfo = (data.Tuan.MinDeductAmount * num).toFixed(2)
                data.Tuan.scoreNum = data.Tuan.MinDeductScore * num
                data.Tuan.amountNum = data.Tuan.MinDeductAmount * num
              }
            }
          }

          if (self.type == 2) {
            data.Tuan.showPrice = data.Tuan.GroupPrice

            if (data.Tuan.GroupMasterPrice > 0 && self.gid == 0) {
              data.Tuan.isHaveGMPrice = true
              data.Tuan.showPrice = data.Tuan.GroupMasterPrice
            } else {
              data.Tuan.isHaveGMPrice = false
            }
          } else {
            data.Tuan.showPrice = data.Tuan.Price
          }
          self.orderData = data
          self.minLimit = minLimit
          self.buyCount = minLimit > 1 ? minLimit : 1
          self.isScroeLack = isScroeLack
          self.calculate(self.buyCount)
        } else if (res.m == 1601 || res.m == 1602 || res.m == 1607) {
          const routeUrl = `v/marketing/tuan/index`
          self.$common.goRoutePage({ url: routeUrl })
        }
      },

      sliding(e) {
        var price = Object.keys(this.orderData).length > 0 ? (this.type == 2 ? (this.orderData.Tuan.isHaveGMPrice ? this.orderData.Tuan.GroupMasterPrice : this.orderData.Tuan.GroupPrice) : this.orderData.Tuan.Price) : ''
        const score = e.detail.value
        const buyCount = this.buyCount
        //const orderData = this.orderData
        const total = (buyCount * price).toFixed(2)
        const num = parseInt(score / this.orderData.Tuan.MinDeductScore)
        this.orderData.Tuan.amountPayTemp = (total - this.orderData.Tuan.MinDeductAmount * num).toFixed(2)
        this.orderData.Tuan.scorePayTemp = score
        //this.$set(this.orderData.Tuan, 'amountPayTemp', (total - this.orderData.Tuan.MinDeductAmount * num).toFixed(2))
        //this.$set(this.orderData.Tuan, 'scorePayTemp', score)
        this.$forceUpdate()
      },

      //创建订单
      createOrder: function () {
        const self = this
        this.$common.throttle(() => {
          if (self.$common.isNullOrEmpty(self.$common.getAuthToken)) {
            // 去登陆界面
            uni.showModal({
              title: '请先登录',
              showCancel: true,
              cancelText: '取消',
              confirmText: '登陆',
              success: function (res) {
                if (res.confirm) {
                  self.$common.goAuthPage({ url: self.pageUrl })
                }
              },
            })
          }

          if (self.btnCommit) return //下单
          self.createOrderHandle()
        })()
      },
      async createOrderHandle() {
        const self = this
        var postData = {
          Count: self.buyCount,
          TuanId: self.tid,
          TuanPrice: self.orderData.Tuan.Price,
          Channel: '',
          MallId: self.$store.getters.mid,
          //datasource: _type,
          TuanVersion: self.version,
          SSL: true,
          CaptchKey: self.captchkey,
          Captch: self.inputText,
          BuyerMessage: self.buyerMsg,
          IsSupportShareProfit: true,
        }

        if (self.type == 2) {
          postData.TuanPrice = self.orderData.Tuan.GroupPrice

          if (self.orderData.Tuan.isHaveGMPrice) {
            postData.TuanPrice = self.orderData.Tuan.GroupMasterPrice
          }

          postData.IsGroupOrder = true
          postData.GroupId = this.gid
        }

        if (self.orderData.Tuan.IsCompatFullScore) {
          if ((self.orderData.Tuan.IsAllowDynamicDeduct && self.isOn) || !self.orderData.Tuan.IsAllowDynamicDeduct) {
            postData.IsUseScroe = true
            postData.UsedScore = self.orderData.Tuan.scorePay
            postData.ScorePrice = ((self.orderData.Tuan.scorePay / self.orderData.Tuan.MinDeductScore) * self.orderData.Tuan.MinDeductAmount).toFixed(2)
          }
        } else {
          if (self.isOn) {
            postData.IsUseScroe = true
            postData.UsedScore = self.orderData.Tuan.scoreInfo
            postData.ScorePrice = self.orderData.Tuan.amountInfo
          }
        }

        if (!self.isObjectValueEqual(postData, self.orderPostData)) {
          //订单数据不一样
          self.r = self.$common.createUuid().toString()
          self.orderPostData = self.$common.extend({}, postData)
        }

        if (self.cardId) {
          self.isVipCard ? (postData.PaidMemberCardLevelId = self.cardId) : (postData.MemberCardLevelId = self.cardId)
          postData.TuanPrice = self.discountData.Price
        }

        postData._R = self.r
        self.btnCommit = true
        const res = await this.$axios({
          url: `api/tuan/Order/CreateNew`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.PayOrderCreated) {
            self.payButtonStatus = true
            self.orderId = res.d.OrderId
            self.$refs.popPay.accquireOrderInfo(res.d.PayOrderId)
            self.paytab()
          } else {
            if (res.d.IsFullScorePayment) {
              //全积分支付直接跳结果页
              self.payButtonStatus = true
              const routeUrl = `v/marketing/tuan/order/payresult?oid=${res.d.OrderId}`
              self.$common.goRoutePage({ url: routeUrl })
            } else {
              //支付单创建失败，底部下单按钮变成支付
              self.btnCommit = false
              self.payButtonTitle = '支付'
              self.$common.showToast('创建支付单失败')
            }
          }
        } else if (res.m == 1529) {
          //需要验证码
          self.btnCommit = false //$(btn).removeAttr("style");

          self.showCaptch(res)
        } else if (res.m == 1530) {
          //验证码错误
          self.btnCommit = false //$(btn).removeAttr("style");

          self.$common.showToast(res.e)
          self.showCaptch(res)
        } else if (res.m == 1602 || res.m == 1603 || res.m == 1604 || res.m == 1601 || res.m == 1605) {
          //团购（不存在、冻结、未开始、结束、卖光）
          self.$common.showToast(res.e)
        } else if (res.m == 1502 || res.m == 1501) {
          //团购库存不足，团购价格变更
          self.btnCommit = false
          self.maxLimit = 1
          self.$common.showToast(res.e)
          setTimeout(function () {
            self.getdata()
          }, 3000) //页面刷新
        } else if (res.m == 1405) {
          //用户未验证手机号
          uni.showModal({
            title: '你尚未验证手机号',
            showCancel: true,
            cancelText: '取消',
            confirmText: '登陆',
            success: function (res) {
              if (res.confirm) {
                const local = encodeURIComponent(`${self.$store.getters.domain}a/tuan/${self.$store.getters.mid}/order/confirm?tid=${self.tid}`) //跳转链接
                const routeUrl = `${self.$store.getters.domain}a/user/${self.$store.getters.mid}/bindmobile?redirectUrl=${local}`
                self.$common.goRoutePage({ url: routeUrl })
              }
            },
          })
        } else {
          self.$common.showToast(res.e)
          self.btnCommit = false
        }
      },
      //创建支付单
      async createpayorder() {
        const self = this

        if (this.$common.isNullOrEmpty(this.$common.getAuthToken)) {
          // 去登陆界面
          uni.showModal({
            title: '请先登录',
            showCancel: true,
            cancelText: '取消',
            confirmText: '登陆',
            success: function (res) {
              if (res.confirm) {
                self.$common.goAuthPage({ url: self.pageUrl })
              }
            },
          })
        }

        if (self.btnCommit) return
        var postData = {
          MallId: self.$store.getters.mid,
          SSL: true,
          Id: self.tid,
        }
        const res = await this.$axios({ url: `api/tuan/Order/CreatePayOrder`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const href = `v/payment/detail?id=${res.d.OrderId}`
          self.$common.goRoutePage({ url: href })
        } else {
          self.btnCommit = false
        }
      },
      async refreshCaptch() {
        var self = this
        var postData = {
          MallId: self.$store.getters.mid,
        }
        const res = await this.$axios({ url: `api/tuan/Order/RefreshCaptch`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          self.captchkey = res.d.CaptchKey
          self.captch = res.d.Captch
        }
      },
      showCaptch: function (res) {
        this.captchkey = res.d.CaptchKey
        this.captch = res.d.Captch
        this.showCaptchkey = true
        this.showMask = false
        this.$showModal({
          name: 'captchkeyModal',
          title: '输入验证码',
          cancelText: '取消',
          confirmText: '确定',
          success: (res) => {
            if (res.confirm) {
              //验证码提交
              this.showCaptchkey = false
              this.showMask = true
              this.createOrder()
            } else if (res.cancel) {
              this.captchkey = ''
              this.captch = ''
              this.inputText = ''
              this.showCaptchkey = false
              this.showMask = true
            }
          },
        })
      },
      CaptchTextarea: function (e) {
        const msg = e.detail.value
        this.inputText = msg
      },
      //检查对象是否相等
      isObjectValueEqual: function (a, b) {
        var aProps = Object.getOwnPropertyNames(a)
        var bProps = Object.getOwnPropertyNames(b)

        if (aProps.length != bProps.length) {
          return false
        }

        for (var i = 0; i < aProps.length; i++) {
          var propName = aProps[i]

          if (a[propName] !== b[propName]) {
            return false
          }
        }

        return true
      },
      calculate: function (count) {
        const self = this
        var price = Object.keys(self.orderData).length > 0 ? (this.type == 2 ? (this.orderData.Tuan.isHaveGMPrice ? self.orderData.Tuan.GroupMasterPrice : self.orderData.Tuan.GroupPrice) : self.orderData.Tuan.Price) : ''
        const orderData = self.orderData
        const discountData = self.discountData
        let isDiscount = false
        if (orderData.Tuan && self.cardId && orderData.Tuan.MemberCardDiscountParams && orderData.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
          price = orderData.Tuan.IsAllowScoreDeduct && !orderData.Tuan.IsAllowDynamicDeduct ? discountData.PayAmount : discountData.Price
          isDiscount = true
        }
        let total = (count * price).toFixed(2)

        if (self.orderData.Tuan && self.orderData.Tuan.IsAllowScoreDeduct) {
          if (self.orderData.Tuan.IsCompatFullScore) {
            //let isOn = true;
            var scorePay = this.type == 2 ? (this.orderData.Tuan.isHaveGMPrice ? self.orderData.Tuan.GroupMasterPayScore : self.orderData.Tuan.GroupPayScore) : self.orderData.Tuan.TuanPayScore
            var amountPay = this.type == 2 ? (this.orderData.Tuan.isHaveGMPrice ? self.orderData.Tuan.GroupMasterPayAmount : self.orderData.Tuan.GroupPayAmount) : self.orderData.Tuan.TuanPayAmount
            self.orderData.Tuan.scorePayBase = scorePay
            self.orderData.Tuan.amountPayBase = amountPay
            scorePay = isDiscount ? discountData.PayScore : scorePay
            amountPay = isDiscount ? discountData.PayAmount : amountPay
            if (self.orderData.TotalScore >= scorePay * count) {
              self.orderData.Tuan.scorePay = scorePay * count
              self.orderData.Tuan.scorePayTemp = scorePay * count
              self.orderData.Tuan.maxScorePay = scorePay * count
              self.orderData.Tuan.amountPay = (amountPay * count).toFixed(2)
              self.orderData.Tuan.amountPayTemp = self.orderData.Tuan.amountPay // if(orderData.TotalScore < orderData.Tuan.MinDeductScore){
              //   //isOn = false
              // }else{

              if (this.isOn || !self.orderData.Tuan.IsAllowDynamicDeduct) {
                total = self.orderData.Tuan.amountPay
              } //}
              self.payButtonStatus = false
              //按钮状态
              self.payButtonTitle = '确认下单'
            } else {
              if (self.orderData.Tuan.IsAllowDynamicDeduct) {
                if (self.orderData.TotalScore >= self.orderData.Tuan.MinDeductScore) {
                  // orderData.Tuan.scorePay = orderData.TotalScore;
                  // orderData.Tuan.scorePayTemp = orderData.TotalScore;
                  // orderData.Tuan.maxScorePay = orderData.TotalScore;
                  const num = parseInt(self.orderData.TotalScore / self.orderData.Tuan.MinDeductScore)
                  self.orderData.Tuan.scorePay = self.orderData.Tuan.MinDeductScore * num
                  self.orderData.Tuan.scorePayTemp = self.orderData.Tuan.MinDeductScore * num
                  self.orderData.Tuan.maxScorePay = self.orderData.Tuan.MinDeductScore * num
                  self.orderData.Tuan.amountPay = (total - self.orderData.Tuan.MinDeductAmount * num).toFixed(2)
                  self.orderData.Tuan.amountPayTemp = self.orderData.Tuan.amountPay

                  if (this.isOn) {
                    total = self.orderData.Tuan.amountPay
                  }
                } else {
                  //isOn = false;
                }
              } else {
                self.orderData.Tuan.scorePay = scorePay * count
                self.orderData.Tuan.amountPay = (amountPay * count).toFixed(2) //if (this.data.isOn) {

                total = self.orderData.Tuan.amountPay //}

                self.payButtonStatus = true
                //按钮状态
                self.payButtonTitle = '积分不足'
              }
            }
          } else {
            if (self.orderData.TotalScore >= self.orderData.Tuan.MinDeductScore) {
              if (self.orderData.TotalScore >= self.orderData.Tuan.MaxDeductScore) {
                if (self.orderData.Tuan.MaxDeductScore * count <= self.orderData.TotalScore) {
                  self.orderData.Tuan.scoreInfo = self.orderData.Tuan.MaxDeductScore * count
                  self.orderData.Tuan.amountInfo = (self.orderData.Tuan.MaxDeductAmount * count).toFixed(2)

                  if (this.isOn) {
                    total = (total - self.orderData.Tuan.amountInfo).toFixed(2)
                  }

                  if (self.orderData.Tuan.MaxDeductScore * (count + 1) > self.orderData.TotalScore) {
                    self.orderData.Tuan.maxDeductCount = count
                    const num = parseInt((self.orderData.TotalScore - self.orderData.Tuan.scoreInfo) / self.orderData.Tuan.MinDeductScore)
                    self.orderData.Tuan.scoreNum = self.orderData.Tuan.MinDeductScore * num
                    self.orderData.Tuan.amountNum = self.orderData.Tuan.MinDeductAmount * num
                  }
                } else {
                  const maxDeductScoreAll = self.orderData.Tuan.MaxDeductScore * self.orderData.Tuan.maxDeductCount
                  const minDeductScoreAll = self.orderData.Tuan.scoreNum * (count - self.orderData.Tuan.maxDeductCount)

                  if (maxDeductScoreAll + minDeductScoreAll <= self.orderData.TotalScore) {
                    const maxDeductAmountAll = self.orderData.Tuan.MaxDeductAmount * self.orderData.Tuan.maxDeductCount
                    const minDeductAmountAll = self.orderData.Tuan.amountNum * (count - self.orderData.Tuan.maxDeductCount)
                    self.orderData.Tuan.scoreInfo = maxDeductScoreAll + minDeductScoreAll
                    self.orderData.Tuan.amountInfo = (maxDeductAmountAll + minDeductAmountAll).toFixed(2)
                  } else {
                    const maxDeductAmountAll = self.orderData.Tuan.MaxDeductAmount * self.orderData.Tuan.maxDeductCount
                    const num = parseInt((self.orderData.TotalScore - maxDeductScoreAll) / self.orderData.Tuan.scoreNum)
                    self.orderData.Tuan.scoreInfo = maxDeductScoreAll + self.orderData.Tuan.scoreNum * num
                    self.orderData.Tuan.amountInfo = (maxDeductAmountAll + self.orderData.Tuan.amountNum * num).toFixed(2)
                  }

                  if (this.isOn) {
                    total = (total - self.orderData.Tuan.amountInfo).toFixed(2)
                  }
                }
              } else {
                if (self.orderData.Tuan.scoreNum * count <= self.orderData.TotalScore) {
                  self.orderData.Tuan.scoreInfo = self.orderData.Tuan.scoreNum * count
                  self.orderData.Tuan.amountInfo = (self.orderData.Tuan.amountNum * count).toFixed(2)
                } else {
                  const num = parseInt(self.orderData.TotalScore / self.orderData.Tuan.scoreNum)
                  self.orderData.Tuan.scoreInfo = self.orderData.Tuan.scoreNum * num
                  self.orderData.Tuan.amountInfo = (self.orderData.Tuan.amountNum * num).toFixed(2)
                }

                if (this.isOn) {
                  total = (total - self.orderData.Tuan.amountInfo).toFixed(2)
                }
              }
            }
          }
        }
        if (orderData.Tuan && self.cardId && orderData.Tuan.MemberCardDiscountParams && orderData.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
          const dprice = orderData.Tuan.IsAllowScoreDeduct && !orderData.Tuan.IsAllowDynamicDeduct ? orderData.Tuan.amountPayBase : orderData.Tuan.showPrice
          const disPrice = orderData.Tuan.IsAllowScoreDeduct && !orderData.Tuan.IsAllowDynamicDeduct ? discountData.PayAmount : discountData.Price
          const disScore = orderData.Tuan.IsAllowScoreDeduct && !orderData.Tuan.IsAllowDynamicDeduct ? discountData.PayScore : 0
          let discountScore = disScore > 0 ? `-¥${((disScore / orderData.Tuan.MinDeductScore) * orderData.Tuan.MinDeductAmount * count).toFixed(2)} (${disScore * count}${self.jifen})` : '-¥0'
          const discountScoreTemp = disScore * count
          if (self.isOn) {
            discountScore = orderData.Tuan.scorePay > 0 ? `-¥${((orderData.Tuan.scorePay / orderData.Tuan.MinDeductScore) * orderData.Tuan.MinDeductAmount).toFixed(2)} (${orderData.Tuan.scorePay}${self.jifen})` : '-¥0'
          }
          let discountPrice = dprice > disPrice ? `-¥${((dprice - disPrice) * count).toFixed(2)}` : ''
          if (!orderData.Tuan.IsAllowDynamicDeduct) {
            discountPrice = dprice > disPrice ? `-¥${((dprice - disPrice) * count).toFixed(2)}` : ''
            discountPrice += orderData.Tuan.scorePayBase * count > discountScoreTemp ? `-${orderData.Tuan.scorePayBase * count - discountScoreTemp}${self.jifen}` : ''
            if (orderData.Tuan.scorePayBase * count < discountScoreTemp || dprice < disPrice) {
              const disScorePrice = ((orderData.Tuan.scorePayBase * count - discountScoreTemp) / orderData.Tuan.MinDeductScore) * orderData.Tuan.MinDeductAmount
              discountPrice = `-¥${((dprice - disPrice) * count + disScorePrice).toFixed(2)}`
            }
          }
          const discountSubTotal = (dprice * count).toFixed(2)
          self.discountPrice = discountPrice
          self.discountScore = discountScore
          self.discountScoreTemp = discountScoreTemp
          self.discountSubTotal = discountSubTotal
        }
        self.allPrice = total
      },
      //数量获取
      callbackA: function (e) {
        const count = e.detail.count
        this.calculate(count)
        this.buyCount = count
      },
      //输入框内容获取
      textarea: function (e) {
        const msg = e.detail.value
        this.buyerMsg = msg
      },
      //弹框
      paytab: function () {
        this.showMask = false
      },
      closepal: function () {
        this.showMask = true

        if (!this.$common.isNullOrEmpty(this.orderId)) {
          const routeUrl = `v/marketing/tuan/order/detail?oid=${this.orderId}`
          this.$common.goRoutePage({ url: routeUrl })
        }
      },

      stopTouchMove() {},
    },
  }
</script>
<style lang="scss" scoped>
  @charset "UTF-8";
  /*退款详情*/
  .grp {
    padding-bottom: 140rpx;
  }
  .flm-inner {
    .pic {
      margin-right: 36rpx;
      image {
        width: 160rpx;
        height: 160rpx;
        border-radius: 10rpx;
      }
    }
    .flm-box {
      .tit {
        line-height: 44rpx;
        height: 88rpx;
        word-break: break-all;
        overflow: hidden;
        text-overflow: ellipsis;
        display: -webkit-box;
        -webkit-box-orient: vertical;
        -webkit-line-clamp: 2;
      }
      .price {
        margin-top: 30rpx;
      }
      .spgrp-pirce {
        display: flex;
        align-items: center;
        margin-top: 30rpx; //50rpx
      }
      .type {
        color: $gray-400;
        font-size: $h4-font-size;
        margin-left: auto;
      }
    }
  }
  .grp-item {
    background-color: $white;
    .flm-inner {
      padding: 20rpx $padlr_normal; //32rpx
    }
  }
  .grp {
    .s_btn_lg {
      border-radius: 0 !important;
    }
    .grp-mardo {
      padding: 30rpx $padlr_normal 40rpx; //32rpx
      background-color: $block-bg-white;
      width: 100%;
      border: none;
      word-break: break-all;
      color: $gray-500;
      font-size: $h3-font-size;
      height: 370rpx;
      position: relative;
      .reviewicon {
        width: 174rpx;
        height: 170rpx;
        position: absolute;
        bottom: 1;
        right: 0;
        z-index: 1;
      }
    }
  }
  .flm-con .tit {
    padding: 20rpx $padlr_normal; //32rpx
    font-size: $h4-font-size;
    color: $gray-400;
  }
  .flm-list {
    font-size: 32rpx;
    background-color: $white;
    .sitem {
      padding: 38rpx 24rpx;
      border-bottom: 1rpx $border-gray-color solid;
      overflow: hidden;
      &:after {
        content: '';
        display: block;
        clear: both;
        zoom: 1;
        overflow: hidden;
      }
      &:last-child {
        border: none;
      }
      text {
        color: $gray-400;
        em {
          padding-right: 10rpx;
        }
      }
    }
    [class^='ftype'] {
      margin: 0 20rpx;
      color: $white;
    }
    .posminus {
      padding: 32rpx;
      border-bottom: 1rpx #f4f4f4 solid;
      width: 100%;
      .ptit {
        color: $gray-500;
        font-size: 32rpx;
        margin-bottom: 10rpx;
      }
    }
  }
  .flm-pay-type {
    .sitem {
      height: 114rpx;
      line-height: 112rpx;
      padding: 0 $padlr_normal;
    }
    .sbar {
      line-height: normal;
      padding: 26rpx $padlr_normal; //32rpx
      height: inherit;
      border-bottom: 1rpx $border-gray-color solid;
      /deep/.mc_count {
        margin-top: 0;
        margin-right: 0;
        text {
          width: 50rpx;
          height: 50rpx;
          border-radius: 8rpx;
          background-color: #eee;
        }
        .num {
          width: 55rpx;
          height: 48rpx;
          background: transparent;
          color: $gray-400;
        }
        text:before,
        .plus:after {
          background-color: $gray-300;
        }
        .minus_disabled:before,
        .plus_disabled:before,
        .plus_disabled:after {
          background-color: $white !important;
        }
      }
      .numchose {
        margin-bottom: 14rpx;
        margin-top: 4rpx;
      }
      .sword {
        margin-top: 32rpx;
      }
    }
  }
  .veribox {
    .inner {
      margin: 20rpx 0;
      text-align: center;
      input {
        display: inline-block;
        margin-top: 20rpx;
        margin-right: 40rpx;
        padding-right: 20rpx;
        border-right: 1rpx $gray-200 solid;
        text-align: center;
        width: 200rpx;
      }
      image {
        width: 200rpx;
        height: 50rpx;
      }
    }
  }

  .track {
    display: inline-block;
    position: relative;
    width: 82rpx;
    height: 50rpx;
    border-radius: 36rpx;
    background: $theme-color;
  }

  .track-gray {
    background-color: #ccc;
  }

  .switch-on,
  .switch-off {
    background-color: $white;
    width: 45rpx;
    height: 45rpx;
    border-radius: 50%;
    position: absolute;
    top: 3rpx;
    transition: left 0.3s ease;
    box-shadow: 0 1rpx 1rpx 1rpx rgba(0, 0, 0, 0.3);
  }

  .switch-on {
    left: 36rpx;
  }

  .switch-off {
    left: 1rpx;
  }

  /*滑动弹框*/
  .slidepop {
    border-radius: 16rpx;
    background: $white;
    padding: 48rpx;
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    z-index: 100;
    width: 590rpx;
    height: 500rpx;

    .tit {
      text-align: center;
      font-size: 36rpx;
      color: $gray-500;
      font-weight: bold;
      margin-bottom: 40rpx;
    }

    .con {
      padding: 30rpx 0;
      slider {
        margin: 0 18rpx;
      }
      .total {
        margin-top: 50rpx;
        color: $theme-color;
        .lt {
          font-size: 20rpx;
          color: $gray-300;
        }
        .add {
          vertical-align: top;
          display: inline-block;
          margin: 10rpx 10rpx 0;
        }
        .font18 {
          font-size: $h2-font-size;
        }
      }

      .btns {
        display: flex;
        margin-top: 80rpx;

        > view {
          border-radius: 40rpx;
          padding: 21rpx 0 20rpx;
          text-align: center;
          font-size: 32rpx;
          flex: 1;
        }

        .cancel {
          background: #f9f9f9;
          border: 1rpx solid rgba(5, 5, 5, 0.1);
          color: $gray-500;
          margin-right: 30rpx;
        }

        .confirm {
          background-image: $btn-bg;
          color: $white;
        }
      }
    }
  }
  .textarea-text {
    color: $black;
    cursor: auto;
    width: 300px;
    height: 150px;
    display: block;
    position: relative;
    overflow: hidden;
    &.holder {
      color: $gray-300;
    }
  }
</style>
