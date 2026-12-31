<template>
  <view>
    <!-- views/applyerror/index.wxml -->
    <mc-head title="申请开票"></mc-head>
    <view :style="wrapStyle">
      <mc-resulttip :isCustomSlot="isCustomSlot" :iconType="iconType" :iconColor="iconColor" :statusText="statusText" :describeText="describeText"></mc-resulttip>
      <view class="fixb_btn">
        <button hover-class="none" class="btn2" @tap="finish">完成</button>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        iconType: 'warn',
        iconColor: '#fd6a5f',
        statusText: '',
        describeText: '',
        isCustomSlot: true,
        callbackurl: '',
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.options = this.$Route.query
      this.statusText = this.$common.deepDecodeURIComponent2(this.options.title || '')
      this.describeText = this.$common.deepDecodeURIComponent2(this.options.msg || '')
      this.callbackurl = decodeURIComponent(this.options.callbackurl)
    },
    methods: {
      finish: function () {
        if (!this.$common.isNullOrEmpty(this.callbackurl)) {
          this.$common.goRoutePage({
            url: this.callbackurl,
            routeType: 'replace',
          })
        } else {
          uni.navigateBack({
            delta: 1,
          })
        }
      },
    },
  }
</script>
<style lang="scss">
  page {
    background-color: $block-bg-white;
    min-height: 100vh;
  }
</style>
<style lang="scss"></style>
