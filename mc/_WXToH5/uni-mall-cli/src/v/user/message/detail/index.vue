<template>
  <view>
    <mc-head :title="title"></mc-head>
    <view class="main" :style="'padding-top: ' + navigationBarHeight + 'px;min-height:' + windowHeight + 'px;padding-bottom: ' + btmH">
      <view class="main_image" v-if="messageType == 1 || messageType == 3">
        <image class="_image" :src="coverImg" mode="widthFix" />
      </view>
      <view class="main_content">
        <mc-richtext class="_text" v-if="messageType == 1 || messageType == 2" :text="content"></mc-richtext>
      </view>
      <view class="main_btn" id="main_btn" v-if="url">
        <view class="_btn" :data-url="url" @tap="gotoPage(url)">前往查看</view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        navigationBarHeight: this.$store.getters.systemInfo.statusBarHeight + 60,
        windowHeight: this.$store.getters.systemInfo.windowHeight - this.$store.getters.systemInfo.statusBarHeight - 44,
        title: '',
        summary: '',
        content: '',
        coverImg: '',
        messageType: '',
        url: '',
        btmH: '65px',
      }
    },
    computed: {
      ...mapGetters(['mid']),
    },
    onLoad: function (options) {
      const id = options.id
      this.getDetail(id)
      //#ifdef H5
      if (!this.$store.getters.isInsideWallet) {
        this.windowHeight = this.$store.getters.systemInfo.windowHeight
        this.navigationBarHeight = this.$store.getters.systemInfo.statusBarHeight + 20
      }
      //#endif
    },
    methods: {
      async getDetail(id) {
        if (!id) return
        const self = this
        const res = await self.$axios({
          url: 'api/msg2/notifyMessage/getMessage',
          data: {
            mallId: this.mid,
            messageId: id,
          },
        })
        if (res.m === 1 && res.d) {
          const { title, summary, content, coverImg, messageType, url } = res.d
          self.title = title
          self.summary = summary
          self.content = content
          self.coverImg = coverImg
          self.messageType = messageType
          self.url = decodeURIComponent(url)
        }
      },
      gotoPage(url) {
        this.$common.goRoutePage({ url })
      },
    },
  }
</script>

<style lang="scss">
  .main {
    padding: 32rpx;
    .main_image {
      width: 100%;
      margin-bottom: 32rpx;
      border-radius: 16rpx;
      overflow: hidden;
      ._image {
        width: 100%;
      }
    }
    .main_content {
      font-size: 28rpx;
      line-height: 44rpx;
      color: #666666;
    }
    .main_btn {
      position: fixed;
      z-index: 1;
      bottom: 0;
      left: 32rpx;
      right: 32rpx;
      padding-bottom: 32rpx;
      padding-bottom: calc(32rpx + var(--safe-bottom));
      ._btn {
        width: 100%;
        height: 80rpx;
        line-height: 80rpx;
        background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
        border-radius: 44rpx;
        font-size: 32rpx;
        color: #ffffff;
        text-align: center;
      }
    }
  }
</style>
