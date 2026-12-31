<template>
  <view class="modal" cathctouchmove>
    <view class="modal-box">
      <view class="bg-bottom">
        <button v-if="isAgree" class="cu-btn login-btn" open-type="getPhoneNumber"
                @getphonenumber="decryptPhoneNumber">手机号快捷登录
        </button>

        <button v-else class="cu-btn login-btn" @tap="toAgree">手机号快捷登录</button>

        <view class="tip-box">
          <view class="checkbox" :class="{ checked: isAgree }" @tap="onAgree"></view>
          <view class="agree-text">
            我已阅读并同意
            <text class="tcp" @tap="toAgreement()">《会员隐私政策》</text>
          </view>
        </view>

      </view>
    </view>
  </view>
</template>

<script>
import {loginByWeixin, regist,} from '@/common/requestUtil/api';
import {throttle} from "@/common/util";

export default {
  components: {},
  data() {
    return {
      isAgree: false,
    };
  },
  methods: {
    decryptPhoneNumber(e) {
      if (e.detail.errMsg == 'getPhoneNumber:ok') {

        uni.showLoading()
        uni.login({
          provider: 'weixin',
          success: res => {

            let data = {
              code: res.code
            }
            loginByWeixin(data).then(res => {
              if (res.errno == 0) {
                uni.setStorageSync('userId', res.data.userId);
                uni.setStorageSync('token', res.data.token);
                this.$store.commit('setLogin', true)
                uni.setStorageSync('ifVip', res.data.userLevel == 1 ? true : false);
                uni.navigateBack()
              } else if (res.errno == 404) {

                let dataReg = {
                  encryptedData: e.detail.encryptedData,
                  iv: e.detail.iv,
                  user: {
                    sessionKey: res.data.sessionKey,
                    wechatUnionId: res.data.wechatUnionId,
                    weixinOpenid: res.data.weixinOpenid
                  }
                };

                regist(dataReg).then(res => {
                  uni.hideLoading()
                  if (res.errno == 0) {
                    uni.setStorageSync('userId', res.data.userId);
                    uni.setStorageSync('token', res.data.token);
                    this.$store.commit('setLogin', true)
                    uni.navigateBack()
                    uni.showToast({
                      title: '登录成功',
                    })
                  } else if (res.errno == 701) {
                    //key过期
                    uni.showToast({
                      title: '请重新授权登录',
                      icon: "none"
                    })
                  } else {
                    uni.showToast({
                      title: res.data.errmsg,
                      icon: "none"
                    })
                  }
                })
              }
            })

          }
        })


      }
    },

    toAgree: throttle(function () {
      if (!this.isAgree) {
        uni.showToast({
          title: '请阅读并同意会员隐私政策',
          icon: 'none'
        });
      }
    }),

    onAgree() {
      this.isAgree = !this.isAgree;
    },

    toAgreement() {
      uni.navigateTo({
        url: '/pages/myPage/agreement?type=privacy_agreement',
      })
    }


  }
};
</script>

<style lang="scss">
.modal {
  position: fixed;
  top: 0;
  right: 0;
  bottom: 0;
  left: 0;
  z-index: 1110;
  text-align: center;
  background: rgba(0, 0, 0, 0.6);
}

.modal-box {
  width: 100%;
  height: 100%;
  position: relative;
  background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/r85gs9zuorzwrdmazpu5.png");
  background-size: cover;
  background-position: 50%;


  .bg-bottom {
    width: 100%;
    position: absolute;
    bottom: 180rpx;

    .login-btn {
      width: 500rpx;
      height: 78rpx;
      background: #007AFF;
      border-radius: 5rpx;
      font-size: 26rpx;
    }

    .tip-box {
      margin-top: 28rpx;
      font-size: 20rpx;
      display: flex;
      justify-content: center;

      .checkbox {
        height: 34rpx;
        width: 34rpx;
        background: url(https://jtminio.chudaoyi.com/hbjt-prod/d5nlels0cw5jbro47hj0.png) no-repeat;
        background-size: 70%;
        background-position: center;
      }

      .checked {
        background: url(https://jtminio.chudaoyi.com/hbjt-prod/17qvpa7jmwmm6gxvrazl.png) no-repeat;
        background-size: 70%;
        background-position: center;
      }

      .tcp {
        color: #007AFF;
        margin-left: 10rpx;
      }

      .agree-text {
        color: white;
        margin-left: 9rpx;
        height: 34rpx;
        line-height: 34rpx;
      }
    }
  }
}
</style>
