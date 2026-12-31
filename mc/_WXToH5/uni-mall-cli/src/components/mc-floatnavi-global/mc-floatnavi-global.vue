<template>
  <view
    v-if="isShow && backgroundImage"
    class="float-navi"
    @touchstart.stop.prevent="startMove"
    @touchmove.stop.prevent="moving"
    @touchend.stop.prevent="endMove"
    :style="'transform: translate3d(' + movex + 'px, ' + movey + 'px, 0);'"
  >
    <image :src="backgroundImage" mode="widthFix" class="float-navi-image"></image>
  </view>
</template>

<script>
  import { trackAction } from '@/libs/sa/index'
  export default {
    props: {
      // 悬浮位置：老项目 优惠首页 type==1?4:3，列表/详情固定 3
      locateid: {
        type: [Number, String],
        default: 0,
      },
    },
    data() {
      return {
        systemInfo: null,
        movex: 0,
        movey: 0,
        targetArea: 0,
        backgroundImage: '',
        link: '',
        timeStamp: 0,
        safeArea: {},
        isShow: false,
      }
    },
    watch: {
      locateid: {
        handler() {
          this.fetchConfig()
        },
        immediate: true,
      },
    },
    mounted() {
      this.loadfuc()
    },
    methods: {
      loadfuc() {
        const sys = this.$store.getters.systemInfo
        this.systemInfo = sys
        this.targetArea = parseInt((sys.windowWidth / 750) * 106)
        const barHeight = sys.statusBarHeight + (sys.titleBarHeight || 44)
        const safeArea = {
          left: 0,
          right: sys.windowWidth,
          top: 0,
          bottom: sys.safeArea ? sys.safeArea.bottom - barHeight : sys.windowHeight,
          width: sys.windowWidth,
          height: sys.windowHeight,
        }
        this.safeArea = safeArea
        this.movex = safeArea.right - this.targetArea
        this.movey = safeArea.bottom - 100 - this.targetArea
      },
      async fetchConfig() {
        if (!this.locateid) {
          this.isShow = false
          return
        }
        const postData = {
          ShowEnvironment: 1,
          MallID: this.$store.getters.mid,
          ShowLocation: this.locateid,
        }
        try {
          const res = await this.$axios({ url: 'api/content/AdsBuoy/AdsBuoyShow', data: postData })
          if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
            this.backgroundImage = this.$common.formatImgUrl(res.d.Img, 106, 106, 1, 100, '_raw')
            this.link = res.d.Url
            this.isShow = true
          } else {
            this.isShow = false
          }
        } catch (e) {
          this.isShow = false
        }
      },
      startMove(e) {
        this.timeStamp = e.timeStamp
      },
      moving(e) {
        const _targetArea = this.targetArea
        let _movex = e.changedTouches[0].clientX - _targetArea / 2
        let _movey = e.changedTouches[0].clientY - _targetArea / 2
        const safeArea = this.safeArea
        if (_movex <= safeArea.left) {
          _movex = safeArea.left
        }
        if (_movex >= safeArea.right - _targetArea) {
          _movex = safeArea.right - _targetArea
        }
        if (_movey <= safeArea.top) {
          _movey = safeArea.top
        }
        if (_movey >= safeArea.bottom - _targetArea) {
          _movey = safeArea.bottom - _targetArea
        }
        this.movex = _movex
        this.movey = _movey
      },
      endMove(e) {
        if (e.timeStamp - this.timeStamp < 200 && this.link) {
          try {
            trackAction({ eventarg: '_114_0', iconname: '浮标', iconurl: this.backgroundImage, ua_type: '2' })
          } catch (ex) {
            //
          }
          this.$common.goRoutePage({ url: this.link })
        }
      },
    },
  }
</script>

<style lang="scss" scoped>
  .float-navi {
    position: fixed;
    left: 0;
    top: 0;
    z-index: 2999;
    width: 106rpx;
    height: 106rpx;
    border-radius: 100%;
    box-shadow: 0 0 20rpx #eee;
    overflow: hidden;
    text-align: center;
    background-size: cover;
  }
  .float-navi-image {
    width: 106rpx;
    height: 106rpx;
  }
</style>
