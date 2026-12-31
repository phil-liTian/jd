<template>
  <view :style="!isShow ? 'display: none;' : ''" @touchmove.stop.prevent="preventTouchMove">
    <view class="globalpro-modal-mask" disable-scroll="true"></view>
    <view class="globalpro-modal">
      <view class="globalpro-modal-head" disable-scroll="true">协议授权</view>
      <view class="globalpro-modal-body">
        <view class="globalpro-modal-infor">
          <view class="mc-protocol">
            <view class="mc-protocol-desc" disable-scroll="true"> 请使用前查阅并充分了解以下相关信息，并完成相应操作： </view>
            <template v-if="userAgreementList.length">
              <view class="mc-protocol-allcheck" disable-scroll="true">
                <view class="mc-protocol-label">协议授权</view>
                <view v-if="!isAutoChecked" class="mc-protocol-sall" @click="toggleCheckAll"> <view :class="'mc-protocol-checkbox' + (chekedAll ? ' active' : '')"></view>全部授权</view>
              </view>
              <scroll-view class="mc-protocol-scroll" scroll-y>
                <view class="mc-protocol-group">
                  <view class="mc-protocol-item" v-for="(item, index) in userAgreementList" :key="index">
                    <view v-if="!isAutoChecked" :class="'mc-protocol-checkbox' + (item.IsDefultChecked ? ' active' : '')" @click="toggleCheck" :data-index="index"></view>
                    <view class="mc-protocol-text">
                      <text v-if="!!item.TipsCopywritingPrefix" class="mc-protocol-tip" @click="toggleCheck" :data-index="index">{{ item.TipsCopywritingPrefix }}</text>
                      <template v-if="item.IsAgreementContent">
                        <text v-if="(item.AgreementShowType === 0 || item.AgreementShowType === 2) && !!item.AgreementName" class="mc-protocol-cur" @click="showAgreement" data-type="agre" :data-config="item.Config"
                          >《{{ item.AgreementName }}》</text
                        >
                        <template v-if="item.AgreementShowType === 0 && !!item.AgreementName && !!item.PrivacyAgreementName">及</template>
                        <template v-if="item.AgreementShowType === 0 && !!item.PrivacyAgreementName"
                          ><text class="mc-protocol-cur" @click="showAgreement" data-type="private" :data-config="item.Config1">《{{ item.PrivacyAgreementName }}》</text>
                        </template>
                        <view v-if="item.AgreementShowType === 1 && !!item.AgreementDiyContent" class="mc-protocol-span">
                          <mc-richtext :text="item.AgreementDiyContent"></mc-richtext>
                        </view>
                      </template>
                    </view>
                  </view>
                </view>
              </scroll-view>
            </template>
          </view>
        </view>
      </view>
      <view class="globalpro-modal-footer" disable-scroll="true">
        <template v-if="useUserAuthorize && !isDisabled">
          <!-- 云Mall开卡 -->
          <button v-if="isAliMall" type="default" class="globalpro-modal-footer--btn" hover-class="none" @click="handleOpenAliCard">{{ confirmText }}</button>
          <template v-else>
            <!-- #ifdef MP-ALIPAY || MP-WEIXIN -->
            <button type="default" class="globalpro-modal-footer--btn" hover-class="none" open-type="getPhoneNumber" @getphonenumber="getPhoneNumber" @click="handleConfirm">{{ confirmText }}</button>
            <!-- #endif -->
          </template>
          <!-- #ifdef H5 -->
          <view @click="handleConfirm" v-if="isInsideWallet">
            <UPButton class="globalpro-modal-footer--btn" scope="scope.mobile,scope.paybonus" @click="getPhoneNumber">{{ confirmText }}</UPButton>
          </view>
          <!-- #endif -->
        </template>
        <view v-else @click="handleConfirm" :class="'globalpro-modal-footer--btn' + (isDisabled ? ' disabled' : '')"> {{ confirmText }} </view>
        <view @click="handleCancel" class="globalpro-modal-footer--btn"> {{ cancelText }} </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'

  // #ifdef H5
  import Vue from 'vue'
  import vueCupUi from '@/static/js/unionpay/vue-cup-ui.common.js'
  import '@/static/css/unionpay/vue-cup-ui.css'
  if (window.isInsideWallet) {
    Vue.use(vueCupUi)
  }
  // #endif

  export default {
    props: {
      confirmText: {
        type: String,
        default: '授权登录',
      },
      cancelText: {
        type: String,
        default: '取消并退出',
      },
      useCustomEvent: {
        type: Boolean,
        default: false,
      },
      useUserAuthorize: {
        type: Boolean,
        default: false,
      },
      isAliMall: {
        type: Boolean,
        default: false,
      },
      agreement: {
        type: Object,
        default: () => {
          return {
            userAgreementList: null,
            isShow: false,
          }
        },
      },
      isAutoChecked: {
        type: Boolean,
        default: false,
      },
    },
    data() {
      return {
        isShow: false,
        chekedAll: false,
        isDisabled: true,
        userAgreementList: [],
      }
    },
    mounted() {},
    computed: {
      ...mapGetters(['mid', 'uid', 'wxOpenId', 'miniOpenId', 'isInsideWallet', 'hasConfirmAgreement']),
    },
    watch: {
      userAgreementList: {
        deep: true,
        immediate: true,
        handler(val) {
          const isDisabled = val.length ? val.filter((item) => item.IsForcedConfirmation).some((item) => !item.IsDefultChecked) : true
          const checkAll = this.userAgreementList.every((item) => item.IsDefultChecked)
          this.isDisabled = isDisabled
          this.chekedAll = checkAll
        },
      },
      agreement: {
        deep: true,
        immediate: true,
        handler(val) {
          if (val.userAgreementList !== null) {
            const { userAgreementList, isShow } = val
            this.userAgreementList = userAgreementList
            this.isShow = isShow
          } else {
            if (!this.$common.isLogin() || this.hasConfirmAgreement) return
            this.getAgreement()
          }
        },
      },
    },
    methods: {
      showAgreement(e) {
        const { type, config } = e.currentTarget.dataset
        this.$common.goRoutePage({
          url: `/v/general/customeagreement`,
          query: {
            agreementType: type,
            config: encodeURIComponent(encodeURIComponent(JSON.stringify(config))), // 编两次码，解决goPage跳转问题，后续处理了此处只需编一次码
          },
        })
      },
      toggleCheck(e) {
        const { index } = e.currentTarget.dataset
        this.userAgreementList[index].IsDefultChecked = !this.userAgreementList[index].IsDefultChecked
      },
      toggleCheckAll() {
        this.userAgreementList.forEach((item) => {
          item.IsDefultChecked = !this.chekedAll
        })
      },
      async getAgreement() {
        const res = await this.$axios({
          url: 'api/user/Agreement/NewCheckUserAgreementConfirm',
          data: {
            MallID: this.mid,
            UserID: this.uid,
          },
        })
        if (res && res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.IsNeedConfirmation) {
            let userAgreementList = []
            if (res.d.UserAgreement) {
              const Type = res.d.Type
              const { ID, AgreementShowType, AgreementDiyContent, AgreementName, PrivacyAgreementName, IsForcedConfirmation, IsDefultChecked } = res.d.UserAgreement
              if (AgreementShowType === 0 || AgreementShowType === 1) {
                userAgreementList = [
                  {
                    ID,
                    TipsCopywritingPrefix: AgreementShowType === 0 ? '我已阅读并同意' : '',
                    IsAgreementContent: true,
                    AgreementName,
                    PrivacyAgreementName,
                    AgreementDiyContent,
                    IsForcedConfirmation,
                    AgreementShowType,
                    IsDefultChecked,
                    Type,
                    UserAgreementID: ID,
                    Config: {
                      Title: AgreementName,
                      ID,
                      Type,
                      AgreementShowType,
                    },
                    Config1: {
                      Title: PrivacyAgreementName,
                      ID,
                      Type,
                      AgreementShowType,
                    },
                  },
                ]
              } else if (AgreementShowType === 2) {
                if (res.d.CustomUserAgreementList?.length) {
                  userAgreementList = res.d.CustomUserAgreementList
                  userAgreementList.forEach((item) => {
                    item.AgreementShowType = AgreementShowType
                    item.Type = Type
                    item.UserAgreementID = ID
                    item.Config = {
                      Title: item.AgreementName,
                      ID: item.ID,
                      Type,
                      AgreementShowType,
                    }
                  })
                }
              }
            }
            this.userAgreementList = userAgreementList
            this.isShow = true
          } else {
            this.isShow = false
            this.userAgreementList = []
          }
        }
      },
      handleCancel() {
        if (this.useCustomEvent) {
          this.$emit('cancel')
        } else {
          this.cancelAgreement()
        }
      },
      emitConfirmData(type = '') {
        const { Type, UserAgreementID, AgreementShowType } = this.userAgreementList[0]
        const agreementIDList = this.userAgreementList.filter((item) => item.IsDefultChecked).map((item) => item.ID)
        this.$emit('confirm', {
          detail: {
            type: Type,
            userAgreementID: UserAgreementID,
            agreementShowType: AgreementShowType,
            agreementIDList,
          },
          type,
        })
      },
      handleConfirm() {
        if (this.isDisabled) return
        if (this.useCustomEvent) {
          this.emitConfirmData()
        } else {
          this.confirmAgreement()
        }
      },
      async confirmAgreement() {
        const { Type, UserAgreementID, AgreementShowType } = this.userAgreementList[0]
        const agreementIDList = this.userAgreementList.filter((item) => item.IsDefultChecked).map((item) => item.ID)

        let obj = {
          Type,
          UserAgreementID,
        }

        if (AgreementShowType === 2) {
          obj = {
            ...obj,
            CustomAgreementIDList: agreementIDList,
            IsConfirmationCustomAgreement: true,
          }
        }

        const res = await this.$axios({
          url: 'api/user/Agreement/NewUserAgreementConfirm',
          data: {
            MallID: this.mid,
            UserID: this.uid,
            ...obj,
          },
        })
        if (res.m === 1) {
          this.emitConfirmData()
          this.$store.commit('base/setHasConfirmAgreement', true)
          this.isShow = false
          this.userAgreementList = []
        } else {
          this.$common.showToast(res.e)
        }
      },
      async cancelAgreement() {
        const res = await this.$axios({
          url: `api/user/user/LoginOut`,
          data: {
            UserID: this.uid,
            OpenID: this.wxOpenId || '',
            MiniOpenID: this.miniOpenId || '',
            MallID: this.mid,
            SNSType: this.$store.state.base.snsType,
          },
        })
        if (res.m === 1) {
          this.$store.commit('base/setHasConfirmAgreement', false)
          this.$store.commit('user/cleanStorage')
          this.$common.setCookie(this.$siteCommon.Cookie_User_Checkin_Group, '0')
          this.$common.goHomePage()
          this.$emit('cancel')
        } else {
          this.$common.showToast(res?.e)
        }
      },
      getPhoneNumber(e) {
        if (e.errcode) {
          return
        }
        this.$emit('getUserAuthorize', { type: 'mobile', result: e })
      },
      handleOpenAliCard() {
        this.emitConfirmData('openAliCard')
      },
    },
  }
</script>

<style lang="scss" scoped>
  .globalpro-modal-mask {
    position: fixed;
    left: 0;
    top: 0;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.6);
    z-index: 1000;
  }
  .globalpro-modal {
    position: fixed;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
    width: 85%;
    background: $block-bg-white;
    z-index: 1001;
    border-radius: 32rpx;
    overflow: hidden;
    .globalpro-modal-head {
      padding: 48rpx 32rpx 24rpx;
      text-align: center;
      font-size: $h2-font-size;
      font-weight: bold;
      color: #000;
      @include ellipsis(1);
    }
    .globalpro-modal-body {
      padding-bottom: 44rpx;
    }
    .globalpro-modal-footer {
      padding: 0rpx 32rpx 18rpx;
      .globalpro-modal-footer--btn {
        @include flexform();
        height: 80rpx;
        font-size: 32rpx;
        border-radius: 40rpx;
        letter-spacing: 0;
        padding: 0;
        &:nth-child(1) {
          background: $btn-bg;
          color: #fff;
        }
        &:nth-child(2) {
          color: #999;
        }
        &.disabled {
          background: #ddd !important;
        }
      }
      .up-button {
        width: 100%;
        height: 80rpx;
        font-weight: 400;
        font-size: 32rpx;
        border-radius: 40rpx;
        letter-spacing: 0;
        border: none;
        @include flexform();
        &:focus {
          outline: none;
        }
      }
    }
  }

  // 协议样式
  .mc-protocol {
    .mc-protocol-desc {
      font-size: 32rpx;
      color: #444;
      font-weight: 400;
      line-height: 50rpx;
      padding: 0 32rpx;
    }
    .mc-protocol-allcheck {
      display: flex;
      align-items: center;
      margin-top: 17rpx;
      margin-bottom: 32rpx;
      padding: 0 32rpx;
      .mc-protocol-label {
        font-size: 28rpx;
        color: #999;
      }
      .mc-protocol-sall {
        margin-left: auto;
        font-size: 24rpx;
        color: #999;
        display: flex;
        align-items: center;
        .mc-protocol-checkbox {
          margin-right: 11rpx;
        }
      }
    }
    .mc-protocol-checkbox {
      display: inline-block;
      vertical-align: middle;
      width: 28rpx;
      height: 28rpx;
      line-height: 28rpx;
      border: 2rpx #ccc solid;
      border-radius: 8rpx;
      margin-right: 10rpx;
      &.active {
        background-color: $theme-color;
        border-color: $theme-color;
        text-align: center;
        &::after {
          content: '\e604';
          color: $white;
          font-family: 'uiconfont';
          font-size: 18rpx;
          display: inline-block;
          vertical-align: top;
        }
      }
    }

    .mc-protocol-scroll {
      max-height: 500rpx;
      -webkit-overflow-scrolling: touch;
    }

    .mc-protocol-group {
      padding: 0 32rpx;
      .mc-protocol-item {
        display: flex;
        &:not(:first-child) {
          margin-top: 32rpx;
        }
        .mc-protocol-text {
          flex: 1;
          min-width: 0;
          line-height: 32rpx;
          font-size: 24rpx;
          color: #999;
          word-break: break-all;
          .mc-protocol-cur {
            color: $theme-color;
          }
          .mc-protocol-span {
            display: inline-block;
            vertical-align: top;
          }
        }
      }
    }
  }
</style>
