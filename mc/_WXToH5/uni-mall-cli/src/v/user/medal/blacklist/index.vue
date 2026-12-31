<template>
  <view>
    <mc-head title="任务中心"></mc-head>
    <view class="layout" :style="wrapStyle">
      <image class="img" src="https://i1.mallcoo.cn/sp_mall/6cu6df58-59dc-4563-9336-4c56cd94f3db.png"></image>
      <view class="tit">功能即将上线、敬请期待</view>
      <view class="bt" @tap="goback">返回</view>
    </view>
    <!-- <mc-statistics title="任务中心" signid="0" curentpage="wsk_user/medal/blacklist" class="mc-statistics"></mc-statistics> -->
  </view>
</template>

<script>
  export default {
    data() {
      return {
        wrapStyle: '',
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.Sa = {
        ...this.Sa,
        id: 0,
        tit: '任务中心',
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {}, // /**
    //  * 用户点击右上角分享
    //  */
    // onShareAppMessage: function () {
    // }
    methods: {
      goback() {
        uni.navigateBack({
          delta: 1,
        })
      },
    },
  }
</script>
<style lang="scss" scoped>
  page {
    background: #f4f4f4;
  }

  .layout {
    width: 100%;
    text-align: center;
    height: 100vh;
    background-color: #f9f9f9;
  }
  .layout .img {
    width: 185rpx;
    height: 167rpx;
    margin-top: 150rpx;
  }
  .layout .tit {
    font-size: 27rpx;
    color: #999999;
    margin-top: 25rpx;
  }
  .layout .bt {
    width: 240rpx;
    background: #f9f9f9;
    border: 2rpx solid rgba(5, 5, 5, 0.1);
    border-radius: 40rpx;
    font-size: 32rpx;
    color: #444444;
    padding: 23rpx 0;
    margin-top: 90rpx;
    margin-left: 50%;
    transform: translateX(-50%);
  }
</style>
