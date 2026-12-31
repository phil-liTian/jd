<template>
  <view>
    <mc-head title="修改密码"></mc-head>
    <view class="changepassword" :style="wrapStyle">
      <!-- 修改密码 -->
      <view class="step step1">
        <view class="item">
          <view class="title">原密码</view>
          <input placeholder="请输入您的原密码" password="true" :value="oldPassword" @input="bindOldpwd" placeholder-class="r_place-holder" />
          <view class="uiconfont uicon-close" @click="clearoldpwd" v-if="oldPassword"></view>
        </view>
        <view class="item">
          <view class="title">新密码<text class="prmemo">6-20位，字母和数字的组合</text></view>
          <input placeholder="请输入您的新密码" password="true" :value="newPassword" @input="inputNewfuntion" placeholder-class="r_place-holder" />
          <view class="uiconfont uicon-close" @click="clearnewpwd" v-if="newPassword"></view>
        </view>
        <view class="forget" v-if="showcode"><text @click="forgetPwd">忘记密码？</text></view>
      </view>
      <view class="flm-footer">
        <button :class="'acct-btn font16 ' + disabledchange" :disabled="disState" @click="btnClicked">确认修改</button>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        oldPassword: '',
        newPassword: '',
        disabledchange: 'disabled',
        disState: false,
        //修改密码
        showcode: false, //没有绑定手机号的时候不显示验证码修改密码
      }
    },
    onLoad: function (options) {
      this.options = this.$Route.query
      this.showcode = this.options.showcode
    },
    onShow: function () {},
    methods: {
      //修改用户密码
      async btnClicked() {
        const oPwd = this.oldPassword
        const nPwd = this.newPassword
        if (this.disabledchange == 'disabled') return
        if (this.$common.isNullOrEmpty(oPwd) || this.$common.isNullOrEmpty(nPwd)) {
          this.$common.showToast('请输入密码')
          return false
        }
        if (!this.$common.isPwd(nPwd)) {
          this.$common.showToast('请输入 6-20 位字数字与母组合的密码。')
          return false
        }
        const postData = {
          MallID: this.$store.getters.mid,
          Pwd: nPwd,
          OldPwd: oPwd,
          NotGraphicVCode: true,
        }
        const res = await this.$axios({
          url: `api/user/user/UpdateUserPwd`,
          data: postData,
        })
        if (res.m === 1) {
          this.$common.showToast('密码修改成功')
          uni.navigateBack({})
        } else {
          this.$common.showToast(res?.e)
        }
      },
      checkDisable() {
        if (this.$common.isNullOrEmpty(this.newPassword) || this.$common.isNullOrEmpty(this.oldPassword)) {
          this.disabledchange = 'disabled'
        } else {
          this.disabledchange = false
        }
      },
      //输入旧密码
      bindOldpwd: function (e) {
        this.oldPassword = e.detail.value
        this.checkDisable()
      },
      //输入新密码
      inputNewfuntion: function (e) {
        this.newPassword = e.detail.value
        this.checkDisable()
      },
      //清除旧密码
      clearoldpwd: function () {
        this.oldPassword = ''
        this.checkDisable()
      },
      //清除新密码
      clearnewpwd: function () {
        this.newPassword = ''
        this.checkDisable()
      },
      //忘记密码使用手机号验证修改密码
      forgetPwd: function () {
        this.$common.goRoutePage({
          url: `/v/user/passwordrest/index`,
        })
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .changepassword {
    .step {
      .item {
        padding: 40rpx 0 20rpx;
        margin: 0 50rpx;
        border-bottom: 1rpx solid $border-gray-color;
        position: relative;
        .title {
          display: block;
          font-size: 28rpx;
          color: #999;
          margin-bottom: 20rpx;
        }
        .oldtel {
          font-size: 36rpx;
          color: #666;
          line-height: 36rpx;
        }
        input {
          font-size: 36rpx;
          color: #666;
          line-height: 36rpx;
        }
        .imgcode {
          display: block;
          position: absolute;
          z-index: 2;
          width: 180rpx;
          height: 64rpx;
          right: 0;
          bottom: 15rpx;
          image {
            width: 146rpx;
            height: 64rpx;
          }
          .refresh {
            width: 34rpx;
            height: 64rpx;
            line-height: 64rpx;
            float: right;
            color: #ccc;
          }
        }
        .notecode {
          position: absolute;
          z-index: 2;
          right: 0;
          bottom: 30rpx;
          text {
            font-size: 36rpx;
            color: #444;
            line-height: 36rpx;
            .getnote {
              color: $theme-color;
            }
          }
          .countDown {
            width: 180rpx;
            text-align: center;
            font-size: 36rpx;
            color: #444;
            line-height: 36rpx;
          }
        }
        .uiconfont {
          display: block;
          position: absolute;
          z-index: 2;
          font-size: 40rpx;
          color: #444;
          right: 0;
          bottom: 20rpx;
        }
      }
      .forget {
        text-align: right;
        margin: 20rpx 30rpx 0;
        text {
          display: inline-block;
          padding: 10rpx 20rpx;
          font-size: 28rpx;
          color: $theme-color;
        }
      }
    }
  }

  .prmemo {
    float: right;
    font-size: 20rpx;
    line-height: 36rpx;
  }

  .flm-footer {
    position: fixed;
    bottom: 0;
    width: 100%;
    bottom: 0;
    left: 0;
    padding: 18rpx 32rpx;
    padding-bottom: calc(18rpx + var(--safe-bottom));
    background: #fff;
    .acct-btn {
      height: 80rpx;
      line-height: 80rpx;
      border-radius: 44rpx;
      color: #fff;
      font-family: PingFangSC-Regular;
      background: $btn-bg;
      .disabled {
        background: $gray-100;
        color: #fff;
      }
    }
  }
  .r_place-holder {
    color: $gray-200;
    z-index: 1;
  }
</style>
