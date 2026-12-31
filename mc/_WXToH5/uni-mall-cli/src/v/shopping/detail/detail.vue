<template>
  <view>
    <mc-head backdelta="1" homeurl="123" :title="shopdetail.Name"></mc-head>
    <view :class="'shopdetail ' + (shopdetail.HasAuthLimit ? 'pagebottom200' : 'pagebottom190')" :style="(!showpop ? '' : typeclass) + '  ' + wrapStyle + '  '" v-if="isshow">
      <!-- 商品详情活动配饰跑马灯 -->
      <view class="acmarquee" v-if="marqueenObj.isShowMarqueen">
        <mc-marquee @closeMarqueen="closeMarqueen" color="#666" size="24" backgroundColor="rgba(255,255,255,0.1)" hideMessageIcon="true" :marqueeType="marqueenObj.marqueenType" :notice="marqueenObj.activeTips"> </mc-marquee>
      </view>
      <!-- 商品详情头部 -->
      <view class="d-head">
        <view class="banner">
          <swiper :indicator-dots="false" :autoplay="false" @change="swiperChange">
            <block v-for="(item, index) in shopdetail.PhotoList" :key="index">
              <swiper-item class="swiper-item">
                <image v-if="item.urlType == 1" class="slide-image" :src="item.Url"></image>
                <video
                  v-if="item.urlType == 2"
                  class="slide-image"
                  :src="item.Url"
                  :show-fullscreen-btn="true"
                  :show-play-btn="true"
                  :show-center-play-btn="true"
                  :muted="videoObj.videoMuted"
                  id="video"
                  :controls="true"
                  :autoplay="false"
                  :initial-time="videoObj.playTimes.nowtime"
                  :poster="videoObj.showPoster ? shopdetail.PhotoList[1].Url : ''"
                  :show-mute-btn="true"
                  @timeupdate="getPlayTime"
                  objectFit="contain"
                  @fullscreenchange="fullScreen"
                  @ended="playEnd"
                  @play="playing"
                  :enable-progress-gesture="false"
                >
                </video>
              </swiper-item>
            </block>
          </swiper>
          <view class="tips">
            <text>{{ currentSwiper + 1 }}/{{ shopdetail.PhotoList.length }}</text>
          </view>
        </view>
        <!--秒杀/拼团条以及预告-->
        <detmarkting :skuInfoBoxObj="skuInfoBoxTemp" :marktingType="1"></detmarkting>
        <view class="infor">
          <view class="hd">
            <view class="con">
              <view class="price" v-if="!skuInfoBoxTemp.IsInSeckill && skuInfoBoxTemp.OnGroupingType != 1">
                <view class="new">
                  <text v-if="skuInfoBoxTemp.Bonus > 0"
                    ><text class="f-bold">{{ skuInfoBoxTemp.Bonus }}</text
                    ><text class="font14">{{ jifen }}</text></text
                  >
                  <text v-if="skuInfoBoxTemp.SkuPrice > 0 && skuInfoBoxTemp.Bonus > 0"
                    ><text class="font14">+</text><text class="f-bold">{{ skuInfoBoxTemp.SkuPrice }}</text
                    ><text class="font14">元</text></text
                  >
                  <text v-if="skuInfoBoxTemp.SkuPrice >= 0 && skuInfoBoxTemp.Bonus <= 0"
                    ><text class="f-bold">{{ skuInfoBoxTemp.SkuPrice }}</text
                    ><text class="font14">元</text></text
                  >
                </view>
                <text class="old" v-if="skuInfoBoxTemp.MarketPrice > 0 && skuInfoBoxTemp.SkuPrice < skuInfoBoxTemp.MarketPrice">{{ skuInfoBoxTemp.MarketPrice }}元</text>
              </view>
              <view class="name">
                <view class="tit">{{ shopdetail.Name }}</view>
                <text>{{ shopdetail.SellingPoints }}</text>
              </view>
            </view>
            <!--分享入口-->
            <view hover-class="none" class="sharefild" @click="sharepop" v-if="skuInfoBoxTemp.OnDisType != 1"> <view class="uiconfont uicon-share"></view>分享 </view>
            <view class="disshare" hover-class="none" v-if="skuInfoBoxTemp.OnDisType == 1" @click="sharepop">
              <view class="distit">{{ skuInfoBoxTemp.DItemAmount }}元</view>
            </view>
            <mc-share v-if="isShowpop" :isShow="isShowpop" @closeCB="closepal" btntype="2" :shareDataGlobal="sharedata"><view></view></mc-share>
          </view>

          <view class="sellnum clearfix">
            <!--<text class="fl" wx:if="{{shopdetail.StoreCount>0 && shopdetail.OnSaleStatus==1 &&  !pintuanIng}}">剩余 {{shopdetail.StoreCount}}</text>-->
            <text class="fl" v-if="shopdetail.StoreCount == 0 && shopdetail.OnSaleStatus == 1">该商品已售罄</text>
            <text class="fl" v-if="shopdetail.OnSaleStatus != 1 && !hasPreSale">该商品已下架</text>
            <text class="fr">销量 {{ shopdetail.SaleCount }}</text>
          </view>
          <!--商户优惠-->
          <view class="sfree" :hidden="!shopdetail.shopDiscount.isDisplay">
            <view class="tit">
              <text>商户优惠</text> ( <text class="ellipsis">{{ shopdetail.shopDiscount.shopName }}</text
              >)
            </view>
            <view class="word">
              <block v-for="(discountDetail, idx) in shopdetail.shopDiscount.discountContent" :key="idx">
                {{ discountDetail.memberName }}
                <text>{{ discountDetail.discountDesc }}</text>
              </block>
            </view>
          </view>
        </view>
        <!--优惠活动 -->
        <detmarkting :skuInfoBoxObj="skuInfoBoxTemp" :shopdetailObj="shopdetail" @popscroll="marktingPopScroll" :marktingType="2"></detmarkting>
      </view>
      <!-- 商品详情已选和地址 -->
      <view class="d-mid">
        <view class="item clearfix" @click="showSkuPop">
          <view class="item-l fl">已选</view>
          <view class="item-r fl">
            <view class="ellipsis font14 f_color444">{{ chooseSkuObj.chooseStr }}</view>
            <text class="righticon"></text>
          </view>
        </view>
        <!--4为虚拟商品不需要配送方式-->
        <view class="item clearfix" v-if="shopdetail.DeliverType != 4">
          <view class="item-l fl">配送</view>
          <view class="item-r fl">
            <view class="address ellipsis font14 f_color444">{{ shopdetail.delivertypeName }}</view>
            <view class="tips font14 f_color999" v-if="shopdetail.SendTime != '' && shopdetail.SendTime != 0"> {{ shopdetail.SendTime }}天内送达</view>
            <text></text>
          </view>
        </view>
      </view>
      <mcPinTuan id="pintuanmc" ref="pintuanmc" :mviewData="pindata" @sharepop="sharepop" :mviewType="showPinInforAlert ? 5 : 0" @closepinTuanAlert="closepinTuanAlert" @openalert="openalert"></mcPinTuan>
      <!--商户介绍-->
      <detshopinfo :shopObj="shopdetail"></detshopinfo>
      <!--享库存适用商户-->
      <detfitshop :fitShopObj="shopdetail"></detfitshop>
      <!-- 评论 -->
      <detcomment :commentObj="commentObj"></detcomment>
      <!-- 详情 -->
      <view class="d-detail">
        <view class="list-h3 font16 f_color444">详情</view>
        <view class="d-detail-inner">
          <mc-richtext class="xheditorReset" :text="shopdetail.Desc"></mc-richtext>
        </view>
      </view>
      <!--价格说明-->
      <view class="d-price mart10">
        <view class="tit">价格说明</view>
        <view class="con">
          <view class="bar">
            <view class="setit"> <text class="ciricon"></text>划线价格 </view>
            <view class="word wpad1"> 指商品的专柜价、吊牌价、正品零售价、厂商指导价或该商品的曾经展示过的销售价等，<text class="f-bold f_color444">并非原价</text>，仅供参考。 </view>
          </view>
          <view class="bar">
            <view class="setit"> <text class="ciricon"></text>未划线价格 </view>
            <view class="word wpad1"> 指商品的<text class="f-bold f_color444">实时标价</text>，不因表述的差异改变性质。具体成交价格根据商品参加活动，或会员使用优惠券、{{ jifen }}等发生变化，最终以订单结算页价格为准。 </view>
          </view>
          <view class="bar">
            <view class="word dis_flex">
              <text class="ciricon"></text><text class="wpad">以图片或文字形式标注的一口价、促销价、优惠价等价格可能在使用优惠券、满减或特定优惠活动和时段等情形下的价格，具体请以结算页面的标价、优惠条件或活动规则为准。</text>
            </view>
          </view>
          <view class="bar">
            <view class="word dis_flex"> <text class="ciricon"></text><text class="wpad">此说明仅当出现价格比较时有效。若商家单独对划线价格进行说明，以商家的表述为准。</text> </view>
          </view>
        </view>
      </view>
      <!--瀑布流-->
      <view class="wptit">
        <text class="font16">商户推荐商品</text>
        <text class="wrword" @click="gotoPage" :data-url="'/v/shopping/productlist?shopID=' + shopdetail.ShopID">更多<text class="arrow-r"></text></text>
      </view>
      <view class="bgwhite">
        <mcshopwaterfall :sid="shopdetail.ShopID" ref="shopwf" id="shopwf"></mcshopwaterfall>
      </view>
      <!--会员等级限制-->
      <view class="cardleveltip" v-if="!memberLimitData.isCanBuy">
        <text class="doubleline">本商品仅限{{ shopdetail.LimitDesc }}购买</text>
      </view>

      <!-- 底部按钮 -->
      <view class="fixb_btn">
        <view class="cancell clearfix" style="width: 100%">
          <view class="shopcart fl clearfix">
            <!-- #ifdef  MP-WEIXIN   -->
            <view class="item fl position-rel" v-if="mallconfigdata == 1" :data-url="airline">
              <view class="uiconfont uicon-kefu img"></view>
              <text>客服</text>
              <!-- 客服消息button -->
              <button class="contact-btn" open-type="contact" @contact="handleContact"></button>
            </view>
            <!-- #endif -->
            <view class="item fl" v-if="shopdetail.ProductSource3TP != 5" @click="gotoshopCart" data-tap="tapProxy" data-eventarg="DSSPXQClickCart" data-iconname="shopdetail.Name">
              <view class="uiconfont uicon-gouwuche img">
                <text class="numTips" v-if="shopCartCount > 0">{{ shopCartCount }}</text>
              </view>
              <text>购物车</text>
            </view>
          </view>
          <view class="btns fr clearfix">
            <!-- 是否售罄 -->
            <block v-if="!hasPreSale && !!shopdetail.OnSaleStatus && shopdetail.OnSaleStatus != 1">
              <button class="disabled fl">已下架</button>
            </block>
            <block v-else>
              <block v-if="hasPreSale">
                <button v-if="(surTimePre != '' && !preSaleOpened) || preSaleOpened" data-tap="preSaleBtn" @click="tapProxy" :class="'textpinBox presale fl ' + (preSaleOpened ? 'btn2' : 'presaleclose') + ' '">
                  <view class="pre-tit">{{ preSaleOpened ? '已开启提醒' : '开售提醒' }}</view>
                  <view class="pre-sub" v-if="surTimePre != ''"> {{ surTimePre }}</view>
                </button>
              </block>
              <block v-else-if="pintuanIng">
                <button
                  :class="'textpinBox addbtn fl ' + (!memberLimitData.isCanBuy ? 'dis_abled' : '')"
                  data-tap="buynow"
                  @click="tapProxy"
                  data-eventarg="DSSPXQClickBuyNow"
                  :disabled="!memberLimitData.isCanBuy"
                  data-iconname="shopdetail.Name"
                >
                  <view class="textcolumn">
                    <text v-if="allprice.price > 0"> {{ allprice.price }}元</text>
                    <text v-if="allprice.price > 0 && allprice.bouns > 0">+{{ allprice.bouns }}{{ jifen }}</text>
                    <text v-if="allprice.price <= 0 && allprice.bouns > 0">{{ allprice.bouns }}{{ jifen }}</text>
                    <text v-if="allprice.price <= 0 && allprice.bouns <= 0">{{ allprice.price }}元</text>
                  </view>
                  <view class="textcolumn1">单独购买</view>
                </button>

                <button @click="buyPinTuanNow" v-if="skuInfoBoxTemp.CanCreateGroup" :disabled="!memberLimitData.isCanBuy" :class="'textpinBox fl btn2 ' + (!memberLimitData.isCanBuy ? 'dis_abled' : '')">
                  <view class="textcolumn">
                    <text v-if="pinAllPrice.price > 0"> {{ pinAllPrice.price }}元</text>
                    <text v-if="pinAllPrice.price > 0 && pinAllPrice.bouns > 0">+{{ pinAllPrice.bouns }}{{ jifen }}</text>
                    <text v-if="pinAllPrice.price <= 0 && pinAllPrice.bouns > 0">{{ pinAllPrice.bouns }}{{ jifen }}</text>
                    <text v-if="pinAllPrice.price <= 0 && pinAllPrice.bouns <= 0">{{ pinAllPrice.price }}元</text>
                  </view>
                  <view class="textcolumn1">我要开团</view>
                </button>
                <button v-if="!skuInfoBoxTemp.CanCreateGroup" :disabled="!skuInfoBoxTemp.CanCreateGroup" :class="'textpinBox fl btn2 ' + (!skuInfoBoxTemp.CanCreateGroup ? 'dis_abled' : '')">
                  <view class="textcolumn">库存紧张</view>
                  <view class="textcolumn1">无法开团</view>
                </button>
              </block>
              <block v-else-if="shopdetail.StoreCount > 0">
                <button
                  data-tap="addshopcard"
                  @click="tapProxy"
                  data-eventarg="DSSPXQClickAddCart"
                  :disabled="!memberLimitData.isCanBuy"
                  :class="'addbtn fl ' + (!memberLimitData.isCanBuy ? 'dis_abled' : '')"
                  data-iconname="shopdetail.Name"
                  v-if="shopdetail.ProductSource3TP != 5"
                  >加入购物车</button
                >
                <button data-tap="buynow" @click="tapProxy" data-eventarg="DSSPXQClickBuyNow" :disabled="!memberLimitData.isCanBuy" :class="'cellbtn fl btn2 ' + (!memberLimitData.isCanBuy ? 'dis_abled' : '')" data-iconname="shopdetail.Name"
                  >立即购买</button
                >
              </block>
              <block v-else-if="shopdetail.StoreCount <= 0">
                <button class="disabled fl">已售罄</button>
              </block>
            </block>
          </view>
        </view>
      </view>
      <!-- 规格弹框-->
      <mcSkuAlert ref="skuAlert" :isShow="showSkuAlert" @cancleSkuAlert="cancleSkuAlert" :detailObj="shopdetail" @chooseSkuObjFuc="chooseSkuObjFuc"></mcSkuAlert>
    </view>
    <mc-livingsymbol :isShow="isShowLivingSymbol" :roomid="roomid"></mc-livingsymbol>
    <!-- 会员专享弹框 -->
    <mc-modal ref="mcModalMember">
      <view class="pad10">
        <view class="taC font16 f_color999">{{ memberLimitData.message }}</view>
      </view>
    </mc-modal>
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  import detailExtendJS from './detailExtend.js'
  import mcPinTuan from '../components/mc-pinTuan/mc-pinTuan'
  import detcomment from './components/det-comment'
  import detmarkting from './components/det-markting'
  import detshopinfo from './components/det-shopinfo'
  import mcSkuAlert from '../components/mc-skualert/mc-skualert'
  import shoppingCommon from '../util.js'
  import detfitshop from '../components/mc-fitshop/mc-fitshop'
  import mcshopwaterfall from '../components/mc-waterfall/mc-waterfall.vue'
  export default {
    data() {
      return {
        id: '',
        fx: '',
        //分销人信息
        room_id: '',
        shopdetail: {},
        currentSwiper: 0,
        showSkuAlert: false,
        chooseSkuObj: {},
        skuInfoBoxTemp: {},
        videoObj: {
          showPoster: false,
          videoMuted: false,
          //视频播是否静音播放
          mutedImage: 'https://i1.mallcoo.cn/sp_mall/69m0jb70-d996-45eb-bdac-7459f20a155b.png',
          //静音播放的按钮图片
          videoPlay: false,
          //视频是否在播放状态
          playImage: 'https://i1.mallcoo.cn/sp_mall/6emdj264-7b17-4d9e-acff-49ecd4f7a618.png',
          //默认显示暂停播放
          showVideoMark: false,
          //是否显示静音标志以及播放标志
          sliderValue: 0,
          //播放进度
          playTimes: {},
        },
        allprice: {
          price: 0,
          bouns: 0,
        },
        //购买数量

        //购物车数量
        shopCartCount: 0,
        gotoUrl: '',
        airline: '',
        mallconfigdata: 0,
        isshow: false,
        typeclass: '',
        //分享弹框
        isQrShow: false,
        miniQrcode: '',
        delivertypeName: '',
        commentObj: { show: false, productId: 0 },
        intervalStartedPre: false,
        //预售定时器是否开启
        setTimeIntervalPre: '',
        surTimePre: '',
        //倒计时消息
        serverTimePre: '',
        memberLimitData: { isCanBuy: true },
        //会员限制时候 加入购物车，立即购买置灰色
        isShowLivingSymbol: false,
        //商品是否直播中
        roomid: 0,
        //跳转到参加满减的商品列表
        GAID: -1,
        //拼团的id
        gorderID: '',
        //用于分享
        gorderNumber: '',
        //用于分享
        pintuanIng: false,
        //商品是否拼团
        pinAllPrice: {},
        //
        showPinAlert: false,
        //拼团规格
        pindata: {},
        showPinInforAlert: false,
        //参加拼团的信息
        sharedata: {},
        //拼团分享的信息包含价格等
        showpop: false,
        distributerNo: '',
        //分销员
        userDistribtuterNo: '',
        //用户分销，用户在分享的时候需要带上这个参数如果没有
        daid: 0,
        //分销活动id
        disProptertyID: 0,
        hasPreSale: false,
        presaleTime: '',
        //预售倒计时
        preSaleOpened: false,
        //预售状态是否已开启
        marqueenObj: {
          isShowMarqueen: false,
          activeTips: '',
          marqueenType: 5,
        },
        shareNumber: '',
        //当前分享人的id，
        shareNO: '',
        //通过别人分享的连接地址带过来的分享人id
        subscribeMessageConfig: [
          {
            msgkey: 405,
            // key值根据msg.js中的来
            template: null,
          },
        ],
        channelCode: '', //卓悦汇大屏显示电商详情页商品标识
        jifen: '积分',
        DetailTitle: '详情',
        imgUrl: '',
        isShowpop: false,
      }
    },
    components: { detcomment, detmarkting, detshopinfo, mcSkuAlert, mcPinTuan, detfitshop, mcshopwaterfall },
    onReady() {},
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      const option = this.$Route.query
      if (this.IsOpenSaleRemind) {
        this.getServerTime()
      }
      this.loadFuc(option)
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.intervalStartedPre = false
      clearInterval(this.setTimeIntervalPre)
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.intervalStartedPre = false
      clearInterval(this.setTimeIntervalPre)
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {},

    //页面上拉触底
    onReachBottom() {
      if (this.$refs.shopwf && !this.$refs.shopwf.loading) {
        this.$refs.shopwf.getMoreList()
      }
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      this.closepal()
      let url = ''
      if (!!this.gorderID && this.gorderID != 0) {
        url = `v/shopping/detail/detail?id=${this.id}&gorderID=${this.gorderID}&PropertyValueIds=${this.skuInfoBoxTemp.PropertyValueIds}` //跳转链接;g
      } //个人分销

      if (this.skuInfoBoxTemp.OnDisType == 1 && !!this.userDistribtuterNo) {
        url = `v/shopping/detail/detail?id=${this.id}&userDistribtuterNo=${this.userDistribtuterNo}&DAID=${this.skuInfoBoxTemp.DAID}&PropertyValueIds=${this.skuInfoBoxTemp.PropertyValueIds}&gorderID=${this.gorderID}`
      }

      const shareUrl = this.$common.isNullOrEmpty(url)
        ? this.HandleShareURL(decodeURIComponent(this.pageUrl))
        : `/v/index/index?mid=${this.$store.getters.mid}&url=` + encodeURIComponent(`${url}&ShareSource=1&ShopId=${this.shopdetail.ShopID}&shareNO=${this.shareNumber}`)
      const shareImageurl = !this.$common.isNullOrEmpty(this.shopdetail.SharePhoto) ? this.shopdetail.SharePhoto : this.shopdetail.shareimge //分享事件添加点击埋点
      const sharePostData = {
        MallId: this.$store.getters.mid,
        ShopId: this.shopdetail.ShopID,
        ProductId: this.id,
        PropertyValueIds: this.skuInfoBoxTemp.PropertyValueIds,
        ShareSource: 1,
      }
      detailExtendJS.shareBtnClickEvent(sharePostData)
      return {
        title: this.$common.isNullOrEmpty(this.shopdetail.ShareTitle) ? this.shopdetail.Name : this.shopdetail.ShareTitle,
        path: shareUrl,
        imageUrl: shareImageurl,
      }
    },
    mounted() {
      this.jifen = this.$store.getters.ext.jifen
    },
    methods: {
      marktingPopScroll(e) {
        this.showpop = e
      },
      loadFuc(option) {
        // #ifdef  MP-WEIXIN
        this.videoObj.videoMuted = true
        // #endif
        const id = option.id
        this.id = id || ''
        this.room_id = option.room_id || ''
        this.fx = option.fx || ''
        this.typeclass = 'overflow: hidden;height:' + uni.getSystemInfoSync().windowHeight + 'px;'
        this.seckillID = option.seckillID || ''
        this.GAID = option.GAID || 0
        this.gorderNumber = option.gorderNumber || 0
        this.propertyValueIds = option.propertyValueIds || option.PropertyValueIds || ''
        this.gorderID = option.gorderID || ''
        this.distributerNo = option.userDistribtuterNo || ''
        this.daid = option.DAID || ''
        this.disProptertyID = option.PropertyValueIds || ''
        this.shareNO = option.shareNO || ''
        if (id.indexOf('-') > -1) {
          const array = id.split('-')
          this.id = array[0]
          this.gorderID = array[1]
        } else {
          this.id = id
        } //分销商品商户分销以及用户分销

        if (id.indexOf('|') > -1) {
          const array = id.split('|')
          this.id = array[0]
          this.distributerNo = array[1]
          this.daid = array[2]
          this.disProptertyID = array[3]
          this.propertyValueIds = array[3]
          if (array.length > 4) {
            this.gorderID = array[4]
          }
        }
        // var miniurl = '/' + this.$store.getters.mid + '/shpg/det?id=' + this.id + '&ShareSource=2'
        // this.miniQrcode = api.ApiRootUrl_LiteApp + 'WxMiniAppCode/GetWxaShortCode?appId=' + this.$store.getters.appId + '&path=' + encodeURIComponent(miniurl) + '&mallId=' + this.$store.getters.mid
        if (this.$common.isLogin()) {
          this.getUserDisNo() //获取用户分销NO
        }
        if (option?.ShareSource && option.ShareSource != 0) {
          detailExtendJS.shareURLBrowseEvent({ ...option, MallId: this.$store.getters.mid })
        }
        if (option.channelCode) {
          this.channelCode = option.channelCode || ''
        }

        //购物车数量
        this.getdetail()
        this.getMallConfig()
        if (this.$common.isLogin()) {
          this.getShopcartCount() //分享营销置换用户id 接口
          this.getShareUID()
        } //获取商品是否直播中
        this.getDetailLiving()
        this.showpop = false
      },
      sharepop(e) {
        //拼团分享
        let miniurl = ''
        let sharedata = {}
        let gorderID = 0
        let shareURL = this.pageUrl
        if (e?.detail?.ID) {
          const detdata = e.detail
          miniurl = `/v/shopping/detail/detail?ShareSource=2&PropertyValueIds=${this.skuInfoBoxTemp.PropertyValueIds}&ShopId=${this.shopdetail.ShopID}&shareNO=${this.shareNumber}`
          if (!this.$common.isNullOrEmpty(detdata.ID) && detdata.ID != 0) {
            miniurl += '&id=' + detdata.ProductID + '-' + detdata.ID
          }
          sharedata = detdata
          shareURL = `v/index/index?url=${encodeURIComponent(miniurl)}`
          sharedata.shareURL = shareURL
          sharedata.isDistribute = false
          gorderID = detdata.ID
        } else {
          //用户分销
          if (this.skuInfoBoxTemp.OnDisType == 1) {
            if (!this.$common.isLogin()) {
              this.$common.goAuthPage()
              return
            }
            miniurl = `/v/shopping/detail/detail?id=${this.id}&userDistribtuterNo=${this.userDistribtuterNo}&DAID=${this.skuInfoBoxTemp.DAID}&PropertyValueIds=${this.skuInfoBoxTemp.PropertyValueIds}&ShareSource=2&ShopId=${this.shopdetail.ShopID}&shareNO=${this.shareNumber}`
          } else {
            miniurl = `/v/shopping/detail/detail?id=${this.id}&ShareSource=2&PropertyValueIds=${this.skuInfoBoxTemp.PropertyValueIds}&ShopId=${this.shopdetail.ShopID}&shareNO=${this.shareNumber}`
          }
          shareURL = `v/index/index?url=${encodeURIComponent(miniurl)}`
          sharedata = {
            isDistribute: true,
            shareURL: shareURL,
            goodsImg: this.shopdetail.PhotoList[0].urlType == 1 ? this.shopdetail.PhotoList[0].Url : this.shopdetail.PhotoList[1].Url,
            Bonus: this.skuInfoBoxTemp.OnGroupingType == 1 ? this.skuInfoBoxTemp.GroupPoint : this.skuInfoBoxTemp.Bonus,
            SkuPrice: this.skuInfoBoxTemp.OnGroupingType == 1 ? this.skuInfoBoxTemp.GroupSalePrice : this.skuInfoBoxTemp.SkuPrice,
            MarketPrice: this.skuInfoBoxTemp.MarketPrice,
            title: this.shopdetail.Name,
            DItemAmount: this.skuInfoBoxTemp.DItemAmount,
          }
        }

        this.gorderID = gorderID
        this.miniQrcode = `${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCode?appId=${this.$store.getters.appId}&path=${encodeURIComponent(miniurl)}&mallId=${this.$store.getters.mid}`
        sharedata.miniQrcode = this.miniQrcode
        this.sharedata = Object.assign({}, this.sharedata, sharedata)
        this.isShowpop = true
      },
      closepal() {
        this.isShowpop = false
      },
      closeMarqueen() {
        this.marqueenObj.isShowMarqueen = false
      },
      //sku 选择，取消
      cancleSkuAlert() {
        this.showSkuAlert = false
      },
      handlestarnumber() {
        //e 区分立即购买
        this.$refs.skuAlert.setStartNumber(this.gotoUrl != '')
      },
      //选中的sku 数据
      chooseSkuObjFuc(e) {
        this.chooseSkuObj = e
        this.skuInfoBoxTemp = e.skuObj
        this.showpop = false
        this.allprice = e.allprice
        this.sellnum = e.chooseCount
        if (e.skuObj.OnGroupingType == 1) {
          this.handleSkuPinTuan(e.skuObj)
        } else {
          this.pintuanIng = false
        }
        //选择了sku 有变化并且没有不选中的情况下需要判断sku的勋章活动以及满减
        //切换sku 需要判断能否购买
        if (this.handleChooseArrayFit() < 0) {
          //满减以及勋章是以sku维度展开，所以切换sku 需要判断是否显示满减以及勋章
          this.shopdetail = Object.assign({}, this.shopdetail, { choosePropertyIds: this.skuInfoBoxTemp.PropertyValueIds })
          Promise.all([this.checkLimit()]).then((resolve) => {
            if (e.isSure) {
              this.handleMakeSureSku(e.skuObj)
            }
          })
        }
      },
      handleChooseArrayFit() {
        return this.chooseSkuObj.chooseIdarr.findIndex((item) => {
          return item == 0
        })
      },
      //查询限购条件
      checkLimit() {
        if (this.$common.isLogin()) {
          this.getShoppingCanBuy(1)
          // 去登陆界面
        } else {
          this.memberLimitData = {
            isCanBuy: true,
          }
        }
      },
      //处理sku 拼团 展示逻辑
      handleSkuPinTuan(e) {
        const pindata = this.pindata
        pindata.id = this.id
        pindata.propertyValueIds = this.propertyValueIds
        pindata.fx = this.fx
        pindata.room_id = this.room_id
        pindata.defaultimage = this.shopdetail.PhotoDefault
        pindata.distributerNo = this.distributerNo
        pindata.daid = this.daid
        pindata.disProptertyID = this.disProptertyID
        pindata.GAID = e.GAID
        this.pintuanIng = true
        this.pindata = pindata
        const pinallprice = this.chooseSkuObj.chooseCount * parseFloat(e.GroupSalePrice)
        const pinallbons = this.chooseSkuObj.chooseCount * parseFloat(e.GroupPoint)
        this.pinAllPrice = {
          price: pinallprice.toFixed(2),
          bouns: pinallbons.toFixed(0),
        }
        this.$nextTick(() => {
          this.$refs.pintuanmc?.getPinTuanOrderSummary()
        })
      },
      async handleMakeSureSku(e) {
        if (this.shopdetail.OnSaleStatus != 1) {
          this.$common.showToast('商品已下架或还未上架，无法购买!')
          return
        }
        if (!this.checkStoreCount(this.chooseSkuObj.chooseCount)) {
          return false
        }
        if (e.StoreCount <= 0) {
          this.$common.showToast('抱歉，当前规格已经没有库存了!')
          return false
        }
        if (!this.$common.isLogin()) {
          this.$common.goAuthPage({ url: this.pageUrl })
          return
        }
        if (this.$common.isNullOrEmpty(this.gotoUrl)) {
          let url = `api/shopping/Userinfo/AddShoppingCart?_mid=${this.$store.getters.mid}&sid=${this.shopdetail.ShopID}&productId=${this.id}&propertyValueIds=${this.chooseSkuObj.chooseIdarr.join(',')}&quantity=${
            this.chooseSkuObj.chooseCount
          }&backupfield1=${this.fx}&backupfield2=${this.room_id}`
          if (this.skuInfoBoxTemp.IsInSeckill) {
            url = url + '&seckillid=' + this.skuInfoBoxTemp.SeckillID
          }
          if (this.disProptertyID == this.chooseSkuObj.chooseIdarr.join(',')) {
            url = url + '&distributerNo=' + this.distributerNo + '&daid=' + this.daid
          }
          if (this.channelCode) {
            url += '&channelCode=' + this.channelCode
          }
          const res = await this.$axios({ url: url, data: {} })
          if (res.m === 1) {
            uni.showToast({
              title: '加入购物车成功',
            })
            this.shopCartCount = this.shopCartCount += this.sellnum
          } else {
            if (res.m == 320) {
              this.$common.goAuthPage({ url: this.pageUrl })
            }
            this.$common.showToast(res?.e)
          }
        } else {
          //立即购买
          let url = `/v/shopping/order/confirm?productId=${this.id}&propertyValueIds=${this.chooseSkuObj.chooseIdarr.join(',')}&quantity=${this.chooseSkuObj.chooseCount}&fx=${this.fx}&room_id=${this.room_id}`
          if (this.disProptertyID === this.chooseSkuObj.chooseIdarr.join(',')) {
            url = url + '&distributerNo=' + this.distributerNo + '&daid=' + this.daid
          }
          if (this.channelCode) {
            url += '&channelCode=' + this.channelCode
          }
          this.$common.goRoutePage({ url })
        }
      },

      //获取用户分销的NO
      async getUserDisNo() {
        const res = await this.$axios({ url: `api/shopping/Distribution/StartDisShare?_mid=${this.$store.getters.mid}`, data: {} })
        if (res?.d) {
          this.userDistribtuterNo = res.d.DistributerNo
        }
      },

      //获取商品是否直播中
      async getDetailLiving() {
        const postData = {
          MallId: this.$store.getters.mid,
          AppId: this.$store.getters.appId,
          SystemId: 14,
          GoodsId: this.id,
        }
        const res = await this.$axios({ url: `${process.env.VUE_APP_API_LITEAPP}/LiveInfo/GoodsIsLive`, data: postData })
        if (res?.d) {
          this.isShowLivingSymbol = res.d.IsLive
          this.roomid = res.d.RoomId
        }
      },
      //查询当前商品，当前用户是否支持购买
      async getShoppingCanBuy(alert) {
        const res = await this.$axios({ url: `api/shopping/Order/OrderPreCheck?_mid=${this.$store.getters.mid}&productId=${this.id}&skuid=${this.skuInfoBoxTemp.PropertyValueIds}`, data: {} })
        if (res?.d) {
          this.shopdetail.LimitDesc = this.$common.isNullOrEmpty(res.d.message) ? '' : res.d.message
          this.shopdetail.HasAuthLimit = !res.d.IsSucess
          if (alert == 1) {
            //只在底部提示文案并且按钮置灰
            this.memberLimitData = {
              isCanBuy: res.d.IsSucess,
              message: this.shopdetail.LimitDesc,
              mtitle: this.$common.isNullOrEmpty(res.d.mtitle) ? '' : res.d.mtitle,
            }
          } else {
            //有弹框
            this.memberLimitData = {
              isCanBuy: res.d.IsSucess,
              message: this.$common.isNullOrEmpty(res.d.message) ? '' : res.d.message,
              mtitle: this.$common.isNullOrEmpty(res.d.mtitle) ? '' : res.d.mtitle,
            }
            if (res.d.IsSucess) {
              //没有限制的时候直接跳转，有会员限制的时候弹框提醒 不换起规格弹框
              this.alertTips(alert)
            } else {
              this.$showModal({
                name: 'mcModalMember',
                title: this.memberLimitData.mtitle,
                showCancel: false,
                confirmText: '确定',
                success: (res) => {},
              })
            }
          }
        } else {
          this.alertTips(alert)
        }
      },
      alertTips(alert) {
        let url = ''
        if (alert === 2 || alert === 3) {
          if (alert === 2) {
            //立即购买
            url = `/v/shopping/order/confirm?productId=${this.id}&propertyValueIds=${this.chooseSkuObj.chooseIdarr.join(',')}&quantity=${this.sellnum}&fx=${this.fx}&room_id=${this.room_id}`
          }
          this.showSkuAlert = true
          this.gotoUrl = url
          this.showpop = true
          this.handlestarnumber()
        }
      },
      async getShareUID() {
        const res = await this.$axios({ url: `api/shopping/userinfo/GetUserNo?_mid=${this.$store.getters.mid}`, data: {} })
        if (res?.d?.CustomNo) {
          this.shareNumber = res.d.CustomNo
        }
      },

      //购物车数量
      async getShopcartCount() {
        const res = await this.$axios({ url: `api/shopping/UserInfo/GetShoppingCartCount?_mid=${this.$store.getters.mid}`, data: {} })
        if (res?.d) {
          this.shopCartCount = parseInt(res.d)
        }
      },
      //获取商场客服配置
      async getMallConfig() {
        const res = await this.$axios({ url: `api/shopping/Config/GetMallConfigByMallID?_mid=${this.$store.getters.mid}`, data: {} })
        if (res?.d) {
          if (res.d?.NoticeText && !this.$common.isNullOrEmpty(res.d.NoticeText)) {
            this.marqueenObj = {
              isShowMarqueen: true,
              activeTips: res.d.NoticeText,
              marqueenType: res.d.NoticeText.length > 25 ? 4 : 5,
            }
          }
          if (!this.$common.isNullOrEmpty(res.d.CustServiceStatus) && res.d.CustServiceStatus == 1) {
            this.airline = this.$store.getters.domain + 'a/shopping/' + this.$store.getters.mid + '/CustomerService'
            this.mallconfigdata = res.d.CustServiceStatus
          } //如果配置了不显示评论则直接隐藏，配置了显示或者没配置需要拉取评论接口判断
          if (!res?.d?.IsHideCommont) {
            this.commentObj = {
              show: true,
              productId: this.id,
            }
          }
        } else {
          this.commentObj = {
            show: true,
            productId: this.id,
          }
        }
      },
      //设置商户优惠相关描述
      setShopDiscount(productDetail) {
        const shopDiscount = {}
        if (productDetail.ProductDiscountRateModel) {
          const rateModel = productDetail.ProductDiscountRateModel
          shopDiscount.shopName = productDetail.ShopName
          shopDiscount.discountContent = [] //优惠内容
          if (rateModel.CardLevelDRConfigModelList && rateModel.CardLevelDRConfigModelList.length > 0) {
            //进行倒序和去掉=1的
            rateModel.CardLevelDRConfigModelList = rateModel.CardLevelDRConfigModelList.sort(function (item1, item2) {
              return item1.DiscountRate - item2.DiscountRate
            })
            for (var item in rateModel.CardLevelDRConfigModelList) {
              if (rateModel.CardLevelDRConfigModelList[item].DiscountRate == 1) {
                continue
              }
              var memberName = rateModel.CardLevelDRConfigModelList[item].CardLevelDesc + '享'
              var discountDesc = parseInt(rateModel.CardLevelDRConfigModelList[item].DiscountRate * 100) / 10.0 + '折；'
              shopDiscount.discountContent.push({
                memberName: memberName,
                discountDesc: discountDesc,
              })
            }
          }
          shopDiscount.isDisplay = rateModel.IsOpenCLDiscount && shopDiscount.discountContent.length > 0
        }
        return shopDiscount
      },
      //获取快递描述
      getTransportDesc: function (res) {
        var result = ''
        var transportDescs = []
        const transportTypes = [
          {
            id: 1,
            name: 'Express',
            desc: '普通快递',
          },
          {
            id: 2,
            name: 'EMS',
            desc: 'EMS',
          },
          {
            id: 3,
            name: '平邮',
            desc: '平邮',
          },
          {
            id: 4,
            name: '京东速配',
            desc: '京东速配',
          },
          {
            id: 5,
            name: '京东自营',
            desc: '京东自营',
          },
        ]

        if ((res.DeliverType & 2) == 2) {
          res.TransportFormTypeList &&
            res.TransportFormTypeList.forEach(function (item) {
              transportTypes.forEach(function (type) {
                if (type.id == item) {
                  if (type.desc == '普通快递') {
                    type.desc = '快递'
                  }
                  transportDescs.push(type.desc)
                }
              })
            })
        }
        if (transportDescs.length > 0 && (res.DeliverType & 1) == 1) {
          result = [transportDescs.join('/'), '自提'].join('/')
        }
        if (transportDescs.length > 0 && (res.DeliverType & 1) != 1) {
          result = transportDescs.join('/')
        }
        if (transportDescs.length == 0 && (res.DeliverType & 1) == 1) {
          result = '自提'
        }
        return result
      },
      //获取商户券
      async getShopCoupon() {
        const res = await this.$axios({ url: `api/shopping/Promotion/GetReceiveCouponList?_mid=${this.$store.getters.mid}`, data: { shopIds: [this.shopdetail.ShopID] } })
        if (res?.d?.length) {
          res.d.forEach((item) => {
            item.priceClass = (item.Price + '').length >= 5 ? 'top-moneys' : 'top-money'
          })
          this.shopdetail.promotionCouponList = res.d
        } else {
          this.shopdetail.promotionCouponList = []
        }
      },

      //获取商品详情
      async getdetail() {
        const self = this
        uni.showLoading({
          title: '加载中',
        })
        const postData = {
          id: this.id,
          _mid: this.$store.getters.mid,
        }
        const seckillID = this.seckillID
        const GAID = this.GAID
        const propertyValueIds = this.propertyValueIds
        let url = `api/shopping/Product/GetProductDetail?_mid=${this.$store.getters.mid}&id=${this.id}&supportSeckill=true&supportGA=true`

        if (!this.$common.isNullOrEmpty(seckillID)) {
          url += '&seckillID=' + seckillID
        }
        if (!this.$common.isNullOrEmpty(GAID)) {
          url += '&gaID=' + GAID
        }
        if (!this.$common.isNullOrEmpty(this.gorderID)) {
          url += '&gOrderID=' + this.gorderID
        }
        if (this.$common.isLogin) {
          url += '&uid=' + this.$store.getters.uid || ''
        }
        if (!this.$common.isNullOrEmpty(propertyValueIds)) {
          url += '&propertyValueIds=' + propertyValueIds
        }
        const res = await this.$axios({ url, data: postData })
        uni.hideLoading()
        if (res.m === 1) {
          this.handleDetailData(res)
          if (!!self.gorderID && self.gorderID > 0 && !(!!res.d.OrderTradeID && res.d.OrderTradeID > 0) && !!self.sharedata && !('btnnewtype' in self.sharedata)) {
            //分享过来的
            this.pindata.gorderid = this.gorderID
            this.showPinInforAlert = true
            //参加拼团的信息
          }
        } else {
          if (res?.m === 8020) {
            this.handleDetailData(res)
            this.$showModal({
              name: 'mcModal',
              title: '很抱歉',
              content: '该拼团已结束',
              showCancel: false,
              confirmText: '返回',
              success: (res) => {},
            })
            return
          }

          if (res?.m === 800) {
            this.$showModal({
              name: 'mcModal',
              title: '很抱歉',
              content: this.$common.isNullOrEmpty(res?.e) ? '该商品已经下架或删除' : res.e,
              showCancel: false,
              confirmText: '确定',
              success: (res) => {
                if (res.confirm) {
                  this.$common.goRoutePage({ url: `${this.$store.getters.domain}a/shopping/${this.$store.getters.mid}`, routeType: 'replaceAll' })
                }
              },
            })
            return
          }
          this.$common.showToast(res.e)
          uni.navigateBack({
            delta: 10000,
          })
          this.memberLimitData = {
            isCanBuy: true,
          }
        }
      },
      handleDetailData(res) {
        if (res?.d) {
          const data = res.d
          //拼团直接跳转到订单详情页
          if (!!data.OrderTradeID && data.OrderTradeID > 0 && !!this.sharedata && !('btnnewtype' in this.sharedata)) {
            this.$common.goRoutePage({ url: `/v/shopping/order/detail?orderTradeId=${data.OrderTradeID}`, routeType: 'replaceAll' })
          } //设置商户优惠

          data.shopDiscount = this.setShopDiscount(data)
          data.delivertypeName = this.getTransportDesc(data)
          data.Desc = this.$common.formatRichText(data.Desc)
          let swiperList = data.PhotoList //urlType 表示 1 图片 2 video
          data.PhotoDefault = this.$common.formatImgUrl(swiperList[0].Url.replace('//i1.mallcoo.cn/', ''), 160, 160, 0, 100, 'png')
          data.shareimge = this.$common.formatImgUrl(swiperList[0].Url.replace('//i1.mallcoo.cn/', ''), 500, 400, 0, 100, 'jpg')
          swiperList.forEach((item, index) => {
            item.urlType = 1
            item.Url = this.$common.formatImgUrl(item.Url.replace('//i1.mallcoo.cn/', ''), 750, 750, 4, 80, 'jpg')
          })
          data.SellingPoints = this.$common.isNullOrEmpty(data.SellingPoints) ? '' : data.SellingPoints
          // 处理swiper 包含视频以及图片支付宝不支持swiper 添加视频
          // #ifndef  MP-ALIPAY
          if (!this.$common.isNullOrEmpty(data.VideoUrl)) {
            if (this.$common.isNullOrEmpty(swiperList)) {
              swiperList = []
            }
            this.videoObj.showVideoMark = true
            this.showCoverImg = true
            this.videoObj.showPoster = true
            swiperList.splice(0, 0, {
              Url: data.VideoUrl,
              urlType: 2,
            })
          }
          // #endif
          data.PhotoList = swiperList
          if (!this.$common.isNullOrEmpty(data.SharePhoto)) {
            data.SharePhoto = this.$common.formatImgUrl(data.SharePhoto.replace('//i1.mallcoo.cn/', ''), 500, 400, 0, 100, 'jpg')
          }
          this.isshow = true
          this.preSaleOpened = data.IsUserSaleRemind
          this.hasPreSale = data.IsOpenSaleRemind
          data.promotionNewArray = []
          data.discountStr = '' // 有优惠去获取商户的券
          this.shopdetail = data
          if (data.IsOpenSaleRemind) {
            clearInterval(this.setTimeIntervalPre)
            this.intervalStartedPre = false
            this.presaleTime = this.$common.dateFormat(data.OnSaleTime, 'yyyy/MM/dd HH:mm:ss')
            this.getServerTime()
          }
          this.$nextTick(() => {
            this.$refs.skuAlert?.initAttributeData()
            this.$refs.skuAlert?.setDefaultSku()
          })
        }
      },
      async preSaleBtn(e) {
        const result = {} //  await this.$common.requestSubscribeMessage({ subscribeMessageConfig: this.subscribeMessageConfig, msgkey: 405 })
        let postURL = `UserInfo/ProductSaleRemind?_mid=${this.$store.getters.mid}&productId=${this.id}&msgAuthApplyId=${result}`
        let toastStr = ''
        let toastStrFail = ''
        if (this.preSaleOpened) {
          postURL = `UserInfo/ProductSaleRemindCancel?_mid=${this.$store.getters.mid}&productId=${this.id}`
          toastStr = '已关闭开售提醒功能'
          toastStrFail = '关闭开售功能失败，请重试'
        } else {
          toastStr = '成功开启开售提醒功能'
          toastStrFail = '开启开售功能失败，请重试'
        }
        const res = await this.$axios({ url: `api/shopping/${postURL}`, data: {} })
        if (res.m === 1) {
          this.preSaleOpened = !this.preSaleOpened
          this.$common.showToast(toastStr)
        } else {
          this.$common.showToast(toastStrFail)
        }
      },
      //处理定时器
      handleIntervalPre: function () {
        if (this.intervalStartedPre) {
          return
        }
        this.intervalStartedPre = true
        this.timeIntervalPre()
      },
      timeIntervalPre: function () {
        this.setTimeIntervalPre = setInterval(() => {
          this.countdownPre()
        }, 1000)
      },
      countdownPre() {
        const time = this.presaleTime
        let strtime = {}
        let now = this.serverTimePre
        const end = +new Date(this.$common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
        if (now < end) {
          now += 1000
          strtime = shoppingCommon.handleCoutdownTimes(now, end)
        } else {
          clearInterval(this.setTimeIntervalPre)
          this.intervalStartedPre = false
          this.strtime = {
            day: '0',
            hour: '00',
            min: '00',
            sec: '00',
          }
          this.getdetail()
        }
        this.surTimePre = `即将于${strtime.day}天${strtime.hour}时${strtime.min}分${strtime.sec}秒后开售`
        this.serverTimePre = now
      },

      //   //获取服务器时间
      async getServerTime() {
        const res = await this.$axios({ url: `api/shopping/seckill/getservertime`, data: {} })
        if (res?.d) {
          const time = res.d
          this.serverTimePre = +new Date(this.$common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
          this.handleIntervalPre()
        }
      },
      //处理分秒显示
      dealtime: function (leftTime) {
        const s = leftTime % 60 //秒
        const m = parseInt((leftTime / 60) % 60) //分
        return (m < 10 ? '0' + m : m) + ':' + (s < 10 ? '0' + s : s)
      },
      //获取视频播放的时间进度
      getPlayTime: function (e) {
        const currenttime = e.detail.currentTime
        const alltime = e.detail.duration
        const sliderValue = (e.detail.currentTime / e.detail.duration) * 100
        this.videoObj.sliderValue = parseInt(sliderValue)
        this.videoObj.playTimes = {
          nowtime: this.dealtime(parseInt(currenttime)),
          alltime: this.dealtime(parseInt(alltime)),
        }
      },
      //进度条播放完成
      playComplete: function () {
        this.videoContext = uni.createVideoContext('video', this)
        if (this.isFullScreen) {
          this.videoContext.exitFullScreen() //退出全屏
        }
        this.videoObj.videoPlay = !this.videoObj.videoPlay
        this.videoObj.playImage = 'https://i1.mallcoo.cn/sp_mall/63m1j608-7d16-4f1c-86a1-9c5020885b55.png'
        this.showCoverImg = true
      },
      playing: function (e) {
        this.videoObj.showPoster = false
      },
      playEnd: function (e) {
        this.videoContext = uni.createVideoContext('video', this)
        if (this.isFullScreen) {
          this.videoContext.exitFullScreen() //退出全屏
        }
        this.videoObj.showPoster = false
      },
      fullScreen: function (e) {
        var isFull = e.detail.fullScreen
        this.isFullScreen = isFull
      },
      //播放与暂停按钮
      playvideoBtn: function () {
        this.videoContext = uni.createVideoContext('video')
        if (this.videoObj.videoPlay) {
          this.videoContext.pause() //暂停播放
          this.videoObj.videoPlay = !this.videoObj.videoPlay
          this.videoObj.playImage = 'https://i1.mallcoo.cn/sp_mall/63m1j608-7d16-4f1c-86a1-9c5020885b55.png'
        } else {
          this.videoContext.play() //开始播放
          this.videoObj.videoPlay = !this.videoObj.videoPlay
          this.videoObj.playImage = 'https://i1.mallcoo.cn/sp_mall/6emdj264-7b17-4d9e-acff-49ecd4f7a618.png'
          this.showCoverImg = false
        }
      },
      //静音按钮
      muteBtn: function () {
        if (!this.videoObj.videoMuted) {
          this.videoObj.mutedImage = 'https://i1.mallcoo.cn/sp_mall/69m0jb70-d996-45eb-bdac-7459f20a155b.png'
          this.videoObj.videoMuted = !this.videoObj.videoMuted
        } else {
          this.videoObj.mutedImage = 'https://i1.mallcoo.cn/sp_mall/60mej43c-ef03-4d63-9b6b-159e78bb0aa3.png'
          this.videoObj.videoMuted = !this.videoObj.videoMuted
        }
      },
      //  banner切换
      swiperChange: function (e) {
        this.currentSwiper = e.detail.current
        if (this.shopdetail.PhotoList[e.detail.current].urlType != 2) {
          this.videoContext = uni.createVideoContext('video')
          this.videoContext.pause() //暂停播放
        }
      },
      showSkuPop() {
        this.showSkuAlert = true
        this.gotoUrl = ''
        this.showpop = true
        this.handlestarnumber()
      },
      //加入购物车
      addshopcard: function () {
        if (!this.$common.isLogin()) {
          //如果登录先判断是否有购买资格
          this.getShoppingCanBuy(3)
        } else {
          this.showSkuPop()
        }
      },
      //我要开团
      buyPinTuanNow: function () {
        this.pindata.pintuantype = 2 //2表示开团
        this.showpop = true
        this.$refs.pintuanmc?.getPinOrderDetail()
      },
      //弹出正在拼单时候防止滑动事件穿透
      openalert: function () {
        this.showpop = true
      },
      closepinTuanAlert: function () {
        this.showpop = false
      },
      //立即购买
      buynow: function () {
        let url = `/v/shopping/order/confirm?productId=${this.id}
                    &propertyValueIds=${this.chooseSkuObj.chooseIdarr.join(',')}&quantity=${this.chooseSkuObj.chooseCount}&fx=${this.fx}&room_id=${this.room_id}`
        if (this.disProptertyID == this.chooseSkuObj.chooseIdarr.join(',')) {
          url = url + '&distributerNo=' + this.distributerNo + '&daid=' + this.daid
        } //立即购买的时候需要判断是否有权限购买
        if (!this.$common.isLogin()) {
          this.getShoppingCanBuy(2)
        } else {
          this.gotoUrl = url
          this.showpop = true
          this.showSkuAlert = true
          this.handlestarnumber()
        }
      },
      //点击购物车
      gotoshopCart: function () {
        let url = `/v/shopping/shoppingcart`
        if (this.disProptertyID == this.chooseSkuObj.chooseIdarr.join('')) {
          url = url + '?distributerNo=' + this.distributerNo + '&daid=' + this.daid
        }
        this.$common.goRoutePage({ url })
      },
      //库存数据校验
      checkStoreCount: function (quantity) {
        if (quantity <= 0) {
          this.$common.showToast('请选择购买的商品数量!')
          return false
        }
        const skuStoreCount = this.skuInfoBoxTemp.StoreCount
        if (skuStoreCount <= 0) {
          this.$common.showToast('抱歉，当前规格已经没有库存了!')
          return false
        }
        if (quantity > skuStoreCount) {
          this.$common.showToast('抱歉，当前规格库存不足，请重新选择要购买的库存!')
          return false
        }
        return true
      },
      onShareTimeline: function () {
        return {
          title: this.shopdetail.Name,
        }
      },
      HandleShareURL(url) {
        const oriURl = `${url}&ShareSource=1&PropertyValueIds=${this.skuInfoBoxTemp.PropertyValueIds}&ShopId=${this.shopdetail.ShopID}&shareNO=${this.shareNumber}`
        return `v/index/index?q=${encodeURIComponent(oriURl)}`
      },
    },
  }
</script>
<style lang="scss" scoped>
  .shopdetail {
    padding-bottom: 180rpx;
    .acmarquee {
      margin: 16rpx 24rpx;
      position: fixed;
      z-index: 100;
      width: calc(100% - 24px);
      background: rgba(255, 255, 255, 0.9);
      box-shadow: 0 4px 16rpx 0 rgba(0, 0, 0, 0.04);
      border-radius: 16rpx;
      padding: 0 24rpx;
    }
    .d-head {
      .banner {
        background: #fff;
        position: relative;

        swiper {
          height: 750rpx;

          .swiper-item {
            .slide-image {
              width: 750rpx;
              height: 750rpx;
              border-radius: 8rpx;
            }
          }
        }

        .tips {
          width: 72rpx;
          height: 40rpx;
          position: absolute;
          right: 32rpx;
          bottom: 70rpx;
          background: rgba(255, 255, 255, 0.8);
          border-radius: 20rpx 4rpx 20rpx 4rpx;
          text-align: center;
          line-height: 40rpx;
          color: #444;
          text {
            font-size: 22rpx;
            color: #444;
          }
        }
        .videoplaymark {
          position: absolute;
          width: 128rpx;
          height: 128rpx;
          border-radius: 64rpx;
          background-color: rgba(0, 0, 0, 0.4);
          top: 280rpx;
          right: 160px;
          align-items: center;
          display: flex;
          justify-content: center;

          .playimage {
            width: 44rpx;
            height: 48rpx;
          }
        }
        .videoMetuemark {
          position: absolute;
          width: 64rpx;
          height: 64rpx;
          border-radius: 32rpx;
          background-color: rgba(0, 0, 0, 0.4);
          right: 32rpx;
          bottom: 100rpx;
          align-items: center;
          display: flex;
          justify-content: center;

          .playimage {
            width: 29rpx;
            height: 32rpx;
          }
        }

        .videoliderpause {
          position: absolute;
          left: 15rpx;
          bottom: 10rpx;
          width: 90%;
          height: 20rpx;
          align-items: center;
          display: flex;
          justify-content: space-between;
          .lefttime {
            font-size: 24rpx;
            color: #ffffff;
            padding-right: 10rpx;
            padding-bottom: 7rpx;
          }
          .righttime {
            font-size: 24rpx;
            color: #ffffff;
            padding-left: 10rpx;
            padding-bottom: 7rpx;
          }
        }
      }
      .infor {
        padding: 32rpx;
        background: #fff;
        .hd {
          position: relative;
          min-height: 48rpx;
          .con {
            width: calc(100% - 100rpx);
          }
        }
        .price {
          margin-bottom: 13rpx;

          .new {
            color: $theme-color;
            font-size: 56rpx;

            display: inline-block;
          }

          .old {
            margin-left: 20rpx;
            color: $gray-300;
            font-size: $h5-font-size;
            display: inline-block;
            text-decoration: line-through;
          }
        }

        .actistrike {
          margin-bottom: 32rpx;
          .tag {
            color: #f76a49;
            border-radius: 8rpx;
            font-weight: bold;
            text-align: center;
            padding: 3rpx 5rpx 2rpx;
            display: inline-block;
            margin-right: 16rpx;
            font-weight: bold;
            font-size: 20rpx;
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
        }

        .name {
          .tit {
            font-size: 32rpx;
            color: #333;
            line-height: 34rpx;
            margin-bottom: 14rpx;
            width: 95%;
            word-break: break-all;
          }

          text {
            font-size: 24rpx;
            color: #999;
          }
        }

        .sellnum {
          margin-top: 20rpx;

          text {
            font-size: 22rpx;
            color: #999;
          }
        }
        .sfree {
          background: rgba(245, 166, 35, 0.1);
          border-radius: 8px;
          margin-top: 32rpx;
          padding: 32rpx;
          .tit {
            font-size: 28rpx;
            font-weight: bold;
            margin-bottom: 8rpx;
            display: flex;
            flex-wrap: nowrap;
            text {
              white-space: nowrap;
            }
          }
          .word {
            color: #999;
            line-height: 32rpx;
            text {
              font-weight: bold;
              color: #2a2a2a;
            }
          }
        }
        .sharefild {
          font-size: 20rpx;
          border-left: 1rpx $border-gray-color solid;
          padding: 0 30rpx 0 34rpx;
          position: absolute;
          right: -30rpx;
          top: -10rpx;
          .uiconfont {
            margin: 0 auto 3rpx;
            text-align: center;
          }
        }
        .disshare {
          padding: 0 30rpx 0 34rpx;
          position: absolute;
          right: -5rpx;
          top: -20rpx;
          background-repeat: no-repeat;
          background-size: 120rpx 80rpx;
          width: 120rpx;
          height: 80rpx;
          background-image: url('https://i1.mallcoo.cn/sp_mall/6br3h34b-e491-4d30-a0f8-99038752ee41.png');
          .distit {
            font-weight: bold;
            font-size: 22rpx;
            color: #f83131;
            letter-spacing: 0;
            text-align: center;
            line-height: 22rpx;
            margin-top: 50rpx;
            white-space: nowrap;
            position: absolute;
            left: 0;
            width: 120rpx;
          }
        }
      }
    }
    .d-mid {
      margin-top: 20rpx;
      background: #fff;
      padding: 0 32rpx;

      .item {
        padding: 32rpx 0;
        position: relative;
        &:not(:last-child) {
          border-bottom: 1rpx $border-gray-color solid;
        }
        .item-l {
          color: #999;
          font-size: 28rpx;
        }

        .item-r {
          margin-left: 20rpx;
          width: 557rpx;

          .tips {
            margin-top: 10rpx;
          }

          .righticon {
            position: absolute;
            top: 50%;
            right: 10rpx;
            &::before {
              content: '';
              display: block;
              position: absolute;
              top: 0;
              left: 0;
              width: 1rpx;
              height: 16rpx;
              background: #c6cad3;
              transform: rotate(45deg);
            }
            &::after {
              content: '';
              display: block;
              position: absolute;
              top: -10rpx;
              left: 0;
              width: 1rpx;
              height: 16rpx;
              background: #c6cad3;
              transform: rotate(-45deg);
            }
          }
        }
      }
    }
    .d-detail {
      margin-top: 20rpx;
      background: #fff;
      padding: 0 32rpx;

      .list-h3 {
        height: 96rpx;
        line-height: 96rpx;
      }
      .d-detail-inner {
        padding: 20rpx 0;
        word-break: break-all;
        image {
          width: 100%;
        }
      }
    }

    .fixb_btn {
      border-top: 1px solid $bg-gray-color;
      padding: 16rpx 10rpx;
      padding-bottom: calc(16rpx + var(--safe-bottom));
      z-index: 100;
      .shopcart {
        margin-top: 10rpx;
        .item {
          margin: 0 20rpx;
          text-align: center;
          .img {
            width: 40rpx;
            height: 40rpx;
            display: block;
            margin: 0 auto;
            position: relative;
            font-size: 36rpx;
            display: flex;
            align-items: center;
            justify-items: center;
            .numTips {
              position: absolute;
              top: -6rpx;
              right: -6rpx;
              display: block;
              height: 28rpx;
              line-height: 26rpx;
              padding: 0 8rpx;
              color: #fff;
              border-radius: 28rpx;
              background: #f76a49;
              font-size: 20rpx;
            }
          }

          > text {
            color: #666;
            font-size: 20rpx;
            margin-top: 10rpx;
          }
        }
      }

      .btns {
        font-size: 32rpx;
        button {
          font-size: 32rpx;
          padding: 0;
        }
        .addbtn {
          width: 242rpx;
          border: 1rpx solid rgba(5, 5, 5, 0.1);
          background-color: #f9f9f9;
          color: #444;
        }

        .cellbtn {
          width: 232rpx;
          margin-left: 20rpx;
        }

        .disabled {
          width: 480rpx;
          background: $gray-100;
          color: #fff;
          font-size: 32rpx;
        }
        .addbtn.dis_abled {
          opacity: 0.3;
          background: #f9f9f9;
          border-color: rgba(5, 5, 5, 0.1);
        }
        .btn2.dis_abled {
          background-image: none;
          background-color: $gray-100;
          color: #fff;
          border: 0;
        }
        .textpinBox {
          width: 242rpx;
          display: flex;
          flex-direction: column;
          margin-left: 5rpx;
          font-size: 28rpx;
          height: auto;
        }
        .textcolumn {
          padding: 15rpx 0 0 0;
          line-height: 30rpx;
        }
        .textcolumn1 {
          line-height: 50rpx;
        }
        .pre-tit {
          font-size: 28rpx;
          color: #ffffff;
          text-align: center;
          padding: 15rpx 0 0 0;
          line-height: 30rpx;
        }
        .pre-sub {
          font-size: 20rpx;
          color: #ffffff;
          text-align: center;
          line-height: 50rpx;
        }
        .presale {
          width: 488rpx;
        }
        .presaleclose {
          background-image: linear-gradient(-51deg, #4cc77c 0%, #4ee678 100%);
        }
      }
    }
  }
  .contact-btn {
    width: 100rpx;
    height: 64rpx;
    position: absolute;
    left: 50%;
    top: 0;
    transform: translateX(-50%);
  }
  .position-rel {
    position: relative;
  }
  .img {
    width: 100%;
    image {
      width: 100%;
      border-radius: 32rpx;
    }
  }
  .bgwhite {
    background: $white;
  }

  //瀑布流
  .wptit {
    padding: 30rpx 32rpx;
    background: #fff;
    margin-top: 16rpx;
    .wrword {
      float: right;
      font-size: 28rpx;
      color: #999;
      .arrow-r {
        display: inline-block;
        width: 16rpx;
        height: 16rpx;
        margin-left: 2rpx;
      }
    }
  }

  .d-price {
    background: #fff;
    padding: 30rpx 32rpx 44rpx;
    .tit {
      font-size: 26rpx;
      margin-bottom: 48rpx;
    }
    .con {
      .bar {
        margin-top: 32rpx;
        font-size: 22rpx;
        .ciricon {
          display: inline-block;
          margin-right: 12rpx;
          width: 8rpx;
          height: 8rpx;
          border-radius: 100%;
          vertical-align: middle;
          background-image: $btn-bg;
          margin-top: 10rpx;
        }
        .setit {
          font-weight: bold;
          margin-bottom: 10rpx;
          .ciricon {
            margin-top: 0;
          }
        }
        .word {
          color: #666;
          line-height: 30rpx;
          align-items: flex-start;
        }
        .wpad {
          flex: 1;
        }
        .wpad1 {
          display: inline-block;
          padding-left: 20rpx;
        }
      }
    }
  }

  .sorrypop {
    text-align: center;
    image {
      width: 217rpx;
      height: 163rpx;
      margin: 108rpx auto 37rpx;
    }
    .txt {
      font-size: 28rpx;
    }
  }
  .cardleveltip {
    padding: 16rpx 32rpx;
    padding-bottom: calc(16rpx + var(--safe-bottom));
    background: #fff7d6;
    position: fixed;
    width: 100%;
    bottom: 128rpx;
    text-align: center;
    text {
      color: #c8924b;
      line-height: 32rpx;
    }
  }
  .pagebottom200 {
    padding-bottom: calc(132rpx + var(--safe-bottom)) !important;
  }
  .clearfix {
    zoom: 1;
    display: block;
  }
</style>
