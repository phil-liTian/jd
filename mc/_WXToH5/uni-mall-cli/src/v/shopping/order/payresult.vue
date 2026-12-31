<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="支付结果"></mc-head>
    <view class="pgresult" :style="wrapStyle" v-if="!!resultData">
      <view class="inner">
        <image :src="resultData.iconurl" mode="widthFix"></image>
        <view :class="(resultData.PayOrderState == 3 ? 'cor-green' : 'cor-red') + '  name'">{{ resultData.statusText }}</view>
      </view>
      <!--拼团-->
      <view class="fighting" v-if="resultData.OrderType == 2">
        <view class="item">
          <view class="lattend dis_flex" v-if="resultData.PayOrderState == 3">
            <view class="flord">
              <view class="tag">团长</view>
              <image :src="resultData.GroupOrderDetail.LeaderAvatar"></image>
            </view>
            <view class="faudience">
              <view class="imgs">
                <block v-for="(item, index) in resultData.GroupOrderDetail.JoinList" :key="index" :data-idx="index">
                  <image v-if="index < resultData.GroupOrderDetail.limitcount" :src="item.Avator"></image>
                </block>
                <image v-if="resultData.GroupOrderDetail.RemainCount > 0" src="https://i1.mallcoo.cn/sp_mall/6ed71bc7-ada1-44cc-8222-e830fb1a634f.png"></image>
              </view>
            </view>
          </view>

          <view class="invitpin" v-if="resultData.GroupOrderDetail.RemainCount > 0 && resultData.PayOrderState == 3">
            <view class="lmar">
              <view class="ltit"
                >还差<text class="fc_default">{{ resultData.GroupOrderDetail.RemainCount }}人</text> 赶快邀请好友来拼单</view
              >
              <view class="lastnum">仅剩{{ resultData.GroupOrderDetail.RemainCount }}个名额， {{ resultData.GroupOrderDetail.lastTime }}</view>
              <view class="tip">扫描右方二维码参与拼团</view>
            </view>
            <image :src="resultData.GProductDetail.qrShare" class="code"></image>
          </view>
          <view class="fgitem dis_flex" v-if="resultData.PayOrderState == 3">
            <image :src="resultData.GProductDetail.Photo" class="pic"></image>
            <view class="fcon">
              <view class="ftit">{{ resultData.GProductDetail.ProductName }}</view>
              <view class="price fc_default">
                <text v-if="resultData.GProductDetail.Price > 0">{{ resultData.GProductDetail.Price }}元</text>
                <text v-if="resultData.GProductDetail.Point > 0 && resultData.GProductDetail.Price > 0">+{{ resultData.GProductDetail.Point }}{{ jifen }}</text>
                <text v-if="resultData.GProductDetail.Point > 0 && resultData.GProductDetail.Price <= 0">{{ resultData.GProductDetail.Point }}{{ jifen }}</text>
                <text v-if="resultData.GProductDetail.Price <= 0 && resultData.GProductDetail.Point <= 0">{{ resultData.GProductDetail.Price }}元</text>
              </view>
            </view>
            <image src="https://i1.mallcoo.cn/sp_mall/61g1y0b6-b54d-40de-8c16-754fe3402901.png" v-if="resultData.GroupOrderDetail.RemainCount <= 0 && resultData.PayOrderState == 3" class="pinstate"></image>
          </view>
        </view>
      </view>

      <view class="btns dis_flex">
        <button @tap="returnIndex">继续购买</button>
        <button @tap="showOrder" v-if="resultData.OrderType == 1 || resultData.OrderType == 0 || (resultData.OrderType == 2 && resultData.JoinType == 2 && resultData.GroupOrderDetail.RemainCount <= 0)">查看订单</button>
        <button @tap="shareThis" v-if="resultData.OrderType == 2 && resultData.PayOrderState == 3 && (resultData.JoinType == 1 || (resultData.JoinType == 2 && resultData.GroupOrderDetail.RemainCount > 0))" :data-sharedata="shareData"
          >分享好友</button
        >
      </view>
    </view>

    <mc-share v-if="isShowpop" :isShow="isShowpop" @closeCB="closepal" btntype="2" :shareDataGlobal="shareData"><view></view></mc-share>
    <!--mc-poppay组件-->
    <mc-poppay @closeCB="closepal" ref="popPay"></mc-poppay>
    <!-- 推荐位 -->
    <mc-featured :linkUrl="recommendData.ResUrl" :customStyle="'padding: 72rpx 32rpx 0;'" :imgUrl="recommendData.Photo"></mc-featured>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        mc_oid: '',
        //订单id
        resultData: null,
        payOrder: null,
        isShowPay: false,
        serverTime: '',
        //系统时间
        setTimeInterval: '',
        shareData: {},
        timeDiff: 0,
        timer: 0,
        isCanGotoDetail: true,
        isShowpop: false,
        posterdata: {},
        jifen: '',
        recommendData: {
          Photo: '',
          ResUrl: '',
        },
      }
    },

    // components: { mcPostershow },
    props: {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      this.closepal()
      return this.shareData
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const options = this.$Route.query
      this.mc_oid = options.shoppingTradeNo
      this.jifen = this.$store.getters.ext.jifen
      this.getdata()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (!!this.resultData && this.resultData.GroupOrderDetail != null) {
        this.serverTime = Date.now() - this.timeDiff
        this.timeInterval()
      }
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.timer = 0
      clearInterval(this.setTimeInterval)
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.timer = 0
      clearInterval(this.setTimeInterval)
    },
    methods: {
      sendposter: function () {
        this.$refs.showposter.sendposter()
        this.isShowpop = false
      },

      async getdata() {
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        const res = await this.$axios({ url: `api/shopping/Order/GetPayResult?_mid=${this.$store.getters.mid}&tradeNo=${this.mc_oid}`, data: {} })
        if (res.m === 1) {
          uni.hideLoading()
          const payOrder = res.d
          const payStatus = payOrder.PayOrderState
          const resultData = payOrder
          if (payStatus == 3) {
            let statusText = ''
            if (payOrder.OrderType == 1) {
              statusText = '支付成功'
            } else if (payOrder.OrderType == 2) {
              if (payOrder.JoinType == 1) {
                //开团的时候
                statusText = '支付成功'
              } else if (payOrder.JoinType == 2 && payOrder.GroupOrderDetail.RemainCount > 0) {
                statusText = '支付成功'
              } else if (payOrder.JoinType == 2 && payOrder.GroupOrderDetail.RemainCount <= 0) {
                statusText = '拼单成功'
              }
            } else {
              statusText = '支付成功'
            }
            resultData.statusText = statusText
            resultData.defaultBtnText = '返回商城'
            resultData.primaryBtnText = '查看订单'
            resultData.binddefaultevent = 'returnIndex'
            resultData.bindprimaryevent = 'showOrder'
            resultData.iconurl = 'https://i1.mallcoo.cn/sp_mall/7fs7jc28-12e8-4481-9cd6-805f08c861f4.png'
          } else {
            let statusText = ''
            if (payOrder.OrderType == 1) {
              statusText = '支付失败'
            } else if (payOrder.OrderType == 2) {
              if (payOrder.JoinType == 1) {
                //开团的时候
                statusText = '支付失败'
              } else if (payOrder.JoinType == 2) {
                statusText = '拼单失败'
              }
            } else {
              statusText = '支付失败'
            }
            resultData.statusText = statusText
            resultData.defaultBtnText = '返回商城'
            resultData.primaryBtnText = '重新支付'
            resultData.binddefaultevent = 'returnIndex'
            resultData.bindprimaryevent = 'rePay'
            resultData.iconurl = 'https://i1.mallcoo.cn/sp_mall/72scj671-1c54-4c3b-98d9-fac6dc5c5393.png'
          }
          if (resultData?.GProductDetail) {
            const detail = resultData.GProductDetail
            const url = resultData.GProductDetail.Photo.replace('//i1.mallcoo.cn/', '')
            resultData.GProductDetail.Photo = this.$common.formatImgUrl(url, 120, 120, 1)
            resultData.GProductDetail.sharePhoto = this.$common.formatImgUrl(url, 500, 400, 1, 100) //设置分享
            const miniurl = '/' + this.$store.getters.mid + '/shpg/det?id=' + resultData.GroupOrderDetail.ProductID + '-' + resultData.GroupOrderDetail.ID
            this.posterdata = {
              Bonus: detail.InvitePoint,
              SkuPrice: detail.InvitePrice,
              MarketPrice: detail.InviteMarketPrice,
              Name: detail.ProductName,
              //商品名称
              goodsImg: this.$common.formatImgUrl(url, 750, 750, 4, 80, 'jpg'),
              //商品图片
              miniQrcode: this.$store.getters.domain + `${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaCodeUnlimit2?appid=` + this.$store.getters.appId + '&path=' + encodeURIComponent(miniurl),
              //分享链接地址
              bImg: 'https://i1.mallcoo.cn/sp_mall/6fnc1aad-454f-40ff-8462-5a962b4a222e.png',
              //爆款图标
              shopID: detail.InviteShopID, //商户id
            }
            resultData.GProductDetail.bigImageShare = this.$common.formatImgUrl(url, 680, 380, 1)
            resultData.GProductDetail.BigImage = this.$common.formatImgUrl(url, 120, 120, 1)
            resultData.GProductDetail.GroupPrice = resultData.GProductDetail.Price.toFixed(2)
            const shreurl = '/' + this.$store.getters.mid + '/shpg/det?id=' + resultData.GroupOrderDetail.ProductID + '-' + resultData.GroupOrderDetail.ID //跳转链接
            resultData.GProductDetail.qrShare = this.$store.getters.domain + `${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaCodeUnlimit2?appid=` + this.$store.getters.appId + '&path=' + encodeURIComponent(shreurl)
            const shareUrl = `/v/index/index?mid=${this.$store.getters.mid}&url=` + encodeURIComponent(`/v/shopping/detail/detail?id=${resultData.GProductDetail.ProductID}-${resultData.GroupOrderDetail.ID}`)
            this.shareData = Object.assign({}, this.shareData, {
              title: resultData.GProductDetail.ProductName,
              path: shareUrl,
              imageUrl: resultData.GProductDetail.sharePhoto,
            })
          }
          if (resultData?.GroupOrderDetail) {
            if (resultData.GroupOrderDetail.RemainCount > 0) {
              resultData.GroupOrderDetail.limitcount = 3
            } else {
              resultData.GroupOrderDetail.limitcount = 4
            }
            if (this.$common.isNullOrEmpty(resultData.GroupOrderDetail.LeaderAvatar)) {
              resultData.GroupOrderDetail.LeaderAvatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
            } else {
              if (resultData.GroupOrderDetail.LeaderAvatar.indexOf('http') == -1) {
                resultData.GroupOrderDetail.LeaderAvatar = this.$common.formatImgUrl(resultData.GroupOrderDetail.LeaderAvatar, 48, 48, 1, 80)
              }
            }
            if (!!resultData.GroupOrderDetail.JoinList && resultData.GroupOrderDetail.JoinList.length > 0) {
              for (var n in resultData.GroupOrderDetail.JoinList) {
                if (this.$common.isNullOrEmpty(resultData.GroupOrderDetail.JoinList[n].Avator)) {
                  resultData.GroupOrderDetail.JoinList[n].Avator = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                } else {
                  if (resultData.GroupOrderDetail.JoinList[n].Avator.indexOf('http') == -1) {
                    resultData.GroupOrderDetail.JoinList[n].Avator = this.$common.formatImgUrl(resultData.GroupOrderDetail.JoinList[n].Avator, 48, 48, 1, 80)
                  }
                }
              }
            }
            this.getServerTime() //获取服务器时间
          }
          this.resultData = resultData
          this.payOrder = payOrder
        } else {
          uni.hideLoading()
          if (res.m == 320) {
            this.$common.goAuthPage({ url: this.$Route.path })
          } else {
            this.$common.showToast(res?.e ? '网络异常,请重试' : res.e)
          }
        }
      },
      //获取服务器时间
      async getServerTime() {
        const res = await this.$axios({ url: `api/shopping/seckill/getservertime?_mid=${this.$store.getters.mid}`, data: {} })
        if (res?.d) {
          const serverTime = +new Date(this.$common.dateFormat(res.d, 'yyyy/MM/dd HH:mm:ss'))
          const expreisetime = +new Date(this.$common.dateFormat(this.resultData.GroupOrderDetail.EndTime, 'yyyy/MM/dd HH:mm:ss'))
          if (expreisetime > serverTime) {
            this.timeInterval()
          }
          this.serverTime = serverTime
          this.timeDiff = Date.now() - serverTime
        }
      },
      timeInterval() {
        this.setTimeInterval = setInterval(() => {
          this.countDown()
        }, 100)
      },
      countDown() {
        const groupDetail = this.resultData.GroupOrderDetail
        if (groupDetail == null) {
          return
        }
        let timer = this.timer
        const expire = +new Date(this.$common.dateFormat(groupDetail.EndTime, 'yyyy/MM/dd HH:mm:ss'))

        if (!this.$common.isNullOrEmpty(expire)) {
          const timeDifference = expire - this.serverTime - timer
          if (timeDifference > 0) {
            const ms = Math.floor((timeDifference % 1000) / 100)
            let sec = Math.floor((timeDifference / 1000) % 60)
            let min = Math.floor((timeDifference / 1000 / 60) % 60)
            let hour = Math.floor((timeDifference / 1000 / 60 / 60) % 24)
            const days = Math.floor(timeDifference / 1000 / 60 / 60 / 24)
            if (sec < 10) {
              sec = '0' + sec
            }
            if (min < 10) {
              min = '0' + min
            }
            if (hour < 10) {
              hour = '0' + hour
            }
            let day = ''
            if (days > 0) {
              day = days + '天'
            }
            groupDetail.lastTime = day + hour + ':' + min + ':' + sec + '.' + ms + '后结束'
          } else {
            clearInterval(this.setTimeInterval)
            const isCanGotoDetail = this.isCanGotoDetail
            if (isCanGotoDetail) {
              this.showOrder()
              this.isCanGotoDetail = false
            }
          }
        }
        timer += 100
        this.timer = timer
      },
      onShareTimeline() {
        this.closepalshare()
        return {
          title: this.resultData?.GProductDetail?.ProductName,
        }
      },
      //点击分享操作
      shareThis: function () {
        this.isShowpop = true
      },
      closepal() {
        this.isShowpop = false
      },
      /**
       *查看订单
       */
      showOrder: function () {
        this.$common.goRoutePage({ url: '/v/shopping/order/list', routeType: 'replace' })
      },
      /**
       * 返回积分商城首页
       *
       */
      returnIndex: function () {
        this.$common.goRoutePage({ url: 'v/home/shopping/index/index', routeType: 'replaceAll' }) //,'reLaunch'
      },
      /**
       * 重新支付
       */
      rePay: function () {
        if (this.payOrder) {
          this.$refs.popPay.accquireOrderInfo(this.payOrder.PayOrderID)
        } else {
          this.$common.showToast('重新支付失败')
        }
      },
    },
  }
</script>
<style>
  page {
    background-color: #fff;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  @import '../asset/smc_pintuan.scss';
  /*订单结果*/
  .pgresult {
    .inner {
      text-align: center;
      padding: 92rpx 0;
      image {
        width: 128rpx;
        height: 128rpx;
      }
      .name {
        margin-top: 32rpx;
        font-size: $h3-font-size;
      }
    }
    .btns {
      padding: 0 $padlr_normal;
      button {
        flex: 1;
        margin: 0 16rpx;
        text-align: center;
        font-size: $h2-font-size;
        border-radius: 48px;
        &:first-child {
          background-color: #f9f9f9;
          border: 1rpx solid rgba(5, 5, 5, 0.1);
          color: $gray-500;
          line-height: 92rpx;
        }
        &:last-child {
          background-image: $btn-bg;
          color: $white;
          line-height: 96rpx;
        }
      }
    }
    .fighting .item .faudience .imgs {
      margin-top: 25rpx;
    }
  }
  .fighting {
    padding-bottom: 38rpx;
    margin: 0 32rpx;
    .waitres {
      padding-top: 52rpx;
      padding-bottom: 10rpx;
      image {
        display: block;
        width: 120rpx;
        height: 120rpx;
        margin: 0 auto 20rpx;
      }
    }
    .item {
      .lattend {
        justify-content: center;
        padding-top: 12rpx;
        padding-left: 0;
      }
      .flord image,
      .faudience image {
        width: 80rpx;
        height: 80rpx;
      }
      .flord .tag {
        width: 80rpx;
        height: 42rpx;
        line-height: 42rpx;
        font-size: 28rpx;
        border-radius: 7rpx;
        &:after {
          bottom: -14rpx;
          border-width: 8rpx;
        }
      }
    }
    .fgitem {
      border-top: 1rpx #eee solid;
      margin: 20rpx 32rpx 0;
      padding: 42rpx 0 52rpx;
      position: relative;
      overflow: hidden;
      .pic {
        width: 120rpx;
        height: 120rpx;
        border-radius: 10rpx;
      }
      .fcon {
        flex: 1;
        margin-left: 24rpx;
        .ftit {
          color: #333;
          font-size: 28rpx;
        }
        .price {
          font-size: 36rpx;
          margin-top: 10rpx;
        }
      }
      .pinstate {
        position: absolute;
        right: -30rpx;
        bottom: -30rpx;
        width: 130rpx;
        height: 130rpx;
      }
    }
    .invitpin {
      margin: 30rpx 0 30rpx;
      padding: 0 32rpx;
      display: flex;
      justify-content: space-between;
      align-items: center;
      .lmar {
        .ltit {
          color: #444;
          font-size: 32rpx;
          font-weight: bold;
          margin-bottom: 20rpx;
        }
        .tip {
          color: #444;
          margin-top: 36rpx;
        }
        .lastnum {
          color: #999;
          font-size: 20rpx;
        }
      }
      .code {
        width: 148rpx;
        height: 148rpx;
      }
    }
  }

  @keyframes rotation_animate {
    from {
      transform: rotate(0deg);
    }
    to {
      transform: rotate(360deg);
    }
  }
  .icon.icon-verify {
    background-image: url('https://i1.mallcoo.cn/sp_mall/78u6r62b-6a34-42a0-881c-1dcbcffa2abb.png');
    margin: 0 auto;
    width: 110rpx;
    height: 120rpx;
    background-size: 110rpx;
    transform: rotate(360deg);
    animation: rotation_animate 1.2s linear infinite;
  }
  .waittxt {
    font-weight: bold;
    margin-top: 10rpx;
    margin-bottom: 80rpx;
  }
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
</style>
