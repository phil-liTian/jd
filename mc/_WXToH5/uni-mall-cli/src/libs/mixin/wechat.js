/**
 * 微信环境基础能力模拟实现
 */
import { mapState, mapGetters } from 'vuex'

const myMixin = {
  data() {
    return {}
  },
  computed: {
    ...mapGetters(['mid', 'uid', 'token']),
    ...mapState({}),
  },
  watch: {
    // 监听分享数据shareData变化，重新设置当前页面的分享
    shareData: {
      handler: function (val) {
        if (val) {
          this.dynamicSetPageShare(val)
        }
      },
      immediate: false,
      deep: true,
    },
  },
  onLoad() {
    // 初始化
    this.init()
  },
  onShow() {
    // 排除在App.vue混入中执行
    if (this.$parent) {
      // 设置页面分享
      this.setPageShare({
        title: this.shareData.title || this.$Route.meta?.title || '',
        desc: '',
        link: this.shareData.path || this.$common.getShareUrl(),
        imgUrl: this.shareData.imageUrl || '',
      })
    }
  },
  destroyed() {},
  methods: {
    // 初始化
    async init() {
      let url = window.location.href
      if (url.indexOf('#') !== -1) {
        url = url.substring(0, url.indexOf('#'))
      }
      // 使用globalData缓存已初始化过的URL，减少没必要的重复接口请求和wx.config
      const app = getApp()
      app.globalData.initedUrlList = app.globalData.initedUrlList || []
      if (app.globalData.initedUrlList.indexOf(url) === -1) {
        app.globalData.initedUrlList.push(url)
        const res = await this.$axios({
          url: 'api/home/MP/GetWxConfig',
          data: {
            MallID: this.mid,
            SigUrl: uni.getSystemInfoSync().platform === 'ios' ? app.globalData.initedUrlList[0] : url,
          },
        })
        if (res && res.m === 1) {
          if (!res.d.appid) {
            uni.showToast({
              title: '请配置AppID',
              icon: 'none',
              duration: 2000,
            })
            return
          }
          jWeixin.checkJsApi({
            jsApiList: [
              'updateAppMessageShareData',
              'updateTimelineShareData',
              'scanQRCode',
              'chooseImage',
              'previewImage',
              'uploadImage',
              'openLocation',
              'startSearchBeacons',
              'stopSearchBeacons',
              'onSearchBeacons',
              'chooseCard',
              'addCard',
              'getLocation',
            ],
            success: (res) => {
              console.log('checkJsApi:', res)
              // 以键值对的形式返回，可用的api值true，不可用为false
              // 如：{"checkResult":{"chooseImage":true},"errMsg":"checkJsApi:ok"}
            },
          })
          // 通过config接口注入权限验证配置
          jWeixin.config({
            debug: false, // 开启调试模式,调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。
            appId: res.d.appid, // 必填，公众号的唯一标识
            timestamp: res.d.timestamp, // 必填，生成签名的时间戳
            nonceStr: res.d.noncestr, // 必填，生成签名的随机串
            signature: res.d.signature, // 必填，签名
            jsApiList: [
              // 必填，需要使用的JS接口列表
              'updateAppMessageShareData',
              'updateTimelineShareData',
              'scanQRCode',
              'chooseImage',
              'previewImage',
              'uploadImage',
              'openLocation',
              'startSearchBeacons',
              'stopSearchBeacons',
              'onSearchBeacons',
              'chooseCard',
              'addCard',
              'getLocation',
            ],
            openTagList: ['wx-open-launch-weapp'],
          })
          jWeixin.ready(function () {
            console.log('wx sdk ready!')
          })
          jWeixin.error(function (res) {
            console.log('wx sdk error:', res)
          })
        }
      }
    },

    // 设置页面分享
    setPageShare({ title = '', desc = '', link = '', imgUrl = '' }) {
      jWeixin.ready(function () {
        const baseUrl = `${location.origin}${link}`

        // 自定义“分享给朋友”及“分享到QQ”按钮的分享内容
        jWeixin.updateAppMessageShareData({
          title, // 分享标题
          desc, // 分享描述
          link: baseUrl, // 分享链接，该链接域名或路径必须与当前页面对应的公众号JS安全域名一致
          imgUrl, // 分享图标
          success: function () {
            // 设置成功
          },
        })

        // 自定义“分享到朋友圈”及“分享到QQ空间”按钮的分享内容
        jWeixin.updateTimelineShareData({
          title, // 分享标题
          link: baseUrl, // 分享链接，该链接域名或路径必须与当前页面对应的公众号JS安全域名一致
          imgUrl, // 分享图标
          success: function () {
            // 设置成功
          },
        })
      })
    },

    // 动态设置页面分享
    dynamicSetPageShare(val) {
      const { title, path, imageUrl } = val
      this.setPageShare({
        title: title,
        link: path,
        imgUrl: imageUrl,
      })
    },
  },
}

export default myMixin
