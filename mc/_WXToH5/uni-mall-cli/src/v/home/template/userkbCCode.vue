<template>
  <view>
    <view class="kb-main" v-if="isShow">
      <view class="kb-inner">
        <view class="kb-card" :style="bgStyle" @click="IsISVMemberNormal && handleMember()">
          <view class="kbc-inner">
            <view class="kbc-avatar">
              <image class="img" :src="datas.UserCardAvatar" mode="widthFix" />
            </view>
            <view class="kbc-t">{{ datas.UserCardName }}</view>
            <view class="uiconfont uicon-arrow kbc-i" v-if="IsISVMemberNormal"></view>
          </view>
        </view>
        <view class="kb-btn" v-if="!IsISVMemberNormal" @click="canClick && handleReceive()">领取会员卡</view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  export default {
    mixins: [mixinTemplate],
    data() {
      return {
        bgStyle: '',
        IsISVMemberNormal: false,
        aliPassID: '',
        canClick: true,
        isShow: false,
        CardActivateUrl: '',
      }
    },
    created() {
      if (this.datas && this.datas.UserCardBgImg && this.datas.DisplayEffect === 2) {
        this.bgStyle += `background-image: url(${this.datas.UserCardBgImg});`
      }
      if (this.datas && this.datas.UserCardColor && this.datas.DisplayEffect === 1) {
        this.bgStyle += `background-color: ${this.datas.UserCardColor};`
      }
      //#ifdef MP-ALIPAY
      this.isShow = this.$common.isLogin()
      this.checkIsISVMemberNormal()
      //#endif
      //#ifdef H5
      if (this.$store.getters.isInsideWallet) {
        this.isShow = true
        this.checkIsYSFISVMemberNormal()
        this.getCardActivateUrl()
      }
      //#endif
    },
    methods: {
      handleMember() {
        //#ifdef MP-ALIPAY
        my.openCardDetail({ passId: this.aliPassID })
        //#endif
        //#ifdef H5
        if (this.$store.getters.isInsideWallet) {
          location.href = this.CardActivateUrl
        }
        //#endif
      },
      async checkIsYSFISVMemberNormal() {
        if (!this.token) {
          return
        }
        const res = await this.$axios({
          url: 'api/user/Yunshanfu/GetOpenCardStatus',
          data: {
            MallID: this.$store.getters.mid,
            OpenID: this.$store.getters.miniOpenId,
            UID: this.$store.getters.uid,
            Mobile: this.$store.getters.mobile,
          },
        })
        if (res && res.m === 1 && res.d) {
          this.IsISVMemberNormal = res.d.IsISVMemberNormal
        }
      },
      async getCardActivateUrl() {
        const res = await this.$axios({
          url: 'api/user/Yunshanfu/GetCardActivateUrl',
          data: {
            MallID: this.$store.getters.mid,
            AppID: this.$store.getters.appId,
          },
        })
        if (res && res.m === 1 && res.d) {
          this.CardActivateUrl = res.d.CardActivateUrl
        }
      },
      async checkIsISVMemberNormal() {
        if (!this.token) {
          return
        }
        const res = await this.$axios({
          url: 'api/user/Alipay/GetOpenCardStatus',
          data: {
            MallID: this.$store.getters.mid,
            OpenID: this.$store.getters.miniOpenId,
            UID: this.$store.getters.uid,
          },
        })
        if (res && res.m === 1 && res.d) {
          this.IsISVMemberNormal = res.d.IsISVMemberNormal
          this.aliPassID = res.d.PassID
        }
      },
      handleReceive() {
        const _this = this
        this.canClick = false
        // 支付宝开卡
        //#ifdef MP-ALIPAY
        this.$store.dispatch('user/registry', {
          loginType: 3,
          cb: async function (res) {
            this.canClick = true
            // 领卡成功
            if (String(res.resultCode) === '10000') {
              await _this.$store.dispatch('user/aliCardLogin', { LoginType: 3 })
              _this.checkIsISVMemberNormal()
              _this.$store.dispatch('userCard/setWatchToken')
            }
          },
        })
        //#endif
        //#ifdef H5
        if (this.$store.getters.isInsideWallet) {
          this.$common.goAuthPage()
        }
        //#endif
        setTimeout(() => {
          this.canClick = true
        }, 1000)
      },
    },
  }
</script>

<style lang="scss">
  .kb-main {
    padding: 32rpx 32rpx 24rpx;

    .kb-inner {
      background: $block-bg-white;
      box-shadow: 0px 0px 32px 0px rgba(0, 0, 0, 0.12);
      border-radius: 24rpx;
      overflow: hidden;
      width: 100%;
    }

    .kb-card {
      height: 180rpx;
      padding: 40rpx 32rpx;
      border-radius: 24rpx;
      overflow: hidden;
      background-repeat: no-repeat;
      background-size: cover;
      background-color: $theme-color;

      .kbc-inner {
        display: flex;
        align-items: center;
        justify-content: space-between;
      }

      .kbc-avatar {
        width: 100rpx;
        height: 100rpx;
        border-radius: 50%;
        overflow: hidden;

        .img {
          width: 100%;
          height: 100%;
        }
      }

      .kbc-t {
        font-size: 32rpx;
        color: #fff;
        flex: 1;
        margin: 0 20rpx;
      }

      .kbc-i {
        font-size: 32rpx;
        transform: rotate(180deg);
        color: #fff;
      }
    }

    .kb-btn {
      height: 90rpx;
      line-height: 90rpx;
      color: $theme-color;
      font-size: 28rpx;
      background: $block-bg-white;
      text-align: center;
      width: 100%;
    }
  }
</style>
