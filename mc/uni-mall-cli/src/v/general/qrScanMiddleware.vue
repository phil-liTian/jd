<template>
  <view>
    <mc-head title="扫码" :showHome="false"></mc-head>
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>
<script>
import { mapGetters } from 'vuex'
export default {
  data() {
    return {}
  },
  computed: {
    ...mapGetters(['platform', 'isInsideAlipay', 'isInsideWechat']),
  },
  onLoad() {
    let { type, redirecturl,mid } = this.$Route.query
    // type:  alipay,wx
    redirecturl = decodeURIComponent(redirecturl)
    if (this.$common.isNullOrEmpty(type)) {
      this.$nextTick(() => {
        //type 不传的时候
        this.$showModal({
          title: '提示',
          content: '当前环境不支持',
          showCloseBtn: false,
          showCancel: false,
          showConfirm: false,
          confirmText: '知道了',
          success: (res) => {
            // this.$common.goHomePage()
          },
        })
      })
    } else {
      const plantStr = this.judgePlatform(type)
      if (this.platform === 'mp-weixin' || this.isInsideWechat) {
        if (type.indexOf('wx') > -1) {
          this.$nextTick(() => {
            this.$common.goRoutePage({ url: redirecturl, routeType: 'replaceAll' })
          })
        } else {
          this.$nextTick(() => {
            this.$showModal({
              title: '提示',
              content: `当前环境不支持,${plantStr}`,
              showCloseBtn: false,
              showCancel: false,
              showConfirm: false,
              confirmText: '知道了',
              success: (res) => {
                // this.$common.goHomePage()
              },
            })
          })
        }
      } else if (this.platform === 'mp-alipay' || this.isInsideAlipay) {
        if (type.indexOf('alipay') > -1) {
          let url = redirecturl //+ `&plantformxx=${process.env.UNI_PLATFORM}`
          this.$nextTick(() => {
            if (mid == 10895) {
              url = url.replace('m.mallcoo.cn', 'm-crm.joycity.mobi')
              // 仅在 url 没有 templateId 字段时才添加
              if (!/[?&]templateId=/.test(url)) {
                url += url.indexOf('?') > -1 ? '&templateId=13' : '?templateId=13'
              }
              // url += `&plantformxx=${process.env.UNI_PLATFORM}`
              // url = `alipays://platformapi/startApp?appId=2021005121655717&page=/v/index/index?url=${encodeURIComponent(url)}`
            }
            this.$common.goRoutePage({ url, routeType: 'replaceAll' })
          })
        } else {
          this.$nextTick(() => {
            this.$showModal({
              title: '提示',
              content: `当前环境不支持,${plantStr}`,
              showCloseBtn: false,
              showCancel: false,
              showConfirm: false,
              confirmText: '知道了',
              success: (res) => {
                // this.$common.goHomePage()
              },
            })
          })
        }
      } else {
        if (type.indexOf('h5') > -1) {
          this.$nextTick(() => {
            this.$common.goRoutePage({ url: redirecturl, routeType: 'replaceAll' })
          })
        } else {
          this.$nextTick(() => {
            this.$showModal({
              title: '提示',
              content: `当前环境不支持,${plantStr}`,
              showCloseBtn: false,
              showCancel: false,
              showConfirm: false,
              confirmText: '知道了',
              success: (res) => {
                // this.$common.goHomePage()
              },
            })
          })
        }
      }
    }
  },

  methods: {
    judgePlatform(type) {
      const platforms = { wx: '微信', alipay: '支付宝', h5: 'h5', douyin: '抖音', redbook: '小红书' }
      const types = type.split(',')
      const platformName = []
      types.forEach((item) => {
        if (!this.$common.isNullOrEmpty(platforms[item])) {
          platformName.push([platforms[item]])
        }
      })
      return platformName?.length > 0 ? `请使用${platformName.join(',')}扫码` : ''
    },
  },
}
</script>
<style lang="css" scoped></style>
