<template>
  <view>
    <mc-head :title="pageTitle" homeurl="123" backdelta="1"></mc-head>
    <view :style="wrapStyle">
      <view class="orderpay pagebottomS3">
        <view class="item movieInfo">
          <view class="info dis_flex">
            <image :src="FilmImage"></image>
            <view class="info-r dis_flex box_flex">
              <view class="infobox">
                <view class="name"
                  >{{ FilmName }}<text>{{ ShowVersionType }}</text></view
                >
                <view class="room">{{ pageTitle }} {{ HallName }}</view>
                <view class="time">{{ FilmDateStr }}</view>
              </view>
            </view>
          </view>
          <view class="seat">
            <text class="room">{{ HallName }}</text>
            <text class="seats">{{ seatDesc }}</text>
          </view>
          <view class="ticket-rule-list">
            <view class="ticket-rule-item"><text class="uiconfont uicon-close"></text><text class="rule-item-name">不支持退票</text> </view>
            <view class="ticket-rule-item"><text class="uiconfont uicon-close"></text><text class="rule-item-name">不支持改签</text> </view>
          </view>
        </view>
        <!-- 取票手机号 -->
        <view class="item tickettel dis_flex">
          <view class="font16">取票手机号</view>
          <input style="text-align: right" maxlength="11" @input="enterInput" :value="mobile" placeholder="请填写手机号用于接收信息" placeholder-style="color:#ccc;font-size:32rpx;" />
        </view>
        <!-- 总金额 -->
        <view :class="'item allmoney ' + (freeAmount > 0 ? 'hasfreeAmount' : '')">
          <!-- <view class="clearfix">
            <view class="font16 fl">应付金额</view>
            <view class="money fr"><text>{{priceDesc}}</text> 元</view>
          </view> -->
          <view class="new-money">
            <view class="font16 flex1">
              <view class="font16">应付金额</view>
              <view class="font10 txttip">含渠道服务费</view>
            </view>
            <view class="money"
              ><text>{{ priceDesc }}</text> 元</view
            >
          </view>
          <!-- <view class="tips">{{UsedBonusDesc}}</view> -->
          <view class="discount dis_flex" v-if="freeAmount > 0">
            <view class="discounttit">优惠金额</view>
            <view>-{{ freeAmountDesc }}元</view>
          </view>
        </view>
        <!-- 商场优惠 -->
        <view class="malldiscount" v-if="RightsRuleModelList.length > 0">
          <view class="tit">商场优惠</view>
          <view class="list">
            <block v-for="(item, index) in RightsRuleModelList" :key="index">
              <view @tap.stop="tapItem" :data-itemindex="index" :data-disabled="!item.Status" :data-type="item.ShowType" :class="'item dis_flex ' + (item.Checked ? 'selected' : '')" v-if="item.ShowType == 0">
                <view class="item-l">
                  <view class="item-name">{{ item.RuleName }}</view>
                  <text v-if="item.Status">{{ item.RightsList[0].RightsName }}</text>
                  <text v-else-if="item.RightsList[0].ListTips == null">您已享受过优惠了</text>
                  <text v-else>{{ item.RightsList[0].ListTips }}</text>
                </view>
                <view class="radio"></view>
              </view>
              <view v-else :class="'item dis_flex ' + (item.Checked ? 'selected' : '')" @tap.stop="tapItem" :data-itemindex="index" :data-disabled="!item.Status" :data-type="item.ShowType">
                <view class="item-l">
                  <view class="item-name">{{ item.RuleName }}</view>
                  <text v-for="(itemSelect, bindex) in item.RightsList" :key="bindex" v-if="itemSelect.Checked">{{ itemSelect.RightsName }}</text>
                </view>
                <view class="usecoupon" v-if="item.ListTips != '' && item.ListTips != null">{{ item.ListTips }}</view>
                <view class="righticon" v-if="item.Status"></view>
              </view>
            </block>
          </view>
        </view>

        <!-- 购票须知 -->
        <view class="buytips">
          <view class="tit">购票须知</view>
          <view class="list font12">
            <view class="item">1.请确认场次与时间无误，支付成功后将不可退票</view>
            <view class="item">2.存在因影院系统故障等原因，导致购票成功后出票失败，会自动进行退票退款处理</view>
            <view class="item">3.存在少量场次因不可抗力因素取消的情况，会自动进行退票退款处理</view>
            <view class="item">4.线上购票票价可能与现场取票票面价格有差异，金额以实际购票票价为准</view>
            <view class="item">5.购票成功后，取票码可以在“影院-我的订单”中查看</view>
          </view>
        </view>
      </view>
    </view>

    <view class="fixb_btn movie-footer">
      <view class="tip_txt" v-if="isTipServiceFee">
        <view>已包含每张电影票3元平台服务费</view>
      </view>
      <view class="btn_wrap">
        <view class="pay_num f_color999"
          >实付金额：<text class="fc_default">{{ needPay }}</text> 元</view
        >
        <button :data-status="disabledbtn ? 'disabled' : ''" :class="'fr btn2 ' + (disabledbtn ? 'disabled' : '') + '  ' + (isOprate ? 'paying disabled' : '')" @tap.stop="payOrder">
          <view class="loadbtn"> <view class="loader"></view> </view>{{ isOprate ? '下单中' : needPay == 0 ? '确定' : '立即付款' }}
        </button>
      </view>
    </view>
    <!-- 选择电影券弹框 selected(item) nocoupon-->
    <view v-for="(item, index) in RightsRuleModelList" :key="index" @tap.stop="tapCancel" :data-type="item.ShowType" :data-index="index" catchtouchmove="true" class="choiceCoupon" v-if="istype == 2 && item.ShowType == 2">
      <view class="main" catchtouchmove="true" @tap.stop="true">
        <view class="title"
          >选择电影券 <text v-if="item.PanelTips != '' && item.PanelTips != null">{{ item.PanelTips }}</text>
        </view>
        <scroll-view scroll-y style="max-height: 600rpx">
          <view class="list">
            <view
              v-for="(rItem, rIndex) in item.RightsList"
              :key="rIndex"
              @tap.stop="mutiTap"
              :data-disabled="rItem.Dis"
              :class="'item dis_flex ' + (rItem.Dis ? 'nocoupon' : rItem.CheckedM ? 'selected' : '')"
              :data-rindex="rIndex"
              :data-index="index"
              :data-needmany="item.NeedMany"
              :data-rightsid="rItem.RightsID"
              :data-rightstype="rItem.RightsType"
            >
              <view class="item-name">{{ rItem.RightsName }}</view>
              <view class="radio"></view>
            </view>
          </view>
        </scroll-view>
        <view class="fixb_btn">
          <button class="btn2" @tap.stop="couponConfirm" :data-index="index" :data-needmany="item.NeedMany">确定</button>
        </view>
      </view>
    </view>

    <!-- 选择积分弹框 selected(righticon)-->
    <view v-for="(item, index) in RightsRuleModelList" :key="index" class="choiceIntegral" v-if="istype == 1 && item.ShowType == 1" @tap.stop="tapCancel" :data-type="item.ShowType" catchtouchmove="true" :data-index="index">
      <view class="main" catchtouchmove="true" @tap.stop="true">
        <view class="title">
          选择{{ jifen }}抵扣
          <text v-if="item.PanelTips != '' && item.PanelTips != null">{{ item.PanelTips }}</text>
        </view>
        <scroll-view scroll-y style="max-height: 600rpx">
          <view class="list">
            <view class="item dis_flex" @tap.stop="singleTap" :data-rindex="-1" :data-index="index">
              <view class="item-name">不使用{{ jifen }}</view>
              <view :class="'righticon ' + (item.isNotU ? 'selected' : '')"></view>
            </view>
            <view
              v-for="(rItem, rIndex) in item.RightsList"
              :key="rIndex"
              class="item dis_flex"
              @tap.stop="singleTap"
              :data-rindex="rIndex"
              :data-index="index"
              :data-needmany="item.NeedMany"
              :data-rightsid="rItem.RightsID"
              :data-rightstype="rItem.RightsType"
            >
              <view class="item-name">{{ rItem.RightsName }}</view>
              <view :class="'righticon ' + (!item.isNotU && rItem.Checked ? 'selected' : '')"></view>
            </view>
          </view>
        </scroll-view>
      </view>
    </view>
    <!-- 提示框 -->
    <mc-modal ref="mcModal"></mc-modal>
    <!-- <mc-confirm
      @confirmCallBack="confirmCallBack"
      @cancelCallBack="cancelCallBack"
      :isShow="isShow"
      :title="cTitle"
      :cancelText="cBtnCancel"
      :confirmText="cBtnCon"
      :isShowTitle="isShowTitle"
      :content="content"
      :btnType="btnType"
      :data-ctype="cType"
    >
    </mc-confirm>-->
    <mc-modal ref="mcModal01">
      <view style="padding: 0 30rpx">
        <scroll-view class="agreement-content" scroll-y>
          {{ PayTicketTreaty }}
        </scroll-view>
        <view class="check-agreement" @tap="handkeCheckAgreeMent"> <text :class="'uiconfont uicon-duihao icon-checker-box ' + (isChecked ? 'isActive' : '')"></text><text>我已阅读并同意以上协议</text> </view>
        <view class="modal-custom-btns df-isb">
          <view class="modal-btn modal-btn-cancel font32" @tap="cancelAgreeMent">暂不购票</view>
          <view class="modal-btn modal-btn-confirm font32" @tap="confirmAgreeMent">继续购票</view>
        </view>
      </view>
    </mc-modal>
    <!-- <mc-confirm :isShowMaskCancel="false" :hasBtn="false" modalType="customCon" :isShow="IsShowPayTicketTreaty" title="用户购票协议" btnType="2">
      <scroll-view class="agreement-content" scroll-y>
        {{ PayTicketTreaty }}
      </scroll-view>
      <view class="check-agreement" @tap="handkeCheckAgreeMent"> <text :class="'uiconfont uicon-duihao icon-checker-box ' + (isChecked ? 'isActive' : '')"></text><text>我已阅读并同意以上协议</text> </view>
      <view class="modal-custom-btns df-isb">
        <view class="modal-btn modal-btn-cancel font32" @tap="cancelAgreeMent">暂不购票</view>
        <view class="modal-btn modal-btn-confirm font32" @tap="confirmAgreeMent">继续购票</view>
      </view>
    </mc-confirm>  -->

    <!--mc-poppay组件-->
    <mc-poppay ref="popPay" :isShow="isShow_Pay" @closeCB="closepal"></mc-poppay>
  </view>
</template>

<script>
  const util = require('../utils/util.js')
  import { mapGetters } from 'vuex'

  export default {
    data() {
      return {
        pageTitle: '',
        maxUsableBonus: 0,
        price: 0,
        mobile: '',
        needPay: 0,
        freeAmount: 0,
        freeAmountDesc: 0,
        isOprate: false,
        isShow_Pay: false,
        istype: 0,
        seatID: '',
        RightsRuleModelList: [],
        discountData: {},
        isShow: false,
        isShowTitle: false,
        cTitle: '',
        content: '',
        cBtnCancel: '取消',
        cBtnCon: '确定',
        btnType: 1,
        discountClick: false,
        //优惠提示控制
        isTip: false,
        disabledbtn: true,
        isTipServiceFee: false,
        qmmTradeNo: '',
        sid: 0,
        IsShowPayTicketTreaty: false,
        PayTicketTreaty: '',
        isChecked: true,
        FilmImage: '',
        FilmName: '',
        ShowVersionType: '',
        HallName: '',
        FilmDateStr: '',
        seatDesc: '',
        priceDesc: '',
        wrapStyle: '',
        rItem: {
          RightsType: '',
          RightsID: '',
          Dis: '',
          CheckedM: '',
        },
        rIndex: '',
        jifen: '',
        cType: '',
        cid: '',
        showid: '',
        fid: '',
        showTime: '',
        bonusDesc: '',
        isBtnDisWrapShow: false,
        waitId_Pay: '',
        bttype: 0,
        confirmText: '',
        areaList: [],
        isSupportArea: false,
        isSupportAreaDiscount: false,
      }
    },

    components: {},
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'ext', 'uid']),
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.jifen = this.ext.jifen
    },
    onLoad: function () {
      const { SID } = this.$Route.query
      this.sid = SID
      this.getCinemaConfig()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      const { SID, CID, ShowID, FID, seat } = this.$Route.query
      this.seatInfo = JSON.parse(decodeURIComponent(seat || '[]'))
      let seatDesc = ''
      let seatID = ''
      if (this.seatInfo.length) {
        seatDesc = this.seatInfo.map((item) => item.desc).join(',')
        seatID = this.seatInfo.map((item) => item.id).join(',')
        const prices = this.seatInfo.map((item) => item.price)
        this.isSupportAreaDiscount = !this.areAllValuesEqual(prices) // 价格不同使用分区优惠
      }
      this.seatID = seatID
      this.isTipServiceFee = util.hasServiceFee(this.mid)
      this.sid = SID || 0
      this.cid = CID || 0
      this.showid = decodeURIComponent(ShowID || 0)
      this.fid = FID || 0
      this.seatDesc = seatDesc
      this.discountClick = false
      this.getFilmInfo()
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
      showModalTips01() {
        this.$showModal({
          name: 'mcModal01',
          title: '用户购票协议',
          showCancel: false,
          showConfirm: false,
          disableScroll: false,
          success: (res) => {
            if (res.confirm) {
              this.confirmCallBack()
            } else if (res.cancel) {
              this.cancelCallBack()
            }
          },
        })
      },
      hideModalTips01() {
        this.$hideModal({ name: 'mcModal01' })
      },
      handkeCheckAgreeMent() {
        const isChecked = this.isChecked
        this.isChecked = !isChecked
      },

      cancelAgreeMent() {
        this.hideModalTips01()
        //返回上一页
        uni.navigateBack({
          delta: 1,
        })
      },

      confirmAgreeMent() {
        if (this.isChecked) {
          // this.IsShowPayTicketTreaty = false
          this.hideModalTips01()
        } else {
          uni.showToast({
            title: '请先同意用户协议',
            icon: 'none',
            duration: 2000,
          })
        }
      },

      async getFilmInfo() {
        const postData = {
          MallID: this.mid,
          CinemaID: this.cid,
          FilmID: this.fid,
          PlayID: this.showid,
        }
        const res = await this.$axios({
          url: 'api/cinema/Cinema/GetFilmOthersInfo',
          data: postData,
        })

        if (res.m == 1) {
          const data = res.d
          let areaList = [] // 分区金额列表

          // 是否支持分区
          if (data.IsSupportArea) {
            areaList = this.formateAreaPrice(data.AreaPrice)
          }

          this.areaList = areaList
          this.isSupportArea = data.IsSupportArea
          this.pageTitle = data.ShopName || ''
          this.FilmName = data.FilmName || ''
          this.ShowVersionType = data.ShowVersionType || ''
          this.HallName = data.HallName || ''
          this.FilmDateStr = data.FilmDateStr || ''
          this.price = util.signFigures(data.SettlePrice - 0 || 0)
          this.FilmImage = data.FilmImage || ''
          this.showTime = data.showTime || ''

          // const n = this.seatInfo.length > 0 ? this.seatInfo.length : 1
          // this.bonusDesc = util.signFigures(this.maxUsableBonus * n)
          this.priceDesc = util.signFigures(this.getPayPrice())
          this.needPay = util.signFigures(this.getPayPrice())

          this.disabledbtn = false
          this.getDiscount()
        }
      },

      areAllValuesEqual(arr) {
        return arr.every((value) => value === arr[0])
      },

      // 格式化分区金额
      formateAreaPrice(areaPrice) {
        const pairs = areaPrice.split(';')
        const result = pairs
          .map((item) => {
            const [areaStr, priceStr] = item.split(',')
            const areaId = areaStr.split(':')[1]
            const price = priceStr.split(':')[1]
            return { areaId, price: +price }
          })
          .sort((a, b) => a.price - b.price)
        return result
      },

      // 获取购票金额中的最大数
      getMaxPrice() {
        let maxPrice = 0
        if (this.isSupportArea) {
          const price_list = this.seatInfo.map((cur) => this.areaList.find((item) => item.areaId == cur.areaId)?.price || 0)
          maxPrice = Math.max(...price_list)
        } else {
          maxPrice = this.price
        }
        return maxPrice
      },

      // 获取购票总金额
      getPayPrice() {
        let pay_price = 0
        if (this.isSupportArea) {
          const total_price = this.seatInfo.reduce((prev, cur) => {
            const cur_price = this.areaList.find((item) => item.areaId == cur.areaId)?.price || 0
            return prev + cur_price
          }, 0)
          pay_price = total_price
        } else {
          const length = this.seatInfo.length || 1
          pay_price = this.price * length
        }
        return pay_price
      },

      async getCinemaConfig() {
        const postData = {
          ShopID: this.sid,
          MallID: this.mid,
        }
        const res = await this.$axios({
          url: 'api/cinema/Cinema/GetCinemaConfig',
          data: postData,
        })
        if (res.m == 1) {
          const data = res.d
          if (data.IsShowPayTicketTreaty) {
            this.showModalTips01()
          }
          this.PayTicketTreaty = data.PayTicketTreaty
        }
      },

      async getDiscount() {
        const postData = {
          MallID: this.mid,
          CinemaID: this.cid,
          FilmID: this.fid,
          PlayID: this.showid,
          ShopID: this.sid,
          UID: this.uid,
          BuyCount: this.seatInfo.length,
          NeedPayAmount: util.signFigures(this.getMaxPrice() * 100),
          ExtendFields: JSON.stringify({
            IsSupportArea: this.isSupportAreaDiscount,
          }),
        }
        const res = await this.$axios({
          url: 'api/cinema/Cinema/GetDiscountList',
          data: postData,
        })
        if (res.m == 1) {
          const data = res.d //初始化优惠规则
          this.initDiscount(data)
        }
      },

      initDiscount(dataArray) {
        const list = []
        if (dataArray != null) {
          for (let i = 0, len = dataArray.length; i < len; i++) {
            if (dataArray[i] != null && dataArray[i].IsShow) {
              const count = Object.keys(this.discountData).length + 1
              const key = 'key_' + count
              dataArray[i].BindID = key
              dataArray[i].Checked = dataArray[i].Status && dataArray[i].Checked

              if (dataArray[i].ShowType == 0 && dataArray[i].Checked) {
                //仅支持”勾选“默认
                this.needRefresh = true
              }
              dataArray[i].NeedMany = dataArray[i].NeedMany || 0
              dataArray[i].SelectedMaxCountShow = dataArray[i].SelectedMaxCount || 0
              dataArray[i].isNotU = true
              this.discountData[key] = dataArray[i]
              list.push(dataArray[i])
            }
          }
          this.RightsRuleModelList = list
          this.RefreshPrice()
        }
      },

      async payOrder(e) {
        const dataset = e.currentTarget.dataset
        const status = dataset.status

        if (status != '') {
          return
        }

        if (this.mobile == '') {
          uni.showToast({
            title: '请填写取票手机号',
            icon: 'none',
            duration: 2000,
          })
          return
        } else if (!this.$common.isMobile(this.mobile)) {
          uni.showToast({
            title: '请填写正确的手机号',
            icon: 'none',
            duration: 2000,
          })
          return
        }

        if (this.isOprate) {
          return
        }

        this.isOprate = true
        const result = this.getRightsModelList()
        const OrderPrice = util.signFigures(parseFloat(this.needPay) * 100.0)
        const postData = {
          MallID: this.mid,
          CinemaID: this.cid,
          Seat: this.seatDesc,
          SeatID: this.seatID,
          UID: this.uid,
          FilmID: this.fid,
          PlayID: this.showid,
          BuyCount: this.seatInfo.length,
          TelPhone: this.mobile,
          Price: util.signFigures(parseFloat(this.price) * 100.0),
          FreeAmount: util.signFigures(parseFloat(this.freeAmount) * 100.0),
          OrderPrice: OrderPrice,
          FilmName: this.FilmName,
          HallName: this.HallName,
          ShowVersionType: this.ShowVersionType,
          RightsModelList: result.list,
          showTime: this.showTime,
          FilmImage: this.FilmImage,
          ReturnUrl: '/v/cinema/home/payresult?orderid=',
          qmmTradeNo: this.qmmTradeNo,
          IsSupportArea: this.isSupportArea,
          TotalPrice: util.signFigures(parseFloat(this.getPayPrice()) * 100.0),
        }
        console.log(postData)
        this.qmmTradeNo = ''
        const res = await this.$axios({
          url: 'api/cinema/CinemaOrder/Pay',
          data: postData,
        })
        if (res.d) {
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
        } else {
          this.isOprate = false

          if (res.m == 1216) {
            this.qmmTradeNo = res.d != null ? res.d.PayOrderId || '' : ''
          }
          this.isShowTitle = true
          this.cTitle = `提示`
          this.content = `${res.e || ''}`
          this.cType = res.m == 1213 || res.m == 1214 ? 1 : res.m == 1216 ? 3 : 0
          this.confirmText = res.m == 1213 || res.m == 1214 ? `重新选座` : `确认`
          this.showModalTips()
        }
      },

      getRightsModelList() {
        const result = {}
        const list = []
        const resData = {
          Minutes: 0,
          Amount: 0,
        }
        let temp = {}
        this.RightsRuleModelList.forEach((i) => {
          temp = {}

          if (i.Checked) {
            temp.RightsName = i.RuleName

            if (i.ShowType == 0) {
              temp.OrderRecord = i.RightsList[0].OrderRecord
              temp.Minutes = i.RightsList[0].Minutes
              temp.Amount = i.RightsList[0].Amount
              temp.RightsID = i.RightsList[0].RightsID
              temp.RightsType = i.RightsList[0].RightsType

              if (temp.RightsType == 0) {
                resData.Amount += parseFloat(temp.Amount)
              } else {
                resData.Minutes += parseFloat(temp.Minutes)
              }
            } else if (i.ShowType == 1 || i.ShowType == 2) {
              const data = {
                Minutes: 0,
                Amount: 0,
              }
              const ids = []
              i.RightsList.filter((item) => {
                return item.Checked
              }).forEach((item) => {
                temp.OrderRecord = item.OrderRecord
                temp.RightsType = item.RightsType
                ids.push(item.RightsID)

                if (item.RightsType == 0) {
                  data.Amount += parseFloat(item.Amount)
                  resData.Amount += parseFloat(item.Amount)
                } else {
                  data.Minutes += parseFloat(item.Minutes)
                  resData.Minutes += parseFloat(item.Minutes)
                }
              })

              if (i.ShowType == 2) {
                let dh = i.RightsList.filter(function (dhi) {
                  return dhi.RightsType == 2 && dhi.Checked
                })

                if (dh.length > 0) {
                  data.Amount += parseFloat((dh.length / i.NeedMany) * this.getMaxPrice() * 100)
                  resData.Amount += parseFloat((dh.length / i.NeedMany) * this.getMaxPrice() * 100)
                }
              }

              temp.Minutes = data.Minutes
              temp.Amount = data.Amount
              temp.RightsID = ids.join(',')
            }

            list.push(temp)
          }
        })
        result.list = list
        result.freeData = resData
        return result
      },

      //弹框
      paytab: function (waitId) {
        this.isBtnDisWrapShow = false
        this.isShow_Pay = true
        this.waitId_Pay = waitId
      },
      //
      closepal: function (e) {
        this.isShow_Pay = false
        const url = '/v/cinema/order/detail'
        const query = {
          OID: this.OrderID,
        }
        this.$common.goRoutePage({ url, query })
        return
      },

      enterInput(e) {
        let val = e.detail.value
        val = util.trim(val)
        this.mobile = val
      },

      RefreshPrice() {
        const data = {
          Minutes: 0,
          Amount: 0,
        }
        this.RightsRuleModelList.forEach((i, v) => {
          if (i.ShowType == 0) {
            if (i.Checked) {
              if (i.RightsList[0].RightsType == 0) {
                data.Amount += parseFloat(i.RightsList[0].Amount)
              } else {
                data.Minutes += parseFloat(i.RightsList[0].Minutes)
              }
            }
          } else {
            i.RightsList.forEach((item) => {
              if (item.Checked) {
                if (item.RightsType == 0) {
                  data.Amount += parseFloat(item.Amount)
                } else if (item.RightsType == 1) {
                  data.Minutes += parseFloat(item.Minutes)
                }
              }
            })
          }

          if (i.ShowType == 2) {
            const dh = i.RightsList.filter((dhi) => {
              return dhi.RightsType == 2 && dhi.Checked
            })

            if (dh.length > 0) {
              data.Amount += parseFloat((dh.length / i.NeedMany) * this.getMaxPrice() * 100)
            }
          }
        })
        this.freeAmountDesc = Math.max(this.getPayPrice() - data.Amount / 100, 0) == 0 ? this.priceDesc : util.signFigures((data.Amount / 100.0).toFixed(2))
        this.freeAmount = util.signFigures((data.Amount / 100.0).toFixed(2))
        this.needPay = util.signFigures(Math.max(this.getPayPrice() - data.Amount / 100, 0))
      },

      singleTap(e) {
        const dataset = e.currentTarget.dataset
        const disabled = dataset.disabled
        const rindex = dataset.rindex
        const index = dataset.index

        if (disabled) {
          return
        }

        if (rindex == -1) {
          this.RightsRuleModelList[index].RightsList.forEach(function (i, v) {
            i.Checked = false
          })
          this.RightsRuleModelList[index].Checked = false
          this.RightsRuleModelList[index].isNotU = true
          this[`RightsRuleModelList[${index}].RightsList`] = this.RightsRuleModelList[index].RightsList
          this[`RightsRuleModelList[${index}].Checked`] = false
          this[`RightsRuleModelList[${index}].isNotU`] = true
          this.istype = 0
          this.RefreshPrice()
          return
        }

        if (this.RightsRuleModelList[index].RightsList[rindex].Checked) {
          return
        }

        this.RightsRuleModelList[index].RightsList.forEach(function (i, v) {
          i.Checked = false
        })
        this.RightsRuleModelList[index].RightsList[rindex].Checked = !this.RightsRuleModelList[index].RightsList[rindex].Checked
        this.RightsRuleModelList[index].Checked = this.RightsRuleModelList[index].RightsList[rindex].Checked
        this.RightsRuleModelList[index].isNotU = false
        this[`RightsRuleModelList[${index}].RightsList`] = this.RightsRuleModelList[index].RightsList
        this[`RightsRuleModelList[${index}].Checked`] = this.RightsRuleModelList[index].RightsList[rindex].Checked
        this[`RightsRuleModelList[${index}].isNotU`] = false
        this.istype = 0
        this.RefreshPrice()
      },

      mutiTap(e) {
        const dataset = e.currentTarget.dataset
        const index = dataset.index
        const rindex = dataset.rindex
        const rightstype = dataset.rightstype

        const other = this.RightsRuleModelList[index].RightsList.filter(function (i) {
          return i.RightsType != rightstype
        })
        const nowSelect = this.RightsRuleModelList[index].RightsList.filter(function (i) {
          return i.RightsType == rightstype && i.CheckedM
        })
        const disabled = dataset.disabled

        if (disabled) {
          return
        }
        if (other.length > 0) {
          if (nowSelect.length == 0 || nowSelect.length == 1) {
            other.forEach((item, i) => {
              item.Dis = !this.RightsRuleModelList[index].RightsList[rindex].CheckedM
            })
            this.RightsRuleModelList[index].RightsList[rindex].CheckedM = !this.RightsRuleModelList[index].RightsList[rindex].CheckedM
            this.$set(this.RightsRuleModelList[index], 'RightsList', this.RightsRuleModelList[index].RightsList)
            return
          }
        }
        this.$set(this.RightsRuleModelList[index].RightsList[rindex], 'CheckedM', !this.RightsRuleModelList[index].RightsList[rindex].CheckedM)
      },

      tapItem(e) {
        let type = e.currentTarget.dataset.type
        let disabled = e.currentTarget.dataset.disabled
        let itemindex = e.currentTarget.dataset.itemindex
        let isDiscount = !this.RightsRuleModelList[itemindex].Checked && this.needPay == 0 && !this.discountClick

        if (disabled || isDiscount) {
          if (isDiscount) {
            this.showDiscount()
          }

          return
        }

        if (type == 0) {
          this.$set(this.RightsRuleModelList[itemindex], 'Checked', !this.RightsRuleModelList[itemindex].Checked)
          // this[`RightsRuleModelList[${itemindex}].Checked`] = !this.RightsRuleModelList[itemindex].Checked
          this.RefreshPrice()
        } else {
          this.istype = type
        }
      },

      tapCancel(e) {
        let dataset = e.currentTarget.dataset,
          type = dataset.type,
          index = dataset.index
        this.istype = 0

        if (type == 2) {
          //多选
          this.RightsRuleModelList[index].RightsList.forEach((item, i) => {
            item.CheckedM = item.Checked
          })
          this.istype = 0
          this[`RightsRuleModelList[${index}].RightsList`] = this.RightsRuleModelList[index].RightsList
          return
        }
      },

      couponConfirm(e) {
        //暂只支持券
        let dataset = e.currentTarget.dataset
        let index = dataset.index
        let needmany = dataset.needmany
        let filterRes = this.RightsRuleModelList[index].RightsList.filter(function (i) {
          return i.CheckedM
        })
        let filterDH = this.RightsRuleModelList[index].RightsList.filter(function (i) {
          return i.CheckedM && i.RightsType == 2
        })
        let filterDH_len = filterDH.length

        if (filterDH_len > 0 && needmany > 1 && filterDH_len % needmany != 0) {
          this.RightsRuleModelList[index].RightsList.filter(function (i) {
            return i.CheckedM && !i.Checked
          }).forEach((item, j) => {
            item.CheckedM = false
          })
          this.$set(this.RightsRuleModelList[index], 'RightsList', this.RightsRuleModelList[index].RightsList)
          this.isShowTitle = true
          this.content = `${this.seatInfo.length}张电影票需要${needmany * this.seatInfo.length}张电影抵扣券进行抵扣`
          this.cTitle = '选中的券张数有误'
          this.showModalTips()
          return
        }

        this.RightsRuleModelList[index].RightsList.forEach((item, i) => {
          item.Checked = item.CheckedM
        })
        this.istype = 0
        this.RightsRuleModelList[index].Checked = filterRes.length > 0
        this.$set(this.RightsRuleModelList, index, this.RightsRuleModelList[index])
        this.RefreshPrice()
      },

      confirmCallBack(e) {
        const cType = this.ctype

        if (cType == 1) {
          uni.navigateBack({
            delta: 1,
          })
        } else if (cType == 2) {
          //关闭窗口
          this.hideModalTips()
        } else if (cType == 3) {
          // 价格变动
          this.priceDesc = '-'
          this.needPay = '-'
          this.freeAmount = 0
          this.disabledbtn = true
          this.discountClick = false
          this.hideModalTips()
          this.getFilmInfo()
        } else {
          this.priceDesc = util.signFigures(this.getPayPrice())
          this.needPay = util.signFigures(this.getPayPrice())
          this.freeAmount = 0
          this.hideModalTips()
          this.getDiscount()
        }
      },

      cancelCallBack(e) {
        this.hideModalTips()
      },

      showDiscount: function () {
        this.isShowTitle = true
        this.cTitle = '提示'
        this.content = '当前选择的优惠内容已足够抵扣电影费，不必再选择额外的优惠'
        this.bttype = 1
        this.confirmText = '确认'
        this.cType = 2
        this.discountClick = true
        this.showModalTips()
      },
    },
  }
</script>
<style lang="scss" scoped>
  .orderpay {
    padding-top: 32rpx;
    padding-left: 32rpx;
    padding-right: 32rpx;
    > .item {
      padding: 32rpx 28rpx;
      margin-bottom: 28rpx;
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
          margin-left: 30rpx;
          min-height: 156rpx;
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
              margin-top: 16rpx;
              color: $theme-color;
              font-size: $h5-font-size;
            }
          }
        }
      }
      .seat {
        margin-top: 36rpx;
        font-size: 28rpx;
        color: #999;
        .room {
          display: inline;
          text-align: center;
          min-width: 134rpx;
          margin-right: 20rpx;
        }
        .seats {
          display: inline;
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
    .tickettel {
      input {
        margin-left: 40rpx;
        font-size: 32rpx;
        flex: 1;
      }
    }
    .allmoney {
      position: relative;
      padding: 32rpx 28rpx;
      &.hasfreeAmount {
        padding: 32rpx 28rpx 128rpx;
      }
      .new-money {
        display: flex;
        align-items: flex-start;
        justify-content: space-between;
        .txttip {
          color: #999;
          letter-spacing: 0;
          margin-top: 14rpx;
        }
      }
      .money {
        font-size: 24rpx;
        color: #999;
        text {
          color: $theme-color;
          font-size: 32rpx;
        }
      }
      .tips {
        font-size: 22rpx;
        color: #999;
        margin-top: 10rpx;
      }
      .discount {
        width: 100%;
        position: absolute;
        bottom: 0;
        left: 0;
        padding: 0 28rpx;
        line-height: 96rpx;
        color: $theme-color;
        font-size: 32rpx;
        background: rgba(245, 166, 35, 0.08);
        border-radius: 0px 0px 16rpx 16rpx;
        opacity: 0;
        animation: anicount 0.3s forwards;
        .discounttit {
          flex: 1;
        }
      }
      @keyframes anicount {
        from {
          opacity: 0;
          max-height: 0;
        }
        to {
          opacity: 1;
          max-height: 96rpx;
        }
      }
    }
    .malldiscount {
      border-radius: 16rpx;
      .tit {
        background: #f8f8f8;
        height: 70rpx;
        line-height: 70rpx;
        padding: 0 20rpx;
        color: #999;
        border-radius: 16rpx 16rpx 0 0;
      }
      .list {
        padding: 20rpx 20rpx 0;
        background: #fff;
        .item {
          border-bottom: 1rpx solid $bg-gray-color;
          padding: 20rpx 0;
          min-height: 88rpx;
          &:last-of-type {
            border-bottom: 0;
          }
          .item-l {
            flex: 1;
            margin-right: 10rpx;
            .item-name {
              font-size: 32rpx;
              color: #444;
            }
            text {
              display: block;
              font-size: 28rpx;
              color: #999;
              margin-top: 10rpx;
            }
          }
          .radio {
            width: 40rpx;
            height: 40rpx;
            border-radius: 20rpx;
            border: 1rpx solid #ccc;
          }
          .usecoupon {
            height: 48rpx;
            line-height: 48rpx;
            padding: 0 10rpx;
            background: rgba(247, 106, 73, 0.12);
            border-radius: 16rpx 4rpx 16rpx 4rpx;
            color: #f76a49;
            font-size: 24rpx;
            margin-right: 30rpx;
          }
          .righticon {
            position: relative;
            margin-right: 20rpx;
            &::before {
              content: '';
              display: block;
              width: 16rpx;
              height: 16rpx;
              border-top: 1rpx solid #999;
              border-right: 1rpx solid #999;
              transform: rotate(45deg);
            }
          }
          &.selected {
            .item-l {
              text {
                color: $theme-color;
              }
            }
            .usecoupon {
              display: none;
            }
            .radio {
              width: 40rpx;
              height: 40rpx;
              border-radius: 20rpx;
              background: $theme-color;
              position: relative;
              border: 1rpx solid $theme-color;
              &::after {
                display: block;
                content: '';
                width: 8rpx;
                height: 20rpx;
                border-color: #fff;
                border-style: solid;
                border-width: 0 5rpx 4rpx 0;
                transform: rotate(45deg);
                position: absolute;
                top: 4rpx;
                left: 14rpx;
              }
            }
          }
        }
      }
    }

    .buytips {
      margin-top: 28rpx;
      border-radius: 16rpx;
      .tit {
        background: #f8f8f8;
        height: 70rpx;
        line-height: 70rpx;
        padding: 0 20rpx;
        color: #999;
        border-radius: 16rpx 16rpx 0 0;
      }
      .list {
        padding: 20rpx;
        background: #fff;
        color: #999;
        letter-spacing: 0;
        .item {
          padding: 4rpx 0;
        }
      }
    }
  }

  .movie-footer {
    padding: 0;
    flex-direction: column;
  }
  .fixb_btn {
    .tip_txt {
      display: flex;
      align-items: center;
      justify-content: center;
      background-color: #fff7d6;
      text-align: center;
      height: 64rpx;
      color: #c8924b;
    }
    .btn_wrap {
      text-align: right;
      padding: 16rpx 32rpx calc(16rpx + var(--safe-bottom));
    }
    .pay_num {
      display: inline-block;
      line-height: 80rpx;
      margin-right: 20rpx;
      color: $gray-300;
      flex: 1;
      text {
        font-size: $h1-font-size;
      }
    }
    .paying {
      background: $gray-100;
      .loadbtn {
        display: inline-block;
      }
    }
    button {
      width: auto;
      min-width: 224rpx;
    }
    .loadbtn {
      display: none;
      vertical-align: top;
      margin: 16rpx 20rpx 0 0;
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
        top: -1rpx;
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
  }

  .choiceCoupon {
    position: fixed;
    top: 0;
    left: 0;
    z-index: 99;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.6);
    .choiceCouponbg {
      width: 100%;
      height: 100%;
      position: absolute;
      top: 0;
      left: 0;
      background: none;
    }
    .main {
      width: 100%;
      position: absolute;
      left: 0;
      bottom: -100%;
      padding: 32rpx;
      padding-bottom: calc(100rpx + var(--safe-bottom));
      background: #ffffff;
      border-radius: 24rpx 24rpx 0 0;
      animation: movetop 0.5s forwards;
      .title {
        text-align: center;
        font-size: 32rpx;
        color: #444;
        margin-bottom: 20rpx;
        text {
          display: block;
          margin-top: 6rpx;
          font-size: 20rpx;
          color: #999;
        }
      }
      .list {
        .item {
          border-bottom: 1rpx solid $bg-gray-color;
          padding: 20rpx 0;
          min-height: 88rpx;
          .item-name {
            flex: 1;
            font-size: 32rpx;
            color: #444;
          }
          .radio {
            width: 40rpx;
            height: 40rpx;
            border-radius: 20rpx;
            border: 1rpx solid #ccc;
          }
          &.selected {
            .item-l {
              text {
                color: $theme-color;
              }
            }
            .radio {
              width: 40rpx;
              height: 40rpx;
              border-radius: 20rpx;
              background: $theme-color;
              position: relative;
              border: 1rpx solid $theme-color;
              &::after {
                display: block;
                content: '';
                width: 8rpx;
                height: 20rpx;
                border-color: #fff;
                border-style: solid;
                border-width: 0 5rpx 4rpx 0;
                transform: rotate(45deg);
                position: absolute;
                top: 4rpx;
                left: 14rpx;
              }
            }
          }
          &.nocoupon {
            .item-name {
              color: #ddd;
            }
            .radio {
              display: none;
            }
          }
        }
      }
    }
    .fixb_btn {
      button {
        width: 100%;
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

  .choiceIntegral {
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
      padding: 32rpx;
      background: #ffffff;
      border-radius: 24rpx 24rpx 0 0;
      padding-bottom: 100rpx;
      animation: movetop 0.5s forwards;
      .title {
        text-align: center;
        font-size: 32rpx;
        color: #444;
        margin-bottom: 20rpx;
        text {
          display: block;
          margin-top: 6rpx;
          font-size: 20rpx;
          color: #999;
        }
      }
      .list {
        .item {
          border-top: 1rpx solid $bg-gray-color;
          padding: 20rpx 0;
          min-height: 88rpx;
          .item-name {
            flex: 1;
            font-size: 32rpx;
            color: #444;
          }
          .righticon {
            width: 40rpx;
            height: 40rpx;
            position: relative;
            &.selected {
              &::after {
                display: block;
                content: '';
                width: 12rpx;
                height: 24rpx;
                border-color: $theme-color;
                border-style: solid;
                border-width: 0 5rpx 4rpx 0;
                transform: rotate(45deg);
                position: absolute;
                top: 4rpx;
                left: 14rpx;
              }
            }
          }
        }
      }
    }
  }

  .agreement-content {
    max-height: 280rpx;
    font-size: 28rpx;
    word-wrap: break-word;
  }

  .check-agreement {
    margin-top: 22rpx;
    margin-bottom: 20rpx;
  }

  .icon-checker-box {
    display: inline-block;
    width: 28rpx;
    height: 28rpx;
    line-height: 28rpx;
    border: 1px solid #979797;
    border-radius: 8rpx;
    text-align: center;
    font-size: 20rpx;
    font-weight: bold;
    color: #fff;
    margin-right: 11rpx;
    vertical-align: top;
    &.isActive {
      border: none;
      background-color: $theme-color;
    }
  }

  .modal-btn {
    border-radius: 40rpx;
    text-align: center;
    width: 252rpx;
    height: 80rpx;
    line-height: 80rpx;
  }

  .modal-btn-confirm {
    background: $btn-bg;
    color: $white;
  }

  .modal-btn-cancel {
    background: #f8f8f8;
    color: $gray-500;
    border: 1rpx solid rgba(5, 5, 5, 0.1);
  }
  .font32 {
    font-size: 32rpx;
  }
  .df-isb {
    display: flex;
    justify-content: space-between;
  }
</style>
