<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="储值卡转赠" backgroundValue="transparent"></mc-head>
    <view class="cardTransfer gl_hd" :style="wrapStyle" v-if="transferInfo">
      <view class="storedinner">
        <!--倒计时条-->
        <view class="countbar" v-if="transferInfo.giftStatus != 2"> 请于{{ surTime.hour }}小时{{ surTime.min }}分{{ surTime.sec }}秒内领取，逾期将退还至转赠人</view>

        <!--储值卡 转赠状态 1|请求 2| 转赠成功 3|转赠失败-->
        <view class="czkcard">
          <view class="tit">
            <view class="pic">
              <image :src="transferInfo.userAvatar"></image>
            </view>
            <view class="con">
              <text class="t1">{{ transferInfo.userName }}</text>
              <text class="t2">{{ shareTitle }}</text>
            </view>
          </view>
          <view class="cbox">
            <view class="cpic">
              <image :src="transferInfo.cardStylePic" class="pic"></image>
              <view class="cno">NO.{{ transferInfo.cardNo }}</view>
              <view class="cnum"
                >¥<text class="num">{{ transferInfo.faceValue }}</text></view
              >
            </view>
            <view class="info">
              <view class="price"
                ><text class="num">{{ transferInfo.faceValue }}</text
                >元</view
              >
              <view class="cardlev"> <view class="ico"></view>{{ transferInfo.cardTemplateName }} </view>
            </view>
          </view>

          <view class="cardtit">{{ shareText }}</view>
        </view>

        <view class="sendbar" @tap="gotoPage" :data-url="shopUrl">我也要购卡赠好友</view>
      </view>

      <view :class="'fixedcard ' + (isshowPop ? 'disabled' : '')">
        <button class="s_btn_lg" @tap="acceptCard" :disabled="isshowPop">开心收下</button>
      </view>
    </view>

    <!-- 转赠失败弹窗 -->
    <mc-modal ref="transferfailed">
      <view class="nodataimg">
        <image class="imgs" src="https://i1.mallcoo.cn/sp_mall/68wa33b7-6231-4cf5-92de-711d6a7a4398.png"></image>
        <view class="tit">{{ alertDes }}</view>
      </view>
    </mc-modal>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        transferInfo: '',
        //转赠信息
        transferid: '',
        //转增id
        shopUrl: `v/storedCard/index/index`,
        //商店
        walletUrl: `v/storedCard/mywallet/index`,
        quanUrl: `v/storedCard/storedlist/index`,
        //我的卡包
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        surTime: {
          sec: '',
          min: '',
          hour: '',
        },
        //倒计时消息
        isshowPop: false,
        //是否显示弹框
        alertDes: '',
        shareTitle: '送一份大礼，多一份感情',
        shareText: '最美好的事情就是默默的送出我的祝福，毫无保留',
        skillCountDownEnd: false,
      }
    },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.shareText = options.textValue
      this.shareTitle = options.inputTitle
      this.transferid = options.id
    },

    //

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      this.gettransferinfo()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {
      this.intervalStarted = false
      clearInterval(this.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},
    methods: {
      //转增信息
      async gettransferinfo() {
        const res = await this.$axios({
          url: `api/prevaluecard/cardGift/getDetail`,
          data: {
            mallId: this.$store.getters.mid,
            id: this.transferid,
          },
        })

        if (res.m === 1) {
          if (res?.d?.data) {
            let result = res.d.data
            result.userAvatar = this.$common.formatImgUrl(result.userAvatar, 66, 66)
            result.cardStylePic = this.$common.formatImgUrl(result.cardStylePic, 626, 376)
            result.title = this.shareTitle

            this.transferInfo = result
            this.handleInterval()

            if (result.giftStatus == 2) {
              //说明已转赠了
              this.isshowPop = true
              this.showtransfer()
              this.alertDes = '抱歉，该卡片已被领取'
            } else if (result.giftStatus == 3) {
              this.isshowPop = true
              this.showtransfer()
              this.alertDes = '抱歉，卡领取超时'
            }
          } else {
            this.isshowPop = true
            this.showtransfer()
            this.alertDes = '抱歉，卡领取失败'
          }
        }
      },
      //转赠失败弹框
      showtransfer() {
        this.$showModal({
          name: 'transferfailed',
          title: '使用须知',
          confirmText: '我的钱包',
          cancelText: '我要购卡',
          success: (res) => {
            if (res.confirm) {
              this.backToWallet()
            } else {
              this.backToShop()
            }
          },
        })
      },
      //倒计时处理
      countdown(time) {
        //obj:dom对象 end:过期时间
        var end = +new Date(this.$common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss')) + 24 * 60 * 60 * 1000 //当前创建时间之后的24小时内

        var now = new Date().getTime()

        if (now < end) {
          var leftTime = parseInt(end - now)
          var s = Math.floor((leftTime / 1000) % 60)
          var m = Math.floor((leftTime / 1000 / 60) % 60)
          var h = Math.floor((leftTime / 1000 / 60 / 60) % 24)

          if (h < 10) {
            h = '0' + h
          }

          if (s < 10) {
            s = '0' + s
          }

          if (m < 10) {
            m = '0' + m
          }

          now += 1000
          this.surTime = {
            hour: h,
            min: m,
            sec: s,
          }
        } else {
          clearInterval(this.setTimeInterval)
          this.surTime = {
            hour: '00',
            min: '00',
            sec: '00',
          }
          this.skillCountDownEnd = true
          this.isshowPop = true
          this.showtransfer()

          if (this.skillCountDownEnd) {
            this.intervalStarted = false
          }
        }
      },

      //收下储值卡
      async acceptCard() {
        const res = await this.$axios({
          url: `api/prevaluecard/cardGift/receiveGift`,
          data: {
            mallId: this.$store.getters.mid,
            id: this.transferid,
          },
        })
        if (res.m === 1) {
          if (res.d.bizCode === 1 && res.m === 1) {
            this.$common.showToast('恭喜您，卡片领取成功！')
            setTimeout(() => {
              this.$common.goRoutePage({ url: this.quanUrl })
            }, 1000)
          } else {
            this.$common.showToast({ url: res.d.msg })
          }
        }
      },

      //跳转到商店页
      backToShop() {
        this.$common.goRoutePage({ url: this.shopUrl })
      },

      //跳转到钱包页
      backToWallet() {
        this.$common.goRoutePage({ url: this.walletUrl })
      },

      //处理定时器
      handleInterval() {
        if (this.intervalStarted) {
          return
        }

        this.intervalStarted = true
        this.skillCountDownEnd = false //todo 开启定时器

        this.timeInterval()
      },

      timeInterval() {
        let transferInfo = this.transferInfo
        let time = transferInfo.createTime

        if (!this.$common.isNullOrEmpty(time)) {
          clearInterval(this.setTimeInterval)
          this.setTimeInterval = setInterval(() => {
            this.countdown(time)
          }, 1000)
        }
      },
    },
  }
</script>
<style>
  page {
    background: #f4f4f4;
  }
</style>
<style lang="scss" scoped>
  @import '../assets/common';
  .gl_hd:before {
    height: 340rpx;
  }
  .cardTransfer {
    padding: 0 $padlr_normal;
    .countbar {
      background: #f7e3c4;
      margin: 0 -32rpx;
      color: $theme-color;
      font-weight: $font-weight-medium;
      padding: 17rpx 26rpx;
      margin-bottom: 24rpx;
    }

    .czkcard {
      background: #fff;
      border-radius: 30rpx;
      padding: 22rpx 30rpx 42rpx;
      .tit {
        display: flex;
        align-items: center;
        margin-bottom: 20rpx;
        .pic {
          margin-right: 16rpx;
          border-radius: 100%;
          box-shadow: 0 6rpx 14rpx 0 rgba(0, 0, 0, 0.12);
          image {
            width: 66rpx;
            height: 66rpx;
            border-radius: 100%;
          }
        }
        .con {
          .t1 {
            font-size: 28rpx;
            font-weight: $font-weight-medium;
            color: $level1-font-color;
            margin-right: 20rpx;
            @extend %ellipsis;
            display: inline-block;
            max-width: 40%;
          }
          .t2 {
            background: #f7f7f7;
            color: $level2-font-color;
            font-size: 22rpx;
            padding: 6rpx 18rpx;
            border-radius: 14rpx 7.14rpx 7.14rpx 4rpx;
            display: inline-block;
            @extend %ellipsis;
            max-width: 50%;
          }
        }
      }
      .cbox {
        border-radius: 32rpx;
        background-image: $btn-bg;
        .cpic {
          position: relative;
          .pic {
            width: 100%;
            height: 376rpx;
            border-radius: 32rpx;
          }
          .cno {
            position: absolute;
            top: 30rpx;
            left: 36rpx;
            font-size: 28rpx;
            color: $white;
            text-shadow: 0 4rpx 8rpx rgba(0, 0, 0, 0.5);
          }
          .cnum {
            position: absolute;
            bottom: 24rpx;
            right: 24rpx;
            font-size: 44rpx;
            font-weight: $font-weight-bold;
            color: $white;
            text-shadow: 0 4rpx 8rpx rgba(0, 0, 0, 0.5);
            .num {
              font-size: 66rpx;
              font-family: 'DINAlternate-Bold';
              margin-left: 6rpx;
              letter-spacing: 5rpx;
              vertical-align: top;
              display: inline-block;
              margin-top: -5rpx;
            }
          }
        }
        .info {
          display: flex;
          align-items: center;
          justify-content: space-between;
          padding: 32rpx 30rpx 36rpx;
          .price {
            color: $white;
            font-weight: $font-weight-bold;
            .num {
              font-size: 42rpx;
              margin-right: 8rpx;
            }
          }
          .cardlev {
            background: rgba($white, 0.8);
            border-radius: 10rpx;
            color: #ff7259;
            font-weight: $font-weight-bold;
            padding: 3rpx 10rpx;
            height: 42rpx;
            font-size: 24rpx;
            display: flex;
            align-items: center;
            .ico {
              width: 32rpx;
              height: 24rpx;
              margin-right: 6rpx;
              display: inline-block;
              background: url(https://i1.mallcoo.cn/sp_mall/67vfx207-7ee8-4627-ae21-fb0f450cd13d.png) no-repeat;
              background-size: 100% auto;
              vertical-align: middle;
            }
          }
        }
      }
      .cardtit {
        font-size: 30rpx;
        color: $level1-font-color;
        margin-top: 30rpx;
      }
    }

    .sendbar {
      text-align: center;
      color: $theme-color;
      padding: 32rpx 0;
      &:after {
        content: '';
        display: inline-block;
        width: 10rpx;
        height: 10rpx;
        border: $theme-color solid;
        border-width: 1rpx 1rpx 0 0;
        transform: rotate(45deg);
        vertical-align: top;
        margin-top: 10rpx;
        margin-left: 5rpx;
      }
    }

    .fixedcard {
      position: fixed;
      bottom: 0;
      left: 0;
      right: 0;
      padding: 32rpx;
      padding-bottom: calc(32rpx + var(--safe-bottom));
      width: 100%;
      .s_btn_lg {
        line-height: 80rpx;
        font-size: 32rpx;
        color: $white;
      }
      &.disabled .s_btn_lg {
        background-image: linear-gradient(90deg, #ddd 0%, #ddd 100%);
        box-shadow: none;
      }
    }
  }

  .usecon {
    padding: 30rpx 16rpx 20rpx;
    text-align: center;
    font-size: 28rpx;
  }
</style>
