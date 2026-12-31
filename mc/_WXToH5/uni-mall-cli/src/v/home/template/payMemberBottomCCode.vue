<template>
  <view>
    <view class="pm-b-content" :style="{ background: BottomColor }" v-if="!hideComponent">
      <view class="pm-b-inner" v-if="style === 1">
        <view class="l">
          <view class="icon i1" v-if="showShare">
            <image class="img" :src="ShareBtnImg" mode="aspectFit" @tap="openShare" />
          </view>
          <view class="line" v-if="showShare && showExchange"></view>
          <view class="icon i2" v-if="showExchange" @tap="gotoRec" :data-url="redeemCode">
            <image class="img" :src="ExchangeBtnImg" mode="aspectFit" />
          </view>
        </view>
        <view class="r" :style="{ marginLeft: showShare || showExchange ? '24rpx' : '' }" v-if="CardLevelID === 0">
          <view class="btn btn1" :style="{ background: BtnBGColor, color: BtnFontColor }">
            <view class="t2" style="text-align: center; padding-right: 0">当前暂无活动，敬请期待</view>
          </view>
        </view>
        <view class="r" :style="{ marginLeft: showShare || showExchange ? '24rpx' : '' }" v-else>
          <view class="btn btn1" :style="{ background: BtnBGColor, color: BtnFontColor }" @tap="gotoPage" :data-url="joinMemberurl">
            <view class="t1" :style="{ borderTopColor: LeftBtnBGColor, color: LeftBtnFontColor }">
              <view class="t1-p"
                >¥{{ price }}<text class="txt">{{ validate ? '/' + validate : '' }}</text></view
              >
            </view>
            <view class="t2">{{ payTxt }}</view>
          </view>
        </view>
      </view>
      <view class="pm-b-inner" v-if="style === 2">
        <view class="l">
          <view class="icon i1" v-if="showShare">
            <image class="img" :src="ShareBtnImg" mode="aspectFit" @tap="openShare" />
          </view>
        </view>
        <view class="r" v-if="CardLevelID === 0">
          <view class="btn btn2" :style="{ background: BtnBGColor, color: BtnFontColor }">
            <view class="t1" style="text-align: center">
              <text class="p">当前暂无活动，敬请期待</text>
            </view>
          </view>
        </view>
        <view class="r" v-else>
          <view class="btn btn2" :style="{ background: BtnBGColor, color: BtnFontColor }" @tap="gotoPage" :data-url="joinMemberurl">
            <view class="t1">
              <text class="p">{{ payTxt }}</text>
              <text class="m">¥{{ price }}</text>
              <text class="c">{{ validate ? '/' + validate : '' }}</text>
            </view>
          </view>
        </view>
      </view>
    </view>
    <view class="m-box" :class="{ active: showPoster }" :catchtouchmove="true">
      <view class="m-mask" :catchtouchmove="true"></view>
      <view class="m-c">
        <canvas class="canvas" id="myCanvas" canvas-id="myCanvas" style="height: 440px; width: 343px"></canvas>
        <image class="canvas-img" :src="canvasImage" mode="widthFix" @longtap="canvasT" :show-menu-by-longpress="true" />
        <view class="btns">
          <!-- <view class="b l-b" @tap="openShareBtns">
            <view class="r_img">
              <image class="_img" :src="shareBtn" mode="aspectFit" />
            </view>
            <view class="t">分享好友</view>
            <button hover-class="none" open-type="share" class="bar"></button>
          </view> -->
          <view class="b r-b" @tap="saveShare">
            <view class="r_img">
              <image class="_img" :src="downloadBtn" mode="aspectFit" />
            </view>
            <view class="t">保存图片</view>
          </view>
        </view>
      </view>
      <view class="hbsharepop" :style="showPoster ? 'bottom:0' : 'bottom:-100%'" @touchmove.stop.prevent="preventTouchMove">
        <!-- #ifdef H5 -->
        <button hover-class="none" @tap="sharefriend" class="bar"> 发送给朋友 </button>
        <!-- #endif -->

        <!-- #ifdef MP-WEIXIN || MP-ALIPAY -->
        <button hover-class="none" open-type="share" class="bar"> 发送给朋友</button>
        <!-- #endif -->

        <!-- <view class="bar" @tap="sendposter">生成海报</view> -->
        <view class="bar mart10" @tap="closeShare">取消</view>
      </view>
      <template v-if="isshowshare">
        <!--H5分享弹框-->
        <view class="sharebox" v-if="isShowpop">
          <view class="atit">
            <text>分享到：</text>
            <text class="closeico" @tap="closepal"></text>
          </view>
          <view class="shareitems">
            <view class="sitem" v-for="(item, index) in shareicons" :key="index" :data-name="item.sname" @tap="atap">
              <view class="sico" :class="item.sico"></view>
              <view>{{ item.sname }}</view>
            </view>
          </view>
        </view>
        <!--点击微信时提示-->
        <view class="weixintip" v-if="wxshow">
          <image src="https://i1.mallcoo.cn/sp_mall/8dd1lc97-044f-4fcf-9a9e-88f3e128c333.png" class="img"></image>
          <view class="word">点击右上角，分享微信好友或朋友圈</view>
        </view>
      </template>
    </view>
  </view>
</template>

<script>
  import { mapState, mapGetters } from 'vuex'
  const payOptions = {
    1: '立即开通',
    2: '立即续费',
    3: '立即激活',
    5: '立即续费',
    6: '立即激活',
  }
  export default {
    data() {
      return {
        style: 1,
        BottomColor: '',
        BtnBGColor: '',
        BtnFontColor: '',
        ShareBtnImg: '',
        ShareImg: '',
        ExchangeBtnImg: '',
        LeftBtnBGColor: '',
        LeftBtnFontColor: '',
        price: '',
        validate: '',
        showShare: false,
        showExchange: false,
        memberPlusStatus: '',
        payTxt: '',
        joinMemberurl: '',
        redeemCode: '',
        showPoster: false,
        shareBtn: '',
        downloadBtn: '',
        canvasImage: '',
        hideComponent: true,
        CardLevelID: '',
        CanBuy: true,
        isshowshare: false,
        wxshow: false,
        shareicons: [
          { sico: 'sico1', sname: '微信' },
          { sico: 'sico2', sname: '新浪微博' },
          { sico: 'sico3', sname: 'QQ空间' },
        ],
        isShowpop: false,
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain', 'appId', 'payVipCardSwiper']),
      ...mapState({}),
    },
    props: ['messages'],
    watch: {
      messages: {
        handler(val) {
          if (!val) return
          const datas = val.datas
          if (datas.ShareBtnImg) {
            datas.ShareBtnImg = this.$common.formatImgUrl(datas.ShareBtnImg, 60, 66, 0, 100, '_raw')
          }
          if (datas.ExchangeBtnImg) {
            datas.ExchangeBtnImg = this.$common.formatImgUrl(datas.ExchangeBtnImg, 60, 66, 0, 100, '_raw')
          }
          if (datas.ShareImg) {
            datas.ShareImg = this.$common.formatImgUrl(datas.ShareImg, 686, 686, 1, 100)
          }
          datas.style = datas.CardStyle
          Object.assign(this.$data, datas)
        },
        immediate: true,
      },
      payVipCardSwiper: {
        handler(val) {
          const { CardLevelID, hideComponent } = val
          this.getFoolter(CardLevelID, hideComponent)
        },
        immediate: false,
        deep: true,
      },
    },
    mounted() {
      this.getFoolter()
      this.joinMemberurl = this.domain + 'a/vip/' + this.mid + '/order/confirm'
      this.redeemCode = this.domain + 'a/vip/' + this.mid + '/RedeemCode'
      this.$nextTick(() => {
        this.setMenu()
        this.shareBtn = this.$common.formatImgUrl('sp_mall/74709641-6c47-4db1-8f29-49b0995046b4.png', 90, 90, 2, 100)
        this.downloadBtn = this.$common.formatImgUrl('sp_mall/737e9b13-7d6e-4926-86f7-7443bdb23213.png', 90, 90, 2, 100)
        this.drawPoster()
      })
    },
    methods: {
      async getFoolter(CardLevelID = '', hideComponent = false) {
        this.hideComponent = hideComponent
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_VIP}/MemberPlus/GetFoolter`,
          data: {
            CardLevelID,
            MallID: this.mid,
          },
        })
        if (res.m === 1 && res.d) {
          const { ShowPrice, IsShare, IsShowRedeem, MemberPlusStatus, CardLevelID, ValidDate } = res.d
          this.validate = this.changeValidate(ValidDate)
          this.price = ShowPrice
          this.showShare = IsShare
          this.showExchange = IsShowRedeem
          this.memberPlusStatus = MemberPlusStatus
          this.payTxt = payOptions[MemberPlusStatus]
          this.CardLevelID = CardLevelID
          this.joinMemberurl = this.domain + 'a/vip/' + this.mid + '/order/confirm?paymemberID=' + CardLevelID
        }
      },
      changeValidate(val) {
        if (!val) return ''
        const obj = Object.keys(val).find((f) => val[f] !== 0)
        if (!obj) return ''
        if (val[obj] == 1) {
          return {
            Year: '年',
            Quarter: '季度',
            Month: '月',
            Day: '天',
          }[obj]
        }
        return (
          val[obj] +
          {
            Year: '年',
            Quarter: '个季度',
            Month: '个月',
            Day: '天',
          }[obj]
        )
      },
      gotoRec(e) {
        if (e.currentTarget.dataset.url) {
          this.$common.goRoutePage({ url: e.currentTarget.dataset.url })
        }
      },
      gotoPage(e) {
        if (!this.CanBuy) {
          uni.showToast({
            title: '当前有退款正在处理，无法切换卡级',
            icon: 'none',
          })
          return
        }
        if (e.currentTarget.dataset.url) {
          this.$common.goRoutePage({ url: e.currentTarget.dataset.url })
        }
      },
      getInfo() {
        return new Promise(async (resolve, reject) => {
          const res = await this.$axios({
            url: `${process.env.VUE_APP_API_VIP}/MemberPlus/Get`,
            data: {
              MallID: this.mid,
            },
          })
          if (res.m === 1) {
            const { NickName, Avatar, CanBuy } = res.d
            this.CanBuy = CanBuy
            resolve({ NickName, Avatar })
          } else {
            reject({ NickName: null, Avatar: null })
          }
        })
      },
      openShare() {
        this.showPoster = true
        this.$store.dispatch('headSideBar/setPayVipShare', {
          title: '付费会员分享',
          path: '/v/home/payvip/index?mid=' + this.mid,
          imageUrl: this.canvasImage,
        })
      },
      closeShare() {
        this.showPoster = false
      },
      saveShare() {
        uni.showToast({
          title: '长按图片保存',
          icon: 'none',
        })
      },
      openShareBtns() {
        uni.showToast({
          title: '长按图片发送给好友',
          icon: 'none',
        })
      },
      canvasToImage() {
        const self = this
        const dpr = uni.getSystemInfoSync().pixelRatio
        uni.canvasToTempFilePath({
          destWidth: 343 * dpr,
          destHeight: 440 * dpr,
          canvasId: 'myCanvas',
          success: (res) => {
            self.canvasImage = res.tempFilePath
          },
        })
      },
      async drawPoster() {
        const self = this
        self.ctx = uni.createCanvasContext('myCanvas')
        self.ctx.rect(0, 0, 343, 440)
        self.ctx.setFillStyle('#ffffff')
        self.ctx.fill()
        await Promise.all([self.drawShareImage(), self.drawAvatar(), self.drawQrcode()])
        self.ctx.draw()
        setTimeout(() => self.canvasToImage(), 300)
      },
      drawShareImage() {
        const self = this
        return new Promise((resolve, reject) => {
          uni.downloadFile({
            url: self.ShareImg,
            success: (res) => {
              self.ctx.drawImage(res.tempFilePath, 0, 0, 343, 343)
              resolve()
            },
            fail: (res) => {
              resolve(res)
            },
          })
        })
      },
      async drawAvatar() {
        const self = this
        const { NickName, Avatar } = await self.getInfo()
        return new Promise((resolve, reject) => {
          uni.downloadFile({
            url: self.$common.formatImgUrl(Avatar, 90, 90, 2, 100),
            success: (res) => {
              self.ctx.save()
              self.ctx.setFillStyle('#fff')
              self.ctx.beginPath()
              self.ctx.arc(40.5, 389.5, 22.5, 0, 2 * Math.PI)
              self.ctx.clip()
              self.ctx.drawImage(res.tempFilePath, 18, 367, 45, 45)
              self.ctx.closePath()
              self.ctx.restore()
              self.ctx.setFillStyle('#666')
              self.ctx.setFontSize(14)
              self.ctx.fillText(NickName, 76, 380)
              self.ctx.restore()
              self.drawRoundRectPath(self.ctx, 76, 395, 118, 12, 4)
              self.ctx.setFontSize(12)
              self.ctx.fillText('快来一起解锁特权吧~', 78, 404)
              self.ctx.restore()
              resolve()
            },
            fail: (res) => {
              resolve(res)
            },
          })
        })
      },
      drawRoundRectPath(ctx, x, y, w, h, r) {
        ctx.save()
        if (w < 2 * r) {
          r = w / 2
        }
        if (h < 2 * r) {
          r = h / 2
        }
        ctx.beginPath()
        ctx.setStrokeStyle('#f7f7f7')
        ctx.setFillStyle('#666666')
        ctx.setLineWidth(h)
        ctx.moveTo(x + r, y)
        ctx.arcTo(x + w, y, x + w, y + h, r)
        ctx.arcTo(x + w, y + h, x, y + h, r)
        ctx.arcTo(x, y + h, x, y, r)
        ctx.arcTo(x, y, x + w, y, r)
        ctx.stroke()
        ctx.closePath()
      },
      drawQrcode() {
        const self = this
        const miniurl = `a/vip/${this.mid}`
        let miniQrcode = ''
        //#ifdef MP-WEIXIN
        miniQrcode = `${this.domain}${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCode?appId=${this.appId}&path=${encodeURIComponent(miniurl)}&mallId=${this.mid}`
        //#endif
        //#ifndef MP-WEIXIN
        const url = encodeURIComponent(`${self.domain}/v/index/index?mid=${self.mid}&url=${self.pageUrl}`)
        miniQrcode = self.getQrCodeUrl({ url, w: 118, h: 118 })
        //#endif
        return new Promise((resolve, reject) => {
          uni.downloadFile({
            url: miniQrcode,
            success(res) {
              self.ctx.drawImage(res.tempFilePath, 258, 358, 65, 65)
              resolve()
            },
            error(res) {
              reject(res)
            },
          })
        })
      },
      getQrCodeUrl({ url, w, h }) {
        const qrCodeWebSite = `${this.domain}a/home/${this.mid}/service/CreateQrCode`
        return `${qrCodeWebSite}?code=${url}&w=${w}&h=${h}`
      },
      setMenu() {
        let query = uni.createSelectorQuery().in(this)
        //#ifdef MP-ALIPAY
        query = uni.createSelectorQuery()
        //#endif
        const _this = this
        query
          .select('.pm-b-content')
          .boundingClientRect((val) => {
            if (val && val.height) {
              _this.$store.dispatch('headSideBar/setBottomHeight', { bottomHeight: val.height + 10 + 'px', key: 'payvip' })
            }
          })
          .exec()
      },
      canvasT() {
        const self = this
        uni.getSetting({
          success(res) {
            //没有权限，发起授权
            if (!res.authSetting['scope.writePhotosAlbum']) {
              //#ifdef MP-ALIPAY
              self.saveFile()
              //#endif

              //#ifndef MP-ALIPAY
              uni.authorize({
                scope: 'scope.writePhotosAlbum',

                success() {
                  //用户允许授权，保存图片到相册
                  self.saveFile()
                },

                fail() {
                  //用户点击拒绝授权，跳转到设置页，引导用户授权
                  self.$common.showToast('图片保存失败，请开启图片保存权限')
                  uni.openSetting({
                    success() {
                      uni.authorize({
                        scope: 'scope.writePhotosAlbum',

                        success() {
                          self.saveFile()
                        },
                      })
                    },
                  })
                },
              })
              //#endif
            } else {
              //用户已授权，保存到相册
              self.saveFile()
            }
          },
        })
      },
      //保存文件
      saveFile() {
        const self = this
        uni.getImageInfo({
          src: self.canvasImage,

          fail() {},

          success(res) {
            uni.saveImageToPhotosAlbum({
              filePath: res.path,
              success: (data) => {
                uni.showToast({
                  title: '保存成功',
                  icon: 'success',
                  duration: 2000,
                })
              },
              fail: function (err) {
                if (err.errMsg === 'saveImageToPhotosAlbum:fail auth deny') {
                  this.$common.showToast('图片保存失败，请开启图片保存权限')
                  uni.openSetting({
                    success(settingdata) {
                      if (settingdata.authSetting['scope.writePhotosAlbum']) {
                        //.log('获取权限成功，给出再次点击图片保存到相册的提示。')
                      } else {
                        //console.log('获取权限失败，给出不给权限就无法正常使用的提示')
                      }
                    },
                  })
                }
              },

              complete(res) {},
            })
          },
        })
      },
      sharefriend() {
        //如果是云闪付环境直接调用云闪付的分享
        if (this.isInsideWallet) {
          // eslint-disable-next-line no-undef
          upsdk.appletSharePopup({
            success: function () {
              // 插件调用成功
            },
            fail: function () {
              // 插件调用失败
            },
          })
        } else {
          this.isShowpop = true
          this.isshowshare = true
        }
      },
      atap(e) {
        const href = window.location.href
        const name = e.currentTarget.dataset.name
        if (name === '微信') {
          this.wxshow = true
        } else if (name === '新浪微博') {
          const url = `http://service.weibo.com/share/share.php?title=${encodeURIComponent('付费会员分享')}&url=${encodeURIComponent(href)}`
          this.$common.goRoutePage({ url: url })
        } else if (name === 'QQ空间') {
          const url = `http://sns.qzone.qq.com/cgi-bin/qzshare/cgi_qzshare_onekey?url=${encodeURIComponent('付费会员分享')}&url=${encodeURIComponent(href)}`
          this.$common.goRoutePage({ url: url })
        }
      },
      //关闭分享
      closepal() {
        this.isShowpop = false
        this.isshowshare = false
        this.wxshow = false
      },
    },
  }
</script>
<style lang="scss">
  //分享
  .sharebox {
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    background: $white;
    z-index: 101;
    width: 70%;
    border-radius: 16rpx;
    padding: 40rpx 30rpx;
    .atit {
      @include flexform(2);
      font-size: $h4-font-size;
    }
    .closeico {
      position: absolute;
      right: 20rpx;
      top: 24rpx;
      transform: rotate(45deg);
      &:before,
      &:after {
        content: '';
        display: inline-block;
        width: 36rpx;
        height: 1rpx;
        background: $black;
      }
      &:after {
        transform: rotate(90deg);
        margin-left: -36rpx;
      }
    }
    .shareitems {
      @include flexform();
      .sitem {
        flex: 1;
        text-align: center;
        color: $level1-font-color;
        font-size: $h5-font-size;
        .sico {
          display: block;
          width: 48px;
          height: 48px;
          background: url(https://i1.mallcoo.cn/sp_mall/83dal16c-869c-4307-830a-34d2485afc8e.png) no-repeat;
          background-size: 100% auto;
          margin: 20rpx auto 10rpx;
        }
        .sico1 {
          background-position: 0 -159px;
        }
        .sico2 {
          background-position: 0 -106px;
        }
        .sico3 {
          background-position: 0 -53px;
        }
      }
    }
  }
  .weixintip {
    position: fixed;
    top: 100rpx;
    left: 0;
    width: 100%;
    z-index: 101;
    text-align: right;
    font-size: $h2-font-size;
    color: $white;
    .img {
      width: 100rpx;
      height: 210rpx;
      margin-right: 60rpx;
      margin-bottom: 40rpx;
    }
    .word {
      text-align: center;
    }
  }
  .pm-b-content {
    position: fixed;
    z-index: 9;
    bottom: 0;
    left: 0;
    right: 0;
    background: #fff;
    box-shadow: 0px -2rpx 32rpx 0px rgba(0, 0, 0, 0.08);
    border-radius: 45rpx 45rpx 0px 0px;
    overflow: hidden;
    padding-bottom: calc(0rpx + var(--safe-bottom));
    image {
      height: auto;
    }
    .pm-b-inner {
      width: 100%;
      padding: 20rpx 24rpx;
      display: flex;
      justify-content: space-between;
      .l {
        display: flex;
        justify-content: space-between;
        align-items: center;
      }
      .line {
        height: 36rpx;
        width: 2rpx;
        min-width: 1px;
        background-color: rgba(0, 0, 0, 0.1);
      }
      .r {
        flex: 1;
      }
      .btn {
        height: 90rpx;
        border-radius: 45rpx;
        overflow: hidden;
        &.btn1 {
          width: 100%;
          background-color: #ffc798;
          color: #222022;
          display: flex;
          justify-content: space-between;
          align-items: center;
          .t1 {
            font-size: 40rpx;
            color: #e3c092;
            position: relative;
            border-top: 90rpx solid #222022;
            border-right: 20rpx solid transparent;
            width: 60%;
            height: 0;
            .t1-p {
              height: 90rpx;
              line-height: 90rpx;
              padding-left: 43rpx;
              display: inline-block;
              position: absolute;
              top: -90rpx;
              left: 0;
            }
            .txt {
              font-size: 24rpx;
            }
          }
          .t2 {
            flex: 1;
            padding-right: 50rpx;
            text-align: right;
            font-size: 32rpx;
            font-weight: 600;
            color: #222022;
          }
        }
        &.btn2 {
          width: 100%;
          text-align: center;
          line-height: 90rpx;
          color: #e3c092;
          .p {
            font-weight: 500;
            font-size: 28rpx;
            margin-right: 10rpx;
          }
          .m {
            font-weight: 700;
            font-size: 40rpx;
          }
          .c {
            font-weight: 600;
            font-size: 24rpx;
          }
        }
      }
      .icon {
        display: flex;
        justify-content: center;
        align-items: center;
        width: 90rpx;
        height: 90rpx;
        .img {
          height: 66rpx;
        }
      }
    }
  }
  .m-box {
    position: fixed;
    z-index: 9;
    top: 0;
    left: -9999px;
    width: 100%;
    height: 100%;
    &.active {
      left: 0;
      .m-mask {
        left: 0;
      }
    }
    .m-mask {
      position: absolute;
      z-index: 1;
      background-color: rgba(0, 0, 0, 0.6);
      top: 0;
      left: -9999px;
      width: 100%;
      height: 100%;
    }
    .canvas {
      position: absolute;
      left: -9999px;
    }
    .canvas-img {
      width: 343px;
    }
    .m-c {
      position: relative;
      z-index: 2;
      width: 343px;
      height: 440px;
      left: 50%;
      top: 50%;
      transform: translate(-50%, -70%);
      .btns {
        position: relative;
        width: 100%;
        text-align: center;
        .r_img {
          width: 100rpx;
          height: 100rpx;
          border-radius: 50%;
          overflow: hidden;
          display: flex;
          align-items: center;
          justify-content: center;
          margin: 10rpx auto;
        }
        ._img {
          width: 100%;
          height: 100%;
        }
        .b {
          position: absolute;
          top: 10rpx;
          width: 120rpx;
          color: #fff;
          font-size: 28rpx;
          font-weight: 600;
          text-align: center;
          &.l-b {
            left: 20%;
          }
          &.r-b {
            right: 50%;
            transform: translate(50%);
          }
        }
        .c-b {
          display: inline-block;
          margin-top: 200rpx;
          text-align: center;
          font-size: 80rpx;
          &:before {
            color: #fff;
          }
        }
      }
    }
  }
  .hbsharepop {
    position: fixed;
    left: 0;
    bottom: 0;
    background: #f7f7f7;
    width: 100%;
    transition: bottom ease 0.5s;
    font-size: 32rpx;
    color: #000;
    z-index: 101;
    padding-bottom: calc(0rpx + var(--safe-bottom));
    .bar {
      background: #fff;
      text-align: center;
      line-height: 80rpx;
      font-size: 32rpx;
      &:nth-child(1) {
        border-bottom: 1rpx $border-gray-color solid;
      }
    }
  }
</style>
