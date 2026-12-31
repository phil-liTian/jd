<template>
  <view>
    <mc-head title="礼品详情"></mc-head>
    <view v-if="giftInfo != null">
      <view class="intgr-des pagebottom190" :style="wrapStyle">
        <!--基本信息-->
        <!-- <view class="intgr-img">
      <image src="{{giftInfo.p}}" mode="aspectFill"></image> -->
        <view class="intgr-banner" v-if="picList.length > 0" :style="'visibility:' + (isShowPics ? 'visible' : 'hidden')">
          <!-- <image src="{{giftInfo.p}}" mode="aspectFill"></image> -->
          <swiper :indicator-dots="false" :autoplay="autoplay" :circular="true" :interval="interval" @change="swiperChange" :style="'height:' + picList[currentSwiper].height + 'rpx;transition:height 0.6s;'">
            <block v-for="(item, index) in picList" :key="index">
              <swiper-item class="swiper-item">
                <image class="slide-image" :src="item.src" @load="handloadImage" :data-index="index" :style="'width:' + item.width + 'rpx;height: ' + item.height + 'rpx;'"></image>
              </swiper-item>
            </block>
          </swiper>
          <view class="tips" v-if="picList.length > 1">
            <text>{{ currentSwiper + 1 }}/{{ picList.length }}</text>
          </view>
          <!--倒计时-->
          <view :class="'tag3 ' + (dateNow < giftInfo.startTime ? '' : 'end')" v-if="dateNow < giftInfo.endTime && giftInfo.IsShowCountdown">
            <view class="span" v-if="dateNow < giftInfo.startTime">距离开始时间</view>
            <view class="span" v-else>距离结束时间</view>
            <view class="span flex" v-if="dateNow < giftInfo.startTime && giftInfo.day <= 0"><text class="yellow">{{ giftInfo.time.hour }}</text> : <text class="yellow">{{ giftInfo.time.minute }}</text> : <text class="yellow">{{ giftInfo.time.second }}</text></view>
            <view class="span flex" v-if="dateNow >= giftInfo.startTime && giftInfo.endday <= 0"><text class="lar">{{ giftInfo.time.hour }}</text> : <text class="lar">{{ giftInfo.time.minute }}</text> : <text class="lar">{{ giftInfo.time.second }}</text></view>
            <view class="span" v-if="dateNow < giftInfo.startTime && giftInfo.day > 0"><text class="yellow">{{ giftInfo.day }}</text><text class="lar">天</text></view>
            <view class="span" v-if="dateNow >= giftInfo.startTime && giftInfo.endday > 0"><text class="lar">{{ giftInfo.endday }}</text><text class="lar">天</text></view>
          </view>
        </view>
        <view class="intgr-box">
          <view class="tit dis_flex">
            <view class="name font18 box_flex">{{ giftInfo.n }}</view>
            <mc-share :isShow="beginShare" btntype="2" :shareDataGlobal="shareData" ref="sharePop" v-if="isShare">
              <view hover-class="none" class="sharebar">
                <view class="uiconfont uicon-share"></view>
                <text>分享</text>
              </view>
            </mc-share>
          </view>
          <view class="dis_flex">
            <text class="rfd-tag fc_default" v-if="giftInfo.RefundInfo && giftInfo.RefundInfo.IsAnyTimeRefund">随意退</text>
            <text class="rfd-tag fc_default" v-if="giftInfo.RefundInfo && giftInfo.RefundInfo.IsExpireAutoRefund">过期自动退</text>
            <text class="price f_color999 box_flex">{{ giftInfo.MarketPrice != null ? '市场参考价 ￥' + giftInfo.MarketPrice : ' ' }}</text>
            <text class="soldnum" v-if="!giftInfo.IsNotShowSellStock"
              >已售出 <text class="fc_default num">{{ giftInfo.ec }}</text> 件</text
            >
          </view>
        </view>
        <view class="mart10 membGrde font16" v-if="memberRight" @tap="showInvalidCardGrade"
          >会员专享
          <view class="grde-text"
            >查看会员等级
            <text class="arrow-r" style="display: inline-block"></text>
          </view>
        </view>
        <!--券-->
        <view class="acbox mart10" v-if="giftInfo.ExpressType != 1 && giftInfo.CRMGiftNoCoupon == 0">
          <view class="tit font16">兑换物品</view>
          <mc-quan ref="mcquan" :customQuanData="customQuanData"></mc-quan>
        </view>
        <!--物品详情-->
        <view class="intgr-det">
          <view class="tit font16">物品详情</view>
          <view class="xheditorReset">
            <mc-richtext :text="giftInfo.ct != '' ? giftInfo.ct : '暂无'" class="richcon"></mc-richtext>
          </view>
        </view>
        <!--使用规则-->
        <view class="intgr-info">
          <view class="tit font16">使用规则</view>
          <view class="xheditorReset">
            <mc-richtext :text="giftInfo.desc != '' ? giftInfo.desc : '暂无'" class="richcon"></mc-richtext>
          </view>
        </view>
      </view>

      <!--立即兑换-->
      <view v-if="giftInfo.ShowVipTips" class="vipenter" @tap="gotoPage" :data-url="discountData[0].url">
        <view>
          <view class="vipicon"></view>
          <text class="fc_default">{{ discountData[0].Bonus }}</text>
          <text>{{ giftInfo.cn }}{{ giftInfo.PayType == 1 ? '+' : '' }}</text>
          <text v-if="giftInfo.PayType == 1">{{ discountData[0].Price }}</text>
          <text>{{ giftInfo.PayType == 1 ? '元' : '' }}</text>
        </view>
        <text>开通{{ showName }}享超值优惠></text>
      </view>
      <view class="pay-footer dis_flex">
        <view class="vipicon" v-if="nowSelectDiscountData.IsVipCard"></view>
        <view class="fc_default ellipsis" v-if="!nowSelectDiscountData.IsVipCard" style="max-width: 8em">{{ nowSelectDiscountData.Name }}</view>
        <!--显示vip会员-->
        <view class="vipicon dis_none"></view>
        <view class="payinner dis_flex" catchtouchmove="true">
          <view class="pay-inner-pirc" @tap="levelpop">
            <text class="fc_default" v-if="giftInfo.PayType == 0 || nowSelectDiscountData.BonusOrg > 0">{{ nowSelectDiscountData.Bonus }}</text>
            <text v-if="giftInfo.PayType == 0 || nowSelectDiscountData.BonusOrg > 0">{{ giftInfo.cn }}</text
            ><text>{{ giftInfo.PayType == 1 && nowSelectDiscountData.BonusOrg > 0 ? '+' : '' }}</text>
            <text class="fc_default" v-if="giftInfo.PayType == 1">{{ nowSelectDiscountData.Price }}</text>
            <text>{{ giftInfo.PayType == 1 ? '元' : '' }}</text>
            <view class="marketprice" v-if="giftInfo.MarketPrice">{{ giftInfo.MarketPrice }}元</view>
            <view v-if="discountData.length > 1" :class="'arrow-r ' + (isLevel ? 'transt' : 'transb')"></view>
          </view>
          <button class="bgDefa-corFF font14" v-if="giftInfo.gds == 1" @tap="gotoExchange">立即兑换</button>
          <button :class="'bgDefa-corFF font14 goodisget ' + (isArrivalNotice ? 'disabled' : '')" @tap="arrivalNotice" v-else-if="giftInfo.gds == 3 && giftInfo.ian" data-ia="1">到货通知</button>
          <button class="bgDefa-corFF font14 disabled" v-else-if="giftInfo.gds == 3">已售罄</button>
          <button :class="'bgDefa-corFF font14 goodnotget ' + (isArrivalNotice ? 'disabled' : '')" @tap="arrivalNotice" v-else-if="giftInfo.gds == 5" data-ia="0">取消通知</button>
          <button class="bgDefa-corFF font14 disabled" v-else-if="giftInfo.gds == 2">暂未开始</button>
          <button class="bgDefa-corFF font14 disabled" v-else-if="giftInfo.gds == 6">已结束</button>
          <button class="bgDefa-corFF font14 disabled" v-else-if="giftInfo.gds == 4">购买次数不足</button>
          <button class="bgDefa-corFF font14" v-else @tap="gotoExchange">立即兑换</button>
        </view>
      </view>
    </view>

    <!--弹框-->
    <view :class="'popmask ' + (isLevel ? 'dis_block' : 'dis_none')" @tap="popmask"></view>
    <view :class="'poplevel ' + (isLevel ? 'dis_block animated fadeInUp' : 'dis_none')" catchtouchmove="true">
      <view class="tit">会员优惠</view>
      <scroll-view scroll-y class="con">
        <view v-for="(item, index) in discountData" :key="index" class="bar dis_flex">
          <view class="box_flex" @tap="chooseItem" :data-itemdata="index">
            <text class="levelname">{{ item.Name }}</text>
            <block v-if="item.ischoosed">
              <text class="f-bold f-green">已选</text>
            </block>
            <block v-if="!item.IsOpen && item.IsVipCard">
              <text class="f-bold fc_default" @tap="gotoPage" :data-url="item.url">去开通></text>
            </block>
            <block v-if="!item.IsOpen && !item.IsVipCard">
              <text>（不可用）</text>
            </block>
            <!-- <text class="f-bold fc_default">选择此等级</text> -->
          </view>
          <block v-if="item.IsVipCard">
            <text class="fc_default" v-if="giftInfo.PayType == 0 || item.BonusOrg > 0">{{ item.Bonus }}</text>
            <text class="fc_default" v-if="giftInfo.PayType == 0 || item.BonusOrg > 0">{{ giftInfo.cn }}</text
            ><text>{{ giftInfo.PayType == 1 && item.BonusOrg > 0 ? '+' : '' }}</text>
            <text class="fc_default" v-if="giftInfo.PayType == 1">{{ item.Price }}</text>
            <text class="fc_default">{{ giftInfo.PayType == 1 ? '元' : '' }}</text>
          </block>
          <block v-else>
            <text v-if="giftInfo.PayType == 0 || item.BonusOrg > 0">{{ item.Bonus }}</text>
            <text v-if="giftInfo.PayType == 0 || item.BonusOrg > 0">{{ giftInfo.cn }}</text
            ><text>{{ giftInfo.PayType == 1 && item.BonusOrg > 0 ? '+' : '' }}</text>
            <text v-if="giftInfo.PayType == 1">{{ item.Price }}</text>
            <text>{{ giftInfo.PayType == 1 ? '元' : '' }}</text>
          </block>
        </view>
      </scroll-view>
    </view>

    <!-- 会员专享弹框 -->

    <mc-modal ref="mcModalTips">
      <view class="pad10">
        <view class="taC font16 f_color999">{{ modal.mallCardType }}</view>
        <view class="taC fc_default mart10 font16" v-if="modal.isNeedVIPCard">本活动仅限{{ modal.vipCardName }}可参加</view>
      </view>
    </mc-modal>
    <!-- 通知/取消到货 -->

    <mc-modal ref="mcModalTips2">
      <view class="pad10">
        <view class="taC font14">{{ modal.content }}</view>
      </view>
    </mc-modal>

    <!-- 开卡 -->

    <mc-modal ref="mcModalTips3">
      <view class="pad10">
        <view class="taC font14">{{ modal.content }}</view>
      </view>
    </mc-modal>
    <!-- 刷新重试 -->

    <mc-modal ref="mcModalTips4">
      <view class="pad10">
        <view class="taC font14">{{ modal.content }}</view>
      </view>
    </mc-modal>
    <!-- 客服台礼品 -->

    <mc-modal ref="mcModalService"></mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        giftInfo: '',
        //礼品详情数据
        currentSwiper: 0,
        autoplay: true,
        //是否自动切换
        interval: 2000,
        //切换间隔
        picList: [],
        cards: null,
        step: 1,
        coinName: '积分',
        memberRight: false, //是否会员专享
        modal: {},
        //弹框的数据
        ispopshow: true,
        //是否显示弹框true表示不显示
        // isShowDiscountMcComfirm: false,
        hideDiscountMcConModel: false,
        customdata: '',
        isArrivalNotice: false,
        //返回弹框
        isRefreshComfirm: false,
        //开卡弹框
        customQuanData: {},
        //券组件数据
        isLevel: false,
        //优惠列表弹框
        memerPlusData: {},
        //付费会员包含名字是否是付费会员等
        discountData: [
          {
            Bonus: [],
            Price: '',
            url: '',
          },
        ],
        //等级优惠
        goPayVIP: '',
        //付费会员页面
        nowSelectDiscountData: {
          IsVipCard: false,
          Name: '',
          Bonus: '',
          BonusOrg: 0,
          Price: '',
        },
        //选中的优惠
        showName: '',
        posterdata: {},
        null: '',
        signid: '',
        jifen: '',
        mallCard: '',
        ia: '',
        beginShare: false,
        isShowPics: false,
        isShare: false,
        // 到货提醒微信订阅消息模板（mixin 会自动拉取 template）
        subscribeMessageConfig: [
          {
            msgkey: 801,
            template: null,
          },
        ],
        checkToken: '', // 记录进入页面时的登录态，兑换前校验是否变更
        dateNow: 0, // 服务器当前时间
        timeDiff: 0, // 服务器当前时间与手机当前时间差
        intervalStarted: false, // 定时器是否开启
        setTimeInterval: '', // 倒计时定时器
      }
    },
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'ext', 'appId', 'uid']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const { gid } = this.$Route.query
      this.signid = gid
      this.coinName = this.jifen
      this.goPayVIP = '/v/user/payvip/order/'
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.giftInfo = ''
      this.picList = []
      this.currentSwiper = 0
      this.getGiftInfoDetail()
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

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      this.$refs.sharePop.closepal()
      return this.shareData
    },
    methods: {
      handleEvent: function (e) {
        if (e === 'cancelRefreshfunction') {
          this.cancelRefreshfunction()
        } else if (e === 'confirmRefreshfunction') {
          this.confirmRefreshfunction()
        } else if (e === 'returnfunction') {
          this.returnfunction()
        } else if (e === 'refreshfunction') {
          this.refreshfunction()
        }
      },
      showModalTips() {
        const title = this.modal.title
        this.$showModal({
          name: 'mcModalTips',
          title,
          showCancel: false,
          success: (res) => {
            if (res.confirm) {
              this.hideDiscountMcConModelFun()
            }
          },
        })
      },
      showModalTips2() {
        const title = this.modal.title
        this.$showModal({
          name: 'mcModalTips2',
          title,
          success: (res) => {
            if (res.confirm) {
              this.hideGoodsModel()
            } else {
              this.CancelGoodsModal()
            }
          },
        })
      },
      showModalTips3() {
        const title = this.modal.title
        this.$showModal({
          name: 'mcModalTips3',
          showCancel: false,
          title,
          success: (res) => {
            if (res.confirm) {
              this.confirmNotVipfunction()
            }
          },
        })
      },
      showModalTips4() {
        const title = this.modal.title
        const confirmText = this.modal.confirmText
        const cancelText = this.modal.cancelText
        this.$showModal({
          name: 'mcModalTips4',
          showCancel: false,
          title,
          confirmText,
          cancelText,
          success: (res) => {
            if (res.confirm) {
              this.handleEvent(this.modal.confirm)
            } else {
              this.handleEvent(this.modal.cancel)
            }
          },
        })
      },
      //优惠列表弹框
      levelpop: function () {
        if (this.discountData.length > 1) {
          this.isLevel = !this.isLevel
        }
      },
      popmask: function () {
        this.isLevel = false
      },
      /**
       * 处理头图轮播图的加载
       */
      handloadImage(e) {
        const { height, width } = e.detail
        const { index } = e.currentTarget.dataset
        this.$set(this.picList[index], 'width', 750)
        this.$set(this.picList[index], 'height', height * (750 / width))
        this.isShowPics = true
      },
      onShareTimeline: function () {
        return {
          title: this.shareData.title,
          query: 'gid=' + this.signid + '&changeMid=' + this.mid + '&pageUrl=' + this.pageUrl,
        }
      },

      /**
       * 获取礼品详情
       */
      async getGiftInfoDetail() {
        this.checkToken = this.$common.getAuthToken()
        var postData = {
          mid: this.mid,
          gid: this.signid,
          m: this.$common.getUid(),
        }
        uni.showLoading({
          title: '',
          mask: true,
        })
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GetGiftInfoDetail',
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          uni.hideLoading()
          const giftInfo = res.d //新版礼品详情，头图可以轮播
          this.Sa = {
            ...this.Sa,
            id: giftInfo.id,
          }
          var photos = []
          let posterGoodsImg = giftInfo.p

          if (giftInfo.Photos && giftInfo.Photos.length > 0) {
            posterGoodsImg = giftInfo.Photos[0]
            giftInfo.Photos.map((item) => {
              photos.push({
                src: this.$common.formatImgUrl(item, 750, 0, 3, 100),
              })
            })
          } else {
            photos.push({
              src: this.$common.formatImgUrl(giftInfo.p, 750, 0, 3, 100),
            })
          }
          this.picList = photos
          this.interval = giftInfo.WheelPlantingRate <= 0 ? 5000 : giftInfo.WheelPlantingRate * 1000
          this.autoplay = giftInfo.IsWheelPlanting
          //giftInfo.p = this.$common.formatImgUrl(giftInfo.p, 750, 320, 4);

          const coinName = res.d.cn
          const memberCount = giftInfo.mtl.length
          let memberRight = false

          if (memberCount > 0 || giftInfo.IsNeedVIPCard) {
            memberRight = true
          }

          if (giftInfo.CouponList && giftInfo.CouponList.length > 0) {
            const quanList = giftInfo.CouponList.map((item) => {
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

          giftInfo.DiscountPrice.Name = this.$common.isNullOrEmpty(giftInfo.DiscountPrice.Name) ? '' : giftInfo.DiscountPrice.Name
          giftInfo.DiscountPrice.BonusOrg = giftInfo.DiscountPrice.Bonus
          giftInfo.DiscountPrice.Bonus = this.$common.numSeparateFormat(giftInfo.DiscountPrice.Bonus)
          giftInfo.DiscountPrice.PriceOrg = giftInfo.DiscountPrice.Price
          giftInfo.DiscountPrice.Price = this.$common.numSeparateFormat(giftInfo.DiscountPrice.Price)

          if (!this.$common.isNullOrEmpty(giftInfo.MarketPrice)) {
            giftInfo.MarketPrice = this.$common.numSeparateFormat(giftInfo.MarketPrice)
          }

          if (giftInfo.DiscountPrices != null) {
            var data = giftInfo.DiscountPrices

            for (var i in data) {
              if (data[i].ID === giftInfo.DiscountPrice.ID) {
                data[i].ischoosed = true
              } else {
                data[i].ischoosed = false
              }

              data[i].url = this.goPayVIP + '?paymemberID=' + data[i].ID
              data[i].BonusOrg = data[i].Bonus
              data[i].Bonus = this.$common.numSeparateFormat(data[i].Bonus)
              data[i].PriceOrg = data[i].Price
              data[i].Price = this.$common.numSeparateFormat(data[i].Price)
            }

            var showName = data.length > 0 ? this.dealName(data[0].Name) : ''

            this.discountData = data
            this.showName = showName
          }
          if(!giftInfo.IsShare) {
            uni.hideShareMenu()
          }
          const miniurl = '/' + this.mid + '/gift/det?gid=' + this.signid
          this.isShare = giftInfo.IsShare
          // 倒计时相关时间计算
          giftInfo.startTime = new Date(giftInfo.ExchangeStartTime.replace(/-/g, '/')).getTime()
          giftInfo.endTime = new Date(giftInfo.ExchangeEndTime.replace(/-/g, '/')).getTime()
          const dateNow = new Date(giftInfo.CurrentTime.replace(/-/g, '/')).getTime()
          const timeDiff = Date.now() - dateNow
          // 预置响应式字段，供 countDown 更新
          giftInfo.time = { hour: '00', minute: '00', second: '00' }
          giftInfo.day = 0
          giftInfo.endday = 0
          this.giftInfo = giftInfo
          this.dateNow = dateNow
          this.timeDiff = timeDiff
          this.coinName = coinName
          this.memberRight = memberRight

          // 动态设置分享数据
          const shareData = {
            title: giftInfo.n,
            imageUrl: this.$common.formatImgUrl(giftInfo.p, 500, 400, 1, 100, 'jpg'),
            Content: '',
          }
          if (res.d.ShareContent != null && !this.$common.isNullOrEmpty(res.d.ShareContent.Title)) {
            shareData.title = res.d.ShareContent.Title
          }
          if (res.d.ShareContent != null && !this.$common.isNullOrEmpty(res.d.ShareContent.Photo)) {
            shareData.imageUrl = res.d.ShareContent.Photo // this.$common.formatImgUrl(res.d.ShareContent.Photo, 300, 240, 1, 100, "_raw")
            posterGoodsImg = res.d.ShareContent.Photo // 海报主图优先用分享配置图
          }
          if (res.d.ShareContent != null && !this.$common.isNullOrEmpty(res.d.ShareContent.Content)) {
            shareData.Content = res.d.ShareContent.Content
          }
          this.shareData = Object.assign({}, this.shareData, shareData)
          console.log('shareData', this.shareData)
          this.cards = giftInfo.mtl
          this.nowSelectDiscountData = giftInfo.DiscountPrice
          this.posterdata = {
            Bonus: giftInfo.DiscountPrice.Bonus,
            SkuPrice: giftInfo.DiscountPrice.Price,
            MarketPrice: giftInfo.MarketPrice,
            shareTitle: shareData.title,
            //商品名称
            goodsImg: this.$common.formatImgUrl(posterGoodsImg, 750, 750, 4, 80, 'jpg'),
            //商品图片
            miniQrcode: `${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCode?appId=` + this.appId + '&path=' + encodeURIComponent(miniurl) + '&mallId=' + this.mid, //分享链接地址
          }

          if (giftInfo.IsShowCountdown) {
            this.handleInterval()
          }
          if (this.$common.getAuthToken()) {
            this.getMallCard()
          }
        } else {
          uni.hideLoading()
          if (res.m === 320) {
            const pageUrl = this.pageUrl
            this.$common.goAuthPage({ url: pageUrl })
            return
          }
          // 客服台礼品：提示后返回上一页
          if (res.m === -1000) {
            this.$showModal({
              name: 'mcModalService',
              title: res.e,
              showCancel: false,
              confirmText: '知道了',
              success: (r) => {
                if (r.confirm) {
                  uni.navigateBack({ delta: 1 })
                }
              },
            })
            return
          }
          this.$common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
        }
      },
      // 付费会员名字处理
      dealName: function (name) {
        if (!this.$common.isNullOrEmpty(name)) {
          name = name.substring(0, name.indexOf('('))
        }

        return name
      },
      // },

      /**
       * 选中某一行优惠
       */
      chooseItem: function (e) {
        var itemindex = e.currentTarget.dataset.itemdata
        var choosedata = this.discountData[itemindex] // choosedata.Name = this.dealName(choosedata.Name);

        if (choosedata.IsOpen) {
          this.discountData.forEach((item) => {
            if (choosedata.ID === item.ID) {
              item.ischoosed = true
            } else {
              item.ischoosed = false
            }
          })
          this.nowSelectDiscountData = choosedata
          this.isLevel = false
          this.posterdata.Bonus = choosedata.Bonus
          this.posterdata.SkuPrice = choosedata.Price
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

          this.mallCard = res.d

          this.checkCardGrade()
        } else {
          uni.hideLoading()

          this.mallCard = res.d

          if (res.m === -909) {
            // 超时
            const modal_info = {
              title: '系统服务繁忙',
              content: this.ext.jifen + '兑换服务繁忙（CRM），请稍后重试',
              cancel: 'returnfunction',
              confirm: 'refreshfunction',
              confirmText: '点击重试',
              cancelText: '返回',
            }
            this.modal = Object.assign({}, this.modal, modal_info)
            this.showModalTips4()
          } else if (res.e === '未开通线上会员卡或已冻结') {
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
        this.modal = Object.assign({}, this.modal, modal_info)
        this.showModalTips3()
      },

      /**
       * 等级不够的提示
       */
      showInvalidCardGrade: function () {
        var modalData = {}
        let mtlStr = ''
        if (this.giftInfo.mtl.length > 0) {
          this.giftInfo.mtl.forEach(function (item, index, array) {
            mtlStr += item.Name + ','
          })
          mtlStr = mtlStr.substr(0, mtlStr.length - 1)
          modalData.mallCardType = mtlStr
        }

        modalData.isNeedVIPCard = this.giftInfo.IsNeedVIPCard

        if (this.giftInfo.IsNeedVIPCard) {
          modalData.vipCardName = this.giftInfo.VipCardName
        }

        modalData.title = '以下卡等级可购买'
        this.modal = Object.assign({}, this.modal, modalData)
        this.showModalTips()
      },

      /**
       * 到货通知和取消到货通知
       */
      arrivalNotice(evet) {
        this.$common.throttle(() => {
          if (this.isArrivalNotice) {
            return
          }
          if (!this.$common.getAuthToken()) {
            const pageUrl = this.pageUrl
            this.$common.goAuthPage({ url: pageUrl })
          }

          const ia = evet.currentTarget.dataset.ia
          const modal_info = {
            ia: evet.currentTarget.dataset.ia,
            gds: ia == 1 ? 5 : 3,
            title: ia == 1 ? '到货通知' : '取消到货通知',
            content: ia == 1 ? '该礼品到货时，我们会第一时间推送消息给您。' : '您确定取消到货通知？取消后，礼品到货时将不会推送消息给您。',
            msg: ia == 1 ? '设置成功' : '已取消到货通知',
          }
          this.ia = evet.currentTarget.dataset.ia
          this.modal = Object.assign({}, this.modal, modal_info)
          this.isArrivalNotice = true
          this.showModalTips2()
        })()
      },
      CancelGoodsModal: function () {
        this.$common.throttle(() => {
          this.$hideModal({ name: 'mcModalTips2' })
          this.isArrivalNotice = false
        })()
      },
      hideGoodsModel: function () {
        this.$common.throttle(() => {
          const ia = this.ia
          this.$hideModal({ name: 'mcModalTips2' })
          this.doArrivalNotice(ia, () => {
            const giftInfo = this.giftInfo
            giftInfo.gds = this.modal.gds
            this.giftInfo = giftInfo
            this.isArrivalNotice = false
            this.$common.showToast(this.modal.msg)
          })
        })()
      },

      /**
       * 更改到货通知的数据
       */
      async doArrivalNotice(ia, callback) {
        const postData = {
          mid: this.mid,
          gid: this.signid,
          m: this.$common.getUid(),
          ia: parseInt(ia),
        }
        // 到货通知（ia==1）需拉起微信订阅消息并回传 AuthApplyId
        if (parseInt(ia) === 1) {
          const { applyId } = await this.$common.requestSubscribeMessage({
            subscribeMessageConfig: this.subscribeMessageConfig,
            msgkey: 801,
          })
          postData.AuthApplyId = applyId
        }
        const res = await this.$axios({
          url: 'api/gift/giftmanager/ArrivalNotice',
          data: postData,
        })
        if (res) {
          callback()
        } else {
          const modal_info = {
            title: '提示',
            content: typeof res.e === 'undefined' ? '网络异常,请重试' : res.e,
            cancel: 'cancelRefreshfunction',
            confirm: 'confirmRefreshfunction',
            confirmText: '重新加载',
            cancelText: '取消',
          }

          this.modal = Object.assign({}, this.modal, modal_info)
          this.showModalTips4()
        }
      },

      /**
       * 检查卡等级
       */
      checkCardGrade: function () {
        let canExchange = false
        canExchange = this.checkVipCard() // if (canExchange) {

        return canExchange
      },
      checkVipCard: function () {
        const canExchange = this.giftInfo.CanExchange //this.data.giftInfo.IsNeedVIPCard && !this.data.giftInfo.UserIsVipCard;

        if (!canExchange) {
          this.showInvalidCardGrade()
        }

        return canExchange
      },
      async checkForExchangeGift() {
        return new Promise(async (resolve, rejected) => {
          const postData = {
            MallID: this.mid, //商场ID
            GID: this.signid, //礼品ID
            UID: this.uid, //用户ID
          }
          const res = await this.$axios({
            url: 'api/gift/giftmanager/CheckForExchangeGift',
            data: postData,
          })

          if (res.m == 1) {
            const m = res.m
            resolve({ m })
          } else {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            try {
              rejected(res)
            } catch (res) {
              console.log(res + 'ressssss')
            }
          }
        })
      },
      /**
       * 自己兑换
       */
      gotoExchange: function () {
        if (!this.$common.getAuthToken() || this.checkToken != this.$common.getAuthToken()) {
          const pageUrl = this.pageUrl
          console.log('pageUrl' + pageUrl)
          const gid = this.signid
          this.$common.goAuthPage({ url: pageUrl, query: { gid } })
          return
        } //检查卡等级
        if (!this.checkCardGrade()) return false

        if (!this.giftInfo.NewPeopleCanBuy) {
          this.$common.showToast('抱歉，本礼品仅限新注册会员可购买')
          return
        } // 积分

        // 直接跳转至兑换页面
        this.checkForExchangeGift().then((res) => {
          if (res.m == 1) {
            var url = '/v/marketing/gift/confirm?gid=' + this.signid

            if (this.nowSelectDiscountData.DiscountID != 0 && !this.$common.isNullOrEmpty(this.nowSelectDiscountData.DiscountID)) {
              url += '&did=' + this.nowSelectDiscountData.DiscountID
            }

            // this.$common.goRoutePage(url, 'navigateTo', false, true)
            this.$common.goRoutePage({ url })
          }
        })

        return false
      },
      confirm: function () {
        this.ispopshow = true
      },
      hideDiscountMcConModelFun: function () {
        this.$hideModal({ name: 'mcModalTips' })
      },
      returnfunction: function () {
        this.$common.throttle(() => {
          this.$hideModal({ name: 'mcModalTips4' })
          this.$common.goRoutePage({ url: '/v/marketing/gift/index' })
        })()
      },
      refreshfunction: function () {
        this.$common.throttle(() => {
          this.$hideModal({ name: 'mcModalTips4' })
          this.giftInfo = ''
          this.picList = []
          this.currentSwiper = 0
          this.getGiftInfoDetail()
        })()
      },
      confirmNotVipfunction: function () {
        this.$common.throttle(() => {
          this.$hideModal({ name: 'mcModalTips3' })
          this.$common.goRoutePage({
            url: '/v/user/obc/index',
            query: { redirectUrl: this.pageUrl },
          })
        })()
      },
      cancelRefreshfunction: function () {
        this.$common.throttle(() => {
          this.isRefreshComfirm = false
          this.isArrivalNotice = false
        })()
      },
      confirmRefreshfunction: function () {
        this.$common.throttle(() => {
          this.isRefreshComfirm = false
          this.isArrivalNotice = false
          this.giftInfo = ''
          this.picList = []
          this.currentSwiper = 0
          this.getGiftInfoDetail()
        })()
      },
      //  banner切换
      swiperChange: function (e) {
        this.currentSwiper = e.detail.current
      },
      // 处理定时器
      handleInterval: function () {
        if (!this.giftInfo) {
          return
        }
        if (this.intervalStarted) {
          return
        }
        this.intervalStarted = true
        this.timeInterval()
      },
      timeInterval: function () {
        const self = this
        this.setTimeInterval = setInterval(function () {
          self.countDown()
        }, 1000)
      },
      wen: function (leftTime) {
        const s = leftTime % 60
        const m = parseInt((leftTime / 60) % 60)
        const h = parseInt((leftTime / 3600) % 24)

        const ss = s < 10 ? '0' + s : s
        const mm = m < 10 ? '0' + m : m
        const hh = h < 10 ? '0' + h : h

        return {
          hour: hh,
          minute: mm,
          second: ss,
        }
      },
      countDown: function () {
        const giftInfo = this.giftInfo
        let dateNow = this.dateNow
        if (!giftInfo) return
        if (dateNow < giftInfo.startTime) {
          // 未开始
          const leftTime = parseInt((giftInfo.startTime - dateNow) / 1000)
          const day = parseInt(leftTime / 3600 / 24)
          if (day == 0) {
            // 开始倒计时
            giftInfo.time = this.wen(leftTime)
          }
          giftInfo.day = day
        } else if (dateNow < giftInfo.endTime) {
          // 进行中
          const endTime = parseInt((giftInfo.endTime - dateNow) / 1000)
          const endday = parseInt(endTime / 3600 / 24)
          if (endday == 0) {
            // 开始倒计时
            giftInfo.time = this.wen(endTime)
          }
          giftInfo.endday = endday
        }
        dateNow += 1000
        this.dateNow = dateNow
      },
    },
  }
</script>
<style scoped lang="scss">
  @import './assets/css/_gift.scss';
  page {
    background: #f4f4f4;
  }
  .intgr-img image {
    height: 320rpx;
  }
  .goodisget.disabled {
    background-image: $btn-bg !important;
  }
  .goodnotget.disabled {
    background: $bg-gray-color !important;
  }
  .pagebottom190 {
    padding-bottom: 190rpx;
  }
  .intgr-banner {
    background: #fff;
    position: relative;

    swiper {
      .swiper-item {
        .slide-image {
          width: 0rpx;
          height: 0rpx;
        }
      }
    }

    .tips {
      width: 72rpx;
      height: 40rpx;
      position: absolute;
      right: 32rpx;
      bottom: 32rpx;
      background: rgba(0, 0, 0, 0.2);
      border-radius: 20rpx 4rpx 20rpx 4rpx;
      text-align: center;
      line-height: 40rpx;
      text {
        font-size: 22rpx;
        color: #fff;
      }
    }
  }
  .tag3 {
    position: absolute;
    top: 16rpx;
    left: 16rpx;
    font-size: 24rpx;
    color: #fff;
    background: rgba(0, 0, 0, 0.5);
    padding: 8rpx 15rpx;
    border-radius: 10rpx;
    text-align: center;
    &::after {
      content: '';
      width: 0;
      height: 0;
      border-top: 16rpx solid rgba(0, 0, 0, 0.5);
      border-left: 16rpx solid transparent;
      display: inline-block;
      position: absolute;
      bottom: -16rpx;
      left: 16rpx;
    }
    &.end {
      background: #f5a623;
      &::after {
        border-top-color: #f5a623;
      }
    }
    .span {
      font-size: 20rpx;
      color: #fff;
      font-weight: 400;
      margin-bottom: 5rpx;
      &.flex {
        display: flex;
        justify-content: space-evenly;
      }
      .yellow {
        font-size: 26rpx;
        color: #f5a623;
        font-weight: 600;
      }
      .lar {
        font-size: 26rpx;
        font-weight: 600;
      }
    }
  }
  .vipenter {
    position: fixed;
    z-index: 20;
    left: 0;
    right: 0;
    background: #fff7d6;
    padding: 18rpx 32rpx;
    display: flex;
    justify-content: space-between;
    color: #c8924b;
    bottom: calc(109rpx + var(--safe-bottom));
    .vipicon {
      margin-top: 0;
    }
  }
  .payinner .transt,
  .payinner .transb {
    display: inline-block;
    transform: rotate(-45deg);
    width: 16rpx;
    height: 16rpx;
    margin-top: 4rpx;
    margin-left: 16rpx;
    border-color: #999;
    vertical-align: middle;
  }
  .payinner .transb {
    transform: rotate(135deg);
    margin-top: -10rpx;
    vertical-align: middle;
  }
  .popmask {
    position: fixed;
    top: 0;
    bottom: 0;
    width: 100%;
    background: rgba(0, 0, 0, 0);
  }
  .poplevel {
    position: fixed;
    z-index: 30;
    left: 0;
    right: 0;
    background-color: #fff;
    padding: 0 32rpx;
    box-shadow: 0 0 20rpx 5rpx rgba(0, 0, 0, 0.1);
    bottom: calc(109rpx + var(--safe-bottom));

    .Sicon-checker {
      margin-top: -8rpx;
    }
    .Sicon-checker:before {
      font-size: 22rpx;
      color: #45bb44;
      margin: 0 6rpx 0 10rpx;
      vertical-align: middle;
    }
    .tit {
      color: #444;
      font-size: 28rpx;
      font-weight: bold;
      text-align: center;
      padding: 26rpx 0;
    }
    .con {
      color: #999;
      padding: 10rpx 0;
      max-height: 300rpx;
      overflow-y: scroll;
      .bar {
        margin-bottom: 38rpx;
        .levelname {
          font-size: 28rpx;
        }
      }
    }
  }
  .f-bold {
    font-weight: bold;
  }

  @keyframes fadeInUp {
    0% {
      transform: translate3d(0, 100%, 0);
    }
    to {
      transform: translateZ(0);
    }
  }
  .fadeInUp {
    animation-name: fadeInUp;
  }
  @keyframes fadeInDown {
    0% {
      transform: translate3d(0, 100%, 0);
    }
    to {
      transform: translateZ(0);
    }
  }
  .fadeInDown {
    animation-name: fadeInDown;
  }
  .animated {
    animation-duration: 0.5s;
    animation-fill-mode: both;
  }
  .pay-footer .bgDefa-corFF {
    width: 180rpx;
  }
  .pad10 {
    padding-top: 48rpx;
    padding-bottom: 64rpx;
  }

  .rfd-tag {
    font-size: 22rpx;
    padding-right: 30rpx;

    &::before {
      content: '';
      display: inline-block;
      position: relative;
      top: 3rpx;
      width: 20rpx;
      height: 20rpx;
      background-image: url('https://i1.mallcoo.cn/sp_mall/7eh8h597-eea7-488c-ad9c-6111efb266c2.png');
      background-repeat: no-repeat;
      background-size: 20rpx;
      margin-right: 5rpx;
    }
  }
</style>
