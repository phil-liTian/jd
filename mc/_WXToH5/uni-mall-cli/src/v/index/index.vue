<template>
  <view v-if="src">
    <web-view :webview-styles="webviewStyles" :src="src"></web-view>
  </view>
</template>

<script>
  /**
   * 落地页|中转页
   *
   * (微信小程序)
   * opts 包含3种方式: url | q | scene
   * url __direct 直接跳web-view
   * q 微信小程序普通二维码，q携带原始url
   * scene 小程序码
   *
   * (支付宝)
   *
   */
  import store from '@/store/index'
  export default {
    data() {
      return {
        src: '',
        webviewStyles: {
          progress: {
            color: '#FF3333',
          },
        },
      }
    },
    onInit() {},
    async onLoad(options = {}) {
      // console.log(options)
      // console.log(this.$Route)
      const $c = this.$common
      // 兼容h5环境下options中参数被深度解码问题
      // #ifdef H5
      Object.keys(options).forEach((key) => {
        options[key] = $c.getQueryString(this.$Route.fullPath, key)
      })
      // #endif
      const mid = options.mid
      if (mid) {
        store.commit('base/setMid', mid)
      }
      let url = $c.deepDecodeURIComponent(options.url)
      if (url) {
        // 直接去web-view
        if (options._direct) {
          if (url.startsWith('//')) {
            url = 'https:' + url
          }
          this.src = url
        } else {
          this.extChannelStatistics(null, url)
          // 去小程序页
          this.$nextTick(() => {
            this.goRoutePage({ url, routeType: 'replace' })
          })
        }
        return
      }
      // 普通二维码
      const qrCode = getApp().globalData?.qrCode
      const q = $c.deepDecodeURIComponent(options.q) || qrCode // 微信 || 支付宝
      if (qrCode) {
        // 用完清除
        getApp().globalData.qrCode = null
      }
      if (q) {
        this.extChannelStatistics(options.weixinadinfo, q)
        this.$nextTick(() => {
          this.goRoutePage({ url: q, routeType: 'replaceAll' })
        })
        return
      }
      // 默认去首页
      this.$nextTick(() => {
        this.goRoutePage({ url: '/v/home/index/index', routeType: 'replaceAll' })
      })
    },
    methods: {
      // 外部渠道来源统计
      extChannelStatistics(weixinadinfo, url) {
        // 去除hash部分无用参数
        if (url.indexOf('#') !== -1) {
          url = url.split('#')[0]
        }
        // 如果来源为微信朋友圈广告则将微信广告ID参数拼到地址后面
        let wxaid = null
        if (weixinadinfo) {
          const weixinadinfoArr = weixinadinfo.split('.')
          wxaid = weixinadinfoArr[0]
        }
        if (wxaid) {
          url = url.indexOf('?') !== -1 ? `${url}&wxaid=${wxaid}` : `${url}?wxaid=${wxaid}`
        }
        // 获取来源参数并触发统计
        // sceneSource：渠道枚举(内部0, 广点通1, 朋友圈2...)
        // appName：渠道二级名称（广点通A...) an为写死的某个内部渠道，wxaid为微信朋友圈动态广告
        const searchStr = url.split('?')[1] || ''
        const searchObj = this.$common.queryStringToObj(searchStr) || {}
        const sceneSource = searchObj.ss || 0
        const appName = searchObj.an || searchObj.wxaid
        this.Sa = {
          mrk: 'wsk_landing',
          sceneSource,
          appName,
        }
      },
    },
  }
</script>

<style></style>
