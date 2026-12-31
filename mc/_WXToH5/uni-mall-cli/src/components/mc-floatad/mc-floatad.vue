<template>
  <view v-if="hasShowFloatAD" :class="'ad-slot ' + floatadClass" :style="floatadStyle" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true">
    <image class="img" :src="imgUrl" :data-url="linkUrl" @click="gotoPage" @load="floatAdLoad"></image>
    <view v-if="hasCloseBtn" class="ad-slot-btn" @click="closeFloatAd"></view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'

  export default {
    props: {
      //域
      currentArea: {
        type: String,
        default: '',
      },
      //控制器
      currentControl: {
        type: String,
        default: '',
      },
      //域
      currentAction: {
        type: String,
        default: '',
      },

      /**
       * 如果浮动广告居底且当前页面为首页，若首页底部也有浮动元素，则优先显示该浮动元素，
       * 浮动广告向上偏移
       */
      bottom: {
        default: '',
      },
    },
    data() {
      return {
        imgUrl: '',
        linkUrl: '',
        floatadClass: '',
        floatadStyle: '',
        hasCloseBtn: false,
        hasShowFloatAD: false,
        isTop: false,
        settingStorage: '_floatADS',
        recordStorage: '_floatADR',
        cacheFloatAdInfo: {},
        setting: null,
      }
    },
    computed: {
      ...mapGetters(['mid', 'uid', 'domain', 'systemInfo']),
    },
    mounted() {
      this.check()
    },
    methods: {
      check() {
        if (this.setting == null) {
          const value = this.$common.getCookie(this.settingStorage)
          if (value) {
            this.setting = JSON.parse(value)
          }
        }
        if (this.setting?.Enable) {
          this.handleShowAD()
        } else {
          this.getADSetting(this.check)
        }
      },
      closeFloatAd() {
        if (!this.isTop) {
          this.$emit('floatadevent', {
            detail: {
              h: 0,
            },
          })
        }

        const { pid, id, tt } = this.cacheFloatAdInfo
        const now = new Date()
        const nowms = now.getTime()
        const value = this.$common.getCookie(this.recordStorage)
        let records = []

        if (value) {
          records = JSON.parse(value)
        }

        const findItem = records.find((item) => item.pid == pid && item.id == id)
        if (findItem) {
          findItem.closedTime = nowms
        } else {
          records.push({
            pid,
            id,
            tt,
            showDate: now.toLocaleDateString(),
            closedTime: nowms,
          })
        }

        if (records.length) {
          this.$common.setCookie(this.recordStorage, JSON.stringify(records))
        }

        this.hasShowFloatAD = false
      },
      handleShowAD() {
        const currentPageUrl = (this.currentArea != '' ? '/' + this.currentArea : '') + '/' + this.currentControl + '/' + this.currentAction
        this.setting.List.forEach((item) => {
          if (currentPageUrl.toLowerCase() == item.url.toLowerCase()) {
            this.showAD(item.id)
          } else if (item.id == 3) {
            this.showAD(item.id)
          }
        })
      },
      async getADSetting(cb) {
        const cookie = this.$common.getCookie(this.settingStorage)
        if (cookie) {
          this.setting = JSON.parse(cookie)
        } else {
          const res = await this.$axios({
            url: 'api/content/AdsFloat/GetPageLocationList',
            data: {
              mid: this.mid,
              mallid: this.mid,
            },
          })
          if (res.m === 1) {
            this.setting = res.d
            this.$common.setCookie(this.settingStorage, JSON.stringify(this.setting))
            // if (this.setting?.Enable) {
            //   this.handleShowAD()
            // }
            if (typeof cb == 'function') {
              cb.call(this)
            }
          }
        }
      },
      async showAD(pid) {
        const res = await this.$axios({
          url: 'api/content/AdsFloat/AdsFloatShow',
          data: {
            mallid: this.mid,
            uid: this.uid,
            pid,
          },
        })
        if (res.m === 1 && res.e == null) {
          const { env, tt, fp, pid, id, ug, hcb, p, rurl } = res.d

          // 环境判断
          if (env.indexOf('1') < 0) return

          const now = new Date()
          const showDate = now.toLocaleDateString()
          let records = []

          const value = this.$common.getCookie(this.recordStorage)
          if (value) {
            records = JSON.parse(value)
          }

          const findItem = records.find((item) => item.pid == pid && item.id == id)
          if (findItem) {
            //首次进入
            if (tt === 1) {
              return
            }

            //每日一次
            if (tt === 3 && findItem.showDate == showDate) {
              return
            }

            //每次进入但是已关闭了
            if (tt === 2 && now.getTime() - findItem.closedTime < 72e5) {
              return
            }

            //要求非登录，但已登录
            if (ug === 2 && this.uid != 0) {
              return
            }

            //要求登录，但未登录
            if (ug === 3 && this.uid == 0) {
              return
            }
            findItem.showDate = showDate
          } else {
            records.push({
              pid,
              id,
              tt,
              showDate,
            })
          }

          if (records.length) {
            this.$common.setCookie(this.recordStorage, JSON.stringify(records))
          }

          this.imgUrl = this.$common.formatImgUrl(p, 750, 800, 3, 100, 'png')
          this.linkUrl = rurl
          this.isTop = fp === 1
          this.floatadClass = fp === 1 ? 'top-fixed' : 'bottom-fixed'
          this.hasCloseBtn = hcb
          this.cacheFloatAdInfo = {
            pid,
            id,
            tt,
          }
          this.hasShowFloatAD = true
          //排除配置了包含小程序的跳转地址
          // #ifndef MP-WEIXIN
          const pattern = /^(?!.*\/(a|v)\/liteapp).*\.mallcoo\.cn/
          this.hasShowFloatAD = pattern.test(rurl)
          //  #endif
        }
      },
      floatAdLoad(e) {
        const picHeight = ((e.detail.height * this.systemInfo.windowWidth) / e.detail.width) * 2
        if (this.isTop) {
          if (this.currentControl.toLowerCase() == 'home') {
            this.floatadStyle = `height:${picHeight}rpx;top: ${this.systemInfo.statusBarHeight + 44}px;`
          } else {
            // #ifdef H5
            this.floatadStyle = `height:${picHeight}rpx;top: 0px;`
            // #endif

            // #ifdef MP-WEIXIN
            this.floatadStyle = `height:${picHeight}rpx;top: ${this.systemInfo.statusBarHeight + 44}px;`
            // #endif

            // #ifdef MP-ALIPAY
            this.floatadStyle = `height:${picHeight}rpx;top: 0px;`
            // #endif
          }
        } else {
          this.floatadStyle = `height:${picHeight}rpx;bottom: ${this.bottom}px;`
          this.$emit('floatadevent', {
            detail: {
              h: picHeight,
            },
          })
        }
      },
    },
  }
</script>

<style lang="scss" scoped>
  .ad-slot {
    position: fixed;
    left: 0;
    width: 100%;
    z-index: 1000;
    &.top-fixed {
      top: 0;
    }
    &.bottom-fixed {
      bottom: 0;
    }
    .img {
      width: 100%;
      height: 100%;
    }
    .ad-slot-btn {
      position: absolute;
      top: 20rpx;
      right: 20rpx;
      background: url('https://i1.mallcoo.cn/sp_mall/5ct3f2a1-c378-4a3e-b507-3a7e386dd59a_500x1_3_0_0.png') no-repeat;
      background-size: 50rpx auto;
      width: 50rpx;
      height: 50rpx;
    }
  }
</style>
