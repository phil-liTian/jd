<template>
  <view>
    <mc-head title="设置密码"></mc-head>
    <view class="wrap padb60" :style="wrapStyle">
      <!-- 顶部进度条 -->
      <view class="step-bar step-3"></view>

      <!-- 设置密码页step-3 -->
      <view class="r_step-item">
        <view class="r_content--2">
          <view class="inforbox">
            <view class="enterbar">
              <view class="type">密码<text class="prmemo">6-20位，字母和数字的组合</text></view>
              <input password="true" class="sm-input font16" placeholder="请设置账号密码" placeholder-class="place-holder" @input="bindPwd" />
            </view>
          </view>
        </view>
      </view>

      <view class="fixb_btn">
        <button :class="'btn2 ' + disabled" :disabled="disabled" @tap="submit">提交</button>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        pwd: '',
        disabled: false,
        redirectUrl: '',
        // 默认不跳过成功页
        skipSuccessPage: false,
      }
    },
    computed: {
      ...mapGetters(['mobile']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (opts) {
      const q = this.$Route.query
      this.redirectUrl = q.redirectUrl || this.$store.getters.homePageUrl
      this.skipSuccessPage = opts.skipSuccessPage === '1'
    },
    methods: {
      bindPwd(e) {
        this.pwd = e.detail.value
      },
      async submit() {
        var pwd = this.pwd
        if (!this.$common.isPwd(pwd)) {
          this.$common.showToast('请输入 6-20 位数字与字母组合的密码。')
          return false
        }
        this.$store.dispatch('user/openCard', {
          mobileV: this.mobile,
          redirectUrl: this.redirectUrl,
          settings: this.$common.getCookie(`${this.$store.getters.mid}_mcSetting`) || '',
          refID: this.$Route.query.refID,
          pwd: this.pwd,
          isHavePwd: true,
          skipSuccessPage: this.skipSuccessPage,
        })
      },
    },
  }
</script>
<style lang="scss" scoped>
  /* 头部进度条 */
  .step-bar {
    position: relative;
    top: 0;
    left: 0;
    width: 100%;
    height: 8rpx;
    background-color: $bg-gray-color;
    z-index: 11;
    &::after {
      content: '';
      display: block;
      height: 8rpx;
      width: 0%;
      transition: all 0.3s;
      background-color: $theme-color;
    }
    &.step-3::after {
      width: 100%;
    }
  }

  .r_content--2 .enterbar {
    position: relative;
    padding: 64rpx 64rpx 0;
    border: 0;
    background-color: $white;
  }

  .r_content--2 .enterbar .type {
    font-size: 28rpx;
    color: #999;
  }

  .r_content--2 .enterbar .sm-input {
    height: 100rpx;
    line-height: 100rpx;
    font-size: 36rpx;
    border-bottom: 2rpx $border-gray-color solid;
  }

  .prmemo {
    float: right;
    font-size: 20rpx;
    line-height: 36rpx;
  }
</style>
