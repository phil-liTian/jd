<template>
  <view class="tabBar">
    <view v-for="(item,index) in tabBar" :key="index" class="tabbar_item" :class="{'active':index === currentIndex}"
          @click="navTo(item,index)">
      <image v-if="index === currentIndex" :src="item.selectedIconPath" mode=""
             style="width:82rpx; height:82rpx"></image>
      <image v-else :src="item.iconPath" mode="" style="width:82rpx; height:82rpx"></image>
      <view>{{ item.text }}</view>
      <uni-badge class="num-view" :text="num" v-if="index==3"/>
    </view>
  </view>
</template>

<script>
export default {
  props: {
    currentIndex: {
      type: Number,
      default: 0
    },
    num: {
      type: Number,
      default: 0
    },


  },
  data() {
    return {
      tabBar: [
        {
          pagePath: "index",
          text: "首页",
          iconPath: "https://jtminio.chudaoyi.com/hbjt-prod/dbykakcvx8rprybemoa8.png",
          selectedIconPath: "https://jtminio.chudaoyi.com/hbjt-prod/dbykakcvx8rprybemoa8.png"
        },
        // {
        //   pagePath: "serviceAreaList",
        //   text: "出行",
        //   iconPath: "/static/image/tabbar/service.png",
        //   selectedIconPath: "/static/image/tabbar/service_seleted.png"
        // },
        {
          pagePath: "shop",
          text: "积分商城",
          iconPath: "https://jtminio.chudaoyi.com/hbjt-prod/3k10hab8z2vz6gdka0sl.png",
          selectedIconPath: "https://jtminio.chudaoyi.com/hbjt-prod/3k10hab8z2vz6gdka0sl.png"
        },
        {
          pagePath: "photoPoint",
          text: "拍照积分",
          iconPath: "https://jtminio.chudaoyi.com/hbjt-prod/xfw920ialu88zucpk545.png",
          selectedIconPath: "https://jtminio.chudaoyi.com/hbjt-prod/xfw920ialu88zucpk545.png"
        },
        // {
        //   pagePath: "information",
        //   text: "资讯",
        //   iconPath: "/static/image/tabbar/info.png",
        //   selectedIconPath: "/static/image/tabbar/info_seleted.png"
        // },
        {
          pagePath: "user",
          text: "个人中心",
          iconPath: "https://jtminio.chudaoyi.com/hbjt-prod/t6axvp0uzqab1y9vvuo3.png",
          selectedIconPath: "https://jtminio.chudaoyi.com/hbjt-prod/t6axvp0uzqab1y9vvuo3.png"
        }
      ]
    };
  },
  created() {
    uni.hideTabBar()
  },
  computed: {},
  methods: {
    navTo(item, index) {
      if (index !== this.currentIndex) {

        // if (index == 1 && !this.$store.state.ifLogin) {
        //   uni.navigateTo({
        //     url: '/pages/loginPage/loginPage'
        //   })
        //   return
        // }

        if (item.pagePath === 'shop') {
          uni.openEmbeddedMiniProgram({
            appId: 'wx8c4a477d788ae3b0',
            path: '/views/home/index/index',
            allowFullScreen: true,
            // extraData: {
            //   'data1': 'test'
            // },
            success(res) {
              // 打开成功
            }
          })
        } else if (item.pagePath === 'photoPoint') {
          uni.openEmbeddedMiniProgram({
            appId: 'wx8c4a477d788ae3b0',
            path: '/views/user/selfintegral/index',
            allowFullScreen: true,
            // extraData: {
               //   'data1': 'test'
            // },
            success(res) {
              // 打开成功
            }
          })
        } else {
          var isUrl = `/pages/index/${item.pagePath}`
          const that = this
          uni.switchTab({
            url: isUrl
          })
        }
      }
    }
  }
}
</script>

<style lang="scss" scoped>
.tabBar {
  width: 100vw;
  position: fixed;
  bottom: 0;
  left: 0;
  right: 0;
  margin: 0 auto;
  z-index: 998;
  background-color: white;
  height: calc(120rpx + env(safe-area-inset-bottom));
  color: rgba(16, 16, 16, 1);
  display: flex;
  padding-bottom: env(safe-area-inset-bottom);
  font-size: 20rpx;
  justify-content: space-around;
  box-sizing: border-box;
  overflow: hidden;

  .tabbar_item {
    width: 25%;
    font-size: 24rpx;
    display: flex;
    flex-direction: column;
    justify-content: center;
    align-items: center;
    position: relative;
    //padding-top: 10rpx;

    .num-view {
      position: absolute;
      top: 0;
      left: 100rpx;
    }

    &.active {
      color: #3388ff;
    }
  }

  image {
    width: 50rpx;
    height: 50rpx;
  }
}
</style>
