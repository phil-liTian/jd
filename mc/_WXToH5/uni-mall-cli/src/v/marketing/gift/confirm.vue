<template>
  <view>
    <mc-head title="确认订单"></mc-head>
    <view class="grp pagebottom190" :style="wrapStyle">
      <view class="grp-item">
        <view class="flm-inner dis_flex">
          <view class="pic">
            <image :src="giftInfo.iht ? giftInfo.tn : giftInfo.p" mode="aspectFill"></image>
          </view>
          <view class="flm-box box_flex">
            <view class="tit font16">{{ giftInfo.n }}</view>
            <view class="spgrp-pirce">
              <text class="fc_default font18" v-if="giftInfo.PayType == 0 || giftInfo.BonusOrg > 0">{{ giftInfo.formatBonus }}</text>
              <text v-if="giftInfo.PayType == 0 || giftInfo.BonusOrg > 0">{{ jifen }}</text>
              <block v-if="giftInfo.PayType == 1">
                <text v-if="giftInfo.BonusOrg > 0">+</text>
                <text class="fc_default font18" v-if="giftInfo.PriceOrg > 0">{{ giftInfo.formatPayMoney }}</text>
                <text v-if="giftInfo.PriceOrg > 0">元</text>
              </block>
              <view v-if="giftInfo.DiscountPrice.IsVipCard" class="vipicon"></view>
              <text class="fc_default font12" v-if="!giftInfo.DiscountPrice.IsVipCard && giftInfo.DiscountPrice.Name != null">{{ giftInfo.DiscountPrice.Name }}</text>
            </view>
          </view>
        </view>
      </view>
      <view class="flm-list flm-pay-type mart10">
        <view class="sbar">
          <view class="numchose">
            数量
            <text class="font12 f_color999 marl10">限购{{ giftInfo.mcc }}件</text>
            <view class="fr">
              <mc-count :v="buyCount" :min="1" :max="maxLimit" @callback="callbackA" :isTrue="islimite" ref="mcCount"></mc-count>
            </view>
          </view>
        </view>
        <view class="totalbox" v-if="giftInfo.istp">
          <view class="sitem">
            兑换地址<view class="taddr">{{ giftInfo.tp }}</view>
          </view>
        </view>
        <view class="totalbox">
          <view class="sitem"
            >总价
            <view class="fr font12 f_color999">
              <text class="fc_default font16" v-if="giftInfo.PayType == 0 || payBonusOrg > 0">{{ payBonus }}</text
              ><text v-if="giftInfo.PayType == 0 || payBonusOrg > 0">{{ jifen }} </text>
              <block v-if="giftInfo.PayType == 1">
                <text v-if="payBonusOrg > 0">+</text>
                <text class="fc_default font16">{{ payMoney }}</text
                ><text>元</text>
              </block>
            </view>
          </view>
          <view class="note">您的当前{{ jifen }}为{{ bonus }}{{ jifen }}，若兑换失败，系统将自动退还支付金额和{{ jifen }}。</view>
        </view>
      </view>
      <block v-if="giftInfo.ExpressType == 1">
        <!--地址未填时-->
        <view class="goodstop dis_flex mart10" v-if="address == null" @tap="shippingAddressSelect">
          <view class="addicon">
            <text class="uiconfont uicon-location Sicon-addr-3"></text>
          </view>
          <view class="box_flex">
            <view class="name font16">收货地址</view>
          </view>
          <text class="arrow-r"></text>
        </view>
        <!--地址已填时-->
        <view class="goodstop dis_flex mart10" v-else @tap="shippingAddressSelect">
          <view class="addicon">
            <text class="uiconfont uicon-location Sicon-addr-3"></text>
          </view>
          <view class="box_flex">
            <view class="name">
              <text class="getgoods font16">收货人：{{ address.ShippingName }}</text>
              <text class="f_color999 fr font14">{{ address.formatMobile }}</text>
            </view>
            <view class="getgoodsadress font14">收货地址：{{ address.ProvincialAreas }}{{ address.Address }}</view>
          </view>
          <text class="arrow-r"></text>
        </view>
      </block>
    </view>
    <view class="fixb_btn">
      <button :class="isDisabled ? 'disabled' : 'btn2'" @tap="click">{{ btnText }}</button>
      <!--灰掉加disabled-->
    </view>

    <!--mc-poppay组件-->
    <mc-poppay @closeCB="closepal" ref="popPay"></mc-poppay>
    <!-- 开卡 -->
    <mc-modal ref="mcModalTips">
      <view class="pad10">
        <view class="taC font14">{{ modal.content }}</view>
      </view>
    </mc-modal>
    <!-- 刷新重试 -->
    <mc-modal ref="mcModalTips2">
      <view class="pad10">
        <view class="taC font16 f_color999">{{ modal.content }}</view>
      </view>
    </mc-modal>
    <!--确认地址对话框-->
    <mc-modal ref="mcModalTips3">
      <view class="pad10">
        <view class="taC font16 f_color999">{{ giftInfo.tp }}</view>
      </view>
    </mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import mcModal from '../../../components/mc-modal/mc-modal.vue'
  export default {
    components: { mcModal },
    data() {
      return {
        hiddenmodalput: true,
        //可以通过hidden是否掩藏弹出框的属性，来指定那个弹出框
        giftInfo: {
          iht: '',
          tn: '',
          p: '',
          n: '',
          formatBonus: '',
          PayType: 0,
          BonusOrg: 0,
          formatPayMoney: '',
          PriceOrg: 0,
          DiscountPrice: false,
          mcc: '',
          tp: '',
          istp: false,
          ExpressType: 0,
        },
        coinName: '积分',
        address: null,
        bonus: 0,
        maxLimit: 50,
        payBonus: 0,
        payMoney: 0,
        isDisabled: true,
        //按钮是否可用   true表示不可用
        btnText: '确认兑换',
        //按钮的文字
        buyCount: 1,
        recordInfo: null,
        islimite: false,
        routePageUrl: '',
        //当前页面地址
        discountID: '',
        //优惠id
        modal: '',
        //弹框的数据
        ispopshow: true,
        //是否显示弹框true表示不显示
        jifen: '',
        null: '',
        payBonusOrg: 0,
        payMoneyOrg: '',
        subscribeMessageConfig: [
          {
            msgkey: 800, // 积分换礼订阅消息模板
            template: null,
          },
        ],
      }
    },
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'ext']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.discountID = this.$common.isNullOrEmpty(this.options.did) ? '' : this.options.did
      this.jifen = this.ext.jifen
      this.coinName = this.ext.jifen
      uni.removeStorage({
        key: '_SelShippingAddress',
        success(res) {
          console.log(res.data)
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getGiftInfoDetail()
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
      showModalTips() {
        const title = this.modal.title
        this.$showModal({
          name: 'mcModalTips',
          title,
          showCancel: false,
          confirmText: '确定',
          success: (res) => {
            if (res.confirm) {
              this.confirmNotVipfunction()
            }
          },
        })
      },
      showModalTipsMore() {
        const title = this.modal.title
        const confirmText = this.modal.confirmText
        const cancelText = this.modal.cancelText
        this.$showModal({
          name: 'mcModalTips2',
          title,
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

      //取消按钮
      cancel: function () {
        this.hiddenmodalput = true
      },
      //确认
      confirm: function () {
        this.hiddenmodalput = true
      },

      //弹框
      poparch() {
        this.hiddenmodalput = false
      },

      //加减控件
      calculate: function (v) {
        if (!v) {
          v = 1
        }

        const newpayBonus = (v * this.giftInfo.DiscountPrice.Bonus).toFixed(2).replace(/\.?0+$/, '') //积分

        const payMoney = this.giftInfo.PayType === 1 ? (v * this.giftInfo.DiscountPrice.Price).toFixed(2).replace(/\.?0+$/, '') : 0

        if (parseInt(this.bonus) < parseInt(newpayBonus)) {
          this.payBonus = this.$common.numSeparateFormat(newpayBonus)
          this.payMoney = this.$common.numSeparateFormat(payMoney)
          this.isDisabled = true
          this.btnText = this.jifen + '不足，无法兑换'
          this.buyCount = parseInt(v)
          this.payBonusOrg = newpayBonus
          this.payMoneyOrg = payMoney
        } else {
          this.payBonus = this.$common.numSeparateFormat(newpayBonus)
          this.payMoney = this.$common.numSeparateFormat(payMoney)
          this.isDisabled = false
          this.btnText = '确认兑换'
          this.buyCount = parseInt(v)
          this.payBonusOrg = newpayBonus
          this.payMoneyOrg = payMoney
        }
      },

      /**
       * 数量加减的回调
       */
      callbackA(e) {
        if (JSON.stringify(this.giftInfo) === '{}') {
          return
        } // 判断值是否改变，执行

        if (e.detail.count != this.buyCount) {
          this.calculate(e.detail.count)
        }
      },

      /**
       * 获取礼品详情
       */
      async getGiftInfoDetail() {
        var postData = {
          mid: this.mid,
          gid: this.options.gid,
          m: this.$common.getUid(),
          did: this.discountID,
        }
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GetGiftInfoDetail',
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const giftInfo = res.d
          giftInfo.p = this.$common.formatImgUrl(giftInfo.p, 750, 375, 4)

          if (giftInfo.iht) {
            giftInfo.tn = this.$common.formatImgUrl(giftInfo.tn, 750, 375, 4)
          } //单次可以购买的数量

          var max = giftInfo.sec

          if (giftInfo.mcc > 0) {
            max = Math.min(giftInfo.mcc, max)
          } // if (giftInfo.IsVipPrice) {

          giftInfo.BonusOrg = giftInfo.DiscountPrice.Bonus
          giftInfo.PriceOrg = giftInfo.DiscountPrice.Price
          giftInfo.formatBonus = this.$common.numSeparateFormat(giftInfo.DiscountPrice.Bonus)
          giftInfo.formatPayMoney = this.$common.numSeparateFormat(giftInfo.DiscountPrice.Price) // }

          giftInfo.mcc = giftInfo.sec > 1 || giftInfo.mcc > 0 ? max : 1

          this.giftInfo = res.d
          //礼品数据
          this.coinName = res.d.cn
          //单位名称
          this.maxLimit = giftInfo.mcc
          //单次可以购买的最大数量
          this.islimite = giftInfo.mcc <= 1 ? true : false

          this.getMallCard()
          // 地址管理
          if (giftInfo.ExpressType === 1) {
            var cookie_address = this.$common.getCookie('_SelShippingAddress') //获取存储的地址

            if (cookie_address != null) {
              var addObj = JSON.parse(cookie_address)
              addObj.formatMobile = this.formatMobile(addObj.Mobile)

              this.address = addObj

              return
            }

            this.getDefaultShippingAddress()
          }
        } else {
          if (res.m === 320) {
            const pageUrl = this.pageUrl
            this.$common.goAuthPage({ url: pageUrl })
          }

          this.$common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
        }
      },

      /**
       * 获取会员卡信息
       */
      async getMallCard() {
        const postData = {
          MallID: this.mid,
          ISRealBonus: true,
        }
        uni.showLoading({
          title: '',
          mask: true,
        })
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GetMallCard',
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          uni.hideLoading()
          const checkBouns = Math.max(res.d.Bonus, res.d.CacheBonus)
          this.bonus = checkBouns
          this.calculate(1)
        } else {
          uni.hideLoading()

          if (res.e === '未开通线上会员卡或已冻结') {
            this.notVip()
          } else {
            this.$common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
          }
        }
      },

      /**
       * 没有开通会员，提醒框
       */
      notVip: function () {
        const modal_info = {
          title: '提示',
          content: '您未开通线上会员卡，是否现在去开通？',
        }
        this.modal = modal_info
        this.showModalTips()
      },
      confirmNotVipfunction: function () {
        this.$common.throttle(() => {
          this.$hideModal({ name: 'mcModalTips' })
          this.$common.goRoutePage({
            url: '/v/user/obc/index',
            query: { redirectUrl: this.pageUrl },
          })
        })()
      },

      /**
       * 影藏电话号码中间四位
       */
      formatMobile: function (mobile) {
        if (this.$common.isNullOrEmpty(mobile)) {
          return mobile
        } else {
          const reg = /(\d{3})\d{4}(\d{4})/
          return mobile.replace(reg, '$1****$2')
        }
      },

      /**
       * 刷新默认地址
       */
      async getDefaultShippingAddress() {
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GetDefaultShippingAddress',
          data: {},
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.ID > 0) {
            // 有默认地址
            this.$common.setCookie('_SelShippingAddress', JSON.stringify(res.d))
            var addObj = res.d
            addObj.formatMobile = this.formatMobile(addObj.Mobile)
            this.address = addObj
          } else {
            this.address = null
            this.isDisabled = true
            uni.removeStorage({
              key: '_SelShippingAddress',
              success(res) {
                console.log(res.data)
              },
            })
          }
        } else {
          if (res.m === 320) {
            const pageUrl = this.pageUrl
            this.$common.goAuthPage({ url: pageUrl })
          } else {
            this.$common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
          }
        }
      },
      showModalTips3() {
        this.$showModal({
          name: 'mcModalTips3',
          success: (res) => {
            if (res.confirm) {
              this.confirmAddressConfirm()
            } else {
              this.cancelAddressConfirm()
            }
          },
        })
      },
      /**
       * 确认兑换按钮弹框判断
       * @returns
       */
      click: function () {
        const isShowAddressConfirm = this.giftInfo.istp && this.giftInfo.IsNeedConfirmTakePlace
        if (isShowAddressConfirm) {
          this.showModalTips3()
        } else {
          this.confirmChange()
        }
      },
      /**
       * 取消确认兑换地址弹框
       */
      cancelAddressConfirm() {
        this.$common.throttle(() => {
          this.$hideModal({ name: 'mcModalTips3' })
        })()
      },
      /**
       * 确认兑换地址弹框
       */
      confirmAddressConfirm() {
        this.confirmChange()
        this.cancelAddressConfirm()
      },
      /**
       * 确认兑换
       */
      async confirmChange() {
        if (!this.$common.getAuthToken()) {
          //判断是否登录
          const pageUrl = this.pageUrl
          this.$common.goAuthPage({ url: pageUrl })
          return
        }

        if (this.isDisabled) {
          //判断按钮是否是disabled
          return
        }

        if (parseInt(this.payBonus) > parseInt(this.bonus)) {
          //判断积分是否够
          this.$common.showToast(this.jifen + '不足，无法兑换')
          return
        }

        if (this.giftInfo.ExpressType === 1 && this.address == null) {
          //判断需要快递的，地址有没有选择
          this.$common.showToast('请先选择收货地址!')
          return
        }

        this.isDisabled = true

        let AuthApplyId = ''
        // #ifdef MP-WEIXIN
        const { applyId } = await this.$common.requestSubscribeMessage({ subscribeMessageConfig: this.subscribeMessageConfig, msgkey: 800 })
        AuthApplyId = applyId
        // #endif

        var postData = {
          mid: this.mid,
          gid: this.options.gid,
          c: this.buyCount,
          s: '11',
          cbu: this.domain + 'a/gift/' + this.mid + '/result?oid=',
          exp: this.address,
          did: this.discountID,
          IsSplitOrder: true,
          AuthApplyId,
        }
        const res = await this.$axios({
          url: 'api/gift/giftmanager/DoExchange',
          data: postData,
        })
        if (res.m === 1) {
          // 清掉cookie
          uni.removeStorage({
            key: '_SelShippingAddress',
            success(res) {
              console.log(res.data)
            },
          })

          this.recordInfo = res

          const result = res

          if (result.pid !== '' && result.pid != null) {
            this.$refs.popPay.accquireOrderInfo(result.pid)
          } else {
            this.isDisabled = false

            const modal_info = {
              title: '提示',
              content: '礼品兑换成功!',
              cancel: 'confirmfunction',
              confirm: 'cancelfunction',
              cancelText: '查看详情',
              confirmText: '确定',
            }
            this.modal = modal_info
            this.showModalTipsMore()
          }
        } else {
          this.isDisabled = false

          if (res.m === 320) {
            const pageUrl = this.pageUrl
            this.$common.goAuthPage({ url: pageUrl })
          } else if (res.m === -909) {
            const modal_info = {
              title: '系统服务繁忙',
              content: this.jifen + '兑换服务繁忙（CRM），请稍后重试!!',
              cancel: 'cancelRefreshfunction',
              confirm: 'confirmRefreshfunction',
              confirmText: '点击重试',
              cancelText: '取消',
            }

            this.modal = modal_info
            this.showModalTipsMore()
          } else {
            this.$common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
          }
        }
      },
      shippingAddressSelect: function () {
        this.$common.goRoutePage({
          url: '/v/marketing/gift/address/addindex',
        })
      },
      //关闭
      closepal: function () {
        if (this.recordInfo != null) {
          this.$common.goRoutePage({
            url: '/v/marketing/gift/order/detail',
            query: { rid: this.recordInfo.oid },
          })
        }
      },
      cancelfunction() {
        this.$common.throttle(() => {
          this.$hideModal({ name: 'mcModalTips2' })
          this.$common.goRoutePage({
            url: '/v/marketing/gift/order/detail',
            query: { rid: this.recordInfo.oid },
          })
        })()
      },
      confirmfunction() {
        this.$common.throttle(() => {
          this.$hideModal({ name: 'mcModalTips2' })
          this.$common.goRoutePage({
            url: '/v/marketing/gift/index',
          })
        })()
      },
      cancelRefreshfunction() {
        this.$common.throttle(() => {
          this.$hideModal({ name: 'mcModalTips2' })
        })()
      },
      confirmRefreshfunction() {
        this.$common.throttle(() => {
          this.$hideModal({ name: 'mcModalTips2' })
          this.click()
        })()
      },
    },
  }
</script>
<style lang="scss" scoped>
  @import './assets/css/_gift.scss';
  page {
    background-color: #f4f4f4;
  }
  .pad10 {
    padding-top: 48rpx;
    padding-bottom: 64rpx;
  }
</style>
