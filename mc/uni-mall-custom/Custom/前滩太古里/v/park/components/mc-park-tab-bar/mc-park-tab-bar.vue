<template>
  <view id="parkMenu" :class="'global_nav' + (pFixed ? '' : ' global_nav_absolute')" v-if="buttonList.length">
    <view v-for="(item, index) in buttonList" :key="index" class="item" :data-id="item.id" :data-url="highBtnId == item.id ? '' : item.url" @click="switchTab">
      <view :class="'img-icon ' + (highBtnId == item.id ? '' : 'dislight')" :style="'background-image:url(' + item.icon + ');'"></view>
      <view :class="'tit ' + (highBtnId == item.id ? 'hightlight' : '')">{{ item.name }}</view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'

  export default {
    data() {
      return {
        buttonList: [],
        pid: -1,
      }
    },
    props: {
      pFixed: {
        type: Boolean,
        default: true,
      },
      parkId: {
        type: [Number, String],
        default: -1,
      },
      highBtnId: {
        type: [Number, String],
        default: 0,
      },
    },
    watch: {
      parkId: {
        immediate: true,
        handler(newVal) {
          if (newVal == -1 || newVal === undefined || newVal === '') return
          this.pid = newVal
          this.getMenu()
        },
      },
    },
    computed: {
      ...mapGetters(['mid', 'lightUid']),
    },
    methods: {
      async getMenu() {
        if (this.pid == 0) {
          const res = await this.$axios({
            url: 'api/taikooli/Park/ParkInfoList',
            data: {
              mallID: this.mid,
            },
          })
          if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
            this.pid = res.d[0].parkID
            this.getButtonList()
          } else {
            this.buttonList = []
            this.$emit('load', { bottom: 0 })
          }
        } else {
          this.getButtonList()
        }
      },
      getBtnUrl({ url, name }) {
        const hash = url.split('#')[1]
        const urlNow = url.split('#')[0]
        const suffix = `_ops_id=5&_ops_data=${encodeURIComponent(name)}`
        let gotourl = !this.$common.isNullOrEmpty(urlNow.match(/\?.*/)) ? `${urlNow}&${suffix}` : `${urlNow}?${suffix}`
        gotourl = hash ? `${gotourl}#${hash}` : gotourl
        return gotourl
      },
      async getButtonList() {
        const res = await this.$axios({
          url: 'api/taikooli/Park/ParkInfo',
          data: {
            mallID: this.mid,
            uuid: this.lightUid,
            parkID: this.pid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          res.d.buttonList.forEach((item) => {
            item.icon = this.$common.formatImgUrl(item.icon, 44, 44, 1, 60, '_raw')
            item.url = this.getBtnUrl({ url: item.url, name: item.name })
          })

          this.buttonList = res.d.buttonList

          if (this.buttonList.length) {
            this.$nextTick(async () => {
              const menuDomRes = await this.$common.queryElementInfoSync('#parkMenu', this)
              if (menuDomRes !== null) {
                this.$emit('load', { bottom: menuDomRes.height })
              }
            })
          } else {
            this.$emit('load', { bottom: 0 })
          }
        } else {
          this.buttonList = []
          this.$emit('load', { bottom: 0 })
        }
      },
      switchTab(e) {
        const { url } = e.currentTarget.dataset
        this.$common.goRoutePage({ url, routeType: 'replace' })
      },
    },
  }
</script>
<style lang="scss" scoped>
  .global_nav {
    position: fixed;
    bottom: 0;
    left: 0;
    width: 100%;
    background-color: #fdfdfd;
    display: flex;
    box-shadow: 0 -20rpx 20rpx 0rpx rgba(0, 0, 0, 0.03);
    padding: 28rpx 0 calc(24rpx + var(--safe-bottom));
    border-radius: 64rpx 64rpx 0 0;
    border: 1px solid rgba(45, 57, 69, 0.04);
    border-bottom: none;
    z-index: 2;
    .item {
      flex: 1;
      width: 80rpx;
      height: 100%;
      text-align: center;
      .tit {
        font-size: 20rpx;
        color: $level2-font-color;
        line-height: 20rpx;
        margin-top: 10rpx;
        text-align: center;
      }
      .hightlight {
        color: #292825;
        &::before {
          color: #292825;
        }
      }
      .img-icon {
        width: 44rpx;
        height: 44rpx;
        margin: 0 auto;
        background-size: 100% auto;
      }
      .default-icon {
        font-size: 36rpx;
        width: 40rpx;
        height: 40rpx;
      }
      .dislight {
        opacity: 0.5;
      }
    }
    &.global_nav_absolute {
      position: absolute;
    }
  }
</style>
