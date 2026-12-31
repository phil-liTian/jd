<template>
  <view>
    <mc-head :title="jifen + '领取'"></mc-head>

    <view :style="wrapStyle">
      <!-- 积分领取成功 -->
      <view class="content" v-if="isShow === 1 || isShow === 5">
        <view class="img"><image class="_image" mode="widthFix" src="https://i1.mallcoo.cn/sp_mall/68x34c71-8c36-4bc2-9b7c-f84734301370.png"></image></view>
        <view class="f1" v-if="isShow === 1">
          您已领取
          <text class="point-f">{{ pointBonus }}</text>
          {{ jifen }}
        </view>
        <view v-if="isShow === 5" class="f1">我们将在3-7个工作日内帮您完成{{ jifen }}，在此期间请您保留小票以便核对。</view>

        <view class="bottom">
          <view class="btn" @tap="gotoPage" :data-url="homeUrl">返回首页</view>
          <view class="btn btn1" @tap="gotoPage" :data-url="pointUrl">查看申请记录</view>
        </view>
      </view>
      <!-- 积分领取失败 -->
      <view class="content" v-if="isShow === 2">
        <view class="img"><image mode="widthFix" src="https://i1.mallcoo.cn/sp_mall/66x14043-c694-460c-b191-ce34af459572.png"></image></view>
        <view class="point-text">优活值领取失败</view>
        <view class="f1 a">{{ errorText}}</view>
        <view class='codeInfo' v-if="ExceptTraceCode">代码信息：{{ExceptTraceCode}}</view>

        <view class="bottom" style="justify-content: center;">
          <view class="btn btn1" @click="goScan">立即重试</view>
        </view>
      </view>
      <!-- 积分领取无卡 -->
      <view class="no-card" v-if="isShow == 3">
        <view class="top" @tap="gotoPage" :data-url="noCardGotoUrl">
          <view class="rt-text1">开通/绑定会员卡</view>
          <view class="rt-text2">查看对应等级{{ jifen }}</view>
          <text class="s1"></text>
        </view>
        <!-- 图片展示 -->
        <view class="center-img"></view>
        <view class="bf">请开通或绑定会员卡</view>
      </view>
      <!-- 海鼎积分 -->
      <view class="hdqt-wrap" v-if="isShow === 4">
        <view class="top white-bg">
          <view class="image"></view>
          <view class="text">预计可获得{{ tradeInfo.Bonus }}{{ jifen }}</view>
          <view class="text">请尽快在7天有效期内领取</view>
          <view v-if="cardTitle" class="card-title">
            <image class="vip-image" src="https://i1.mallcoo.cn/sp_mall/61xd4eca-baa2-4a63-9fa5-dfb38e7511af.png" />
            {{ cardTitle }}
          </view>
        </view>
        <view class="title">消费信息</view>
        <view class="form white-bg">
          <view class="item">
            <view>消费金额</view>
            <view class="highlight">¥{{ tradeInfo.Amount }}</view>
          </view>
          <view class="item">
            <view>消费商户</view>
            <view class="item-text">{{ tradeInfo.ShopName }}</view>
          </view>
          <view class="item">
            <view>消费时间</view>
            <view class="item-text">{{ tradeInfo.TradeTime }}</view>
          </view>
        </view>
        <view class="button-box">
          <view class="button" @click="receive">立即领取</view>
        </view>
      </view>
    </view>
    <!-- 底部背景图片 -->
    <view v-if="isShow !== 4" class="right-bg-bottom"></view>
    <!-- 推荐位 -->
    <mc-featured :linkUrl="recommendData.ResUrl" :customStyle="'padding: 46rpx 0 24rpx;'" :imgUrl="recommendData.Photo"></mc-featured>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        isShow: 0,
        errorText: '抱歉，服务器开小差了，请稍后再试！',
        pointBonus: '',
        homeUrl: 'v/home/index/index',
        pointUrl: 'v/user/point/list/index',
        noCardGotoUrl: 'v/user/obc/index',
        recommendData: {},
        pageUrl: '',
        cardTitle: '',
        isNetwork: false,
        jifen: this.$store.getters.ext.jifen,
        isOprate: false,
        ExceptTraceCode: '',
        tradeInfo: {},
      }
    },
    methods: {
      goScan() {
        const self = this
        this.$common.scanCode({
          scanType: ['barCode', 'qrCode'],
          success (result) {
            self.$common.checkIntegral(result, self.$common)
          },
        })
      },
      receive() {
        if (this.isOprate) {
          return false
        }
        this.isOprate = true

        const postData = {
          MallID: this.$store.getters.mid,
          TradeNo: this.$Route.query.fn,
          BillType: 'hdqt',
        }
        this.$axios({
          url: 'api/custom/Point/QueryTrade',
          data: postData,
        })
          .then((res) => {
            this.isOprate = false
            this.isShow = 5
          })
          .catch((err) => {
            this.isOprate = false
            if (err.ExceptTraceCode) {
              this.ExceptTraceCode = err.ExceptTraceCode
            }
            this.isShow = 2
            this.errorText = err.e
          })
      },
      getUserCard() {
        this.$axios({
          url: 'api/user/user/GetUserAndMallCard',
          data: { MallID: this.$store.getters.mid,},
        }).then((res) => {
          this.cardTitle = res.d.CardTitle
        })
      },
      async getBonus() {
        if (this.isNetwork) {
          return false
        }
        this.isNetwork = true
        const { fn, ct, FN, CT } = this.$Route.query
        const postData = {
          MallID: this.$store.getters.mid,
          FN: decodeURIComponent(this.getFN('FN') || this.$common.getQueryString(this.pageUrl, 'd') || fn || FN),
          CustomType: this.$common.getQueryString(this.pageUrl, 'ct') || ct || CT || '',
          Other: this.$common.getQueryString(this.pageUrl, 'm') || '',
        }
        const res = await this.$axios({
          url: 'api/custom/point/GetBonus',
          data: postData,
        })
        this.isNetwork = false
        this.getUserMemberBehavior()
        if (res.m === 1) {
          if (typeof res.d.CallBack !== 'undefined' && res.d.CallBack != '') {
            this.$common.goRoutePage(res.d.CallBack)
            return
          }
          this.isShow = 1
          this.pointBonus = res.d.Bonus
        } else {
          if (res.m === 403) {
            this.isShow = 3
            return
          }
          if (res.e) this.errorText = res.e
          this.isShow = 2
        }
      },
      async getUserMemberBehavior() {
        const postData = {
          MallID: getApp().globalData.mallId,
        }
        const res = await this.$axios({
          url: 'api/user/user/MemberBehavior',
          data: postData,
        })
        if (res.d && res.d.Url) {
          this.noCardGotoUrl = res.d.Url + '?redirectUrl=' + encodeURIComponent(this.pageUrl)
        }
      },

      getFN(name) {
        const url = this.pageUrl

        let val = ''
        if (url.indexOf('?') > -1) {
          val = url.substring(url.indexOf('?') + 1)
        }
        if (this.$common.isNullOrEmpty(val)) {
          return null
        }

        name = name || ''
        name = name.toLowerCase()
        const array = val.split('&')
        for (let i = 0; i < array.length; i++) {
          const temp = array[i].split('=')
          if (temp[0].toLowerCase() === name) {
            if (temp.length == 2) {
              return temp[1]
            } else if (temp.length > 2) {
              return array[i].substr(temp[0].length + 1)
            } else {
              return null
            }
          }
        }
        return null
      },
      //获取商场推荐位
      async getrecommend() {
        const res = await this.$axios({
          url: 'api/content/Recommend/GetRecommend',
          data: {
            MallID: this.$store.getters.mid,
            ModuleID: 6,
            RefID: '',
            SubModuleID: 61,
          },
        })
        if (res != null && res.d != null) {
          const imgUrl = this.$common.formatImgUrl(res.d.Photo)
          res.d.Photo = imgUrl
          if (!this.$common.isNullOrEmpty(res.d.ResUrl)) {
            const dataHref = res.d.ResUrl.replace('{PPRID}', '')
            res.d.ResUrl = dataHref
          } else {
            res.d.ResUrl = ''
          }
          this.recommendData = res.d
        }
      },
      getTradeInfo() {
        this.isNetwork = true
        this.$axios({
          url: 'api/custom/point/GetTradeInfo',
          data: {
            MallID: this.$store.getters.mid,
            TradeNo: this.$Route.query.fn,
            BillType: 'hdqt',
          },
        })
          .then((res) => {
            if (res.m === 1) {
              this.isNetwork = false
              this.isShow = 4
              this.tradeInfo = res.d
            } else {
              this.isNetwork = false
              this.isShow = 2
              this.errorText = res.e
              this.ExceptTraceCode = res.ExceptTraceCode
            }
          })
          .catch((err) => {
            if (err.ExceptTraceCode) {
              this.ExceptTraceCode = err.ExceptTraceCode
            }
            this.isNetwork = false
            this.isShow = 2
            this.errorText = err.e
          })
      },
    },
    onLoad: function (options) {
      if (options) {
        this.pageUrl = decodeURIComponent(options.pageUrl)
        this.noCardGotoUrl = 'v/user/obc/index?redirectUrl=' + encodeURIComponent(this.pageUrl)
      }
      this.getrecommend()
      if (options.ct === 'hdqt') {
        this.getTradeInfo()
        this.getUserCard()
      } else {
        this.getBonus()
      }
    },
  }
</script>

<style lang="scss" scoped>
  .content {
    overflow: hidden;
    margin-top: 120rpx;
    .img {
      width: 144rpx;
      height: 144rpx;
      margin: 0 auto;
      ._image {
        width: 100%;
        height: 100%;
      }
    }
    .f1 {
      color: #333;
      margin: 70rpx auto 0;
      text-align: center;
      font-size: 32rpx;
      width: 600rpx;
      line-height: 1.2;
      .point-f {
        color: $theme-color;
      }
    }
    .bottom {
      margin-top: 40rpx;
      .btn {
        width: 710rpx;
        border-radius: 10rpx;
        background-color: #fff;
        height: 88rpx;
        line-height: 88rpx;
        text-align: center;
        color: $theme-color;
        border: 1px solid $theme-color;
        margin: 0 auto;
        margin-top: 20rpx;
        font-size: 32rpx;
      }
      .btn1 {
        background: $theme-color;
        color: #fff;
      }
    }
  }
  .no-card {
    .top {
      border-bottom: 1px #f4f4f4 solid;
      padding: 20rpx 20rpx 20rpx 110rpx;
      position: relative;
      background: url(https://res.mallcoo.net/mobile/css/1.0.0/images/pos.png) no-repeat 20rpx 18rpx;
      background-size: 300rpx auto;
      .rt-text1 {
        font-size: 32rpx;
        line-height: 1.17;
        color: $theme-color;
      }
      .rt-text2 {
        color: #999;
        margin-top: 6rpx;
      }
      .s1 {
        position: absolute;
        top: 30%;
        right: 10px;
        color: #666;
        font-size: 16px;
      }
      .s1:after {
        float: right;
        margin-top: 4rpx;
        display: block;
        content: '';
        width: 20rpx;
        height: 20rpx;
        border: 1px solid;
        border-color: #666 #666 transparent transparent;
        transform: rotate(45deg);
        -webkit-transform: rotate(45deg);
      }
    }
    .center-img {
      background: url(https://res.mallcoo.net/mobile/css/1.0.0/images/pos.png) no-repeat 0 -400rpx;
      width: 294rpx;
      height: 294rpx;
      background-size: 300rpx auto;
      margin: 0 auto 20rpx;
      margin-top: 60rpx;
    }
    .bf {
      font-size: 32rpx;
      color: #666;
      text-align: center;
      margin-top: 20rpx;
    }
  }
  .hdqt-wrap {
    .white-bg {
      background-color: #fff;
    }
    .top {
      padding-top: 50rpx;
      padding-bottom: 20rpx;
    }
    .image {
      background: url(https://res.mallcoo.net/mobile/css/1.0.0/images/pos.png) no-repeat 0 -86rpx;
      width: 294rpx;
      height: 294rpx;
      background-size: 300rpx auto;
      margin: 0 auto 24rpx;
    }
    .text {
      text-align: center;
      font-size: 28rpx;
      color: #999999;
      margin-bottom: 8rpx;
    }
    .card-title {
      height: 120rpx;
      color: $theme-color;
      font-size: 32rpx;
      line-height: 120rpx;
      padding: 0 32rpx;
      margin-top: 40rpx;
      border-top: 1px solid #f4f4f4;
      display: flex;
      align-items: center;
      .vip-image {
        width: 68rpx;
        height: 68rpx;
        margin-right: 22rpx;
      }
    }
    .title {
      height: 80rpx;
      line-height: 80rpx;
      font-size: 28rpx;
      color: #999;
      padding: 0 32rpx;
    }

    .form {
      padding: 0 32rpx;
      .item {
        width: 100%;
        height: 112rpx;
        display: flex;
        justify-content: space-between;
        align-items: center;
        font-size: 32rpx;
        color: #999;
        border-bottom: 1px solid #f4f4f4;
        &:last-child {
          border-bottom: none;
        }
        .highlight {
          color: $theme-color;
        }
        .item-text {
          color: #292825;
        }
      }
    }
    .button-box {
      width: 100%;
      padding: 16rpx 32rpx;
      background-color: #fff;
      position: fixed;
      bottom: 0;
      left: 0;
      .button {
        width: 100%;
        height: 80rpx;
        background-color: $theme-color;
        font-size: 32rpx;
        color: #fff;
        text-align: center;
        line-height: 80rpx;
        border-radius: 44rpx;
        margin-bottom: var(--safe-bottom);
      }
    }
  }

  .right-bg-bottom {
    width: 340rpx;
    height: 230rpx;
    background: url(https://i1.mallcoo.cn/sp_mall/6bubc78d-ce5f-4a97-bff2-ed5c89dfb258.png) no-repeat;
    background-size: cover;
    position: fixed;
    right: 0;
    bottom: 0;
  }
  .f1 {
    color: #999;
    margin: 32rpx auto 0;
    text-align: center;
    font-size: 28rpx;
    width: 600rpx;
    line-height: 1.4;
    .point-f {
      color: $theme-color;
    }
  }
  .content{
    overflow: hidden;
    margin-top: 120rpx;
    .img{
      width: 144rpx;
      height: 144rpx;
      margin: 0 auto 64rpx;
      image{
        width: 100%;
        height: 100%;
      }
    }
    .point-text {
      font-size: 36rpx;
      color: #292825;
      text-align: center;
    }
    .f1{
      color: #999;
      margin: 32rpx auto 0;
      text-align: center;
      font-size: 28rpx;
      width: 600rpx;
      line-height: 1.4;
      .point-f{
        color: $theme-color;
      }
    }
    .codeInfo {
      font-weight: 700;
      text-align: center;
      margin-top:20rpx;
      font-size: 28rpx;
    }
    .bottom{
      margin-top: 64rpx;
      padding: 0 50rpx;
      display: flex;
      justify-content: space-between;
      .btn{
        width: 310rpx;
        border-radius: 48rpx;
        background-color: #F9F9F9 ;
        height: 96rpx;
        line-height: 96rpx;
        text-align: center;
        color: #292825;
        border: 1px solid rgba(5,5,5,0.10) ;
        font-size: 36rpx;
      }
      .btn1{
        background: $theme-color;
        color: #fff;
        font-weight: 600;
      }
    }
  }
</style>
