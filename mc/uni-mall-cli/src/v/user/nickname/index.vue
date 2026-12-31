<template>
  <view>
    <mc-head title="修改昵称"></mc-head>

    <view class="nickname" :style="wrapStyle">
      <view class="newname">
        <text>昵称</text>
        <input placeholder="请输入您的新昵称" :value="nameStr" @input="bindinput" placeholder-style="color:$gray-200;" />
        <view class="delname" @tap="clearname"></view>
      </view>
      <view class="flm-footer">
        <button :class="'acct-btn font16 ' + disabled" :disabled="disState=='disabled'?true:false" @click="submitname">确认修改</button>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        nameStr: '',
        disabled: '',
        disState: false,
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.nameStr = this.options.name
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},
    methods: {
      //修改用户昵称
      async submitname() {
        if(this.disabled=='disabled')return
        const nName = this.nameStr
        if (this.$common.isNullOrEmpty(nName)) {
          this.$common.showToast('请输入昵称')
          return false
        }
        this.disState = true
        const postData = {
          NickName: nName,
          MallID: this.$store.getters.mid,
        }
        const res = await this.$axios({
          url: `api/user/user/UpdateUser`,
          data: postData,
        })
        if (res.m === 1) {
          this.$common.showToast('昵称修改成功')
          uni.navigateBack({})
        }
      },
      checkDisable() {
        if (this.$common.isNullOrEmpty(this.nameStr)) {
          this.disabled = 'disabled'
        } else {
          this.disabled = false
        }
      },
      //输入用户名称
      bindinput: function (e) {
        this.nameStr = e.detail.value
        this.checkDisable()
      },
      //清除内容
      clearname: function () {
        this.nameStr = ''
        this.checkDisable()
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
  }
</style>
<style lang="scss">
  .nickname {
    .newname {
      padding: 60rpx 0 20rpx;
      margin: 0 50rpx;
      border-bottom: 1rpx solid $bg-gray-color;
      position: relative;
      text {
        display: block;
        font-size: $h4-font-size;
        color: $gray-300;
        margin-bottom: 20rpx;
      }
      input {
        font-size: $h2-font-size;
        color: $gray-400;
        line-height: 36rpx;
        height: 64rpx;
        margin-right: 60rpx;
      }
      .delname {
        display: block;
        position: absolute;
        z-index: 2;
        width: 40rpx;
        height: 40rpx;
        right: 0;
        bottom: 26rpx;
        &:before,
        &:after {
          position: absolute;
          left: 20rpx;
          content: ' ';
          height: 42rpx;
          width: 2rpx;
          background-color: #999;
        }
        &:before {
          transform: rotate(45deg);
        }
        &:after {
          transform: rotate(-45deg);
        }
      }
    }
  }
  .flm-footer {
    position: fixed;
    bottom: 0;
    width: 100%;
    bottom: 0;
    left: 0;
    padding: 18rpx 32rpx;
    padding-bottom: calc(18rpx + var(--safe-bottom));
    background: $white;
    border-top: 1rpx solid $bg-gray-color;
    .acct-btn {
      height: 80rpx;
      line-height: 80rpx;
      border-radius: 44rpx;
      color: $white;
      font-family: PingFangSC-Regular;
      background: $btn-bg;
      &.disabled {
        background: $gray-100;
        color: #fff;
      }
    }
  }
</style>
