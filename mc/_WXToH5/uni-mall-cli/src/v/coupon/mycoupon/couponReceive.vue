<template>
  <view>
    <!-- 顶部导航 -->
    <mc-head title="券赠送领取"></mc-head>
    <!-- 主体内容 -->
    <view :style="wrapStyle">
      <view class="donatepg">
        <!-- 头部 -->
        <view class="hd">
          <view class="tit">
            <image class="img" :src="detail.MallLogo"></image>
            <text v-if="detail.MallName">{{ detail.MallName }}</text>
          </view>
          <image class="img pic" src="https://i1.mallcoo.cn/sp_mall/66m6x49c-9f82-4194-a5fb-3134a076a0dc.png"></image>
        </view>
        <!-- 分享描述 -->
        <view class="friendbox">
          <image :src="detail.BestowLogo" class="sspic"></image>
          <view class="con">
            <view class="tit">
              您的好友<text class="name">{{ detail.BestowName }}</text>
            </view>
            <view v-if="detail.DonationCouponInfo" class="word"> 送您一张 {{ detail.DonationCouponInfo.TypeDesc }}，快领到券包使用吧 </view>
          </view>
        </view>
        <!-- 券信息 -->
        <view v-if="detail.DonationCouponInfo" class="darchbox">
          <view :class="'dpic ' + (detail.DonationCouponInfo.LogoList[0].isDefaultPics ? 'pics-default' : '') + ' ' + (detail.DonationCouponInfo.LogoList.length == 1 ? 'pics-only' : '')">
            <image :src="detail.DonationCouponInfo.LogoList[0].url"></image>
          </view>
          <view class="con">
            <view class="tit" :style="!detail.DonationCouponInfo.Subtitle && !detail.DonationCouponInfo.ValidityPeriodDesc ? 'padding-top:10px' : ''">{{ detail.DonationCouponInfo.Name }}</view>
            <view class="setit" v-if="detail.DonationCouponInfo.Subtitle">{{ detail.DonationCouponInfo.Subtitle }}</view>
            <view class="deadtime" v-if="detail.DonationCouponInfo.ValidityPeriodDesc"
              ><text class="fc_default">{{ detail.DonationCouponInfo.ValidityPeriodDesc }}</text></view
            >
          </view>
          <view class="rbox" v-if="detail.DonationCouponInfo.isShowRight">
            <view class="num"
              ><text class="cnum">{{ detail.DonationCouponInfo.text }}</text
              >{{ detail.DonationCouponInfo.unit }}</view
            >
            <view class="allfit" v-if="detail.DonationCouponInfo.isSupportMulti">多商户适用</view>
          </view>
        </view>
        <!-- 底部按钮 -->
        <view class="fixeddonat">
          <button class="all_btn" @click="donationReceive">领取到券包</button>
          <text class="tip" v-if="!isLogin">如果您尚未登录/注册，需先完成后再进入券包</text>
        </view>
      </view>
    </view>

    <!-- 异常展示 -->
    <view v-if="isGiftPopShow" class="mask dis_block" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true"></view>
    <view v-if="isGiftPopShow" class="archdonatepop" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true">
      <view class="con">
        <view class="tit">{{ errorTitle }}</view>
        <image src="https://i1.mallcoo.cn/sp_mall/69m9ye77-77ff-4c8a-a122-eed063699f9e.png" class="pic"></image>
        <text class="word">{{ errorInfo }}</text>
        <view class="more" @click="gotoHome">去看看更多内容</view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  const CUtil = require('../utils/index.js')
  export default {
    components: {},
    data() {
      return {
        // 转赠标识
        donationNo: '',

        // 券转赠详情
        detail: {},

        // 是否登录
        isLogin: false,

        // 异常展示相关
        isGiftPopShow: false,
        errorTitle: '',
        errorInfo: '',
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.donationNo = this.$Route.query.donationno
      this.isLogin = this.$common.isLogin()
      this.donationGet()
    },
    methods: {
      // 获取券转赠详情
      async donationGet() {
        const [err, res] = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/donation/getByNo`,
          data: {
            MallID: this.mid,
            DonationNo: this.donationNo,
          },
        })
          .then((res) => [null, res])
          .catch((err) => [err, null])
        if (res) {
          if (res.m === 1) {
            if (!this.$common.isNullOrEmpty(res.d.MallLogo)) {
              res.d.MallLogo = this.$common.formatImgUrl(res.d.MallLogo, 100, 100, 1, 100)
            }

            if (this.$common.isNullOrEmpty(res.d.BestowLogo)) {
              res.d.BestowLogo = 'https://i1.mallcoo.cn/sp_mall/65m3xcf8-da05-44c5-9cb0-4643c399a135.png'
            }

            const couponInfo = res.d.DonationCouponInfo
            const defImg = couponInfo.Type === 5 ? 'https://i1.mallcoo.cn/sp_mall/6cxbp8fd-8404-44dc-993e-83c21e4b38f0.png' : 'https://i1.mallcoo.cn/sp_mall/65x4peed-320f-4bb3-9bf2-4b01b7bd3ec2.png'
            couponInfo.MallLogo = res.d.MallLogo
            couponInfo.LogoList = CUtil.GetLogo(couponInfo, defImg)

            const descObj = CUtil.GetRightDesc(couponInfo)
            couponInfo.isSupportMulti = descObj.isSupportMulti
            couponInfo.isShowRight = descObj.isShowRight
            couponInfo.text = descObj.text
            couponInfo.unit = descObj.unit

            this.detail = res.d
          } else {
            this.showError(res)
          }
        }
        if (err) {
          console.log(err)
        }
      },

      // 点击领取到券包按钮
      donationReceive() {
        if (!this.isLogin) {
          const url = `${this.domain}a/coupon/${this.mid}/donation/receive?donationno=${this.donationNo}`
          this.$common.goAuthPage({ url })
          return
        }
        this.receive()
      },

      // 领取转赠
      async receive() {
        const [err, res] = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/donation/Receive`,
          data: {
            MallID: this.mid,
            DonationNo: this.donationNo,
          },
        })
          .then((res) => [null, res])
          .catch((err) => [err, null])
        if (res) {
          if (res.m === 1) {
            this.$common.showToast('领取成功')
            setTimeout(() => {
              const url = `${this.domain}a/coupon/${this.mid}`
              this.$common.goRoutePage({
                url,
              })
            }, 1500)
          } else {
            this.showError(res)
          }
        }
        if (err) {
          console.log(err)
        }
      },

      // 异常展示
      showError(res) {
        let title = res.e
        let info = res.e
        if (res.m === 7507) {
          title = '券转赠已被领取'
          info = '您来晚了，此券已被领取了…\n去商场看看其他精彩内容吧~~'
        } else if (res.m === 7508) {
          title = '数据处理中，请勿重复操作'
          info = '数据处理中，请勿重复操作…\n去商场看看其他精彩内容吧~~'
        } else if (res.m === 7509) {
          title = '券不支持转赠'
          info = '此券不支持转赠…\n去商场看看其他精彩内容吧~~'
        } else if (res.m === 7510) {
          title = '券已达到转赠次数上限'
          info = '您来晚了，此券已达到转赠次数上限…\n去商场看看其他精彩内容吧~~'
        } else if (res.m === 616) {
          title = '券已被使用'
          info = '您来晚了，此券已被使用…\n去商场看看其他精彩内容吧~~'
        } else if (res.m === 617) {
          title = '券已过期'
          info = '您来晚了，此券已过期…\n去商场看看其他精彩内容吧~~'
        } else if (res.m === 7004) {
          title = '券使用状态异常'
          info = '此券使用状态异常…\n去商场看看其他精彩内容吧~~'
        }

        this.isGiftPopShow = true
        this.errorTitle = title
        this.errorInfo = info
      },

      // 去看看更多内容
      gotoHome() {
        this.$common.goHomePage()
      },
    },
  }
</script>

<style lang="scss">
  page {
    min-height: 100vh;
    background-color: #fff;
  }
</style>
<style lang="scss" scoped>
  .donatepg {
    .hd {
      padding: 13px 12px;
      .tit {
        color: #999;
        font-size: 14px;
        .img {
          width: 44rpx;
          height: 44rpx;
          margin-right: 6px;
          vertical-align: middle;
        }
      }
      .pic {
        display: flex;
        width: 182px;
        height: 141px;
        flex-shrink: 1;
        margin: 13px auto 0;
      }
    }

    .friendbox {
      display: flex;
      align-items: center;
      padding: 0 16px;
      .img {
        width: 100%;
      }
      .sspic {
        width: 35px;
        height: 35px;
        margin-right: 10px;
        border-radius: 100%;
      }
      .con {
        .tit {
          color: #444;
          font-size: 14px;
          margin-bottom: 5px;
          font-weight: bold;
          .name {
            color: $theme-color;
            margin-left: 6px;
          }
        }
        .word {
          color: #999;
        }
      }
    }

    .darchbox {
      background: #fff;
      box-shadow: 0 0 16px 0 rgba(0, 0, 0, 0.06);
      border-radius: 8px;
      padding: 20px 12px 14px 16px;
      display: flex;
      align-items: flex-start;
      margin: 22px 16px 0;
      .dpic {
        width: 40px;
        height: 40px;
        margin-right: 16px;
        border-radius: 50%;
        border: 2rpx #fff solid;
        overflow: hidden;
        &.pics-default {
          background: $btn-bg;
        }
        &.pics-only {
          width: 80rpx;
          height: 80rpx;
          border: 0;
          &:not(.pics-default) {
            border-radius: 8rpx;
          }
        }
        image {
          display: block;
          width: 100%;
          height: 100%;
        }
      }
      .con {
        flex: 1;
        .tit {
          font-size: 16px;
          color: #444;
          margin-bottom: 8px;
        }
        .setit,
        .deadtime {
          color: #999;
        }
        .deadtime {
          margin-top: 16px;
        }
      }
      .rbox {
        font-size: 10px;
        color: #999;
        .num {
          .cnum {
            font-size: 27px;
            font-weight: bold;
            color: $theme-color;
          }
        }
        .allfit {
          text-align: right;
          margin-right: 10px;
        }
      }
    }
  }

  .fixeddonat {
    position: fixed;
    bottom: 0;
    left: 16px;
    right: 16px;
    padding-bottom: 20px;
    text-align: center;
    .all_btn {
      border-radius: 20px;
      background-image: $btn-bg;
      font-size: 16px;
      color: #fff;
      font-weight: bold;
      text-align: center;
      height: 96rpx;
      line-height: 96rpx;
      width: 100%;
      margin-bottom: 20rpx;
    }
    .tip {
      text-align: center;
      color: #999;
      margin-top: 12px;
    }
  }
  .archdonatepop {
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    z-index: 100;
    width: 80%;
    .con {
      background: #fff;
      border-radius: 16px;
      padding: 21px 15px 18px;
      text-align: center;
      .tit {
        color: #333;
        font-weight: bold;
        text-align: center;
        font-size: 18px;
      }
      .pic {
        width: 148px;
        height: 77px;
        display: block;
        margin: 32px auto;
      }
      .word {
        font-size: 14px;
        color: #999;
        text-align: center;
        line-height: 20px;
      }
      .more {
        border-radius: 40px;
        background-image: $btn-bg;
        color: #fff;
        font-weight: bold;
        text-align: center;
        margin: 20px auto 10px;
        display: block;
        font-size: 16px;
        width: 190px;
        height: 40px;
        padding-top: 12px;
      }
    }
  }
</style>
