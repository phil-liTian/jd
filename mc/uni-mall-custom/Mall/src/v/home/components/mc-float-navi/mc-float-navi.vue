<template>
  <view class="float-navi" @touchstart.stop.prevent="startMove" @touchmove.stop.prevent="moving" @touchend.stop.prevent="endMove" :style="'transform: translate3d(' + movex + 'px, ' + movey + 'px, 0);'">
    <image :src="backgroundImage" mode="widthFix" style="width: 106rpx; height: 106rpx"></image>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        systemInfo: null,
        isMoving: false,
        movex: 0,
        movey: 0,
        targetArea: 0,
        backgroundImage: '',
        link: '',
        timeStamp: 0,
        safeArea: {},
        autoWidth: 0,
        autoHeight: 0,
        showArea: true,
        bottomH: 0,
        currentKey: '',
      }
    },
    props: {
      buoy: {
        type: Object,
        default: () => {},
      },
    },
    computed: {
      ...mapGetters(['bottomHeight']),
    },
    watch: {
      buoy: {
        handler(val) {
          if (!val) return
          this.backgroundImage = val.Photo
          this.link = val.Url
        },
        immediate: true,
        deep: true,
      },
      bottomHeight: {
        handler(val) {
          this.bottomH = val[this.currentKey]
        },
        immediate: true,
        deep: true,
      },
    },
    mounted() {
      this.loadfuc()
    },

    methods: {
      loadfuc() {
        const route = getCurrentPages()
        const fullPath = route[route.length - 1].$page.fullPath
        let key = 'home'
        if (fullPath.search('user') !== -1) {
          key = 'userCenter'
        } else if (fullPath.search('custom') !== -1) {
          key = 'custom'
        } else if (fullPath.search('shopping') !== -1) {
          key = 'shopping'
        } else if (fullPath.search('payvip') !== -1) {
          key = 'payvip'
        } else {
          key = 'home'
        }
        this.currentKey = key
        this.systemInfo = this.$store.getters.systemInfo
        const barHeight = this.systemInfo.statusBarHeight + (this.systemInfo.titleBarHeight || 44)
        this.targetArea = parseInt((this.systemInfo.windowWidth / 750) * 106)
        let safeArea = {}
        // 安卓
        safeArea = {
          left: 0,
          right: this.systemInfo.windowWidth,
          top: key === 'home' ? barHeight : 0,
          bottom: key === 'home' ? this.systemInfo.windowHeight + barHeight : this.systemInfo.windowHeight,
          width: this.systemInfo.windowWidth,
          height: this.systemInfo.windowHeight,
        }
        // ios
        if (this.systemInfo.safeArea) {
          safeArea.top = key === 'home' ? this.systemInfo.safeArea.top + (this.systemInfo.titleBarHeight || 44) : 0
          safeArea.bottom = key === 'home' ? this.systemInfo.safeArea.bottom : this.systemInfo.safeArea.bottom - barHeight
        }
        this.safeArea = safeArea

        this.movex = this.safeArea.right - this.targetArea
        this.movey = this.safeArea.bottom - 100 - this.targetArea

        this.$store.dispatch('headSideBar/setDisScrollPage', false)

        this.bottomH = this.$store.getters.bottomHeight[key]
      },

      startMove(e) {
        this.timeStamp = e.timeStamp
        this.autoWidth = this.safeArea.width
        this.autoHeight = this.safeArea.height
        this.$store.dispatch('headSideBar/setDisScrollPage', true)
      },

      endMove(e) {
        const _this = this
        this.autoWidth = 0
        this.autoHeight = 0

        this.$store.dispatch('headSideBar/setDisScrollPage', false)

        if (e.timeStamp - this.timeStamp < 200 && _this.link) {
          this.$common.goRoutePage({ url: _this.link })
        }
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

        if (_movey >= safeArea.bottom - _targetArea - this.bottomH) {
          _movey = safeArea.bottom - _targetArea - this.bottomH
        }

        this.movex = _movex
        this.movey = _movey
      },

      areaTouchStart(e) {
        return false
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import './mc-float-navi.scss';
</style>
