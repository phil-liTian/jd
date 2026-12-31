<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="我的卡包" backgroundValue="transparent"></mc-head>
    <view class="storedlist gl_hd" :style="wrapStyle">
      <view class="storedinner">
        <!-- 卡类型选择 -->
        <view class="tabs" id="top">
          <view v-for="(item, index) in tabsData" :key="index" :class="'citem dis_flex ' + (item.cur ? 'cur' : '')" @click="HandletabsBtn" :data-index="index">
            <view class="tabs_btn">{{ item.Name }}</view>
          </view>
        </view>
        <!-- 二卡列表 -->
        <scroll-view scroll-y class="list" v-if="showView" :style="'height:' + windowHeight + 'px;'">
          <block v-if="list.length > 0">
            <view v-for="(itemlist, itemlistidx) in list" :key="itemlistidx" class="item" v:for-index="itemlistidx">
              <view class="img" :style="'background-image:url(' + itemlist.cardStylePic + ') ;background-size: 100% 100%;background-repeat: no-repeat;'" @click="handleItemTap" @longtap="handleItemLongTap" :data-index="itemlistidx">
                <view class="infor-box">
                  <view class="num">NO.{{ itemlist.cardNo }}</view>
                  <view class="price"><text class="font12">￥</text>{{ itemlist.faceValue }}</view>
                </view>
                <view class="invalid" v-if="currentTabsIndex == 2"></view>
              </view>
              <view class="m-box">
                <view class="tit">{{ itemlist.cardTempName }}</view>
                <view class="r-box" @click="HandleShowCode" :data-curindex="itemlistidx">
                  <view class="invalidtext" v-if="currentTabsIndex == 2"> 已于{{ itemlist.validityEndDate }}失效 </view>
                  <view class="price" v-if="currentTabsIndex != 2">余额： ￥{{ itemlist.balance }}</view>
                  <view class="uiconfont uicon-erweima" v-if="currentTabsIndex != 2"> </view>
                </view>
              </view>
              <view :class="'btm storebtns itemBtnAnimationin ' + (itemlist.isShowItemBtm ? 'movetop' : 'movedown')" v-if="currentTabsIndex != 2">
                <button class="btn btn_cur" @click="HandleNormBtn" data-index="1">充值</button>
                <button class="btn btn_cur" data-tap="HandleNormBtn" :data-msgkey="602" @click="tapProxy" data-index="2" v-if="currentTabsIndex == 0 && !itemlist.gifted">转赠</button>
                <button :class="'btn ' + (currentTabsIndex == 0 ? 'btn_cur' : 'btn_disable') + ' ' + (itemlist.isShowItemBtm ? '' : 'btn_animation')" data-index="3" @click="HandleNormBtn">{{
                  currentTabsIndex == 0 ? '详细说明' : '解绑'
                }}</button>
              </view>
            </view>
          </block>
          <!--暂无数据-->
          <view class="nodataimg item" v-else>
            <image class="imgs" src="https://i1.mallcoo.cn/sp_mall/68wa33b7-6231-4cf5-92de-711d6a7a4398.png"> </image>
            <view class="tit">暂无卡片哦~</view>
          </view>
        </scroll-view>
        <view class="fixb_btn storebtns" id="bottom">
          <button class="btn" @click="gotoPage" data-url="v/storedCard/index/index">我要购卡</button>
          <button class="btn btn_cur" @click="gotoPage" data-url="v/storedCard/mywallet/index">我的钱包</button>
        </view>
      </view>
      <view class="code" v-if="isShowCode">
        <view class="code-bg" @click="closeCodeAlert" data-type="0"></view>
        <view class="card-QRCode" :catchtouchmove="true">
          <view class="card-QRCode-con font16">
            <view class="text discolum">
              <text>No.{{ itemCardCodeData.cardNo }}</text>
              <text class="ckind">{{ itemCardCodeData.cardTempName }}</text>
            </view>
            <view class="barbox">
              <image :src="itemCardCodeData.barCodeUrl" :class="'two-QRCode ' + (itemCardCodeData.qrCodeShowLoading ? 'qrcodeshow' : '')"></image>
              <view class="sk-circleQr sk-circle" v-if="itemCardCodeData.qrCodeShowLoading">
                <view class="sk-circle1 sk-child"></view>
                <view class="sk-circle2 sk-child"></view>
                <view class="sk-circle3 sk-child"></view>
                <view class="sk-circle4 sk-child"></view>
                <view class="sk-circle5 sk-child"></view>
                <view class="sk-circle6 sk-child"></view>
                <view class="sk-circle7 sk-child"></view>
                <view class="sk-circle8 sk-child"></view>
                <view class="sk-circle9 sk-child"></view>
                <view class="sk-circle10 sk-child"></view>
                <view class="sk-circle11 sk-child"></view>
                <view class="sk-circle12 sk-child"></view>
              </view>
            </view>
            <view class="refreshbox" v-if="itemCardCodeData.expiresTimes > 0" @click="HandleRefreshCardCode" data-type="0">
              <image class="images" src="https://i1.mallcoo.cn/sp_mall/64nai3d8-0f5d-4fc3-b6bc-1c6a3e814217.png"> </image>
              <text class="freshtext">每{{ itemCardCodeData.expiresTimes }}秒自动刷新</text>
            </view>
            <image :src="itemCardCodeData.qrCodeUrl" :class="'thr-QRCode ' + (itemCardCodeData.qrCodeShowLoading ? 'qrcodeshow' : '')"></image>
            <view class="sk-circle" v-if="itemCardCodeData.qrCodeShowLoading">
              <view class="sk-circle1 sk-child"></view>
              <view class="sk-circle2 sk-child"></view>
              <view class="sk-circle3 sk-child"></view>
              <view class="sk-circle4 sk-child"></view>
              <view class="sk-circle5 sk-child"></view>
              <view class="sk-circle6 sk-child"></view>
              <view class="sk-circle7 sk-child"></view>
              <view class="sk-circle8 sk-child"></view>
              <view class="sk-circle9 sk-child"></view>
              <view class="sk-circle10 sk-child"></view>
              <view class="sk-circle11 sk-child"></view>
              <view class="sk-circle12 sk-child"></view>
            </view>
            <view class="la-ball-pulse la-2x">
              <view></view>
              <view></view>
              <view></view>
            </view>
            <view class="card-QRCode-num discolum" v-if="!!itemCardCodeData.qrCode">
              <text>验证码：</text>
              <text class="codetext">{{ itemCardCodeData.qrCode }}</text>
            </view>

            <view class="card-QRCode-tips font14 f_color999">使用时请将此页面出示给工作人员</view>
          </view>
          <view class="Sicon-close-wrap" @click="closeCodeAlert" data-type="0">
            <view class="uiconfont uicon-close"></view>
          </view>
        </view>
      </view>
      <!-- 解绑弹框 -->
      <mc-modal ref="unbindDialog"> </mc-modal>
      <!-- 使用说明 以及支付金额选择弹框 type="number" -->
      <mc-dialog @HandleConfirm="HandlePayConfirm" @HandleCanle="HandlePayCancle" :isShow="isShowPayDialog || isShowInfor" :content="payDialogContent">
        <view class="pricelist" v-if="isShowPayDialog">
          <view v-for="(item, index) in priceList" :key="index" :class="'priceitem ' + (item.cur ? 'priceitem_cur' : '') + ' ' + (index == priceList.length - 1 ? 'priceimte_last' : '')" @click="handlePriceSelected" :data-index="index">
            {{ index != priceList.length - 1 ? item.Name + '元' : '' }}
            <input
              class="inputc"
              type="text"
              :data-index="index"
              v-if="index == priceList.length - 1"
              :disabled="index != priceList.length - 1"
              :adjust-position="true"
              @focus="handlePriceSelected"
              maxlength="7"
              @blur="handleBlur"
              :value="item.Name"
            />
            <view class="pri-mark" :class="item.cur ? 'pri-mark_cur' : ''" v-if="!!item.promotion && item.promotion > 0"> 充值立减{{ item.promotion }}元 </view>
          </view>
        </view>

        <view class="fixb_btn btns" v-if="isShowPayDialog && cardDetailData.hasPromotion && cardDetailData.pricePromotionInfo != ''">
          <view class="pricebtm">
            <view class="price-promotion">{{ cardDetailData.pricePromotionInfo }}</view>
            <button class="btn btn_cur" @click="HandlePayConfirm">立即充值</button>
          </view>
        </view>

        <view class="dio_infor-box" v-if="isShowInfor">
          <view class="top">
            <view class="inforimage">
              <image src="https://i1.mallcoo.cn/sp_mall/6dv5v307-bdaf-4136-8ced-e2ca9a0f0093.png"></image>
            </view>
            <view class="con">
              <view class="tit">{{ cardDetailData.name }}</view>
              <view class="sub">¥{{ cardDetailData.faceValue }}</view>
            </view>
          </view>
          <scroll-view class="mid" scroll-y>
            <view class="mid-line" v-if="!!cardDetailData.shopDTOListNew">
              <view class="lef">适用门店</view>
              <view class="rig">{{ cardDetailData.shopDTOListNew }}</view>
            </view>
            <view class="mid-line" v-if="!!cardDetailData.times">
              <view class="lef">有效期 </view>
              <view class="rig">{{ cardDetailData.times }}</view>
            </view>
            <view class="mid-line">
              <view class="mid-line">
                <view class="lef">使用说明</view>
                <text class="rig">{{ cardDetailData.desc }}</text>
              </view>
            </view>
          </scroll-view>
        </view>
      </mc-dialog>

      <!-- 储值卡转赠弹框 -->
      <mc-modal ref="CardTransfer" v-if="list.length > 0">
        <view class="modal-dialog-storeCard">
          <view class="transfer-box">
            <view class="img" :style="'background-image:url(' + list[currentIndex].cardStylePic + ') ;background-size: 100% 100%;background-repeat: no-repeat;'" v-if="list[currentIndex].cardStylePic">
              <view class="infor-box" style="width: 80%">
                <view class="num">No:{{ list[currentIndex].cardNo }}</view>
                <view class="price"><text class="font12">￥</text>{{ list[currentIndex].faceValue }}</view>
              </view>
            </view>
            <view class="tf-tit">转赠标题</view>
            <view class="input-box input-box_dis">
              <input class="inputc" @blur="inputValuetap" :value="inputValue" placeholder="请输入转赠标题" maxlength="15" />
              <text>{{ inputValue.length }}/15</text>
            </view>
            <view class="tf-tit">祝福语</view>
            <view class="input-box input-box_disc">
              <textarea class="texc" auto-height @blur="textValuetap" placeholder-style="texp" placeholder="请输入祝福语" maxlength="30" :value="textValue"></textarea>
              <text v-if="platform != 'mp-alipay'">{{ textValue.length }}/30</text>
            </view>
          </view>
        </view>
        <!--btns-->
        <view class="tapbtns">
          <!--生成海报-->
          <!-- <view class="cbtn cposter">
            <view @click="HandlePoster">生成海报</view>
          </view> -->
          <view class="cbtn cposter disabled">
            <view>生成海报</view>
          </view>
          <!--发送好友-->
          <view class="cbtn cfriend" @click="sendfriend">
            <mc-share btntype="1" shareType="nativeShare" :shareDataGlobal="shareData">
              <text>发送好友</text>
            </mc-share>
          </view>
        </view>
      </mc-modal>
      <!--储值卡海报-->
      <mc-poppay @closeCB="closepal" ref="popPay"></mc-poppay>

      <!--生成海报弹框-->
      <mc-share :isShowPosterQR="isShowPoster" :shareDataGlobal="posterdata" v-if="isShowPoster" @closeCB="closeQrSharePop">
        <text>生成海报</text>
      </mc-share>
      <!-- 授权弹窗 -->
      <mc-modal ref="authDialog">
        <view class="authcontent">
          <view class="closeico" @click="closepop"></view>
          <view class="t1"
            >感谢您选择储值卡服务，我们非常注重您的个人信息安全和隐私保护。依据最新法律要求，使用我们产品前，请仔细阅读并同意<text class="fc_default" @click="gotoPage" :data-url="agreeUrl">《服务协议和隐私政策》</text
            >，以便我们向您提供更优质的服务！ 为保障产品正常使用，需点击下方接受并授权按钮，我们承诺将尽全力保护您的个人信息及合法权益，再次感谢您的信任！</view
          >
          <view class="t2">*根据法律规定，您若不同意将无法使用储值卡相关功能</view>
        </view>
      </mc-modal>
    </view>
  </view>
</template>

<script>
  import mcDialog from '../components/mc-dialog/mc-dialog'
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        list: [],
        pageIndex: 1,
        pageSize: 10,
        tabsData: [
          {
            Name: '储值卡',
            cur: true,
            type: 1,
          },
          {
            Name: '实体卡',
            cur: false,
            type: 2,
          },
          {
            Name: '已失效',
            cur: false,
            type: 3,
          },
        ],
        currentTabsIndex: 0,
        //顶部 储值卡  实体卡  无效 三种
        currentIndex: 0,
        //选中的item
        isShowCode: false,
        //券码展示
        isShowPayDialog: false,
        //展示充值弹框
        isShowInfor: false,
        //是否展示 详细说明
        isShowPoster: false,
        //海报弹框
        posterdata: {},
        //生成海报的数据
        cardDetailData: {
          name: '',
          faceValue: '',
          shopDTOListNew: '',
          times: '',
          desc: '',
        },
        //获取卡的充值梯度  说明解绑等信息
        itemCardCodeData: {},
        //二维码以及条码信息
        payDialogContent: {
          tit: '',
          subtit: '',
          cancleBtn: '',
          //为空时候不显示
          confirmBtn: '立即充值',
          isShowBottomBtn: true,
          //显示底部按钮
          isShowClose: true, //是否展示X 关闭
        },
        priceList: [
          { Name: '50', cur: true, promotion: 0 },
          { Name: '100', cur: false, promotion: 0 },
          { Name: '200', cur: false, promotion: 0 },
          { Name: '500', cur: false, promotion: 0 },
          { Name: '1000', cur: false, promotion: 0 },
          { Name: '其他金额', cur: false, promotion: 0 },
        ],
        currentPriceIndex: 0,
        inputValue: '送一份大礼，多一份感情',
        textValue: '最美好的事情就是默默的送出我的祝福，毫无保留',
        times: 0,
        //
        setTimeInterval: '',
        transferID: '',
        //转赠id
        SharePhoto: '',
        showView: false,
        authdata: '',
        baseInfo: {},
        //基础信息
        agreeUrl: 'v/general/customeagreement?agreementType=storecard',
        subscribeMessageConfig: [
          {
            msgkey: 601,
            // key值根据msg.js中的来
            template: null,
          },
          {
            msgkey: 602,
            // key值根据msg.js中的来
            template: null,
          },
        ],
      }
    },
    components: { mcDialog },
    props: {},
    computed: {
      ...mapGetters(['platform']),
    },
    onLoad: function (options) {
      this.currentTabsIndex = options.index ? options.index : 0

      if (!!options.index) {
        this.HandletabsBtn({
          currentTarget: {
            dataset: {
              index: 1,
            },
          },
        })
      } else {
        this.getList()
      }

      this.getscrollHeight()
      this.getbaseinfo()
      this.getAuthState()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.selectComponent('#pulldown')?.pullDownScrollTop()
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
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage(e) {
      // if (!!e && e.from != 'button') {
      //   return {
      //     title: `我的卡包`,
      //     path: this.shareUrl,
      //     imageUrl: '', //后期需要完善
      //   }
      // } else {
      //   //转赠弹框中的分享
      //   this.$hideModal({ name: 'CardTransfer' })
      //   let img = this.SharePhoto // common.formatImgUrl(this.data.SharePhoto, 750, 600, 0);

      //   let miniurl = `v/storedCard/cardTransfer/index?id=${this.transferID}&inputTitle=${this.inputValue}&textValue=${this.textValue}` //跳转链接;

      //   let shareUrl = '/pages/index/index?q=' + encodeURIComponent(miniurl)
      //   console.log('title', this.inputValue)
      //   console.log('path', shareUrl)
      //   console.log('imageUrl', img)
      //   return {
      //     title: this.inputValue,
      //     path: shareUrl,
      //     imageUrl: img,
      //   }
      // }

      // this.$hideModal({ name: 'CardTransfer' })
      return this.shareData
    },

    onReachBottom() {
      this.getList()
    },

    onPullDownRefresh() {
      uni.stopPullDownRefresh()
      this.pageIndex = 1
      this.list = []
      this.showView = false
      this.getList()
    },

    methods: {
      showposterpng() {},
      //点击item
      handleItemTap(e) {
        if (this.currentTabsIndex == 2) return
        let toucheIndex = e.currentTarget.dataset.index
        this.list.forEach((item, index) => {
          if (index == toucheIndex) {
            item.isShowItemBtm = !item.isShowItemBtm

            if (item.isShowItemBtm) {
              this.getCardDetail(item.cardTempId) //获取卡的配置 定价梯度 详细说明 等信息
            }
          } else {
            item.isShowItemBtm = false
          }
        })
        this.currentIndex = toucheIndex
        this.$forceUpdate()
      },

      //长按item
      handleItemLongTap(e) {
        if (this.currentTabsIndex == 2) return
        let toucheIndex = e.currentTarget.dataset.index
        let item = this.list[toucheIndex]
        this.list[toucheIndex] = item
        this.currentIndex = toucheIndex
        this.getCardCode()
      },

      //转赠时候生成转赠海报
      HandlePosterShare() {
        const miniurl = `v/storedCard/cardTransfer/index?id=${this.transferID}&inputTitle=${this.inputValue}&textValue=${this.textValue}`
        const curItemData = this.list[this.currentIndex]
        this.posterdata = {
          titType: 4,
          storedCardImg: 'https://i1.mallcoo.cn/sp_mall/67vfx207-7ee8-4627-ae21-fb0f450cd13d.png',
          otherData: {
            infor: this.inputValue,
            name: curItemData.cardTempName,
            num: curItemData.cardNo,
          },
          Bonus: '',
          SkuPrice: curItemData.faceValue,
          MarketPrice: 0,
          Name: this.textValue,
          //商品名称
          goodsImg: curItemData.cardStylePic,
          //商品图片
          title: this.textValue,
        }

        //非微信环境二维码地址
        if (this.platform != 'mp-weixin') {
          this.posterdata.unionQrcode = location.origin + encodeURIComponent(`/v/index/index?mid=${this.$store.getters.mid}&url=${encodeURIComponent(miniurl)}`)
        } else {
          //分享链接地址
          this.posterdata.miniQrcode = this.$store.getters.domain + `${process.env.VUE_APP_API_LITEAPP}/` + 'WxMiniAppCode/GetWxaShortCode?appId=' + this.$store.getters.ext.appId + '&path=' + encodeURIComponent(miniurl) + '&mallId=' + this.$store.getters.mid
        }

        //云闪付中的分享地址
        if (this.$store.getters.isInsideWallet) {
          this.posterdata.unionQrcode = location.origin + encodeURIComponent(`/v/index/index?mid=${this.$store.getters.mid}&url=${encodeURIComponent(miniurl)}`) //非微信环境二维码地址
          this.shareData = Object.assign({}, this.shareData, {
            title: this.posterdata.Name,
            imageUrl: this.posterdata.goodsImg,
            path: location.origin + encodeURIComponent(`/v/index/index?mid=${this.$store.getters.mid}&url=${encodeURIComponent(miniurl)}`),
          })
        }
      },
      //发送好友
      sendfriend() {
        let img = this.posterdata.goodsImg
        let miniurl = `v/storedCard/cardTransfer/index?id=${this.transferID}&inputTitle=${this.inputValue}&textValue=${this.textValue}` //跳转链接;
        let shareUrl = '/pages/index/index?q=' + encodeURIComponent(miniurl)
        this.shareData = Object.assign({}, this.shareData, {
          title: this.inputValue,
          imageUrl: img,
          path: location.origin + encodeURIComponent(`/v/index/index?mid=${this.$store.getters.mid}&url=${encodeURIComponent(miniurl)}`),
        })
        // this.$hideModal({ name: 'CardTransfer' })
      },

      //显示分享海报弹框
      HandlePoster() {
        this.isShowPoster = true
        this.HandlePosterShare()
        this.$hideModal({ name: 'CardTransfer' })
      },

      //转赠点击postNewData//用于区分点击分享后更新输入内容
      async handleTransferClick() {
        const res = await this.$axios({
          url: `api/prevaluecard/cardGift/sendAsGift`,
          data: {
            mallId: this.$store.getters.mid,
            cardNo: this.list[this.currentIndex].cardNo,
            message: this.textValue,
            title: this.inputValue,
          },
        })
        if (res.m === 1) {
          if (res?.d?.data?.id) {
            this.$showModal({
              name: 'CardTransfer',
              title: '请确认需要转赠的卡片',
              showCloseBtn: true,
              showConfirm: false,
              showCancel: false,
              // content: '解绑后卡包将移除此卡',
              success: (res) => {},
            })
            this.transferID = res.d.data.id
            this.HandlePosterShare()
          } else {
            this.$common.showToast(res.d.msg)
          }
        } else {
          this.$common.showToast(res.e)
        }
      },

      //充值金额输入
      handleBlur(e) {
        if (this.$common.isNullOrEmpty(e.detail.value)) {
          this.priceList[5].Name = '其他金额'
          this.priceList[5].promotion = 0
        } else {
          let promotionInfo = 0
          const value = e.detail.value
          if (this.cardDetailData?.hasPromotion && value >= this.cardDetailData?.promotionLimit) {
            if (this.cardDetailData.chargePromotionType == 1) {
              promotionInfo = this.cardDetailData.chargePromotionValue
            }
            if (this.cardDetailData.chargePromotionType == 2) {
              promotionInfo = parseFloat(value * this.cardDetailData.chargePromotionValue).toFixed(2)
            }
          }
          this.priceList[5].Name = value
          this.priceList[5].promotion = promotionInfo
        }
      },

      //价格选择
      handlePriceSelected(e) {
        let curindex = e.currentTarget.dataset.index
        this.priceList.forEach((item, index) => {
          if (index == curindex) {
            item.cur = true
          } else {
            item.cur = false
          }

          if (index == curindex && index == this.priceList.length - 1 && !this.$common.isNullOrEmpty(item.Name)) {
            item.Name = ''
          }
        })
        this.currentPriceIndex = curindex
      },

      //确认支付
      async HandlePayConfirm() {
        if (this.isShowPayDialog) {
          // 消息模板以后需要再放开
          // const { applyId } = await this.$common.requestSubscribeMessage({ subscribeMessageConfig: this.subscribeMessageConfig, msgkey: 601 })
          const res = await this.$axios({
            url: `api/prevaluecard/order/submit`,
            data: {
              mallId: this.$store.getters.mid,
              chargeAmount: this.priceList[this.currentPriceIndex].Name,
              orderType: 2,
              //1|购卡 2|充值
              dataSource: 11,
              //数据来源 11| 微信小程序
              cardStyleId: this.list[this.currentIndex].cardTempId,
              //卡样ID
              cardNo: this.list[this.currentIndex].cardNo,
              // msgAuthApplyId: applyId,
            },
          })

          if (res.m === 1) {
            let result = res.d.data

            if (!this.$common.isNullOrEmpty(result)) {
              this.$refs.popPay.accquireOrderInfo(result.PayOrderID)
            } else {
              this.$common.showToast(res?.d?.msg ? res.d.msg : '充值失败')
            }
          } else {
            this.$common.showToast(res?.d?.msg ? res.d.msg : '充值失败')
          }
        }

        this.isShowPayDialog = false
        this.isShowInfor = false
      },

      async payconfirm(e) {
        const res = await this.$axios({
          url: `api/prevaluecard/order/submit`,
          data: {
            mallId: this.$store.getters.mid,
            chargeAmount: this.priceList[this.currentPriceIndex].Name,
            orderType: 2,
            //1|购卡 2|充值
            dataSource: 11,
            //数据来源 11| 微信小程序
            cardStyleId: this.list[this.currentIndex].cardTempId,
            //卡样ID
            cardNo: this.list[this.currentIndex].cardNo,
            msgAuthApplyId: e?.applyId,
          },
        })
        if (res.m === 1) {
          let result = res.d.data

          if (!this.$common.isNullOrEmpty(result)) {
            if (result?.payAmount > 0) {
              this.$refs.popPay.accquireOrderInfo(result.PayOrderID)
            } else {
              var _urlPayResult = `/v/storedCard/payresult/result?orderTradeNo=${result.orderTradeNo}`
              this.$common.goRoutePage({ url: _urlPayResult })
            }
          } else {
            this.$common.showToast(res?.d?.msg ? res.d.msg : '充值失败')
          }
        } else {
          this.$common.showToast(res?.d?.msg ? res.d.msg : '充值失败')
        }
      },

      //支付关闭
      closepal() {
        const orderUrl = `v/storedCard/order/index?orderType=3`
        this.$common.goRoutePage({ url: orderUrl })
      },

      // 海报关闭
      closeQrSharePop() {
        this.isShowPoster = false
      },

      //支付取消
      HandlePayCancle() {
        this.isShowPayDialog = false
        this.isShowInfor = false
      },

      //item 底部btn 处理
      HandleNormBtn(e) {
        let seletedIndex = e.currentTarget.dataset.index

        if (seletedIndex == 1) {
          //充值
          this.isShowPayDialog = true
          this.payDialogContent = {
            tit: '商场尊享卡',
            subtit: '',
            cancleBtn: '',
            //为空时候不显示
            confirmBtn: '立即充值',
            isShowBottomBtn: this.cardDetailData.hasPromotion && this.cardDetailData.pricePromotionInfo != '' ? false : true, //显示底部按钮
            //显示底部按钮
            isShowClose: true, //是否展示X 关闭
          }
        } else if (seletedIndex == 2) {
          // 转赠
          this.handleTransferClick()
        } else if (seletedIndex == 3) {
          // 解绑以及详细说明 == 1 储值卡 弹出详细说明
          if (this.currentTabsIndex == 0) {
            this.isShowInfor = true
            this.payDialogContent = {
              tit: '',
              subtit: '',
              cancleBtn: '',
              //为空时候不显示
              confirmBtn: '知道了',
              isShowBottomBtn: true,
              //显示底部按钮
              isShowClose: false, //是否展示X 关闭
            }
          } else {
            // 解绑
            this.$showModal({
              name: 'unbindDialog',
              title: '确定需要解绑吗？',
              confirmText: '确定解绑',
              content: '解绑后卡包将移除此卡',
              success: (res) => {
                if (res.confirm) {
                  this.HandleBindCard()
                }
              },
            })
          }
        }
      },

      //二维码刷新
      HandleRefreshCardCode() {
        this.itemCardCodeData.qrCodeShowLoading = true
        setTimeout(() => {
          this.getCardCode(true)
        }, 500)
      },

      HandleShowCode(e) {
        //用于区分 刷新 跟显示
        if (this.currentTabsIndex != 2) {
          let curindex = e.currentTarget.dataset.curindex
          this.currentIndex = curindex
          this.getCardCode()
        }
      },

      closeCodeAlert() {
        this.isShowCode = false
      },

      getscrollHeight() {
        setTimeout(async () => {
          const res1 = await this.$common.queryElementInfoSync('#top')
          const res2 = await this.$common.queryElementInfoSync('#bottom')
          this.windowHeight = this.windowHeight - res1.height + 50
        }, 1000)
      },

      HandletabsBtn(e) {
        let curindex = e.currentTarget.dataset.index
        this.tabsData.forEach((item, index) => {
          if (index == curindex) {
            item.cur = true
          } else {
            item.cur = false
          }
        })
        this.currentTabsIndex = curindex
        this.pageIndex = 1
        this.list = []
        this.showView = false
        this.getList()
      },

      //判断是否授权 一次性授权当点击授权后再进入就不会再弹框
      async getAuthState() {
        const res = await this.$axios({
          url: `api/prevaluecard/grantRecord/getByUser`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          this.authdata = res.d.data
          this.checkauth()
        }
      },

      //关闭授权弹框
      closepop() {
        this.$hideModal({ name: 'authDialog' }) //强制返回
        this.cancelAuth()
      },

      //不同意授权
      cancelAuth() {
        if (getCurrentPages().length === 1) {
          //说明当前是第一页
          this.$common.goHomePage()
        } else {
          //返回上一页
          uni.navigateBack({
            delta: 1,
          })
        }
      },

      //同意授权
      async confirmAuth() {
        const res = await this.$axios({
          url: `api/prevaluecard/GrantRecord/Confirm`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (!(res.m === 1 && res.d.bizCode === 1)) {
          this.cancelAuth()
        }
      },

      checkauth() {
        let baseInfo = this.baseInfo
        let authdata = this.authdata

        if (baseInfo.grantNeed && (authdata == null || authdata.grant == false)) {
          //出授权弹框
          this.$showModal({
            name: 'authDialog',
            title: '服务协议和隐私政策',
            confirmText: '接受并授权',
            cancelText: '不同意',
            success: (res) => {
              if (res.confirm) {
                this.confirmAuth()
              } else {
                this.cancelAuth()
              }
            },
          })
        }
      },

      //获取计处配置
      async getbaseinfo() {
        const res = await this.$axios({
          url: `api/prevaluecard/baseConfig/get`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          if (res?.d?.data) {
            let result = res.d.data
            this.tabsData[0].Name = result.name
            this.baseInfo = result
          }

          this.checkauth()
        }
      },

      //解绑实体卡
      async HandleBindCard(e) {
        const res = await this.$axios({
          url: `api/prevaluecard/card/unBindEntityCard`,
          data: {
            mallId: this.$store.getters.mid,
            cardNo: this.list[this.currentIndex].cardNo,
          },
        })

        if (res.m === 1) {
          if (res?.d?.bizCode === 1) {
            this.$common.showToast('解绑成功')
            this.pageIndex = 1
            this.list = []
            this.showView = false
            this.getList()
          } else {
            this.$common.showToast(res?.d?.msg ? res.d.msg : '解绑失败，请重试')
          }
        } else {
          this.$common.showToast(res?.d?.e ? res.d.e : '解绑失败，请重试')
        }
      },

      //获取二维码
      async getCardCode(isRefresh) {
        let self = this
        this.itemCardCodeData.qrCodeShowLoading = true
        const res = await this.$axios({
          url: `api/prevaluecard/card/getQRCode`,
          data: {
            mallId: self.$store.getters.mid,
            cardNos: self.list[self.currentIndex].cardNo,
          },
        })
        if (res.m === 1) {
          if (res?.d?.data) {
            let result = res.d.data
            result.cardTempName = self.list[self.currentIndex].cardTempName
            result.cardNo = self.list[self.currentIndex].cardNo
            result.qrCodeShowLoading = false
            result.qrCodeUrl = this.$store.getters.domain + 'a/home/' + this.$store.getters.mid + '/service/CreateQrCode?code=' + result.qrCode + '&w=440&h=440'
            result.barCodeUrl = this.$store.getters.domain + 'a/home/' + this.$store.getters.mid + '/service/CreateBarCode?code=' + result.qrCode + '&w=710&h=140'

            if (result?.expires && result?.serverTime) {
              result.expires = self.$common.dateFormat(result.expires, 'yyyy/MM/dd HH:mm:ss')
              result.serverTime = self.$common.dateFormat(result.serverTime, 'yyyy/MM/dd HH:mm:ss')
              result.expiresTimes = (new Date(result.expires).getTime() - new Date(result.serverTime).getTime()) / 1000
            } else {
              result.expiresTimes = 0
            }
            if (isRefresh) {
              self.itemCardCodeData = result
            } else {
              self.isShowCode = true
              self.itemCardCodeData = result
            }
          } else {
            self.$common.showToast(res?.d?.msg)
          }
        } else {
          self.$common.showToast(res.e)
        }
      },

      async getCardDetail(id) {
        let self = this
        const res = await this.$axios({
          url: `api/prevaluecard/cardTemplate/getDetail`,
          data: {
            mallId: this.$store.getters.mid,
            cardTempId: id,
          },
        })
        if (res.m === 1) {
          if (res?.d?.data?.detail) {
            let result = res.d.data.detail
            let list = result.chargeLadders
            let listItem = self.list[self.currentIndex]
            result.shopDTOListNew = result.shopDTOList.map((item) => {
              return item.name
            })
            result.times = `${listItem.validityBeginDate}至${listItem.validityEndDate}`
            result.shopDTOListNew = result.shopDTOListNew?.length > 0 ? result.shopDTOListNew.join('；') : ''
            result.pricePromotionInfo = ''
            if (result.hasPromotion && !self.$common.isNullOrEmpty(result.chargePromotionType)) {
              result.pricePromotionInfo =
                result.chargePromotionType == 1
                  ? result.promotionLimit > 0
                    ? `充值满${result.promotionLimit}立减${result.chargePromotionValue}`
                    : `充值立减${result.chargePromotionValue}`
                  : result.promotionLimit > 0
                  ? `充值满${result.promotionLimit}立享${result.chargePromotionValue}折优惠`
                  : `充值立享${result.chargePromotionValue}折优惠`
            }
            self.cardDetailData = result

            if (list?.length > 0) {
              let newlist = []
              list.forEach((item) => {
                newlist.push({ Name: item.price, cur: false, promotion: item.promotion })
              })
              self.priceList = newlist.concat({
                Name: '其他金额',
                cur: false,
                promotion: 0,
              })
            }
          }
        } else {
          this.$common.showToast(res.e)
        }
      },

      async getList() {
        //first:是否初次加载
        let self = this
        const res = await this.$axios({
          url: `api/prevaluecard/card/getList`,
          data: {
            mallId: self.$store.getters.mid,
            pageIndex: self.pageIndex,
            pageSize: self.pageSize,
            type: self.tabsData[self.currentTabsIndex].type,
          },
        })
        uni.showLoading({
          title: '加载中...',
        })
        if (res.m === 1) {
          uni.hideLoading()
          if (res?.d?.data?.cardList?.length > 0) {
            const result = res.d.data.cardList
            self.handelResult(result)
            self.showView = true
            self.pageIndex += 1
            self.selectComponent('#pulldown')?.loadingStatus(2, result.length === self.pageSize)
          } else {
            if (self.pageIndex === 1) {
              self.list = []
            }

            self.showView = true
            self.selectComponent('#pulldown')?.loadingStatus(0, self.pageIndex === 1)
          }

          self.showView = true
          self.$forceUpdate()
        } else {
          uni.hideLoading()
          self.$common.showToast(res?.d?.msg)
          self.showView = true
          self.selectComponent('#pulldown')?.loadingStatus(-1)
        }
      },

      handelResult(data) {
        data.forEach((item) => {
          item.expireTime = this.$common.isNullOrEmpty(item.expireTime) ? '' : this.$common.dateFormat(item.expireTime, 'yyyy-MM-dd HH:mm:ss')
          item.cardStylePic = this.$common.formatImgUrl(item.cardStylePic, 343 * 2, 420, 0, 100, 'png')
          item.cardTempName = this.$common.isNullOrEmpty(item.cardTempName) && this.currentTabsIndex === 1 ? '实体卡' : item.cardTempName
        })
        this.list = this.list.concat(data)
      },

      inputValuetap(e) {
        this.inputValue = e.detail.value
      },

      textValuetap(e) {
        this.textValue = e.detail.value
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
  }
</style>
<style lang="scss" scoped>
  @import 'index.scss';
</style>
