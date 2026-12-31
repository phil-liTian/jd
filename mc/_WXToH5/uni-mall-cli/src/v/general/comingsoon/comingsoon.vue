<template>
  <view>
    <mc-head title="敬请期待"></mc-head>
    <view class="comingsoon">
      <image src="https://i1.mallcoo.cn/sp_mall/6ah83cb6-15ce-4df7-9b2f-e59420ca40da.png"></image>
      <view class="word">即将上线，敬请期待</view>
    </view>
  </view>
</template>

<script>
  // views/general/comingsoon.js

  export default {
    data() {
      return {}
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {},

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
    onReachBottom: function () {},

    methods: {},
  }
</script>
<style scoped lang="scss">
  page {
    background: #fff;
  }
  .comingsoon {
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    margin-top: -88rpx;
    image {
      display: block;
      width: 185rpx;
      height: 167rpx;
      margin: 0 auto 44rpx;
    }
    .word {
      color: #999;
      font-size: 28rpx;
    }
  }
</style>
