<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="订单详情"></mc-head>
    <view class="detail" :style="wrapStyle" v-if="!!orderList[0]">
      <view class="detail-speed dis_flex">
        <!-- speedIdx为当前状态数值 大于索引 -->
        <view v-for="(item, index) in speed" :key="index" :class="'item ' + (speedIdx > index ? 'complete' : '')">
          <view class="line"></view>
          <view class="box">
            <view class="circle">
              <i class="uiconfont uicon-duihao"></i>
            </view>
            <text>{{ item }}</text>
          </view>
          <view class="confirmtime" v-if="!!orderList[0] && orderList[0].OrderStatus == 4 && index == 2">
            <text v-if="daytime.day > 0">还剩{{ daytime.day }}天{{ daytime.hour }}时自动确认</text>
            <text v-if="daytime.day < 0">还剩{{ daytime.hour }}时{{ daytime.min }}分{{ daytime.seconds }}秒自动确认</text>
          </view>
        </view>
      </view>
      <!-- 收货地址 -->
      <view class="detail-address" v-if="showBueryMsg">
        <view class="user dis_flex">
          <view class="name">{{ orderList[0].Receiver }}</view>
          <text>{{ orderList[0].ReceiverPhone }}</text>
        </view>
        <view class="address"> 收货地址：{{ orderList[0].Province }}{{ orderList[0].City }}{{ orderList[0].District }}{{ orderList[0].ReceiveAddress == null ? '' : orderList[0].ReceiveAddress }} </view>
      </view>
      <!-- 拼团状态 -->
      <mcpintuan :mviewType="pinTuanType" :mviewData="orderList[0].GroupOrderDetail" @sharepop="sharepop" @getdata="getdata"></mcpintuan>
      <!-- 订单列表 -->
      <view class="mallList">
        <view v-for="(detail, mallidx) in orderList" :key="mallidx" class="mallItem">
          <view class="mall-name dis_flex" @tap="goshopURL" :data-shopid="detail.ShopID">
            <icon class="uiconfont uicon-dianpu"></icon>
            <text class="tit ellipsis">{{ detail.ShopName }}</text>
            <view class="arrow-r"></view>
          </view>
          <!-- 快递邮递 -->
          <view class="item-list" v-if="detail.OrderDetailSModelList">
            <view v-for="(shopItem, shopidx) in detail.OrderDetailSModelList" :key="shopidx" class="mItem">
              <view class="item">
                <view class="inner dis_flex" @tap="gotoPage" :data-url="shopItem.godetailUrl">
                  <view class="left">
                    <image :src="shopItem.ProductPhoto"></image>
                  </view>
                  <view class="right">
                    <view class="name">{{ shopItem.ProductName }}</view>
                    <view class="info">
                      <text>{{ shopItem.PropertyValueNamesNew }}</text>
                    </view>
                    <view class="right-bottom">
                      <view class="right-sum" v-if="!shopItem.IsSeckillBuy">
                        <text v-if="shopItem.OrlSalePoint > 0"
                          >{{ shopItem.OrlSalePoint }}<text class="money">{{ jifen }}</text
                          ><text v-if="shopItem.OrlSalePrice > 0">+</text></text
                        >
                        <text v-if="shopItem.OrlSalePrice > 0">{{ shopItem.OrlSalePrice }}<text class="money">元 </text></text>
                        <text v-if="shopItem.OrlSalePrice <= 0 && shopItem.Points <= 0">{{ shopItem.OrlSalePrice }}<text class="money">元 </text></text>
                      </view>
                      <view class="right-sum" v-if="shopItem.IsSeckillBuy">
                        <text
                          >{{ shopItem.SalePrice }}<text class="money">元 </text><text class="oldprice">{{ shopItem.OrlSalePrice }}元</text></text
                        >
                      </view>
                      <view class="right-quantity">
                        <text> ×{{ shopItem.Quantity }}</text>
                      </view>
                    </view>
                  </view>
                </view>
                <!--红框提货时间未到时候灰色展示-->
                <view :class="'expressstatustips redbox ' + (shopItem.PickUp.TimeShowType == 1 ? 'gray' : '')" v-if="!!shopItem.PickUp && (!!shopItem.PickUp.Address || !!shopItem.PickUp.ExpirTime)">
                  <view class="ltime" v-if="(shopItem.PickUp.PickUpStatus == 1 || shopItem.PickUp.PickUpStatus == 8) && !!shopItem.PickUp.ExpirTime"
                    >{{ shopItem.PickUp.timeInfo }}
                    <view class="pickupedcount" v-if="shopItem.PickUp.PickUpStatus == 8">已提货{{ shopItem.PickUp.PickUpQuantity }}件</view>
                  </view>
                  <view class="zaddr" v-if="!!shopItem.PickUp.Address">
                    <view class="quanaddress" v-if="detail.IsCouponOrder">兑换点 </view>
                    <view class="uiconfont uicon-location" v-if="!detail.IsCouponOrder"></view>
                    <view>{{ !detail.IsCouponOrder ? '自提点：' : '' }} {{ shopItem.PickUp.Address }}</view>
                  </view>
                </view>
                <!--红框-->
                <view class="expressstatustips" v-if="!!shopItem.PickUp && !!shopItem.PickUp.pickupstatusName && !shopItem.PickUp.ExpirTime">
                  <view
                    >{{ shopItem.PickUp.pickupstatusName }}
                    <text class="f-blue" v-if="shopItem.PickUp.PickUpStatus == 6 || shopItem.PickUp.PickUpStatus == 3">已退款</text>
                  </view>
                </view>
                <template v-if="!!shopItem.PickUp">
                  <text class="pickupsome" v-if="shopItem.PickUp.PickUpStatus == 9">已提货{{ shopItem.PickUp.PickUpQuantity }}件(部分提货超时自动退款)</text>
                  <text class="pickupsome" v-if="shopItem.PickUp.PickUpStatus == 10">已提货{{ shopItem.PickUp.PickUpQuantity }}件</text>
                  <text class="pickupsome" v-if="shopItem.PickUp.PickUpStatus == 2 && shopItem.PickUp.PickUpQuantity > 0">已提货{{ shopItem.PickUp.PickUpQuantity }}件</text>
                </template>
                <view :class="'buybtn ' + shopItem.btnClass" v-if="!!shopItem.refundBtnDesc">
                  <view @tap.stop="gotoPageApply" :data-itemdata="shopItem">{{ shopItem.refundBtnDesc }}</view>
                </view>
              </view>
            </view>
            <!-- 订单编号 -->
            <view class="order-num dis_flex">
              <text class="tit">订单编号</text>
              <text class="val">{{ detail.OrderNo }}</text>
              <view class="copy" :data-textcopy="detail.OrderNo" @tap="copytext">复制</view>
            </view>
            <view class="shiping-mode dis_flex" v-if="detail.DeliverType != 4">
              <text class="type">配送方式</text>
              <text>{{ detail.postinforshow }}</text>
            </view>
          </view>

          <view class="mall-message" v-if="!!detail.Remark">
            <text class="tit">留言：</text>
            <view class="message-info">{{ detail.Remark }}</view>
          </view>
        </view>
      </view>
      <!-- 下单时间 -->
      <view class="ftimebox">
        <view class="ftime dis_flex">
          <text class="tit font14">下单时间</text>
          <text class="val">{{ orderList[0].CreateTime }}</text>
        </view>
        <!-- 期望配送时间 -->
        <view class="ftime dis_flex" v-if="orderList[0].ishowtime">
          <text class="tit font14">期望配送时间</text>
          <text class="val">{{ orderList[0].sendtiem }}</text>
        </view>
      </view>
      <view class="ftimebox" style="display: flex; flex-direction: column" @tap="invoiceShowClick" v-if="!!orderList[0].Invoice && orderList[0].Invoice.HaveInvoice">
        <view class="ftime dis_flex">
          <text class="tit font14">发票</text>
          <text class="val font12">发票内容</text>
          <text class="invoice-detail">商品明细</text>
          <view class="invoice-right">{{ !invoiceShow ? '展开' : '收起' }}<view :class="(!invoiceShow ? 'arrow-down' : 'arrow-up') + ' '"> </view> </view>
        </view>
        <view class="invoice-infobox" v-if="invoiceShow">
          <view class="dis_flex invoice-item">
            <text class="val">发票抬头</text>
            <text class="invoice-detail">{{ orderList[0].Invoice.Title }}</text>
          </view>
          <view class="dis_flex invoice-item">
            <text class="val">税号</text>
            <text class="invoice-detail invoice-item">{{ orderList[0].Invoice.TaxNO }}</text>
          </view>
          <view class="dis_flex invoice-item">
            <text class="val">Email</text>
            <text class="invoice-detail invoice-item">{{ orderList[0].Invoice.Email }}</text>
          </view>
          <view class="dis_flex invoice-item">
            <text class="val">邮寄地址</text>
            <text class="invoice-detail">{{ orderList[0].Invoice.UserName + ' ' + orderList[0].Invoice.Mobile }}</text>
          </view>
          <view class="dis_flex invoice-item">
            <text class="invoice-detail invoice-address">{{ orderList[0].Invoice.Address }}</text>
          </view>
        </view>
      </view>
      <!-- 订单金额 -->
      <view class="all-money">
        <view class="money dis_flex">
          <text class="tit">订单总额</text>
          <text class="val"
            ><text v-if="orderList[0].origintotalPoints > 0">{{ orderList[0].origintotalPoints }}{{ jifen }}<text v-if="orderList[0].origintotalPrice > 0">+</text></text>
            <text v-if="orderList[0].origintotalPrice > 0">{{ orderList[0].origintotalPrice }}元</text>
            <text v-if="orderList[0].origintotalPrice <= 0 && orderList[0].origintotalPoints <= 0">{{ orderList[0].origintotalPrice }}元</text>
          </text>
        </view>
        <template v-if="!!orderList[0].PromotionList && orderList[0].PromotionList.length > 0 && orderList[0].OrderType != 2">
          <view v-for="(item, index) in orderList[0].PromotionList" :key="index" class="money dis_flex">
            <text class="tit">{{ item.PromotionName }}</text>
            <text class="val f_tipcolor"
              ><text v-if="item.PromotionPoints > 0">-{{ item.PromotionPoints }}{{ jifen }}</text>
              <text v-if="item.PromotionPrice > 0">-{{ item.PromotionPrice }}元</text>
            </text>
          </view>
        </template>
        <view class="freight dis_flex">
          <text class="tit">运费</text>
          <text class="val">{{ orderList[0].detailBtmPostFeeshow }}</text>
        </view>
        <view class="payment dis_flex">
          <text class="tit">实付款：</text>
          <text class="val"
            ><text v-if="orderList[0].detailBtmPoint > 0">{{ orderList[0].detailBtmPoint }}{{ jifen }}<text v-if="orderList[0].detailBtmPrice > 0">+</text></text>
            <text class="val" v-if="orderList[0].detailBtmPrice > 0">{{ orderList[0].detailBtmPrice }}元</text>
            <text class="val" v-if="orderList[0].detailBtmPrice <= 0 && orderList[0].detailBtmPoint <= 0">{{ orderList[0].detailBtmPrice }}元</text>
          </text>
        </view>
        <view class="concact" v-if="telPhoneList != ''" @tap="openPhoneModal">
          <text>联系客服</text>
        </view>
        <mc-phonemodal :isShow="isShowPhoneModal" :phone="telPhoneList" @close="closePhoneModal"></mc-phonemodal>
        <!-- 底部按钮 -->
        <!-- 待支付 -->
        <template v-if="orderList[0].OrderStatus == 1">
          <view class="foot-btns leftflex dis_flex">
            <view class="counttime">{{ time.m }}分{{ time.s }}秒后订单关闭</view>
            <button :data-orderid="orderList[0].OrderTradeID" @tap="btnCanleOrder">取消</button>
            <button @tap="goPay" class="topay">去支付</button>
          </view>
        </template>
        <!-- 除了待付款其他都显示再次购买 -->
        <template v-if="orderList[0].OrderStatus != 1">
          <view
            class="foot-btns dis_flex"
            v-if="
              (orderList[0].ExpressComCode != null && orderList[0].ExpressComCode != '' && orderList[0].ExpressNumber != null && orderList[0].ExpressNumber != '') ||
              orderList[0].OrderStatus == 4 ||
              (orderList[0].OrderStatus == 8 && !orderList[0].IsComment) ||
              orderList[0].CanPickUp ||
              (!!orderList[0].couponList && orderList[0].couponList.length > 0) ||
              orderList[0].ShowCouponCode
            "
          >
            <!-- 单个处理 目前自提物品在备货状态显示 再次购买跟 提货码按钮 -->
            <template v-if="orderList[0].OrderStatus != 1 && (orderList[0].DeliverType == 1 || orderList[0].DeliverType == 4)">
              <button @tap="buyagain">再次购买</button>
            </template>
            <!-- 提货 -->
            <view class="pickewm" v-if="orderList[0].CanPickUp" @tap="pickUpCode" :data-oid="orderId">
              <view class="uiconfont uicon-code"></view>
              提货码
            </view>
            <button @tap="gotoPage" :data-url="orderList[0].couponListUrl" v-if="!!orderList[0].couponList && orderList[0].couponList.length > 0">我的券包</button>
            <view class="pickewm" v-if="!!orderList[0].couponList && orderList[0].couponList.length > 0" @tap="couponCode" :data-oid="orderId">
              <view class="uiconfont uicon-code"></view>
              兑换券
            </view>
            <view class="pickewm" v-else-if="orderList[0].ShowCouponCode" @tap="xiangkucunCouponCode" :data-id="orderId">
              <view class="uiconfont uicon-code"></view>
              兑换券
            </view>
            <template v-if="orderList[0].DeliverType != 1">
              <template v-if="orderList[0].OrderStatus == 4 || orderList[0].OrderStatus == 8">
                <template v-if="orderList[0].ExpressComCode != null && orderList[0].ExpressComCode != '' && orderList[0].ExpressNumber != null && orderList[0].ExpressNumber != ''">
                  <button @tap="gotoPage" :data-url="orderList[0].urlExpressList">查看物流</button>
                </template>
                <template v-if="orderList[0].OrderStatus == 4">
                  <button @tap="confirmReceive" :data-orderid="orderList[0].ID">确认收货</button>
                </template>
              </template>
            </template>
            <template v-if="orderList[0].OrderStatus == 8 && !orderList[0].IsComment">
              <button class="toev-btn" @tap="gotoPage" :data-url="orderList[0].commenturl">评价</button>
            </template>
          </view>
        </template>
      </view>
    </view>
    <!--分享弹框-->
    <!-- <view :class="'mask ' + (isShowpop ? 'dis_template' : 'dis_none')" @tap="closepal" catchtouchmove="stopPageScroll"></view>
    <view class="hbsharepop" :style="isShowpop ? 'bottom:0' : 'bottom:-100%'" catchtouchmove="stopPageScroll">
      <button class="bar" open-type="share">发送给朋友</button>
      <view class="bar" @tap="sendposter">生成海报</view>
      <view class="bar mart10" @tap="closepal">取消</view>
    </view> -->
    <!-- 删除提示框 -->
    <mc-modal ref="mcModal"></mc-modal>
    <!-- 券码弹窗 -->
    <mc-modal ref="mcquanModal">
      <view class="depop">
        <view class="taC font16 mart20">提货券</view>
        <image :src="toastCodeData.VCode_href" mode="widthFix"></image>
        <view class="taC font14">{{ toastCodeData.VCode }}</view>
      </view>
    </mc-modal>
    <!-- 兑换券弹窗 -->
    <mc-modal ref="mcModal1">
      <view class="quanpop" v-if="!!orderList[0]">
        <view class="infortitle">可直接点击以下券进行核销</view>
        <view :style="'height: 800rpx; overflow: auto;' + (!mcQuanIsShowModal ? '-webkit-overflow-scrolling:touch;' : '')">
          <view v-for="(item, index) in orderList[0].couponList" :key="index" class="quanlist">
            <view class="quantitle">{{ item.title }}</view>
            <mc-quan ref="mcquan" :customQuanData="item.coupon" @handleIsShowModal="handleIsShowModal"></mc-quan>
          </view>
          <view v-for="(item, index) in xiangkucunCodeList" :key="index" class="xkcs">
            <view :class="'xkc ' + (item.Status != 0 ? 'item_disable' : '')" @tap="xiangkucunCouponCode" :data-item="item">
              <view class="xkc-lft">
                <image :src="item.Photo" class="img" mode="widthFix"></image>
                <view class="lft-rig">
                  <view class="rig-tp" :style="item.Status != 0 ? 'text-decoration: line-through;' : ''"> {{ item.Code }}</view>
                  <view class="rig-btm">{{ item.timeS }}</view>
                </view>
              </view>
              <view class="xkc-rig">
                <view class="uiconfont uicon-code" v-if="item.Status == 0"></view>
                <view class="rig-txt" v-else>{{ item.statusname }}</view>
              </view>
            </view>
          </view>
        </view>
      </view>
    </mc-modal>
    <mc-quan ref="mcquanToast" :customQuanData="quanCode" :singleQuanShowToast="true"></mc-quan>
    <mc-poppay ref="popPay"></mc-poppay>
    <mc-share v-if="isShowpop" :isShow="isShowpop" @closeCB="closepal" btntype="2" :shareDataGlobal="shareData"><view></view></mc-share>
    <userQRCCode :hideCode="codeJson" @closeCode="closeCode"></userQRCCode>
  </view>
</template>
<script>
  import mcpintuan from '../components/mc-pinTuan/mc-pinTuan'
  import userQRCCode from '../../home/template/userQRCCode.vue'

  export default {
    data() {
      return {
        speed: ['下单', '付款', '发货', '完成'],
        speedIdx: 4,
        orderId: '',
        orderTradeId: '',
        orderTradeIdFromUrl: '',
        //传递过来的orderTradeId
        orderList: [],
        showBueryMsg: false,
        time: {},
        //倒计时消息
        daytime: {},
        //确认收货倒计时
        dateNow: 0,
        //服务器当前时间
        timeDiff: 0,
        //服务器当前时间与手机当前时间差
        //取消订单确认收货时候用到的orderid
        showCodeToast: false,
        //提货码弹框
        toastCodeData: {
          VCode_href: '',
          VCode: '',
        },
        //提货码数据
        telPhoneList: '',
        //商户电话 目前只有一个
        isShowPhoneModal: false,
        seckill: {},
        //秒杀data
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        pinTuanType: 0,
        //拼团显示的类型 2 邀请好友拼团 3 拼单成功 0 没有拼团
        //intervalStartedSeckill: false, //秒杀定时器是否开启
        //setTimeIntervalSeckill: "",
        posterdata: {},
        //分享生成海报需要的数据
        postershow: false,
        isShowpop: false,
        quanCode: {},
        invoiceShow: false,
        jifen: '',
        shopItem: {
          IsSeckillBuy: false,
          PickUp: 0,
          refundBtnDesc: false,
        },
        detail: {
          IsCouponOrder: false,
          Remark: false,
        },
        orderTradeNo: '',
        codeJson: {
          codeHide: true,
        },
        //享库存核销码
        xiangkucunCodeList: [],
        mcQuanIsShowModal: false, // 券组件中是否显示了弹窗
        shareData: {},
      }
    },
    components: { mcpintuan, userQRCCode },
    props: {},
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
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {},

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      this.isShowpop = false
      return this.shareData
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      const option = this.$Route.query
      this.orderId = this.$common.isNullOrEmpty(option.orderId) ? '' : option.orderId
      this.orderTradeId = this.$common.isNullOrEmpty(option.orderTradeId) ? '' : option.orderTradeId
      this.orderTradeIdFromUrl = this.$common.isNullOrEmpty(option.orderTradeId) ? '' : option.orderTradeId
      this.orderTradeNo = this.$common.isNullOrEmpty(option.orderTradeNo) ? '' : option.orderTradeNo
      this.jifen = this.$store.getters.ext.jifen
      if (this.orderList?.length) {
        const timeDiff = this.timeDiff
        this.dateNow = Date.now() - timeDiff
        this.handleInterval()
      }

      if (!this.isShowPhoneModal) {
        this.getdata()
      } //this.getList(true);
    },
    methods: {
      // 接收券组件抛出组件中是否显示了弹窗
      handleIsShowModal(val) {
        this.mcQuanIsShowModal = val
      },
      invoiceShowClick() {
        this.invoiceShow = !this.invoiceShow
      },
      goshopURL: function (e) {
        this.$common.goRoutePage({ url: `/v/shopping/productlist?shopID=${e.currentTarget.dataset.shopid}` })
      },
      //联系电话
      openPhoneModal: function () {
        this.isShowPhoneModal = true
      },
      closePhoneModal: function () {
        this.isShowPhoneModal = false
      },
      // 申请售后以及申请退款需要判断超过15天的订单
      async gotoPageApply(e) {
        const shopItemData = e.currentTarget.dataset.itemdata
        uni.showLoading({
          title: '',
        })
        if (shopItemData.IsAllowReturn && shopItemData.OrderStatus == 8) {
          const postData = {
            orderId: shopItemData.OrderID,
            orderDetailId: shopItemData.ID,
          }
          const res = await this.$axios({ url: `api/shopping/Order/CheckOrderForReturn?_mid=${this.$store.getters.mid}`, data: postData })
          if (res.m === 1) {
            uni.hideLoading()
            if (!res.d?.IsAllowReturn) {
              this.$common.showToast(res.d?.Msg || '申请失败请重试')
              return
            }
          }
        }
        uni.hideLoading()
        this.$common.goRoutePage({ url: shopItemData.urlApplyRefund })
      },
      async getdata() {
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        const res = await this.$axios({ url: `api/shopping/Order/GetDetail?_mid=${this.$store.getters.mid}&orderId=${this.orderId}&orderTradeId=${this.orderTradeIdFromUrl}&orderTradeNo=${this.orderTradeNo}`, data: {} })
        if (res.m === 1) {
          uni.hideLoading()
          this.getShop(res.d[0].ShopID)
          let data = res.d
          data[0].CreateTime = this.$common.dateFormat(new Date(data[0].CreateTime), 'yyyy-MM-dd HH:mm:ss')
          data[0].ReceiverPhone = this.$common.isNullOrEmpty(data[0].ReceiverPhone) ? '' : this.$common.mobileDimmed(data[0].ReceiverPhone)
          data[0].changeAddressUrl = `/v/shopping/address/manage?type=1&attrId=&callbackUrl=${encodeURIComponent(this.$Route.fullPath)}`
          data[0].couponListUrl = `v/coupon/mycoupon/index`
          if (!this.$common.isNullOrEmpty(data[0].SBDTimeStart) && !this.$common.isNullOrEmpty(data[0].SBDTimeEnd)) {
            data[0].ishowtime = true
            data[0].sendtiem = this.$common.dateFormat(new Date(data[0].SBDTimeStart), 'yyyy-MM-dd HH:mm') + '-' + this.$common.dateFormat(new Date(data[0].SBDTimeEnd), 'HH:mm')
          } //是拼单并且支付成功
          if (data[0].OrderType == 2 && data[0].OrderStatus == 2 && data[0]?.GroupOrderDetail) {
            this.handlePintuanDataF(data[0].GroupOrderDetail)
          }
          this.handleDetailData(data)
        } else {
          uni.hideLoading()
          if (res?.m == -1 || res?.m == -2) {
            this.$common.goHomePage()
            return
          } else {
            this.$common.showToast(res?.e || '获取失败！')
          }
        }
      },
      handleDetailData(data) {
        let isHaveSeckill = false
        let amount = 0 //获取商户电话配置
        let detailBtmPrice = 0
        let detailBtmPoint = 0
        let detailBtmNum = 0
        let detailBtmPostFee = 0
        let totalDiscountPoints = 0
        let totalDiscountPrice = 0
        let detailBtmPostFeeToBonus = 0
        let showBueryMsg = false
        let allPromotionData = []
        let couponList = []
        let couponlength = 0
        data.forEach((detail, index) => {
          if (detail.DeliverType == 2) {
            showBueryMsg = true
          }
          //处理优惠信息
          detail.PromotionList.forEach((promotionItem, n) => {
            amount += promotionItem.PromotionPrice
            totalDiscountPoints += promotionItem.PromotionPoints
            if (allPromotionData.length < 1) {
              allPromotionData.push(promotionItem)
            } else {
              let hascontain = false
              allPromotionData.forEach((allItem, m) => {
                if (promotionItem.PromotionType == allItem.PromotionType) {
                  allItem.PromotionPrice += promotionItem.PromotionPrice
                  allItem.PromotionPoints += promotionItem.PromotionPoints
                  allItem.PromotionPoints = parseFloat(allItem.PromotionPoints).toFixed(2)
                  allItem.PromotionPrice = parseFloat(allItem.PromotionPrice).toFixed(2)
                  hascontain = true
                }
                if (m == allPromotionData.length - 1 && !hascontain) {
                  hascontain = false
                }
              })
              if (!hascontain) {
                allPromotionData.push(promotionItem)
              }
            }
          })
          if (detail.DeliverType == 2) {
            showBueryMsg = true
          }
          detailBtmPrice += detail.TotalPrice
          detailBtmPoint += detail.TotalPoints
          detailBtmNum += detail.ProductSum
          detailBtmPostFee += detail.PostFee
          detailBtmPostFeeToBonus += detail.PostFeeToBonus
          detail.OrderDetailSModelList?.forEach((OrderDetailSModel, j) => {
            if (OrderDetailSModel.IsInSeckill) {
              isHaveSeckill = true //seckillDiscount += detail.OrderDetailSModelList[j].DiscountPrice;
            }
            if (OrderDetailSModel?.PickUp) {
              let pickupstatusName = ''
              switch (OrderDetailSModel.PickUp.PickUpStatus) {
                case 1:
                  break
                case 2:
                case 3:
                case 5:
                case 6:
                  pickupstatusName = '提货超时'
                  break
                case 4:
                  pickupstatusName = '已提货'
                  break
                case 8:
                case 9:
                case 10:
                  pickupstatusName = '部分提货'
                  break
              }
              OrderDetailSModel.PickUp.pickupstatusName = pickupstatusName
            }
            OrderDetailSModel.PropertyValueNamesNew = OrderDetailSModel.PropertyValueNames = OrderDetailSModel.PropertyValueNames.replace(',', ' ; ')
            if (detail.IsCouponOrder && !detail.IsAllRefund) {
              couponlength += OrderDetailSModel.BusinessIDList.length
              couponList.push({
                title: OrderDetailSModel.PropertyValueNames,
                coupon: {
                  BusinessIDList: OrderDetailSModel.BusinessIDList,
                  showCustomCode: true,
                  // pageRef: this,
                  pageUrl: this.pageUrl,
                  maxDisplay: '',
                  isOnlyQuanToast: couponlength < 2, // quanList
                },
              })
            }
            OrderDetailSModel.godetailUrl = `/v/shopping/detail/detail?id=${OrderDetailSModel.ProductID}`
            const url = OrderDetailSModel.ProductPhoto.replace('//i1.mallcoo.cn/', '')
            if (this.pinTuanType == 2) {
              let miniurl = '/' + this.$store.getters.mallId + '/shpg/det?id=' + detail.GroupOrderDetail.ProductID + '-' + detail.GroupOrderDetail.ID
              this.posterdata = {
                Bonus: detail.InvitePoint,
                SkuPrice: detail.InvitePrice,
                MarketPrice: detail.InviteMarketPrice,
                Name: OrderDetailSModel.ProductName,
                //商品名称
                goodsImg: this.$common.formatImgUrl(url, 750, 750, 4, 80, 'jpg'),
                //商品图片
                miniQrcode: this.$store.getters.domain + `${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaCodeUnlimit2?appid=` + this.$store.getters.appId + '&path=' + encodeURIComponent(miniurl),
                //分享链接地址
                bImg: 'https://i1.mallcoo.cn/sp_mall/6fnc1aad-454f-40ff-8462-5a962b4a222e.png',
                //爆款图标
                shopID: OrderDetailSModel.ShopID, //商户id
              }
            }
            OrderDetailSModel.ProductPhoto = this.$common.formatImgUrl(url, 71 * 2, 65 * 2, 1, 100)
            OrderDetailSModel.sharePhoto = this.$common.formatImgUrl(url, 500, 400, 1, 100)
            OrderDetailSModel.SalePrice = parseFloat(OrderDetailSModel.SalePrice).toFixed(2)
            OrderDetailSModel.Points = parseFloat(OrderDetailSModel.Points)
            let refundBtnDesc = ''
            let urlApplyRefund = ''
            let btnClass = ''
            if (OrderDetailSModel.IsAllowReturn) {
              urlApplyRefund = `/v/shopping/order/applyrefund?orderId=${detail.ID}&orderDetailId=${OrderDetailSModel.ID}&orderStatus=${detail.OrderStatus}`
              refundBtnDesc = this.$common.isNullOrEmpty(OrderDetailSModel.ReturnOrderStatusName) ? '' : OrderDetailSModel.ReturnOrderStatusName
              if (detail.OrderStatus == 2) {
                refundBtnDesc = '申请退款'
              } else if (detail.OrderStatus == 8) {
                refundBtnDesc = '申请售后'
                urlApplyRefund += '&refundType=1'
              } else {
                btnClass = 'redbtn'
              }
              if (detail.OrderStatus == 3 && detail.TransportFormType == 0) {
                refundBtnDesc = '申请退款'
              }
            } else if (OrderDetailSModel.IsReturned) {
              urlApplyRefund = `/v/shopping/order/applyrefunddetail?returnOrderId=${OrderDetailSModel.ReturnOrderID}&orderId=${detail.ID}&orderDetailId=${OrderDetailSModel.ID}&shopid=${data[0].ShopID}`
              refundBtnDesc = OrderDetailSModel.ReturnOrderStatusName
              btnClass = 'redbtn'
            }
            OrderDetailSModel.urlApplyRefund = urlApplyRefund
            OrderDetailSModel.refundBtnDesc = refundBtnDesc
            OrderDetailSModel.btnClass = btnClass
            OrderDetailSModel.OrderStatus = detail.OrderStatus
          })

          let postinforshow = ''
          if (detail.DeliverType == 1) {
            postinforshow = detail.DeliverTypeName
          } else {
            postinforshow = detail.TransportFormTypeName
          }
          if (detail.PostFee > 0) {
            postinforshow += '(' + this.$common.numFormat(detail.PostFee, 2) + '元)'
          } else {
            postinforshow += '(免费)'
          }
          detail.postinforshow = postinforshow
        })
        data[0].couponList = couponList
        data[0].PromotionList = allPromotionData
        let detailBtmPostFeeshow
        if (detailBtmPostFee > 0) {
          detailBtmPostFeeshow = this.$common.numFormat(detailBtmPostFee, 2) + '元'
        } else {
          detailBtmPostFeeshow = '免费'
        }
        data[0].detailBtmPrice = parseFloat(detailBtmPrice).toFixed(2)
        data[0].detailBtmPoint = parseFloat(detailBtmPoint) //优惠
        data[0].totalDiscountPrice = parseFloat(totalDiscountPrice).toFixed(2)
        data[0].totalDiscountPoints = parseFloat(totalDiscountPoints) // data[0].discountRate =
        //原订单金额
        data[0].origintotalPrice = (parseFloat(amount) + parseFloat(detailBtmPrice)).toFixed(2)
        data[0].origintotalPoints = parseFloat(totalDiscountPoints) + parseFloat(detailBtmPoint)
        data[0].detailBtmNum = detailBtmNum
        data[0].detailBtmPostFeeshow = detailBtmPostFeeshow
        data[0].detailBtmPostFeeToBonus = detailBtmPostFeeToBonus
        if (data[0].OrderStatus == 1) {
          //待支付开启倒计时
          data[0].payurl = '/v/payment/detail?id=' + data[0].PayOrderID //this.handleInterval();
        }
        if (data[0].OrderStatus == 2 && data[0].TransportFormType == 0 && data[0].CanPickUp) {
          var urlGetCoupon = 'v/coupon/mycoupon/getCouponList?oid=' + data[0].ID
          data[0].urlGetCoupon = urlGetCoupon
        } //已发货或已成功
        if (data[0].DeliverType != 1) {
          if (data[0].OrderStatus == 4 || data[0].OrderStatus == 8) {
            if (!this.$common.isNullOrEmpty(data[0].ExpressComCode) && !this.$common.isNullOrEmpty(data[0].ExpressNumber)) {
              data[0].urlExpressList = `/v/shopping/order/logistics?orderId=${data[0].ID}`
            }
          }
        }
        if (data[0].OrderStatus == 8 && !data[0].IsComment) {
          data[0].commenturl = `/v/shopping/commentadd?orderId=${data[0].ID}`
        }
        let speedIdx = 1
        switch (data[0].OrderStatus) {
          case 1:
            speedIdx = 1
            break
          case 3:
            if (data[0].DeliverType == 1) {
              speedIdx = 3
              break
            }
          case 2:
          case 5:
          case 6:
            speedIdx = 2
            break
          case 4:
          case 11:
            speedIdx = 3
            break
          case 7:
          case 8:
          case 10:
            speedIdx = 4
            break
        }
        let dateNow = +new Date(data[0].ServerTime)
        let timeDiff = Date.now() - dateNow
        let seckill = {}
        if (isHaveSeckill) {
          seckill.isHaveSeckill = true
          seckill.amount = amount
        } else {
          seckill.isHaveSeckill = false
        }
        if (data[0].DeliverType == 1) {
          this.speed[2] = '备货'
        }
        this.speedIdx = speedIdx
        this.showBueryMsg = showBueryMsg
        this.orderList = data
        this.timeDiff = timeDiff
        this.dateNow = dateNow
        this.orderId = data[0].ID
        this.orderTradeId = data[0].OrderTradeID
        this.seckill = seckill
        this.speed = this.speed
        if (data[0].OrderStatus == 1 || ((data[0].OrderStatus == 3 || data[0].OrderStatus == 2) && data[0].DeliverType == 1) || data[0].OrderStatus == 4) {
          //待支付开启倒计时
          this.handleInterval()
        }
        let shareUrl = this.$Route.fullPath
        if (this.orderList[0]?.GroupOrderDetail) {
          const url = `/v/shopping/detail/detail?id=${this.orderList[0].GroupOrderDetail.ProductID}-${this.orderList[0].GroupOrderDetail.ID}`
          shareUrl = `/v/index/index?mid=${self.$store.getters.mid}&url=${encodeURIComponent(url)}`
        }
        this.shareData = Object.assign({}, this.shareData, {
          title: this.orderList[0].OrderDetailSModelList[0].ProductName,
          path: shareUrl,
          imageUrl: this.orderList[0].OrderDetailSModelList[0].sharePhoto,
        })
      },
      handlePintuanDataF(data) {
        const typeNum = data.GroupOrderStatus
        if (typeNum == 2 || typeNum == 3) {
          data.EndTimeorg = this.$common.dateFormat(data.EndTime, 'yyyy-MM-dd HH-mm-ss')
          if (this.$common.isNullOrEmpty(data.LeaderAvatar)) {
            data.LeaderAvatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
          } else {
            if (data.LeaderAvatar.indexOf('http') == -1) {
              data.LeaderAvatar = this.$common.formatImgUrl(data.LeaderAvatar, 48, 48, 1, 80)
            }
          }
          if (data?.JoinList.length) {
            for (var n in data.JoinList) {
              if (this.$common.isNullOrEmpty(data.JoinList[n].Avator)) {
                data.JoinList[n].Avator = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
              } else {
                if (data.JoinList[n].Avator.indexOf('http') == -1) {
                  data.JoinList[n].Avator = this.$common.formatImgUrl(data.JoinList[n].Avator, 48, 48, 1, 80)
                }
              }
            }
          }
        }
        this.pinTuanType = typeNum
      },
      //获取商户信息
      async getShop(shopid) {
        const res = await this.$axios({ url: `api/shopping/shop/GetShop?_mid=${this.$store.getters.mid}&sid=${shopid}`, data: {} })
        if (res?.d?.Telphone) {
          this.telPhoneList = res.d.Telphone
        }
      },
      //海报分享
      sharepop: function () {
        this.isShowpop = true
      },

      //享库存兑换码
      async xiangkucunCouponCode(e) {
        const itemdata = e.currentTarget.dataset.item
        if (!this.$common.isNullOrEmpty(itemdata)) {
          //多个券码弹框点击
          if (itemdata.codeDisable) return
          itemdata.codeHide = false
          this.codeJson = itemdata
          this.$store.dispatch('userCard/setCodeJson', this.codeJson)
          return
        }
        const oid = e.currentTarget.dataset.id
        const postData = {
          OrderId: oid,
          MallId: this.$store.getters.mid,
        }
        const res = await this.$axios({ url: `api/shopping/Order/GetOrderVercode`, data: postData })
        if (res.m === 1 && res?.d) {
          const data = res.d
          data.forEach((item) => {
            item.barCodeUrl = this.$store.getters.domain + 'a/home/' + this.$store.getters.mid + '/service/CreateBarCode?code=' + item.Code + '&w=710&h=140'
            item.qrCodeUrl = this.$store.getters.domain + 'a/home/' + this.$store.getters.mid + '/service/CreateQrCode?code=' + item.Code + '&w=440&h=440'
            let statusname = ''
            item.codeDisable = true
            if (item.Status == 1) {
              statusname = '已核销'
            } else if (item.Status == 2) {
              statusname = '已退款'
            } else {
              item.codeDisable = false
            }
            item.statusname = statusname
            item.Photo = this.$common.formatImgUrl(item.Photo, 160, 160, 1, 100)
            item.timeS = `${this.$common.dateFormat(item.StartTime, 'MM-dd HH:ss')}-${this.$common.dateFormat(item.EndTime, 'MM-dd HH:ss')}`
            item.cardNo = data[0].Code
            item.codeHide = true
            item.RefreshTime = 0
            item.cardTitle = ''
            item.VerificationCode = item.Code
          })
          if (data.length === 1) {
            data[0].codeHide = false
            this.codeJson = data[0]
            this.$store.dispatch('userCard/setCodeJson', this.codeJson)
          } else {
            this.xiangkucunCodeList = data
            this.$showModal({
              name: 'mcModal1',
              showCancel: false,
              confirmText: '关闭',
              success: (res) => {},
            })
          }
        }
      },
      codeClose() {
        this.codeJson.codeHide = true
      },
      //兑换码
      couponCode: function () {
        const couponList = this.orderList[0].couponList
        if (!couponList[0].coupon.isOnlyQuanToast) {
          this.$showModal({
            name: 'mcModal1',
            showCancel: false,
            confirmText: '关闭',
            success: (res) => {},
          })
        } else {
          this.quanCode = Object.assign({}, couponList[0].coupon)
        }
      },
      //提货券
      async pickUpCode(e) {
        var oid = e.currentTarget.dataset.oid
        const res = await this.$axios({ url: `api/shopping/Coupon/GetCoupon?_mid=${this.$store.getters.mid}&oid=${oid}`, data: {} })
        if (res?.d?.Coupon) {
          let data = res.d.Coupon
          data.VCode_href = `${this.$store.getters.domain}a/home/${this.$store.getters.mid}/service/CreateQrCode?code=${data.VCode}&w=440&h=440`
          this.toastCodeData = data
          this.$showModal({
            name: 'mcquanModal',
            showCancel: false,
            confirmText: '关闭',
            success: (res) => {},
          })
        } else {
          this.$$common.showToast(res?.e || '券获取失败，请重试')
        }
      },
      //复制功能
      copytext: function (e) {
        const text = e.currentTarget.dataset.textcopy
        uni.setClipboardData({
          data: text,
          success: (res) => {
            uni.getClipboardData({
              success: (res) => {
                this.$common.showToast('复制成功')
              },
            })
          },
        })
      },
      //确认收货
      confirmReceive: function (e) {
        this.$showModal({
          name: 'mcModal',
          title: '提示',
          content: '确认已收货？',
          success: (res1) => {
            if (res1.confirm) {
              this.handleModal({ type: 'confirm', id: this.orderId })
            }
          },
        })
      },
      //支付
      goPay: function () {
        this.$refs.popPay.accquireOrderInfo(this.orderList[0].PayOrderID)
      },
      //取消订单
      btnCanleOrder: function (e) {
        this.$showModal({
          name: 'mcModal',
          title: '提示',
          content: '确认取消订单？',
          success: (res1) => {
            if (res1.confirm) {
              this.handleModal({ type: 'cancle', id: this.orderTradeId })
              // 点击确定
            }
          },
        })
      },
      async handleModal(modalData) {
        let url = `api/shopping/Order/CancelOrder?_mid=${this.$store.getters.mid}&orderTradeId=${modalData.id}`
        let tit = '取消成功'
        let err = '取消订单失败请重试！'
        if (modalData.type === 'confirm' || modalData.type === 'countdown') {
          url = `api/shopping/Order/ConfirmReceive?_mid=${this.$store.getters.mid}&orderId=${modalData.id}`
          tit = '确认收货成功'
          err = '确认收货失败请重试！'
        }
        const res = await this.$axios({ url, data: {} })
        if (res.m === 1) {
          if (modalData.type !== 'countdown') {
            uni.showToast({
              title: tit,
              icon: '',
              image: '',
              duration: 10,
              mask: true,
              success: (res) => {
                this.getdata()
              },
            })
          }
        } else {
          if (modalData.type !== 'countdown') {
            this.$common.showToast(res?.e || err)
          }
        }
      },
      // 再次购买
      async buyagain(e) {
        const shopOderDetailList = this.orderList
        let oderShoplist = []
        shopOderDetailList.forEach((item) => {
          item.OrderDetailSModelList.forEach((data, index) => {
            oderShoplist.push({
              propertyValueIds: data.PropertyValueIds,
              productId: data.ProductID,
              quantity: data.Quantity,
            })
          })
        })
        const res = await this.$axios({ url: `api/shopping/Userinfo/AddShoppingCartBatch?_mid=${this.$store.getters.mid}&sid=${shopOderDetailList[0].ShopID}&itemsStr=${JSON.stringify(oderShoplist)}`, data: {} })
        if (res.m === 1) {
          this.$common.goRoutePage({ url: '/v/shopping/shoppingcart' })
        } else {
          this.$common.showToast(res?.e || '请求失败请重试！')
        }
      },
      //倒计时处理
      countdown() {
        //obj:dom对象 end:过期时间
        if (this.orderList[0].OrderStatus == 1) {
          //付款倒计时
          let end = +new Date(this.orderList[0].PayRemainTime)
          let dateNow = this.dateNow
          if (dateNow < end) {
            const leftTime = parseInt((end - dateNow) / 1000)
            const s = leftTime % 60 //秒
            const m = parseInt(leftTime / 60) //分
            this.time = {
              m: m,
              s: s,
            }
            dateNow += 1000
            this.dateNow = dateNow
          } else {
            clearInterval(this.setTimeInterval)
            this.orderList[0].OrderStatus = 12
            this.orderList[0].OrderStatusName = '交易关闭'
          }
        }
        if (this.orderList[0].OrderStatus == 4 && this.orderList.DeliverType == 2) {
          //确认收货倒计时以小时为单位
          const end = +new Date(this.orderList[0].ReceiptRemainTime)
          let dateNow = this.dateNow
          if (dateNow < end) {
            const leftTime = parseInt((end - dateNow) / 1000)
            const day = parseInt(leftTime / 3600 / 24)
            const hour = parseInt((leftTime / 3600) % 24)
            const minutes = parseInt((leftTime / 60) % 60)
            const seconds = parseInt(leftTime % 60)
            this.daytime = {
              day: day,
              hour: hour,
              min: minutes,
              seconds: seconds,
            }
            dateNow += 1000
            this.dateNow = dateNow
          } else {
            //倒计时结束自动确认收货
            clearInterval(this.setTimeInterval)
            this.orderList[0].OrderStatus = 8
            this.orderList[0].OrderStatusName = '交易完成'
            this.handleModal({ type: 'countdown', id: this.orderId })
          }
        }

        if ((this.orderList[0].OrderStatus == 3 || this.orderList[0].OrderStatus == 2) && this.orderList[0].DeliverType == 1) {
          //确认收货倒计时以小时为单位
          let list = this.orderList
          let dateNow = this.dateNow
          if (list.length == 0) return
          for (const i in list) {
            let order = list[i].OrderDetailSModelList
            for (const j in order) {
              let pickup = order[j].PickUp
              if (pickup != null && pickup.ExpirTime != null) {
                let end = +new Date(this.$common.dateFormat(pickup.ExpirTime, 'yyyy/MM/dd HH:mm:ss'))
                if (dateNow < end) {
                  let leftTime = parseInt((end - dateNow) / 1000)
                  let day = parseInt(leftTime / 3600 / 24)
                  let hour = parseInt((leftTime / 3600) % 24)
                  let minutes = parseInt((leftTime / 60) % 60)
                  let seconds = parseInt(leftTime % 60)
                  pickup.daytime = {
                    day: day,
                    hour: hour,
                    min: minutes,
                    seconds: seconds,
                  } //dateNow += 1000;
                  if (pickup.TimeShowType == 2) {
                    pickup.timeInfo = `提货剩余时间：${day}天${hour}小时${minutes}分${seconds}秒`
                  } else if (pickup.TimeShowType == 1) {
                    //提货开始倒计时
                    pickup.timeInfo = `提货时间未到 （请于${day}天${hour}小时${minutes}分${seconds}秒后提货）`
                  }
                } else {
                  if (pickup.TimeShowType == 2) {
                    pickup.PickUpStatus = 2
                    order.pickUpStatusName = '提货超时'
                  } else if (pickup.TimeShowType == 1) {
                    //提货开始倒计时
                    clearInterval(this.setTimeInterval)
                    this.intervalStarted = false
                    this.dateNow = 0
                    this.orderList = []
                    this.getdata() //重新获取数据
                  }
                }
              }
              order[j].PickUp = Object.assign({}, pickup)
            }
            dateNow += 1000
          }
          if (list.length > 0) {
            this.orderList = list
            this.dateNow = dateNow
          } else {
            this.dataNone = 'display'
          }
        }
      },
      //处理定时器
      handleInterval: function () {
        if (this.intervalStarted) {
          return
        }
        this.intervalStarted = true
        this.timeInterval()
      },
      timeInterval: function () {
        this.setTimeInterval = setInterval(() => {
          this.countdown()
        }, 1000)
      },
      closepal: function () {
        this.isShowpop = false
      },
      sendposter: function () {
        this.selectComponent('#showposter').sendposter()
        this.isShowpop = false
      },
      onShareTimeline: function () {
        return {
          title: this.orderList[0].OrderDetailSModelList[0].ProductName,
        }
      },
      closeCode() {
        this.codeJson.codeHide = true
      },
      hideCodeModal() {
        this.showCodeToast = false
      },
    },
  }
</script>
<style lang="scss" scoped>
  .detail {
    padding-bottom: calc(88rpx + var(--safe-bottom));
    .detail-speed {
      padding: 48rpx 70rpx;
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
            width: 26rpx;
            height: 26rpx;
            border-radius: 20rpx;
            background: #ddd;
            margin: 0 auto;
            i {
              display: none;
            }
          }
          text {
            display: block;
            font-size: 24rpx;
            margin-top: 15rpx;
          }
        }
        &.complete {
          .line {
            background: $theme-color;
          }
          .box {
            .circle {
              background: $theme-color;
              display: flex;
              align-items: center;
              justify-items: center;
              i {
                display: inline-block;
                margin: 0 auto;
                font-size: 16rpx;
                color: #fff;
              }
              // &::after{
              //   display: block;
              //   margin-left: 10rpx;
              //   content: '';
              //   width: 4rpx;
              //   height: 12rpx;
              //   border-color: #fff;
              //   border-style: solid;
              //   border-width: 0 3rpx 3rpx 0;
              //   transform: rotate(45deg);
              // }
            }
            text {
              color: $theme-color;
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
    .detail-address {
      padding: 24rpx 32rpx 32rpx;
      background: #fff;
      border-top: 1rpx #eee solid;
      .user {
        color: #000;
        font-size: 32rpx;
        line-height: 50rpx;
        font-weight: bold;
        margin-bottom: 20rpx;
        .name {
          min-width: 120rpx;
        }
        text {
          flex: 1;
          margin-left: 20rpx;
        }
        .changebtn {
          padding: 0 20rpx;
          line-height: 40rpx;
          border: 2rpx solid rgba(5, 5, 5, 0.1);
          border-radius: 20rpx;
          font-size: 24rpx;
          color: #444;
        }
      }
      .address {
        color: #666;
        font-size: 28rpx;
        line-height: 36rpx;
      }
    }
    .mallList {
      padding: 0 32rpx 20rpx;
      background: #fff;
      margin-top: 16rpx;
      .mallItem {
        margin-bottom: 16rpx;
        .mall-name {
          padding: 24rpx 0;
          font-size: 28rpx;
          color: #444;
          font-weight: bold;
          .uiconfont {
            color: #ddd;
            font-size: 36rpx;
            margin-right: 12rpx;
          }
          .tit {
            max-width: 450rpx;
            color: #999;
          }
          .arrow-r {
            width: 16rpx;
            height: 16rpx;
            border: #999 solid;
            border-width: 1rpx 1rpx 0 0;
            transform: rotate(45deg);
          }
        }
        .item-list {
          padding: 24rpx;
          border-radius: 16rpx;
          .item {
            padding-bottom: 40rpx;
            overflow: hidden;
            .left {
              width: 120rpx;
              height: 120rpx;
              image {
                width: 120rpx;
                height: 120rpx;
                border-radius: 16rpx;
                background: $bg-gray-color;
                margin: 0 auto;
              }
            }

            .right {
              width: 510rpx;
              padding-left: 24rpx;
              .name {
                overflow: hidden;
                white-space: nowrap;
                text-overflow: ellipsis;
                color: #444;
                font-size: 28rpx;
                margin-bottom: 12rpx;
              }

              .info {
                color: #999;
                font-size: 24rpx;
                overflow: hidden;
                white-space: nowrap;
                text-overflow: ellipsis;
              }
              .right-bottom {
                display: flex;
                justify-content: space-between;
                align-items: center;
                margin-top: 24rpx;
                .right-sum {
                  overflow: hidden;
                  white-space: nowrap;
                  text-overflow: ellipsis;
                  font-size: 34rpx;
                  color: #444;
                  font-weight: bold;
                  .oldprice {
                    text-decoration: line-through;
                    color: #999;
                    margin-left: 8rpx;
                    font-size: 24rpx;
                  }
                  .money {
                    font-size: 22rpx;
                  }
                }
                .right-quantity {
                  font-size: 24rpx;
                  color: $gray-300;
                  line-height: 24rpx;
                }
              }
              .fail {
                display: inline-block;
                padding: 0 30rpx;
                background: rgba(247, 106, 73, 0.12);
                line-height: 40rpx;
                font-size: 24rpx;
                color: #f96942;
                font-weight: bold;
                margin-top: 10rpx;
                border-radius: 20rpx;
              }
            }

            .expressstatustips {
              background: #f7f7f8;
              float: left;
              position: relative;
              padding: 12rpx 13rpx;
              margin-top: 10rpx;
              &:before {
                content: '';
                position: absolute;
                top: -20rpx;
                left: 50rpx;
                display: inline-block;
                border: 10rpx solid;
                border-color: transparent transparent #f7f7f8 transparent;
              }
              .f-blue {
                color: #5970a0;
                margin-left: 12rpx;
              }

              &.redbox {
                background: rgba(247, 106, 73, 0.11);
                width: 100%;
                padding: 0 16rpx;
                line-height: 1;
                &:before {
                  border-color: transparent transparent rgba(247, 106, 73, 0.11) transparent;
                }
                .ltime {
                  color: #f76a49;
                  font-weight: bold;
                  border-bottom: 1rpx #e6e6e6 solid;
                  padding: 15rpx 0;
                  display: flex;
                  justify-content: space-between;
                  .pickupedcount {
                    font-size: 20rpx;
                    color: #999999;
                    letter-spacing: 0;
                    text-align: right;
                    line-height: 20rpx;
                  }
                }
                .zaddr {
                  padding: 10rpx 0;
                  display: flex;
                  .quanaddress {
                    background: #040404;
                    border-radius: 4rpx;
                    color: #ffb47a;
                    font-size: 20rpx;
                    line-height: 30rpx;
                    width: 80rpx;
                    height: 30rpx;
                    text-align: center;
                    margin-top: -1rpx;
                    margin-right: 10rpx;
                    white-space: nowrap;
                    padding: 0 10rpx 0 10rpx;
                  }
                  .uiconfont {
                    display: inline-block;
                  }
                }
              }
              &.gray {
                filter: grayscale(100%);
              }
            }
            .pickupsome {
              font-size: 20rpx;
              color: #999999;
              letter-spacing: 0;
              line-height: 20rpx;
              margin: 26rpx 0 0 20rpx;
              position: absolute;
            }
            .buybtn {
              float: right;
              margin-top: 10rpx;
              view {
                border: 1px solid #999;
                border-radius: 200rpx;
                padding: 8rpx 16rpx;
              }
              &::after {
                display: block;
                content: '';
                flex: 1;
              }
              &.redbtn {
                button {
                  min-width: 136rpx;
                  padding: 0 20rpx;
                  background: rgba(247, 106, 73, 0.12);
                  border: none;
                  color: #f96942;
                }
              }
            }
          }
        }
        .order-num {
          padding: 30rpx 10rpx 0;
          border-top: 2rpx solid #e2e2ed;
          font-size: 28rpx;
          color: #444;
          .tit {
            width: 160rpx;
            color: #999;
            // flex: 1;
          }
          .copy {
            margin-left: 20rpx;
            background: #fff;
            line-height: 28rpx;
            border-left: 2rpx solid #ccc;
            font-size: 28rpx;
            color: #5970a0;
            width: 88rpx;
            text-align: center;
          }
        }
        .shiping-mode {
          padding: 0 10rpx 16rpx;
          margin: 14rpx 0 0;
          line-height: 40rpx;
          font-size: 28rpx;
          .type {
            width: 160rpx;
            color: #999;
            // flex: 1;
          }
        }
        .mall-message {
          padding: 40rpx 0 0;
          display: flex;
          line-height: 36rpx;
          font-size: 28rpx;
          .message-info {
            flex: 1;
            margin-left: 20rpx;
            line-height: 36rpx;
          }
        }
      }
    }
    .ftimebox {
      margin: 16rpx 0;
    }

    .ftime {
      padding: 40rpx 32rpx;
      background: #fff;
      font-size: 26rpx;
      color: #444;
      .tit {
        color: #999;
        width: 176rpx;
      }

      .invoice-right {
        position: relative;
        font-size: 28rpx;
        color: #444;
        letter-spacing: 0;
        text-align: right;
        line-height: 28rpx;
        margin-left: 180rpx;
        display: flex;
        align-items: center;
      }
      .arrow-up {
        width: 15rpx;
        height: 15rpx;
        vertical-align: middle;
        border: #999 solid;
        border-width: 2rpx 2rpx 0 0;
        position: relative;
        transform: translateY(-50%) rotate(315deg);
        margin: 25rpx 0 0 10rpx;
      }
      .arrow-down {
        width: 15rpx;
        height: 15rpx;
        vertical-align: middle;
        border: #999 solid;
        border-width: 2rpx 2rpx 0 0;
        transform: translateY(-50%) rotate(135deg);
        position: relative;
        margin: 10rpx 0 0 10rpx;
      }
    }
    .invoice-infobox {
      background: #fff;
      display: flex;
      flex-direction: column;
      padding: 0rpx 0rpx 32rpx 205rpx;
      margin-top: -25rpx;
      .invoice-item {
        padding: 10rpx 0;
        .val {
          width: 104rpx;
        }
      }
    }
    .invoice-detail {
      font-size: 24rpx;
      color: #444;
      letter-spacing: 0;
      line-height: 24rpx;
      margin-left: 32rpx;
      font-weight: bold;
    }
    .invoice-address {
      margin-left: 138rpx;
      width: 380rpx;
      line-height: 30rpx;
    }
    .all-money {
      margin: 0 0 16rpx;
      padding: 24rpx 32rpx;
      background: #fff;
      font-size: 28rpx;
      color: #444;
      line-height: 60rpx;
      .money {
        .tit {
          flex: 1;
          color: #999;
        }
      }
      .freight {
        .tit {
          flex: 1;
          color: #999;
        }
        .val {
          color: #444;
        }
      }
      .payment {
        margin-top: 20rpx;
        border-top: 2rpx #eee solid;
        padding-top: 24rpx;
        &::before {
          display: block;
          content: '';
          flex: 1;
        }
        .tit {
          font-size: 22rpx;
          color: $gray-500;
        }
        .val {
          font-size: 36rpx;
          color: $theme-color;
        }
      }
    }

    .foot-btns {
      padding: 20rpx 10rpx;
      background: #fff;
      position: fixed;
      bottom: 0;
      width: 100%;
      left: 0;
      padding-bottom: calc(20rpx + var(--safe-bottom));
      &.leftflex {
        &::before {
          display: block;
          content: '';
          flex: 0;
        }
      }
      &::before {
        display: block;
        content: '';
        flex: 1;
      }
      .counttime {
        flex: 1;
        color: rgba(155, 152, 152, 0.8);
        font-size: 24rpx;
      }
      .pickewm {
        color: #fff;
        background: linear-gradient(-132deg, #ff9f5a 0%, #fecd56 100%);
        min-width: 160rpx;
        margin-left: 20rpx;
        padding: 0 20rpx;
        border-radius: 28rpx;
        min-width: 160rpx;
        line-height: 64rpx;
        height: 64rpx;
        text-align: center;
        .uiconfont {
          display: inline-block;
          font-size: 24rpx;
          margin-right: 4rpx;
          vertical-align: top;
        }
      }
      button {
        min-width: 160rpx;
        padding: 0 20rpx;
        line-height: 64rpx;
        border-radius: 32rpx;
        font-size: 28rpx;
        margin-left: 20rpx;
        height: 64rpx;
        border: 1rpx solid rgba(5, 5, 5, 0.1);
        &.toev-btn {
          background: rgba(#d6b072, 0.12);
          color: $theme-color;
          border-color: transparent;
        }
      }
      .topay {
        line-height: 64rpx;
        background: rgba(212, 174, 113, 0.12);
        border: none;
        color: $theme-color;
      }
    }
  }

  .depop {
    image {
      display: block;
      width: 320rpx;
      height: 320rpx;
      margin: 20rpx auto;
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
  .striketip {
    display: flex;
    align-items: center;
    padding-bottom: 15rpx;
    position: relative;
    z-index: 6;
    .tag {
      display: inline-block;
      border-radius: 4rpx;
      color: #f76a49;
      text-align: center;
      padding: 3rpx 5rpx 2rpx;
      margin-right: 16rpx;
      position: relative;
      vertical-align: top;
      line-height: 22rpx;
      &:before {
        border: 1rpx solid #f76a49;
        content: '';
        position: absolute;
        top: 0;
        left: 0;
        width: 200%;
        height: 200%;
        transform: scale(0.5);
        transform-origin: 0 0;
        box-sizing: border-box;
        border-radius: 16rpx;
      }
    }
    .countdown {
      color: #999;
      text {
        border: 1rpx #ccc solid;
        border-radius: 8rpx;
        font-weight: bold;
        padding: 0 3rpx;
        margin: 0 6rpx;
        color: #444;
        width: 36rpx;
        display: inline-block;
        text-align: center;
      }
    }
  }
  // .uiconfont {
  //   font-size: 14px;
  // }

  .hbsharepop {
    position: fixed;
    background: #f7f7f7;
    width: 100%;
    transition: bottom ease 0.5s;
    font-size: 32rpx;
    color: #000;
    z-index: 100;
    .bar {
      background: #fff;
      text-align: center;
      padding: 34rpx 0;
      font-size: 32rpx;
    }
    .bar:nth-child(1) {
      border-bottom: 1rpx $border-gray-color solid;
    }
  }
  .quanpop {
    height: 85%;
    .infortitle {
      background: rgba(247, 106, 73, 0.12);
      color: #f76a49;
      font-weight: bold;
      font-size: 24rpx;
      text-align: center;
      height: 64rpx;
      line-height: 64rpx;
    }
    .quanlist {
      background: #ffff;

      padding: 24rpx;
      .quantitle {
        font-size: 28rpx;
        color: #999;
        line-height: 28rpx;
        margin: 24rpx 0 16rpx 0rpx;
      }
    }
    .xkcs {
      margin: 24rpx;
      box-shadow: 0 0 32px 0 rgba(0, 0, 0, 0.06);
      border-radius: 16px;
      .item_disable {
        filter: grayscale(100%);
        opacity: 0.5;
      }
      .xkc {
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding: 24rpx;
        margin-bottom: 16rpx;
        &-lft {
          display: flex;
          align-items: center;
          .img {
            width: 80rpx;
            height: 80rpx;
            border-radius: 16rpx;
            margin-right: 24rpx;
          }
          .lft-rig {
            display: flex;
            flex-direction: column;
            .rig-tp {
              font-size: 28rpx;
              color: #444444;
              margin-bottom: 8rpx;
            }
            .rig-btm {
              font-size: 24rpx;
              color: #999999;
            }
          }
        }
        &-rig {
          .uiconfont {
            font-size: 32rpx;
            color: #666;
            padding: 16rpx;
          }
          .rig-txt {
            font-size: 24rpx;
            color: #999999;
          }
        }
      }
    }
  }
</style>
