<template>
  <view>
    <!--弹框一只有分享好友-->
    <view class="btns">
      <template v-if="btntype == 1">
        <!-- #ifdef H5 -->
        <button hover-class="none" @tap="shareThis" class="sharebar">
          <slot>
            <view class="uiconfont uicon-share"></view>
          </slot>
        </button>
        <!-- #endif -->

        <!-- #ifdef MP-WEIXIN || MP-ALIPAY -->
        <button hover-class="none" open-type="share" class="sharebar">
          <slot>
            <view class="uiconfont uicon-share"></view>
          </slot>
        </button>
        <!-- #endif -->
      </template>

      <!--弹框二 分享好友&生成海报-->
      <template v-if="btntype == 2">
        <button hover-class="none" @tap="shareThis" class="sharebar1">
          <slot> <view class="uiconfont uicon-share"></view>分享 </slot>
        </button>
      </template>
    </view>

    <!--阴影遮罩-->
    <view :class="'mask ' + (isshowMask || isShowpop ? 'dis_block' : 'dis_none')" @tap="closepal" @touchmove.stop.prevent="preventTouchMove"></view>

    <!--发送朋友&生成海报-->
    <template v-if="shareType == 'normal' && !isshowshare">
      <view class="hbsharepop" :style="isShowpop ? 'bottom:0' : 'bottom:-100%'" @touchmove.stop.prevent="preventTouchMove">
        <!-- #ifdef H5 -->
        <button hover-class="none" @tap="sharefriend" class="bar"> 发送给朋友 </button>
        <!-- #endif -->

        <!-- #ifdef MP-WEIXIN || MP-ALIPAY -->
        <button hover-class="none" open-type="share" class="bar"> 发送给朋友</button>
        <!-- #endif -->

        <!-- <view class="bar" @tap="sendposter">生成海报</view> -->
        <view class="bar mart10" @tap="closepal">取消</view>
      </view>
      <view class="payresultpop" v-if="isQrShow && imgUrl && !!viewData && !viewData.isDistribute" @touchmove.stop.prevent="preventTouchMove">
        <view class="realcon">
          <view class="img">
            <image :src="imgUrl" @longtap="canvasT" mode="widthFix"></image>
          </view>
        </view>
        <view class="tipbox">
          <view class="tip">长按保存图片 分享至朋友圈</view>
          <view class="close">
            <image class="imgc" @tap="closeQrSharePop" src="https://i1.mallcoo.cn/sp_mall/6fmfq697-1d68-4ebe-a063-8d40a39a97db.png"></image>
          </view>
        </view>
      </view>
    </template>
    <view class="usermotto" style="position: fixed; bottom: -100%; left: -1000%; z-index: -1">
      <canvas style="width: 750px; height: 1530px" canvas-id="mCanvas" id="mCanvas"></canvas>
    </view>

    <!--原生分享 商户详情-->
    <template v-if="shareType == 'nativeShare' || isshowshare">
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
    <!--分销弹框-->
    <template v-if="!!viewData && viewData.isDistribute">
      <view :class="'popviewdis ' + (isQrShow && viewData.isDistribute ? 'dis_block' : 'dis_none')" @touchmove.stop.prevent="preventTouchMove">
        <view class="toptips">小小分享赚大钱</view>
        <view class="toptipsonw">分享此商品给好友，好友下单并确认收货后15天</view>
        <view class="toptipsonw">
          即可获得
          <view class="tipswarn">
            ￥
            <view class="tipstr">{{ viewData.DItemAmount }}</view> </view
          >佣金
        </view>
        <view class="payresultpop" v-if="isQrShow && imgUrl && viewData.isDistribute">
          <view class="realcon">
            <view class="img">
              <image :src="imgUrl" @longtap="canvasT" mode="widthFix"></image>
            </view>
          </view>
          <view class="tipbox">
            <view class="tip">长按保存图片 分享至朋友圈</view>
            <view class="close" @tap="closeQrSharePop">
              <image class="imgc" src="https://i1.mallcoo.cn/sp_mall/6fmfq697-1d68-4ebe-a063-8d40a39a97db.png"></image>
            </view>
          </view>
        </view>
      </view>
    </template>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        viewData: {},
        //包含了商品的信息 以及 商品id
        imgUrl: '',
        isQrShow: false,
        userAvatar: '',
        userNickName: '',
        mallLogo: '',
        mallTitle: '猫酷商场',
        goodsImg: '',
        qrimg: '',
        logoImg: '',
        rightImg: '',
        bImg: '',
        storedCardImg: '',
        bottomImg: '',
        isShowpop: false, //分享的弹框
        isshowMask: false,
        jifen: '',
        shareicons: [
          { sico: 'sico1', sname: '微信' },
          { sico: 'sico2', sname: '新浪微博' },
          { sico: 'sico3', sname: 'QQ空间' },
        ],
        wxshow: false, //微信提示H5
        isshowshare: false, //原生分享弹框
      }
    },
    props: {
      isShow: {
        type: Boolean,
        default: false,
      },
      shareDataGlobal: {
        type: Object,
        default: () => {},
      },
      //分享弹框模式 默认展示生成海报&分享好友模式
      shareType: {
        type: String,
        default: 'normal',
      },
      //点击按钮类型 默认展示生成海报&分享好友模式
      btntype: {
        type: String,
        default: '2',
      },
      //只展示海报
      isShowPosterQR: {
        type: Boolean,
        default: false,
      },
    },
    watch: {
      isShowPosterQR: {
        handler: function (newVal, oldVal) {
          this.isShowpop = false
          this.isQrShow = true
          if (this.isShowPosterQR) {
            this.sendposter()
          }
        },
      },
      isShow: {
        handler: function (newVal, oldVal) {
          this.isShowpop = newVal
        },
        immediate: true,
      },
      shareDataGlobal: {
        handler: function (newVal, oldVal) {
          this.viewData = newVal
        },
        immediate: true,
        deep: true,
      },
    },
    computed: {
      ...mapGetters(['mid', 'domain', 'isInsideWallet', 'platform']),
    },
    methods: {
      //点击分享好友
      shareThis() {
        //如果是云闪付环境直接调用云闪付的分享
        if (this.isInsideWallet && this.btntype == 1) {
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
        }
      },
      //关闭分享
      closepal() {
        this.isShowpop = false
        this.isshowshare = false
        this.wxshow = false
        this.$emit('closeCB')
      },
      //生成海报
      sendposter() {
        this.createBill()
        this.isShowpop = false
        this.isshowMask = true
        this.$emit('closeCB')
      },
      closeQrSharePop() {
        this.isQrShow = false
        this.isshowMask = false
      },

      //判断用户是否授权"保存到相册"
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

      //生成海报
      createBill() {
        // if (this.imgUrl) {
        //   this.isQrShow = true
        //   this.isshowMask = true
        //   return
        // }

        uni.showLoading({
          title: '海报生成中',
        })
        const self = this
        Promise.all([self.getUserInfo(), self.getMallLogo()]).then(() => {
          self.getCanvasImg(() => {
            uni.canvasToTempFilePath(
              {
                x: 0,
                y: 0,
                width: 750,
                height: 880,
                destWidth: 1125,
                fileType: 'jpg',
                destHeight: 1280,
                canvasId: 'mCanvas',
                success(res) {
                  self.imgUrl = res.tempFilePath
                  console.log('---------res', res)
                  self.isQrShow = true
                  self.isShowpop = false
                  self.isshowMask = true
                },
                complete(res) {
                  uni.hideLoading()
                },
                fail(e) {
                  console.log('-------------e', e)
                },
              },
              self
            )
          })
        })
      },

      //得到商场logo
      async getMallLogo(callback) {
        const mallLogoUrl = 'api/home/Mall/Get'
        const res = await this.$axios({
          url: mallLogoUrl,
          data: {
            ID: this.$store.getters.mid,
          },
        })
        if (res != null && res.d != null && res.d.Logo) {
          const logo = this.$common.formatImgUrl(res.d.Logo, 80, 80)
          const title = res.d.Name

          if (!this.$common.isNullOrEmpty(title)) {
            this.mallTitle = title
          }
        }
      },

      //保存文件
      saveFile() {
        uni.getImageInfo({
          src: this.imgUrl,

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

      canvasIdErrorCallback: function (e) {
        console.error(e.detail.errMsg)
      },

      getQrCodeUrl({ url, w, h }) {
        const qrCodeWebSite = `${this.domain}a/home/${this.mid}/service/CreateQrCode`
        return `${qrCodeWebSite}?code=${url}&w=${w}&h=${h}`
      },
      getCanvasImg(successCallback) {
        // 使用 wx.createContext 获取绘图上下文 context
        // 先下载文件

        //二维码
        // #ifdef MP-WEIXIN
        const qr = new Promise((resolve, reject) => {
          uni.downloadFile({
            url: this.viewData.miniQrcode,
            success: (res) => {
              console.log('二维码', res)
              this.qrimg = res.tempFilePath
              console.log(res.tempFilePath)
              resolve()
            },
            fail: (res) => {
              console.log('二维码fail', res)
              resolve(res)
            },
          })
        })
        // #endif

        // #ifndef MP-WEIXIN
        const qr1 = this.getQrCodeUrl({ url: this.viewData.unionQrcode, w: 368, h: 368 })
        const qr = new Promise((resolve, reject) => {
          uni.downloadFile({
            url: qr1,
            success: (res) => {
              this.qrimg = res.tempFilePath
              resolve()
            },
            fail: (res) => {
              resolve(res)
            },
          })
        })
        // #endif

        //商品图片
        const img = new Promise((resolve, reject) => {
          uni.downloadFile({
            url: this.viewData.goodsImg,

            success: (res) => {
              this.goodsImg = res.tempFilePath
              resolve()
            },
            fail: (res) => {
              console.log(22)
              resolve(res)
            },
          })
        })

        //头像
        const logo = new Promise((resolve, reject) => {
          uni.downloadFile({
            url: this.$common.formatImgUrl(this.userAvatar, 80, 80),
            success: (res) => {
              this.logoImg = res.tempFilePath
              resolve()
            },
            fail: (res) => {
              resolve(res)
            },
          })
        })

        //价格背景

        const rightImg = new Promise((resolve, reject) => {
          uni.downloadFile({
            url: 'https://i1.mallcoo.cn/sp_mall//6bifu662-6f9e-447e-b85c-2d041da626e6.png',
            success: (res) => {
              this.rightImg = res.tempFilePath
              resolve()
            },
            fail: (res) => {
              resolve(res)
            },
          })
        })

        //爆款图片背景

        const bImg = new Promise((resolve, reject) => {
          uni.downloadFile({
            url: this.$common.isNullOrEmpty(this.viewData.bImg) ? 'https://i1.mallcoo.cn/sp_mall/68s3w868-fe38-4782-bfb5-5110d62a1425.png' : this.viewData.bImg,

            success: (res) => {
              this.bImg = res.tempFilePath
              resolve()
            },

            fail: (res) => {
              resolve(res)
            },
          })
        })

        // 储值卡样式图片
        const storedCardImg = new Promise((resolve, reject) => {
          uni.downloadFile({
            url: this.$common.isNullOrEmpty(this.viewData.storedCardImg) ? 'https://i1.mallcoo.cn/sp_mall/67vfx207-7ee8-4627-ae21-fb0f450cd13d.png' : this.viewData.storedCardImg,

            success(res) {
              self.storedCardImg = res.tempFilePath
              resolve()
            },

            fail: (res) => {
              resolve(res)
            },
          })
        })

        //底部图片
        const bottomImg = new Promise((resolve, reject) => {
          uni.downloadFile({
            url: 'https://i1.mallcoo.cn/sp_mall/64s6wa4b-aea6-42ba-85b0-918df914a0cd.png',

            success: (res) => {
              this.bottomImg = res.tempFilePath
              resolve()
            },

            fail: (res) => {
              resolve(res)
            },
          })
        })

        Promise.all([qr, img, logo, bImg, bottomImg, storedCardImg])
          .then((res) => {
            this.drawImg(() => {
              successCallback()
            })
          })
          .catch((e) => {
            console.log('错误！', e)
          })
      },

      //处理 团购里面的 秒杀 拼团 以及正常团购 情况下显示问题
      handleExData() {
        const hdata = {}

        if (this.$common.isNullOrEmpty(this.viewData.titType)) {
          hdata.infor = '向您推荐了一个好物'
        } else {
          let name = ''
          let priceStr = ''

          switch (this.viewData.titType) {
            case 1:
              name = '团购'
              priceStr = '团购价'
              hdata.img1 = '' //团购价图片

              break

            case 2:
              name = '拼团'
              priceStr = '拼团价'
              hdata.img1 = '' //拼团价图片

              break

            case 3:
              name = '秒杀'
              priceStr = '秒杀价'
              hdata.img1 = '' //秒杀价图片
              break
            case 5: //活动
              name = '商场活动'
              priceStr = '报名费用'
              hdata.img1 = this.viewData.bImg
              break
            case 6: //优惠
              name = '商场优惠'
              priceStr = ''
              hdata.img1 = this.viewData.bImg
              break
            case 7: //勋章
              name = ''
              priceStr = ''
              hdata.img1 = ''
              break
            case 8: //邀请有礼
              name = ''
              priceStr = ''
              hdata.img1 = this.viewData.bImg
              break
          }

          //名称旁边的推荐语文案判断
          if (this.viewData.titType == 4) {
            hdata.infor = this.viewData.otherData.infor
          } else if (this.viewData.titType == 8) {
            hdata.infor = '邀您注册会员赢取超多豪礼'
          } else if (this.viewData.titType == 7) {
            hdata.infor = '快来领取商场勋章吧'
          } else {
            hdata.infor = `就等你了，赶快来参加${name} 吧！`
          }

          hdata.priceStr = priceStr
          this.viewData.bImg = hdata.img1
        }

        return hdata
      },

      drawImg(successCallback) {
        //需要填充的数据
        const _bonus = this.viewData.Bonus
        const _price = this.viewData.SkuPrice
        const _marketPrice = this.viewData.MarketPrice
        const _goodsName = this.viewData.title //this.data.userNickName = '以及正常团购情况下显示问题'

        const _userName = this.userNickName.length > 7 ? this.userNickName.substring(0, 7) + '...' : this.userNickName

        const _mallTitle = this.mallTitle

        const _hdata = this.handleExData()

        const ctx = uni.createCanvasContext('mCanvas', this)
        ctx.setFillStyle('#FFFFFF')
        ctx.fillRect(0, 0, 750, 1230)

        let difValue = 0
        //第二次海报生成时候有些内容会y抽向下便宜一个差值
        if (!!this.imgUrl) {
          difValue = 10
        } else {
          difValue = 0
        }

        this.imgfillet(ctx, this.logoImg, 32, 32, 60, 60, 30) //画头像

        ctx.setFontSize(30)
        ctx.setFillStyle('#444444')
        ctx.fillText(_userName, 120, 75 - difValue, 300) //名字传入

        const w5 = ctx.measureText(_userName) //向你推荐一个好物
        ctx.setFontSize(24)
        ctx.setFillStyle('#666666')
        const w6 = ctx.measureText(_hdata.infor)
        this.imgfillet(ctx, '', 145 + parseInt(w5.width), 40, parseInt(w6.width) + 30, 54, 16, '#f7f7f7')

        ctx.fillText(_hdata.infor, 160 + parseInt(w5.width), 76 - difValue)
        ctx.drawImage(this.bottomImg, 32, 485, 686, 138) //右边图片

        this.imgfillet(ctx, this.goodsImg, 32, 116, 686, 382, 24) //商品图片

        let marketPriceHeight = 10

        if (_marketPrice < 0 || _marketPrice <= _price) {
          marketPriceHeight = 23
        }

        if (!this.$common.isNullOrEmpty(this.viewData.titType)) {
          if (this.viewData.titType != 4 && this.viewData.titType != 6 && this.viewData.titType != 7 && this.viewData.titType != 8) {
            //团购秒杀拼团等的价格提示图标 圆角并且填充渐变色
            let width = this.viewData.titType == 5 ? 120 : 96
            this.imgfillet(ctx, '', 64, 473, width, 40, 12, '', {
              color1: '#FFE751',
              color2: '#FEC104',
              type: 'line',
            }) //
            //团购价

            ctx.setFontSize(24)
            ctx.setFillStyle('#462403')
            ctx.fillText(_hdata.priceStr, 76, 501 - difValue / 2, 300)
            marketPriceHeight = 0

            if (_marketPrice < 0 || _marketPrice <= _price) {
              marketPriceHeight = 13
            }
          } else {
            //4储值卡时候需要展示会员号以及 价格
          }
        }

        if (!this.$common.isNullOrEmpty(this.viewData.titType) && this.viewData.titType == 4) {
          let nameWidth = ctx.measureText(this.viewData.otherData.name)
          this.imgfillet(ctx, '', 690 - parseInt(nameWidth.width) - 60, 539, parseInt(nameWidth.width) + 60, 42, 8, '#ffffff')
          ctx.drawImage(this.storedCardImg, 690 - parseInt(nameWidth.width) - 60 + 10, 539 + 10, 32, 24) //储值卡图标
          ctx.setFontSize(24)
          ctx.setFillStyle('#FF7259')
          ctx.fillText(this.viewData.otherData.name, 690 - parseInt(nameWidth.width) - 60 + 20 + 32, 539 + 34 - difValue, 230)
        } else {
          ctx.drawImage(this.bImg, 566, 539, 120, 48) //爆款图标
        }
        // //绘制右侧二维码

        ctx.drawImage(this.qrimg, 566, 648, 144, 144) //二维码
        //查询积分状态
        const status = this.handleTextStatus(_bonus, _price)
        var w = {}
        var w2 = {}
        var w3 = {}
        if (status === 1) {
          ctx.setFontSize(56)
          ctx.setFillStyle('#ffffff')
          ctx.setTextBaseline('bottom')
          ctx.fillText(_bonus, 64, 575 + marketPriceHeight - difValue) //积分值传入

          w = ctx.measureText(_bonus + '') //积分值传入

          ctx.setTextBaseline('bottom')
          ctx.setFontSize(28)
          ctx.setFillStyle('#ffffff')
          ctx.fillText(this.$store.getters.ext.jifen + ' + ', 64 + w.width, 570 + marketPriceHeight) //积分单位

          w2 = ctx.measureText(this.$store.getters.ext.jifen + ' + ')
          ctx.setTextBaseline('bottom')
          ctx.setFontSize(56)
          ctx.setFillStyle('#ffffff')
          ctx.fillText(_price, 64 + w2.width + w.width, 575 + marketPriceHeight) //积分单位

          w3 = ctx.measureText(_price + '')
          ctx.setTextBaseline('bottom')
          ctx.setFontSize(28)
          ctx.setFillStyle('#ffffff')
          ctx.fillText('元', 64 + w2.width + w.width + w3.width, 570 + marketPriceHeight) //价格单位
        } else if (status === 2) {
          ctx.setFontSize(56)
          ctx.setFillStyle('#ffffff')
          ctx.setTextBaseline('bottom')
          ctx.fillText(_bonus, 64, 571 + marketPriceHeight - difValue) //积分传入

          w = ctx.measureText(_bonus + '')
          ctx.setFontSize(28)
          ctx.setFillStyle('#ffffff')
          ctx.fillText(this.$store.getters.ext.jifen, 64 + w.width, 565 + marketPriceHeight) //积分单位
        } else if (status === 3) {
          //元
          if (!this.$common.isNullOrEmpty(this.viewData.titType) && this.viewData.titType == 4) {
            ctx.setFontSize(56)
            ctx.setFillStyle('#ffffff')
            ctx.fillText(_price, 64, 555 + marketPriceHeight - difValue) //价格传入
            w3 = ctx.measureText(_price + '') //价格传入
            ctx.setFontSize(28)
            ctx.setFillStyle('#ffffff')
            ctx.fillText('元', 64 + w3.width, 550 + marketPriceHeight) //价格单位
          } else {
            ;(w2.width = 0), (w.width = 0)
            ctx.setFontSize(56)
            ctx.setFillStyle('#ffffff')
            ctx.fillText(_price, 64 + w2.width + w.width, 571 + marketPriceHeight - difValue) //价格传入
            w3 = ctx.measureText(_price + '') //价格传入
            ctx.setFontSize(28)
            ctx.setFillStyle('#ffffff')
            ctx.fillText('元', 64 + w2.width + w.width + w3.width, 565 + marketPriceHeight) //价格单位
          }
        } else if (status == 4) {
          // 免费（活动&优惠）
          ctx.setFontSize(35)
          ctx.setFillStyle('#ffffff')
          ctx.setTextBaseline('bottom')
          let str = ''
          if (this.viewData.titType == 5) {
            str = '免费报名'
          } else if (this.viewData.titType == 7) {
            str = this.viewData.MedalName
          } else if (this.viewData.titType == 8) {
            str = '邀好友得好礼'
          } else {
            str = '免费领取'
          }
          ctx.fillText(str, 64, 571 + marketPriceHeight - difValue) //积分传入
        }

        ctx.setFontSize(34)
        ctx.setFillStyle('#444444')
        const { str1, str2 } = this.handleStr(_goodsName, ctx) //title字符串处理传入

        ctx.fillText(str1, 40, 680) //头部1汇入

        if (str2) {
          ctx.setFontSize(34)
          ctx.setFillStyle('#444444')
          ctx.fillText(str2, 40, 720)
        }

        ctx.setFontSize(28)
        ctx.setFillStyle('#999999')
        ctx.fillText('长按识别右侧小程序码', 40, 776)
        ctx.setTextAlign('center')
        ctx.setFontSize(28)
        ctx.setFillStyle('#F5A623')
        ctx.fillText(`· ${_mallTitle} ·`, 360, 852, 680)
        ctx.setTextBaseline('middle')
        ctx.setTextAlign('left')
        ctx.setFontSize(24)
        ctx.setFillStyle('#fee6b8') //对划线价格调整

        if (_marketPrice > 0 && _marketPrice > _price) {
          ctx.fillText(_marketPrice + '元', 64, 591) //原价传入

          const w4 = ctx.measureText(_marketPrice + '元') //原价传入

          ctx.moveTo(64, 589)
          ctx.lineTo(64 + w4.width, 589)
          ctx.lineWidth = 2 //线条的宽度

          ctx.strokeStyle = '#fee6b8' //线条的颜色

          ctx.stroke()
        }

        //储值卡需要绘制卡号以及金额
        if (!this.$common.isNullOrEmpty(this.viewData.titType) && this.viewData.titType == 4) {
          ctx.setFontSize(28)
          ctx.setFillStyle('#ffffff')
          ctx.fillText(`NO.${this.viewData.otherData.num}`, 32 + 16, 116 + 40, 1000)

          ctx.setFontSize(42)
          ctx.setFillStyle('#ffffff')
          ctx.font = 'normal bold 42px Arial, sans-serif'
          let priceWidth = ctx.measureText(this.viewData.SkuPrice)
          ctx.fillText('￥', 690 - parseInt(priceWidth.width) - 90, 453)

          ctx.setFontSize(68)
          ctx.setFillStyle('#ffffff')
          ctx.font = 'normal bold 68px Arial, sans-serif'
          ctx.fillText(this.viewData.SkuPrice, 690 - parseInt(priceWidth.width) - 50, 453, 200)
        }

        ctx.draw(false, () => {
          setTimeout(() => {
            console.log('图片画好了')
            successCallback()
          }, 100)
        })
      },

      //处理积分状态
      handleTextStatus(point, price) {
        if (point && price) {
          return 1
        }

        if (point) {
          return 2
        }

        if (price) {
          return 3
        }
        return 4
      },

      getRatio() {
        let w = 0
        uni.getSystemInfo({
          success: (res) => {
            w = res.windowWidth / 375 //按照750的屏宽
          },
        })
        return w
      },

      /* 绘制圆角图片 gradient{color1,color2,type}*/
      imgfillet(ctx, img, left, top, width, height, fillet, fillcolor, gradient) {
        //     ctx   图片  起始点X Y   图片宽  高   适配单位  圆角半径 填充颜色 渐变（颜色 类型）
        ctx.beginPath()
        ctx.save()
        const w = 1 // self.getRatio()

        left = left * w
        top = top * w
        width = width * w
        height = height * w
        fillet = fillet * w
        ctx.setLineWidth(1)
        ctx.setStrokeStyle('#ffffff')
        ctx.moveTo(left + fillet, top) // 创建开始点

        ctx.lineTo(left + width - fillet, top) // 创建水平线

        ctx.arcTo(left + width, top, left + width, top + fillet, fillet) // 创建弧

        ctx.lineTo(left + width, top + height - fillet) // 创建垂直线

        ctx.arcTo(left + width, top + height, left + width - fillet, top + height, fillet) // 创建弧

        ctx.lineTo(left + fillet, top + height) // 创建水平线

        ctx.arcTo(left, top + height, left, top + height - fillet, fillet) // 创建弧

        ctx.lineTo(left, top + fillet) // 创建垂直线

        ctx.arcTo(left, top, left + fillet, top, fillet) // 创建弧

        ctx.stroke()
        ctx.clip()

        if (!this.$common.isNullOrEmpty(img)) {
          ctx.drawImage(img, left, top, width, height)
        }

        if (!this.$common.isNullOrEmpty(fillcolor)) {
          ctx.setFillStyle(fillcolor)
          ctx.fillRect(left, top, width, height)
        }

        if (!this.$common.isNullOrEmpty(gradient)) {
          const type = gradient.type
          let grd = ''

          if (type === 'cirle') {
            //圆心x 75 圆心y坐标 50 圆心半径
            grd = ctx.createCircularGradient(75, 50, 50)
          } else if (type === 'line') {
            //起始点x 0 起点y 0 终点x 终点y
            grd = ctx.createLinearGradient(left, top, left + width, top + height)
          }

          grd.addColorStop(0, gradient.color1)
          grd.addColorStop(1, gradient.color2)
          ctx.setFillStyle(grd)
          ctx.fillRect(left, top, width, height)
        }

        ctx.restore()
        ctx.closePath()
      },

      //画头像
      circleImg(ctx, img, x, y, r) {
        const d = 2 * r
        const cx = x + r
        const cy = y + r
        ctx.save()
        ctx.beginPath()
        ctx.arc(cx, cy, r, 0, 2 * Math.PI)
        ctx.clip()
        ctx.drawImage(img, x, y, d, d)
        ctx.restore()
      },

      handleStr(str, ctx) {
        const arr = str.split('')
        let arr2 = []
        let str1 = ''
        let str2 = ''

        for (let i = 0; i < arr.length; i++) {
          if (ctx.measureText(str1).width < 428) {
            str1 += arr[i]
          } else {
            arr2 = arr.slice(i)
            break
          }
        }

        for (let a = 0; a < arr2.length; a++) {
          if (ctx.measureText(str2).width < 390) {
            str2 += arr2[a]
          } else {
            str2 += '...'
            break
          }
        }

        return {
          str1,
          str2,
        }
      },

      //获取登录人信息
      async getUserInfo() {
        const url = 'api/user/user/GetUserAndMallCard'
        const data = {
          MallId: this.$store.getters.mid,
        }
        return new Promise(async (resolve, reject) => {
          if (!this.$common.isLogin()) {
            this.userAvatar = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
            this.userNickName = ''
            resolve()
            return
          }
          const res = await this.$axios({
            url: url,
            data: data,
          })
          if (res.m === 1) {
            if (res != null && res.d != null) {
              this.userAvatar = res.d.Avatar
              this.userNickName = res.d.NickName
            }

            resolve()
          } else {
            reject()
          }
        })
      },

      //H5获取点击跳转
      atap(e) {
        const href = window.location.href
        const name = e.currentTarget.dataset.name
        if (name === '微信') {
          this.wxshow = true
        } else if (name === '新浪微博') {
          const url = `http://service.weibo.com/share/share.php?title=${encodeURIComponent(this.viewData.title)}&url=${encodeURIComponent(href)}`
          this.$common.goRoutePage({ url: url })
        } else if (name === 'QQ空间') {
          const url = `http://sns.qzone.qq.com/cgi-bin/qzshare/cgi_qzshare_onekey?url=${encodeURIComponent(this.viewData.title)}&url=${encodeURIComponent(href)}`
          this.$common.goRoutePage({ url: url })
        }
      },

      preventTouchMove() {},

      //分享弹框一中的分享朋友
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
    },
  }
</script>

<style lang="scss" scoped>
  .btns {
    position: relative;
    z-index: 22;
    .sharebar {
      border: 0;
      @include flexform;
      .uiconfont {
        &::before {
          color: $level1-font-color;
        }
        &.cur::before {
          color: $theme-color;
        }
      }
    }
    .sharebar .uiconfont {
      font-size: 44rpx;
    }
    .sharebar1 {
      font-size: 20rpx;
      border: 0;
      .uiconfont {
        margin-bottom: 3rpx;
        font-size: 32rpx;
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
    .bar {
      background: #fff;
      text-align: center;
      padding: 34rpx 0;
      font-size: 32rpx;
      &:nth-child(1) {
        border-bottom: 1rpx $border-gray-color solid;
      }
    }
  }
  .payresultpop {
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    background: #fff;
    z-index: 101;
    width: 85%;
    border-radius: 32rpx;
    .realcon {
      .hd {
        .logo {
          width: 80rpx;
          height: 80rpx;
          border: 1rpx $border-gray-color solid;
          border-radius: 4rpx;
        }
        .tit {
          background: $btn-bg;
          color: #fff;
          margin-left: 38rpx;
          padding: 15rpx 40rpx;
          font-size: 28rpx;
          border-radius: 100rpx;
        }
      }
      .bigpic {
        width: 400rpx;
        height: 400rpx;
        border-radius: 24rpx;
        margin: 32rpx auto;
        border: 1rpx #ccc solid;
        display: block;
      }
      .con {
        justify-content: space-between;
        .inner {
          width: calc(100% - 188rpx);
        }
        .tit {
          font-size: 34rpx;
          color: #000;
          line-height: 44rpx;
          max-width: 100%;
          display: inline-block;
        }
        .price {
          font-size: 44rpx;
          color: $theme-color;
          margin: 20rpx 0 20rpx;
          font-weight: $font-weight-bold;
        }
        .oldprice {
          font-size: $h4-font-size;
          color: $level2-font-color;
          text-decoration: line-through;
        }
        .tip {
          margin-top: 32rpx;
          font-size: $h4-font-size;
        }
        .code {
          width: 188rpx;
          height: 188rpx;
        }
      }
    }
    .tipbox {
      position: absolute;
      left: 50%;
      bottom: -200rpx;
      transform: translateX(-50%);
      width: 100%;
      .tip {
        color: #fff;
        text-align: center;
        font-size: $h3-font-size;
      }
      .close {
        display: block;
        margin: 50rpx auto 0;
        text-align: center;
        .imgc {
          width: 80rpx;
          height: 80rpx;
        }
      }
    }
  }
  .img {
    width: 100%;
    image {
      width: 100%;
      border-radius: 32rpx;
    }
  }
  .dis_none {
    display: none;
  }

  .dis_block {
    display: block;
  }

  .mask {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    z-index: 101;
    background: rgba(0, 0, 0, 0.5);
  }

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
  //分销说明文案
  .popviewdis {
    position: fixed;
    top: 5%;
    left: 15%;
    z-index: 101;
    .toptips {
      font-weight: $font-weight-bold;
      color: #fff;
      text-align: center;
      padding-bottom: 12px;
      font-size: $h2-font-size;
    }
    .toptipsonw {
      color: #fff;
      display: flex;
      justify-content: center;
      padding-bottom: 12px;
      font-size: $h5-font-size;
      .tipswarn {
        display: flex;
        color: $theme-color;
        font-size: $h5-font-size;
        .tipstr {
          line-height: 10px;
          font-size: $h1-font-size;
          font-weight: $font-weight-bold;
        }
      }
    }
  }
</style>
