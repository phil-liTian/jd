<template>
  <view v-if="isShowPage">
    <mc-head :title="pageTitle" backgroundValue="transparent"></mc-head>
    <view v-if="!dataNone" :class="(dataNone || canBuystatus ? '' : 'padb100 ') + '  gl_hd'" :style="wrapStyle">
      <view class="storedinners">
        <!--广告位-->
        <!-- <image v-if="!!confirmdata.PageBuyPhoto" mode="widthFix" :src="confirmdata.PageBuyPhoto" class="allcross" @click="gotoPage" :data-url="confirmdata.PageBuyUrl"></image> -->
        <!--tab切换-->
        <view class="listitem">
          <view class="cptab_exchange" v-if="!confirmdata.IsRedeemCode && confirmdata.CardLevelList.length > 0">
            <view class="inner">
              <text v-for="(item, index) in confirmdata.CardLevelList" :key="index" :class="cardIndex == index ? 'cur' : ''" @click="choosecardLevel" :data-index="index">{{ item.CardLevelName }}</text>
            </view>
          </view>
          <view class="cdkey-link clearfixed bg-light" v-if="!confirmdata.IsRedeemCode && confirmdata.IsShowRedeemConfirm && !canBuystatus && !dataNone" @click="gotoPage" :data-url="confirmdata.redeemCodeurl">
            <view class="font14 cor_f_1">选择卡种 </view>
            <view class="rh">使用兑换码<text class="arrow-r"></text></view>
          </view>
          <!--费用-->
          <view class="cardpay dis_flex" v-if="!confirmdata.IsRedeemCode && pricedata.PriceSpecList.length > 0">
            <block v-for="(item, index) in pricedata.PriceSpecList" :key="index">
              <view class="item" v-if="item.isUnderEvent" @click="choosePrice" :data-index="index">
                <view :class="['inner payinner', { cur: priceIndex == index }]">
                  <text class="tag" v-if="!!item.Tag">{{ item.Tag }}</text>
                  <text class="name">{{ item.PriceSpecName }}</text>
                  <text class="price" v-if="!!item.CashPriceShow && item.CashPriceShow.length > 1"
                    >￥<text class="curnum"
                      >{{ item.CashPriceShow[0] }}<text class="pnum">.{{ item.CashPriceShow[1] }}</text></text
                    >
                  </text>
                  <text v-if="item.isUnderEvent" class="oldprice">￥{{ item.OriginalPrice }}</text>
                  <text v-if="item.disperprice != ''" class="discountdes">{{ item.disperprice }}</text>
                </view>
              </view>
              <view class="item" v-if="!item.isUnderEvent" @click="choosePrice" :data-index="index">
                <view :class="['inner payinner', { cur: priceIndex == index }]">
                  <text class="tag" v-if="!!item.Tag">{{ item.Tag }}</text>
                  <text class="name">{{ item.PriceSpecName }}</text>
                  <text class="price" v-if="!!item.OriginalPriceShow && item.OriginalPriceShow.length > 1"
                    >￥<text class="curnum">{{ item.OriginalPriceShow[0] }}</text
                    ><text class="pnum">.{{ item.OriginalPriceShow[1] }}</text></text
                  >
                  <text class="oldprice"></text>
                  <text v-if="item.disperprice != ''" class="discountdes">{{ item.disperprice }}</text>
                </view>
              </view>
            </block>
          </view>
        </view>
        <!--卡内权益-->
        <view class="listitem">
          <view class="revip_info">
            <view class="sec_tit1 font14 f_color666"
              >卡内权益<text class="pdesc">({{ pricedata.PrivilegeList.length }}项)</text></view
            >
          </view>
          <view class="cardpay dis_flex">
            <block v-for="(item, index) in pricedata.PrivilegeList" :key="index">
              <view class="item" @click="gotoPage" :data-url="item.detailURL">
                <view class="privitelist">
                  <image class="img" :src="item.Photo"></image>
                  <view class="pidesc">{{ item.Name }}</view>
                </view>
              </view>
            </block>
          </view>
        </view>
        <!-- 优惠核心 -->
        <view class="distemp">
          <mc-discount
            v-if="confirmdata.AllowCoupon && !confirmdata.IsRedeemCode && cashToPayNoDis > 0 && canBuy"
            ref="discountModal"
            :dType="-1"
            :mallID="$store.getters.mid"
            :busiType="busiType"
            :extraData="extraData"
            :zeroTip="false"
            :refreshData="refreshData"
            @RefreshEvent="discountRefresh"
          ></mc-discount>
        </view>

        <!--订单明细-->
        <view class="listitem">
          <view class="revip_info" v-if="pricedata.PriceSpecList.length > 0">
            <view class="sec_tit1 font14 f_color666">订单明细</view>
            <view class="con">
              <!-- <view<input wx:if="{{confirmdata.IsRedeemCode}}" value='{{confirmdata.RedeemCode}}' bindblur='inputRedeemCode'></input> -->
              <view v-if="confirmdata.IsRedeemCode" class="bar"
                ><text class="f_color999">兑换码</text><text>{{ confirmdata.RedeemCode }}</text></view
              >
              <view v-if="confirmdata.IsRedeemCode" class="bar"
                ><text class="f_color999">兑换内容</text><text>{{ confirmdata.RedeemCodeTitle }}</text></view
              >
              <view v-if="confirmdata.IsRedeemCode" class="bar"
                ><text class="f_color999">兑换时长</text><text>{{ pricedata.PriceSpecList[priceIndex].ValidDateDesc }}</text></view
              >
              <view v-if="!confirmdata.IsRedeemCode && pricedata.PriceSpecList[priceIndex].IndateType != 2" class="bar">
                <text class="f_color999">购买时长</text><text>{{ pricedata.PriceSpecList[priceIndex].ValidDateDesc }}</text>
              </view>
              <view class="bar"
                ><text class="f_color999">生效日期</text><text>{{ pricedata.PriceSpecList[priceIndex].EnableTime }}</text></view
              >
              <view class="bar"
                ><text class="f_color999">到期日期</text><text>{{ pricedata.PriceSpecList[priceIndex].ExpireTime }}</text></view
              >
              <view v-if="!confirmdata.IsRedeemCode && pricedata.PriceSpecList[priceIndex].isUnderEvent" class="bar">
                <text class="f_color999">价格</text><text>¥{{ pricedata.PriceSpecList[priceIndex].CashPrice }}</text>
              </view>
              <view v-if="!confirmdata.IsRedeemCode && !pricedata.PriceSpecList[priceIndex].isUnderEvent" class="bar">
                <text class="f_color999">价格</text><text>¥{{ pricedata.PriceSpecList[priceIndex].OriginalPrice }}</text>
              </view>
              <view v-if="!confirmdata.IsRedeemCode && canBuy && confirmdata.IsExchangeCompensate && pricedata.OperateType == 8" class="bar">
                <text class="f_color999">{{ confirmdata.CardLevelName }}剩余时长</text><text class="fc_default">可抵扣{{ cashDiscount }}元</text>
              </view>
              <block v-if="confirmdata.AllowCoupon && !confirmdata.IsRedeemCode && cashToPayNoDis > 0 && canBuy && quanDiscount > 0">
                <view class="bar">
                  <text class="f_color999">券优惠</text><text style="color: red">-¥{{ quanDiscount }}</text>
                </view>
                <view class="bar">
                  <text class="f_color999">实际应付</text><text style="color: red">¥{{ cashToPay }}</text>
                </view>
              </block>
            </view>
          </view>
        </view>
        <!--信息填写-->
        <view class="listitem">
          <view class="recordslist" v-if="confirmdata.IsCheckIdCard">
            <view class="sec_tit1 font14 f_color666">信息填写</view>
            <view class="con">
              <view class="item">
                <text class="name">真实姓名</text>
                <view class="conbox">
                  <input type="text" :enableNative="false" placeholder-class="inputpalceholder" placeholder="请输入真实姓名" @input="inputNameFun" class="rinput font16" />
                </view>
              </view>
              <view class="item">
                <text class="name">身份证号</text>
                <view class="conbox">
                  <input type="text" :enableNative="false" placeholder-class="inputpalceholder" placeholder="请输入身份证号码" @input="inputIDblur" class="rinput font16" />
                </view>
              </view>
              <view class="item piccode">
                <text class="name">图形验证码</text>
                <view class="conbox">
                  <input type="text" :enableNative="false" placeholder-class="inputpalceholder" placeholder="请输入验证码" @input="inputVcodeFun" class="rinput font16" />
                  <view class="codebox" @click="getAuthCode">
                    <image :src="vcodedata.img" class="codes marlr5"></image>
                    <view class="uiconfont uicon-refresh"></view>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </view>
      </view>
    </view>
    <view class="fixed_y_field" v-if="canBuy && pricedata.OperateType == 8">
      <view class="uiconfont uicon-tips"></view>
      <template v-if="confirmdata.IsRedeemCode"> 兑换后，原{{ confirmdata.CardLevelName }}立即失效，详情请阅读购买协议！ </template>
      <template v-if="!confirmdata.IsRedeemCode"> 购买后，原{{ confirmdata.CardLevelName }}立即失效，详情请阅读购买协议！ </template>
    </view>
    <view class="flm-footer" v-if="!canBuystatus && !dataNone">
      <view v-if="!canBuy" class="big_bor_btn disabled inner" disabled="disabled">{{ message }}</view>
      <view v-else class="flm-pay-btn inner" @click="submit"
        >立即开通
        <text class="prices" v-if="canBuy && !confirmdata.IsRedeemCode">￥{{ cashToPay }}</text>
        <!-- <text v-if="!confirmdata.IsRedeemCode && canBuy && confirmdata.IsExchangeCompensate && pricedata.OperateType == 8" class="costnum f_color999">已抵扣￥{{ cashDiscount }} </text> -->
      </view>
      <view class="agreebox font14 cur dis_flex" v-if="!canBuystatus && !dataNone">
        <view :class="['uiconfont uicon-solidcheck', { cur: confirmdata.AgreementSelected }]" @click="agreementClick"> </view>
        <view class="marlr5" @click="gotoPage" :data-url="confirmdata.agreementUrl"
          >已阅读并同意<text class="f-blue">{{ confirmdata.AgreementName }}</text></view
        >
      </view>
    </view>
    <view class="datanone" v-if="canBuystatus || dataNone">
      <view class="inner">
        <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
        <view class="state font16">{{ canBuystatus ? '暂不可购买' : '此功能暂不可用' }}</view>
      </view>
    </view>
    <!-- 退换吗不存在时候提示 -->
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        processing: false,
        canBuystatus: false,
        //是否支持购买，默认为开放可购买
        canBuy: true,
        redeemCode: '',
        pageTitle: '',
        dataNone: false,
        //暂未开通
        isshow: '',
        toastContent: '',
        confirmdata: {
          AgreementSelected: true,
          CardLevelList: [],
          IsRedeemCode: false,
          redeemCodeurl: '',
          IsShowRedeemConfirm: false,
          AllowCoupon: false,
          RedeemCode: '',
          RedeemCodeTitle: '',
          CardLevelName: '',
          IsExchangeCompensate: false,
          IsCheckIdCard: false,
          AgreementName: '',
          agreementUrl: '',
          CashPriceShow: [],
        },
        cardIndex: 0,
        priceIndex: 0,
        pricedata: {
          PriceSpecList: [],
          OperateType: 0,
          PrivilegeList: [], //卡内权益
        },
        vcodedata: {
          img: '',
        },
        //验证码消息
        inputRedeemCode: '',
        inputName: '',
        inpuID: '',
        inputVcode: '',
        message: '',
        cashToPay: '',
        cashToPayNoDis: '',
        cashDiscount: '',
        paymemberID: '', //积分换礼开通某个卡默认选中某个卡等级
        subscribeMessageConfig: [
          {
            msgkey: 700,
            // key值根据msg.js中的来
            template: null,
          },
        ],
        inputID: '',
        isShowPage: false,
        extraData: {},
        refreshData: {},
        discountModal: '',
        quanDiscount: '',
        wrapStyle: '',
        content: '',
        title: '',
        showCancel: '',
        busiType: 5,
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.redeemCode = this.$common.isNullOrEmpty(this.options?.redeemCode) ? '' : this.options?.redeemCode
      this.paymemberID = this.$common.isNullOrEmpty(this.options?.paymemberID) ? '' : this.options?.paymemberID
      this.getdata()
    },
    onReady: function () {},
    methods: {
      //协议点击事件
      agreementClick() {
        this.confirmdata.AgreementSelected = !this.confirmdata.AgreementSelected
      },
      //获取数据
      async getdata() {
        const postData = {
          MallID: this.$store.getters.mid,
          RedeemCode: this.redeemCode,
        }
        uni.showLoading({
          title: '加载中...',
        })
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_VIP}/order/confirm`,
          data: postData,
        })
        uni.hideLoading()
        if (res.m === 1) {
          this.isShowPage = true
          if (!res?.d) {
            //暂不可用
            this.pageTitle = '超级会员专享'
            this.dataNone = true
          } else {
            const it = res.d
            const pageTitle = res.d.Title
            it.PageBuyPhoto = !this.$common.isNullOrEmpty(it.PageBuyPhoto) ? this.$common.formatImgUrl(it.PageBuyPhoto, 750, 0, 3, 100, 'jpg', 2) : ''
            it.redeemCodeurl = `/v/user/payvip/redeemcode`
            it.AgreementSelected = true
            it.agreementUrl = `${this.$store.getters.domain}a/vip/${this.$store.getters.mid}/order/Agreement?agreementType=payviporder`
            if (res.d?.CardLevelList?.length < 1) {
              this.canBuystatus = true
              this.confirmdata = it
              this.pageTitle = pageTitle
              return
            }
            it.RemainMoney = parseFloat(it.RemainMoney).toFixed(2) //需要实名验证 需要请求验证码接口
            if (it.IsCheckIdCard) {
              //处理图形验证码
              this.getAuthCode()
            } //价格规格列表
            let cardIndex = res?.d?.CardLevelList.findIndex((item) => item.ID === this.paymemberID)
            cardIndex = cardIndex > -1 ? cardIndex : 0
            this.getPriceSpec(res.d.RedeemSkuID, res.d.CardLevelList[cardIndex].ID)
            this.cardIndex = cardIndex > 0 ? cardIndex : 0
            this.confirmdata = it
            this.priceIndex = 0
            this.pageTitle = pageTitle
          }
        } else {
          this.isShowPage = true
          const err = res
          if (err?.m === 403) {
            //去开卡
            const redirect = '/v/user/payvip/order'
            const obcUrl = `/v/user/obc/index?redirectUrl=${encodeURIComponent(redirect)}`
            this.$common.goRoutePage({ url: obcUrl, routeType: 'replace' })
          } else if (err?.m === 9219 || err?.m === 9220) {
            this.$showModal({
              title: '兑换失败',
              content: '此兑换码不存在或已被兑换',
              success: (res) => {
                if (res.confirm) {
                  this.isshow = false
                  this.$common.goRoutePage({
                    url: `/v/user/payvip/redeemcode`,
                  })
                }
              },
            })
          } else {
            this.$common.showToast(err?.e)
            if (err?.m === 9204) {
              this.canBuystatus = true
            }
          }
          return false
        }
      },
      //处理图形验证码
      async getAuthCode() {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_VIP}/VCode/GetVCode`,
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res?.m === 1 && res?.d) {
          this.vcodedata = { keyword: res.d.Keyword, img: res.d.Image }
        }
      },
      inputNameFun: function (e) {
        this.inputName = e.detail.value
      },
      inputIDblur: function (e) {
        this.inputID = e.detail.value
      },
      inputVcodeFun: function (e) {
        this.inputVcode = e.detail.value
      },
      inputRedeemCodeFun: function (e) {
        this.inputRedeemCode = e.detail.value
      },
      //切换卡级时，获取价格规格信息
      async getPriceSpec(_RedeemSkuID, _CardLevelID) {
        const postData = {
          MallID: this.$store.getters.mid,
          RedeemCode: this.redeemCode,
          SpecifiedSkuID: _RedeemSkuID,
          CardLevelID: _CardLevelID,
        }
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_VIP}/order/GetPriceSpecByCardLevel`,
          data: postData,
        })
        if (res.m === 1) {
          if (res == null || res.d == null) {
            this.canBuystatus = true
          } else {
            if (res.d?.PriceSpecList?.length == 0) {
              this.canBuystatus = true
            } else {
              const data = res.d
              data.PriceSpecList.forEach((item) => {
                item.submitEnableTime = item.EnableTime
                item.submitExpireTime = item.ExpireTime
                item.EnableTime = this.$common.dateFormat(item.EnableTime, 'yyyy-MM-dd')
                item.ExpireTime = this.$common.dateFormat(item.ExpireTime, 'yyyy-MM-dd')
                item.CashPrice = parseFloat(item.CashPrice).toFixed(2)
                item.CashPriceShow = parseFloat(item.CashPrice).toFixed(2).split('.')
                item.OriginalPrice = parseFloat(item.OriginalPrice).toFixed(2)
                item.OriginalPriceShow = parseFloat(item.OriginalPrice).toFixed(2).split('.')
                const cardnames = this.getcardNames(item.ValidDate, item.isUnderEvent ? item.CashPrice : item.OriginalPrice)
                item.CardNameNew = cardnames?.name
                item.disperprice = cardnames?.value
              })
              if (data?.PrivilegeList?.length) {
                data.PrivilegeList.forEach((item) => {
                  item.Photo = this.$common.formatImgUrl(item.Photo, 160, 160, 1, 100, 'png')
                  item.detailURL = `${this.$store.getters.domain}a/vip/${this.$store.getters.mid}/Privilege/Detail?id=${item.ID}&cardlevelid=${_CardLevelID}`
                })
              }
              this.pricedata = data
              this.verifyBuyValid()
            }
          }
        }
      },
      getcardNames(validDate, price) {
        let names = ''
        for (const i in validDate) {
          if (validDate[i]) {
            names = i
          }
        }
        switch (names) {
          case 'Year':
            const perprice = price / (validDate[names] * 12)
            return { name: '年卡', value: `折合${parseFloat(perprice).toFixed(2)}元/月` }
          case 'Quarter':
            const perprice1 = price / (validDate[names] * 3)
            return { name: '季卡', value: `折合${parseFloat(perprice1).toFixed(2)}元/月` }
          case 'Month':
            return { name: '月卡', value: validDate[names] > 1 ? `折合${parseFloat(price / validDate[names]).toFixed(2)}元/月` : '' }
          case 'Day':
            return { name: '日卡', value: `` }
        }
      },
      //提交
      async submit() {
        if (!this.confirmdata.AgreementSelected) {
          this.$common.showToast(`请勾选${this.confirmdata.AgreementName}`)
          return false
        }
        if (this.processing) {
          this.$common.showToast('当前正在提交订单，请勿重复操作')
          return false
        }
        const ConfirmData = this.confirmdata
        const priceSpec = this.pricedata.PriceSpecList[this.priceIndex]
        const data = {
          MallID: this.$store.getters.mid,
          Keyword: this.vcodedata.keyword,
          SkuID: priceSpec.ID,
          EnableTime: priceSpec.submitEnableTime,
          ExpireTime: priceSpec.submitExpireTime,
        } //需要实名认证

        if (ConfirmData.IsCheckIdCard) {
          if (this.$common.isNullOrEmpty(this.inputName)) {
            this.$common.showToast('请输入真实姓名')
            return false
          }
          if (this.$common.isNullOrEmpty(this.inputID)) {
            this.$common.showToast('请输入真实身份证号')
            return false
          }
          if (this.$common.isNullOrEmpty(this.inputVcode)) {
            this.$common.showToast('请输入图形验证码')
            return false
          }
          data.RealName = this.inputName
          data.IDNumber = this.inputID
          data.VCode = this.inputVcode
        }

        if (ConfirmData.IsRedeemCode) {
          data.RedeemCode = this.$common.isNullOrEmpty(this.inputRedeemCode) ? ConfirmData.RedeemCode : this.inputRedeemCode
        }
        data.BusinessSourceID = 18 //业务来源
        data.BusinessSourceData = 'VIP' //业务自定义数据
        this.processing = true
        data.RightsList = this.$refs.discountModal?.getRightsModelList()?.list
        // #ifdef MP-WEIXIN
        const { applyId } = await this.$common.requestSubscribeMessage({ subscribeMessageConfig: this.subscribeMessageConfig, msgkey: 700 })
        data.msgAuthApplyId = applyId || ''
        // #endif
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_VIP}/order/submit`,
          data: data,
        })
        if (res.m === 1) {
          this.processing = false
          if (ConfirmData.IsRedeemCode || this.$common.isNullOrEmpty(res.d.PayOrderId) || this.cashToPay <= 0) {
            this.$common.goRoutePage({
              url: `/v/user/payvip/payresult?orderNo=${res.d.OrderNo}`,
            })
          } else {
            this.$common.goRoutePage({
              url: `/v/payment/detail?id=${res.d.PayOrderId}`,
            })
          }
        } else {
          const err = res
          this.processing = false
          if (err.m == 403) {
            //去开卡
            const obcUrl = `/v/user/obc/index?redirectUrl=${this.pageUrl}`
            this.$common.goRoutePage({
              url: obcUrl,
              routeType: 'replace',
            })
          }
          if (err.m == 9202) {
            this.$common.goRoutePage({
              url: `/v/payment/detail?id=${err.d.PayOrderId}`,
            })
          } else {
            this.$common.showToast(err?.e || '提交失败，请重试')
          }
        }
      },
      // 订单总计 模板数据处理
      sumInfoData() {
        let cashToPay = 0
        const confirmData = this.confirmdata
        const priceSpec = this.pricedata.PriceSpecList[this.priceIndex]
        let cashDiscount = confirmData.RemainMoney
        if (priceSpec.isUnderEvent) {
          cashToPay = priceSpec.CashPrice
        } else {
          cashToPay = priceSpec.OriginalPrice
        }
        if (confirmData.IsExchangeCompensate && this.pricedata.OperateType == 8) {
          const disCountCash = (cashToPay * 1000 - confirmData.RemainMoney * 1000) / 1000
          if (disCountCash < 0) {
            cashDiscount = parseFloat(cashToPay)
            cashToPay = '0.00'
          } else {
            cashDiscount = parseFloat(confirmData.RemainMoney)
            cashToPay = parseFloat(disCountCash)
          }
        }

        const tempData = {
          MallID: this.$store.getters.mid,
          NeedPayAmount: cashToPay * 100,
          canUse: true,
          ExtendFields: JSON.stringify({}),
          mType: 0,
          timetip: new Date().valueOf(),
        }
        this.cashToPay = parseFloat(cashToPay).toFixed(2)
        this.cashToPayNoDis = parseFloat(cashToPay).toFixed(2)
        this.cashDiscount = cashDiscount
        this.quanDiscount = 0
        if (this.confirmdata.AllowCoupon && !this.confirmdata.IsRedeemCode && this.cashToPay > 0 && this.canBuy) {
          this.extraData = tempData
        }
      },
      //优惠核心回调
      discountRefresh(e) {
        const discountAmount = e.detail.data.Amount / 100
        let priceDec = this.cashToPayNoDis
        priceDec = priceDec - discountAmount < 0 ? 0 : (priceDec - discountAmount).toFixed(2)
        this.quanDiscount = discountAmount
        this.cashToPay = priceDec
      },
      verifyBuyValid: function () {
        const priceIndex = this.priceIndex
        const priceSpec = this.pricedata.PriceSpecList[priceIndex]
        this.canBuy = priceSpec.CanBuy
        this.message = priceSpec.BuyErrorMessage
        this.sumInfoData()
      },
      //选择价格消息
      choosePrice: function (e) {
        const index = e.currentTarget.dataset.index
        if (this.priceIndex == index) return
        this.priceIndex = index
        this.verifyBuyValid()
      },
      //卡等级切换
      choosecardLevel: function (e) {
        const index = e.currentTarget.dataset.index
        const carlevelID = this.confirmdata.CardLevelList[index].ID
        this.cardIndex = index
        this.priceIndex = 0
        this.getPriceSpec(0, carlevelID)
      },
      hideRefuseConModal() {
        this.isshow = false
        this.$common.goRoutePage({
          url: `/v/user/payvip/redeemcode`,
        })
      },
    },
  }
</script>
<style lang="scss">
  @import './assets/common';

  .datanone {
    min-height: 100vh;
  }

  .storedinners {
    position: relative;
    padding-top: 30rpx;
  }

  .padb100 {
    padding-bottom: 294rpx;
  }

  .allcross {
    width: 100%;
    height: 196rpx;
  }

  .cptab_exchange {
    overflow: hidden;

    .inner {
      -webkit-overflow-scrolling: touch;
      overflow-x: scroll;
      display: flex;

      text {
        font-size: 14px;
        white-space: nowrap;
        color: #999;
        position: relative;
        text-align: center;
        flex: 1;
        padding: 20px 0 10px;
        margin: 0 10px;

        &.cur {
          color: #000;
          font-size: 32rpx;

          &:after {
            content: '';
            position: absolute;
            left: 50%;
            right: 0;
            bottom: 4px;
            transform: translate(-50%, 0);
            width: 45rpx;
            height: 5rpx;
            background: $theme-color;
            border-radius: 5rpx;
          }
        }
      }
    }
  }

  .cardpay {
    background-color: #fff;
    -webkit-overflow-scrolling: touch;
    overflow-x: scroll;
    overflow-y: hidden;
    padding-left: 40rpx;
    padding: 32rpx 0 40rpx 40rpx;

    .item {
      padding-right: 20rpx;

      .inner {
        position: relative;
        background: rgba(0, 0, 0, 0.03);
        border: 1px solid rgba(0, 0, 0, 0.1);
        border-radius: 20rpx;
        font-size: 32rpx;
        text-align: center;
        padding: 32rpx;
        min-width: 190rpx;

        & > text {
          display: block;
          margin-bottom: 10rpx;
        }

        &.payinner {
          width: 260rpx;
          height: 300rpx;
          padding: 32rpx 16rpx;
        }

        .name {
          margin-bottom: 4rpx;
          font-size: 28rpx;
          color: #444;
          font-weight: 500;
          @extend %ellipsis;
        }

        &.cur {
          background-image: linear-gradient(144deg, #fce2c0 0%, #f8c992 100%);
          // border: 0;
        }

        .curnum {
          margin-left: -6rpx;
          font-size: 70rpx;
          font-family: DINAlternate-Bold;
          font-weight: 700;
        }

        .pnum {
          font-size: 32rpx;
          font-family: DINAlternate-Bold;
          font-weight: 700;
        }

        .tag {
          position: absolute;
          left: 0;
          top: -22rpx;
          height: 44rpx;
          width: 135rpx;
          background-image: linear-gradient(135deg, #fd6d30 0%, #ff0089 100%);
          border-radius: 18rpx 18rpx 18rpx 0;
          color: #fff;
          font-weight: 500;
          font-size: 22rpx;
          line-height: 44rpx;
          padding: 0 10rpx;
          @extend %ellipsis;
        }

        .price {
          margin-top: 16rpx;
        }

        .oldprice {
          text-decoration: line-through;
          color: rgba(153, 153, 153, 0.99);
          font-size: 32rpx;
          height: 32rpx;
        }

        .discountdes {
          font-size: 24rpx;
          color: #444;
          font-weight: 500;
          bottom: 30rpx;
        }
      }

      .privitelist {
        display: flex;
        flex-direction: column;
        align-items: center;

        .img {
          width: 80rpx;
          height: 80rpx;
          border-radius: 40rpx;
        }

        .pidesc {
          font-size: 24rpx;
          color: #444;
          margin-top: 8rpx;
          white-space: nowrap;
          width: 120rpx;
          text-align: center;
          @extend %ellipsis;
        }
      }
    }
  }

  .cdkey-link {
    position: relative;
    padding: 34rpx 24rpx;
    background-color: #fff;
    border-top: 1rpx $border-gray-color solid;
    display: flex;
    align-items: center;
    justify-content: space-between;

    .rh {
      display: flex;
      align-items: center;
      color: #999;
      font-size: 28rpx;

      .arrow-r {
        margin-left: 13rpx;
      }
    }
  }

  .revip_info .bar {
    padding: 16rpx 32rpx;
    background: #fff;
    display: flex;
    justify-content: space-between;
    font-size: 28rpx;

    text {
      white-space: nowrap;
      text-align: right;
    }
  }

  .revip_info .sec_tit1,
  .recordslist .sec_tit1 {
    padding: 32rpx 32rpx 0;
    font-size: 32rpx;
    color: #000;
  }

  .pdesc {
    font-size: 28rpx;
    color: #999;
    margin-left: 16rpx;
  }

  .recordslist {
    .conbox {
      display: flex;
      align-items: center;
      justify-content: center;
    }

    .con {
      .item {
        display: flex;
        align-items: center;

        .name {
          width: 200rpx;
          white-space: nowrap;
          font-size: 28rpx;
          color: #444;
        }
      }

      input {
        text-align: right;
        width: 500rpx;
        padding-top: 0;
      }

      .piccode {
        .conbox {
          margin-left: 0;
          width: calc(100% - 100rpx);

          input {
            text-indent: 24rpx;
            width: 260rpx;
            padding-top: 0;
            margin-right: 40rpx;
          }
        }

        .codes {
          width: 150rpx;
          height: 48rpx;
        }
      }

      .inputpalceholder {
        font-size: 28rpx;
        color: #ccc;
      }
    }

    .codebox {
      display: flex;
      align-items: center;

      .uiconfont {
        font-size: 36rpx;
      }
    }

    .recordslist {
      font-size: 32rpx;
      background-color: #fff;
    }

    .item {
      padding: 38rpx 32rpx;
      border-bottom: 1rpx solid $border-gray-color;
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
    }

    .textbox {
      padding: 30rpx 20rpx;
      text-align: justify;
    }
  }

  .marlr5 {
    margin-left: 10rpx;
    margin-right: 10rpx;
  }

  .cataicon,
  .equityicon,
  .cdkeyicon {
    display: inline-block;
    width: 32rpx;
    height: 32rpx;
    vertical-align: top;
    margin-right: 16rpx;
    background-image: url(https://i1.mallcoo.cn/sp_mall/72u2rd09-7a60-460c-9f19-8e2729cc8a57.png);
    background-position: -2rpx -36rpx;
    background-size: 82rpx auto;
  }

  .cdkeyicon {
    width: 28rpx;
    height: 30rpx;
    background-position: -124rpx 2rpx;
  }

  .f-blue {
    color: $bluetip-color;
  }

  .agreebox {
    padding: 24rpx;
    color: #666;

    .uiconfont {
      font-size: 36rpx;
      margin-right: 5rpx;

      &.cur {
        color: #17cc64;
      }
    }

    navigator {
      display: inline-block;
    }
  }

  .flm-footer {
    position: fixed;
    left: 0;
    right: 0;
    border-top: 1rpx solid $border-gray-color;
    background-color: #fff;
    padding: 16rpx 32rpx;
    bottom: 0;
    padding-bottom: calc(16rpx + var(--safe-bottom));
    box-shadow: 0px -2px 32px 0px rgba(0, 0, 0, 0.08);
    display: flex;
    align-items: center;
    justify-content: center;
    flex-direction: column;

    .inner {
      border-radius: 88rpx;
      height: 80rpx;
      line-height: 80rpx;
      width: calc(100% - 64rpx);
    }

    .flm-pay-btn {
      font-size: 28rpx;
      color: #e3c092;
      background-image: linear-gradient(-44deg, #1d1a1b 0%, #2b2a2e 100%);
      border-radius: 88rpx;
      text-align: center;

      .prices {
        font-size: 40rpx;
        margin-right: 20rpx;
        font-weight: 700;
      }

      .costnum {
        margin-left: 16rpx;
        font-size: 28rpx;
      }
    }

    .big_bor_btn {
      background: #999;
      color: #fff;
      font-size: 32rpx;
      text-align: center;
    }
  }

  .fixed_y_field {
    position: fixed;
    bottom: calc(200rpx + var(--safe-bottom));
    left: 0;
    right: 0;
    background: #fff7d6;
    vertical-align: middle;
    padding: 18rpx 32rpx;
    color: #c8924b;
    height: 64rpx;
    z-index: 1;
    display: flex;
    align-items: center;
    justify-content: center;

    .Sicon-failure {
      color: #c8924b;
      margin-right: 10rpx;
      font-size: 22rpx;
      vertical-align: top;
    }
  }

  .revip_info .con {
    padding: 12rpx 0;
    background: #fff;
  }

  .distemp {
    padding: 0 24rpx 24rpx;
  }
</style>
