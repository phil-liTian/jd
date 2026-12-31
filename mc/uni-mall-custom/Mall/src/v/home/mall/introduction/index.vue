<template>
  <view>
    <mc-head title="商场简介"></mc-head>
    <view class="wrap" :style="wrapStyle">
      <view class="integral-rule"><mc-richtext class="xheditorReset" :text="pageData.Desc"></mc-richtext></view>
      <!--电话-->
      <view class="tell">
        <view class="tit">联系方式</view>
        <view class="bar" v-if="tel != ''">
          <text class="uiconfont uicon-tel"></text><text class="field box_flex">{{ tel }}</text
          ><view class="btn" @tap="openPhoneModal">拨打</view>
          <mc-phonemodal :isShow="isShowPhoneModal" :phone="tel" @close="closePhoneModal"></mc-phonemodal>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        pageData: '',
        //页面数据
        tel: '',
        isShowPhoneModal: false,
      }
    },

    components: {},
    props: {},
    computed: {
      ...mapGetters(['mid', 'ext', 'appId']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getdata()
    },
    methods: {
      async getdata() {
        const res = await this.$axios({
          url: 'api/home/Mall/Get',
          data: { ID: this.mid },
        })
        if (res.m === 1) {
          var pageData = ''

          if (res != null && res.d != null) {
            var tell = res.d.Telphone
            res.d.Desc = res.d.Desc == null ? '' : res.d.Desc
            pageData = res.d
          } else {
            pageData = res.e
          }

          this.pageData = pageData
          this.tel = tell
        }
      },
      // 打开电话弹窗
      openPhoneModal: function () {
        this.isShowPhoneModal = true
      },
      // 关闭电话弹窗
      closePhoneModal: function () {
        this.isShowPhoneModal = false
      },
    },
  }
</script>
<style lang="scss" scoped>
  page {
    background-color: #f4f4f4;
  }
  .integral-rule {
    background: #fff;
    padding: 0 10rpx;
  }
  .tell {
    padding-bottom: 40rpx;
  }
  .tell .tit {
    height: 80rpx;
    line-height: 80rpx;
    padding: 0 20rpx;
    background: #f4f4f4;
    font-size: 32rpx;
  }

  .tell .bar {
    display: flex;
    align-items: center;
    justify-content: center;
    padding-right: 32rpx;
    height: 100rpx;
    border-bottom: 1rpx #eee solid;
    font-size: 28rpx;
    color: #333;
    background: #fff;
    padding-left: 32rpx;
  }
  .tell .bar .btn {
    background: rgba(214, 176, 114, 0.12);
    border-radius: 24rpx;
    color: #f5a623;
    padding: 14rpx 20rpx;
    font-size: 24rpx;
    font-weight: bold;
    width: 112rpx;
    text-align: center;
  }
  .tell .bar icon:before {
    display: inline-block;
    margin-right: 16rpx;
    line-height: inherit;
    font-size: 24rpx;
    margin-top: 10rpx;
    vertical-align: top;
  }
</style>
