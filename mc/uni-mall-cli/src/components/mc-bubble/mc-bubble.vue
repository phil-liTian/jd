<template>
  <view>
    <view v-if="pic" :style="boxStyle" class="global-bubble-wrapper" @click="handleClickBubble">
      <view class="global-bubble-content">
        <image class="global-bubble-icon" :src="pic"></image>
        <view v-if="title" class="global-bubble-inner">
          <view class="global-bubble-title">{{ title }}</view>
        </view>
      </view>
    </view></view
  >
</template>

<script>
  import { mapGetters } from 'vuex'

  export default {
    props: {
      parkId: {
        type: [Number, String],
        default: 0,
      },
      customStyle: {
        type: Object,
        default: () => {},
      },
    },
    data() {
      return {
        boxStyle: '',
        pid: '',
        title: '',
        pic: '',
        adinfoItemList: null,
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain', 'platform']),
    },
    watch: {
      parkId: {
        handler(val) {
          if (+val && +val !== -1) {
            if (this.pid !== +val) {
              this.resetData()
            }
            this.pid = +val
            this.getConfig()
          } else {
            this.resetData()
          }
        },
        immediate: true,
        deep: true,
      },
      customStyle: {
        handler(val) {
          this.boxStyle = this.formatStyleObject(val)
        },
        immediate: true,
        deep: true,
      },
    },
    methods: {
      resetData() {
        this.title = ''
        this.pic = ''
        this.pid = ''
        this.adinfoItemList = ''
      },
      handleClickBubble() {
        if (this.adinfoItemList) {
          if (this.platform === 'h5') {
            const adinfoItem = this.adinfoItemList.find((item) => item.jumpType == 0) // 非小程序
            if (adinfoItem?.link) {
              const url = adinfoItem.link
              this.$common.goRoutePage({
                url,
              })
            }
          }

          if (this.platform === 'mp-weixin') {
            const adinfoItem = this.adinfoItemList.find((item) => item.jumpType == 1) // 第三方微信小程序
            if (adinfoItem) {
              const { appId, path, extraData } = adinfoItem
              if (appId && path) {
                const url = `${this.domain}a/liteapp/${this.mid}/navigateToMiniProgram?appId=${appId}&path=${encodeURIComponent(path)}&params=${extraData}`
                this.$common.goRoutePage({
                  url,
                })
              } else if (path) {
                this.$common.goRoutePage({
                  url: path,
                })
              }
            }
          }

          if (this.platform === 'mp-alipay') {
            const adinfoItem = this.adinfoItemList.find((item) => item.jumpType == 2) // 第三方支付宝小程序
            if (adinfoItem) {
              const { appId, path, extraData, query } = adinfoItem
              if (appId && path) {
                const url = `${this.domain}a/liteapp/${this.mid}/navigateToMiniProgram?appId=${appId}&path=${encodeURIComponent(path)}&params=${extraData}&query=${query}`
                this.$common.goRoutePage({
                  url,
                })
              } else if (path) {
                this.$common.goRoutePage({
                  url: path,
                })
              }
            }
          }
        }
      },
      formatStyleObject(obj) {
        if (!obj) return ''
        return Object.entries(obj)
          .map(([key, value]) => `${key.replace(/([A-Z])/g, '-$1').toLowerCase()}: ${value}`)
          .join(';')
      },
      async getConfig() {
        const res = await this.$axios({
          url: 'api/advert/adInfo/getByMallIDAndParkID',
          data: {
            mallID: this.mid,
            parkID: this.pid,
          },
        })
        if (res?.m === 1 && res.d?.bizCode === 1 && res.d.data) {
          const result = res.d.data
          if (result.bizStatus == 1) {
            this.title = result.title
            this.pic = this.$common.formatImgUrl(result.pic, 136, 136, 1, 100, '_raw')
            this.adinfoItemList = result.adinfoItemList
            return
          }
        }
        this.resetData()
      },
    },
  }
</script>
<style lang="scss" scoped>
  @keyframes expandAndCollapse {
    0% {
      max-width: 0;
    }
    10%,
    90% {
      max-width: 400%;
    }
    100% {
      max-width: 0;
    }
  }

  .global-bubble-wrapper {
    position: fixed;
    z-index: 2;
    .global-bubble-content {
      position: relative;
      width: 136rpx;
      height: 136rpx;
      .global-bubble-icon {
        width: 100%;
        height: 100%;
      }
      .global-bubble-inner {
        position: absolute;
        top: 50%;
        right: 68rpx;
        transform: translateY(-50%);
        max-width: 0;
        overflow: hidden;
        z-index: -1;
        animation: expandAndCollapse 4s ease-in-out 1s both;
        .global-bubble-title {
          padding: 14rpx 75rpx 14rpx 16rpx;
          background: #fff;
          box-shadow: 0 2rpx 16rpx 0 rgba(0, 0, 0, 0.1);
          border-radius: 10rpx;
          font-size: 22rpx;
          color: #ef4c30;
          letter-spacing: 0;
          text-align: center;
          line-height: 22rpx;
          white-space: nowrap;
          font-weight: 600;
        }
      }
    }
  }
</style>
