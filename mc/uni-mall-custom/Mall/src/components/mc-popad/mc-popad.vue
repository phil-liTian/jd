<template>
  <view class="maskADS" v-if="hasShowMaskAD" @touchmove.stop.prevent="preventTouchMove">
    <view class="positionADS">
      <template v-if="imgList.length > 1">
        <swiper autoplay circular interval="3000" class="ad-swiper" @change="handleSwiper">
          <swiper-item v-for="(item, index) in imgList" :key="index">
            <image :src="item.imgUrl" mode="aspectFit" class="pic" :data-url="item.linkUrl" @click="gotoPage"></image>
          </swiper-item>
        </swiper>
        <view class="multi-items">
          <view v-for="(item, index) in imgList" :key="index" :class="'mi-span ' + (crrentIndex == index ? 'active' : '')"></view>
        </view>
      </template>
      <template v-else>
        <image :src="imgUrl" mode="aspectFit" class="pic" :data-url="linkUrl" @click="gotoPage"></image>
      </template>
      <view class="uiconfont uicon-close closeADS" @click="maskADClose"></view>
    </view>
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
    },
    data() {
      return {
        imgUrl: '',
        linkUrl: '',
        settingStorage: '_maskADS',
        recordStorage: '_maskADR',
        setting: null,
        hasShowMaskAD: false,
        imgList: [],
        crrentIndex: 0,
      }
    },
    mounted() {
      this.check(true)
    },
    computed: {
      ...mapGetters(['mid', 'uid']),
    },
    methods: {
      check(retry) {
        if (this.setting?.Enable) {
          this.handleShowAD()
        } else {
          if (retry) {
            this.getADSetting()
          }
        }
      },
      handleShowAD() {
        const currentPageUrl = (this.currentArea != '' ? '/' + this.currentArea : '') + '/' + this.currentControl + '/' + this.currentAction
        const findItem = this.setting.List.find((item) => currentPageUrl.toLowerCase() == item.url.toLowerCase())
        findItem && this.showAD(findItem.id)
      },
      async getADSetting() {
        if (!this.setting) {
          const res = await this.$axios({
            url: 'api/content/AdsMask/GetPageLocationList',
            data: {
              mid: this.mid,
            },
          })
          if (res.m === 1) {
            this.setting = res.d
            if (this.setting?.Enable) {
              this.handleShowAD()
            }
          }
        }
      },
      async showAD(pid) {
        const res = await this.$axios({
          url: 'api/content/AdsMask/AdsMaskShow',
          data: {
            mid: this.mid,
            uid: this.uid,
            pid,
          },
        })
        if (res.m === 1 && res.e == null) {
          const { pid, id, tt, ug, p, rurl } = res.d
          let spl = res.d.spl
          let records = []
         //非微信环境下检查到配置的地址不符合规定，则不显示（配置了不是 mallcoo.cn域名的地址或者小程序地址）
           // #ifndef MP-WEIXIN
          const pattern = /^(?!.*\/(a|v)\/liteapp).*\.joycity\.mobi/
          spl = spl?.filter((item) => pattern.test(item.rurl))
        //  const showrurl = this.$common.isNullOrEmpty(rurl) ? true : pattern.test(rurl)
          if (spl.length < 1) {
            this.hasShowMaskAD = false
            return
          }
           //  #endif

          if (this.uid != null && this.uid > 0) {
            const value = this.$common.getCookie(`homeShade${this.mid}${this.uid}`)
            if (value) {
              records = JSON.parse(value)
            }
          }

          if (records.length < 1) {
            const value2 = this.$common.getCookie(`homeShade${this.mid}`)
            if (value2) {
              records = JSON.parse(value2)
            }
          }

          const isMatching = tt === 1 || (ug === 2 && this.uid != null && this.uid > 0) || (ug === 3 && (this.uid == null || this.uid == 0))
          const isShow = records.every((item) => !(item.pid == pid && item.id == id && isMatching))
          //检查到配置的地址不符合规定，则不显示（配置了不是 mallcoo.cn域名的地址或者小程序地址）
          if (!isShow) {
            this.hasShowMaskAD = false
            return
          }

          const findItem = records.find((item) => item.pid == pid && item.id == id)
          if (!findItem) {
            records.push({
              pid,
              id,
              tt,
            })
          }

          if (this.uid != null && this.uid != 0) {
            this.$common.setCookie(`homeShade${this.mid}${this.uid}`, JSON.stringify(records), 30)
            this.$common.removeCookie(`homeShade${this.mid}`)
          } else {
            this.$common.setCookie(`homeShade${this.mid}`, JSON.stringify(records), 30)
          }

          // this.imgUrl = this.$common.formatImgUrl(p, 750, 800, 3, 100, '_row')
          this.linkUrl = rurl || ''
          let imgList = []
          if (spl?.length) {
            imgList = spl.map((item) => {
              return {
                imgUrl: this.$common.formatImgUrl(item.p, 750, 800, 3, 100, '_row'),
                linkUrl: item.rurl || '',
                ...item
              }
            })
          } else {
            imgList = []
          }
          this.imgList = imgList.filter(f => {
            const nt = new Date().getTime()
            if(f.showtimetype === 2) {
              if(f.showstarttime && nt < new Date(f.showstarttime).getTime()) {
                return false
              }
              if(f.showendtime && nt > new Date(f.showendtime).getTime()) {
                return false
              }
            }
            return true
          })
          if(this.imgList.length === 1) {
            this.imgUrl = this.imgList[0].imgUrl
            this.linkUrl = this.imgList[0].linkUrl
          }
          this.crrentIndex = 0
          this.hasShowMaskAD = !!this.imgList.length
        }
      },
      maskADClose() {
        this.hasShowMaskAD = false
      },
      setSetting() {
        this.setting = null
      },
      handleSwiper(e) {
        this.crrentIndex = e.detail.current
      },
    },
  }
</script>
<style lang="scss" scoped>
  .maskADS {
    position: fixed;
    top: 0;
    left: 0;
    z-index: 8000;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.5);
    text-align: center;
  }

  .positionADS {
    position: absolute;
    top: 50%;
    left: 0;
    width: 100%;
    transform: translate(0%, -50%);
  }

  .maskADS .pic {
    width: 710rpx;
    height: 756rpx;
  }

  .closeADS {
    margin-top: 160rpx;
    font-size: 70rpx;
    color: #f4f4f4;
  }

  .ad-swiper {
    width: 710rpx;
    height: 756rpx;
    margin: 0 auto;
  }

  .multi-items {
    position: absolute;
    left: 50%;
    bottom: 112rpx;
    transform: translate(-50%, 0);
    .mi-span {
      width: 16rpx;
      height: 10rpx;
      background: #e5eaee;
      border-radius: 16px;
      display: inline-block;
      margin: 0 4rpx;
      transition: all 0.15s;
      &.active {
        width: 24rpx;
        background: $theme-color;
      }
    }
  }
</style>
