<template>
  <view>
    <mc-head :title="headTitle" :backgroundValue="headBg"></mc-head>
    <view class="list-container" :style="wrapStyle">
      <view v-for="(item, index) in toolsList" :key="index" class="list-item">
        <image lazy-load class="background-image" :src="item.path"></image>
        <image lazy-load class="icon" :src="item.iconPath"></image>
        <text class="tool-name black">{{ item.title }}</text>
        <button class="tool-button" :data-id="item.id" :data-url="item.url" :data-eventarg="'custom_qttgl_' + ua_page + '_117_1_' + (index + 1)" :data-reftit="item.title" data-ua_type="2" data-tap="gotoPage" @tap="tapProxy"
          >立即进入</button
        >
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        ua_page: 'park',
        headTitle: '智慧停车',
        headBg: 'transparent url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat top left',
        toolsList: [],
        parkType: 0,
      }
    },
    onLoad() {
      const { parkType } = this.$Route.query
      this.parkType = parkType || 0
      this.getTools()
    },
    methods: {
      async getTools() {
        const res = await this.$axios({
          url: 'api/taikooli/park/ParkCombineList',
          data: {
            mallID: this.mid,
            parkType: this.parkType,
          },
        })
        if (res.m === 1 && res.d) {
          res.d.forEach((item) => {
            item.path = this.$common.formatImgUrl(item.path, undefined, undefined, 1, 100, '_raw')
            item.iconPath = this.$common.formatImgUrl(item.iconPath, undefined, undefined, 1, 100, 'png')
          })
          this.toolsList = [res.d[0]]
        }
      },
    },
  }
</script>
<style lang="scss">
  page {
    min-height: 100vh;
    background: $theme-color;
  }
</style>

<style lang="scss" scoped>
  .list-container {
    padding: 32rpx;
    .list-item {
      padding: 32rpx;
      box-sizing: border-box;
      margin-bottom: 32rpx;
      height: 248rpx;
      background-size: 100% 100%;
      position: relative;
      display: flex;
      .background-image {
        width: 100%;
        height: 100%;
        display: block;
        left: 0;
        top: 0;
        position: absolute;
        // z-index: -1;
        border-radius: 16rpx;
      }
      .icon {
        position: relative;
        width: 40rpx;
        height: 40rpx;
        display: block;
        margin-right: 16rpx;
      }
      .tool-name {
        position: relative;
        font-size: 32rpx;
        line-height: 40rpx;
        font-weight: $font-weight-bold;
      }
      .tool-button {
        position: relative;
        padding: 0 24rpx;
        height: 60rpx;
        line-height: 60rpx;
        font-size: 24rpx;
        color: #fff;
        font-weight: $font-weight-bold;
        border-radius: 30rpx;
        background: $theme-color;
        position: absolute;
        bottom: 40rpx;
        right: 32rpx;
      }
      .brown {
        color: $theme-color;
      }
      .white {
        color: #fff;
      }
      .black {
        color: #000;
      }
    }
  }
</style>
