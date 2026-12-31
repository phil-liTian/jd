/**
 * 云闪付环境基础能力模拟实现
 * 关于分享：目前没有针对页面增加标识区分哪些页面可以分享，暂时是云闪付中所有页面都可以分享
 */
import { mapState, mapGetters } from 'vuex'
import Storage from '@/libs/utils/util/storage'

const myMixin = {
  data() {
    return {
      // 记录下页面路由路径，给onUnload使用，原因：uniapp中在onUnload中获取页面栈信息获取不到被卸载的页面
      pageRoutePath: null,
    }
  },
  computed: {
    ...mapGetters(['mid', 'uid', 'token']),
    ...mapState({
      miniAppid: (state) => state.base.unionpay.miniAppid,
    }),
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
    this.pageRoutePath = this.$Route.path
    const title = this.$Route.meta?.title || ''
    const shareUrl = this.$common.getShareUrl()
    // 将设置缓存到云闪付页面栈中
    const unionpayPageStack = JSON.parse(Storage.getCookie('unionpayPageStack') || '{}')
    unionpayPageStack[this.$Route.path] = {
      title,
      shareTitle: title,
      sharePath: shareUrl,
    }
    Storage.setCookie('unionpayPageStack', JSON.stringify(unionpayPageStack))
  },
  onShow() {
    // 排除在App.vue混入中执行
    if (this.$parent) {
      // 设置当前页面的导航栏样式
      this.setPageNavStyle()

      // 从云闪付页面栈中获取页面信息并更新
      const unionpayPageStack = JSON.parse(Storage.getCookie('unionpayPageStack') || '{}')
      const { title, shareTitle, sharePath, shareImageUrl } = unionpayPageStack[this.$Route.path] || {}
      this.setPageTitle({
        title,
      })
      this.setPageShare({
        title: shareTitle,
        shareUrl: sharePath,
        picUrl: shareImageUrl,
      })
    }
  },
  destroyed() {
    // 页面卸载的时候同步在云闪付页面栈中清除缓存的页面信息
    const unionpayPageStack = JSON.parse(Storage.getCookie('unionpayPageStack') || '{}')
    delete unionpayPageStack[this.pageRoutePath]
    Storage.setCookie('unionpayPageStack', JSON.stringify(unionpayPageStack))
  },
  methods: {
    // 设置页面导航栏样式
    setPageNavStyle() {
      // eslint-disable-next-line no-undef
      upsdk.pluginReady(() => {
        // eslint-disable-next-line no-undef
        upsdk.setTitleStyle({
          backBtnVisible: '1',
          appletTitleBarVisible: '1',
        })
      })
    },

    // 设置页面标题
    setPageTitle({ title = '' }) {
      // eslint-disable-next-line no-undef
      upsdk.pluginReady(() => {
        // eslint-disable-next-line no-undef
        upsdk.setNavigationBarTitle({
          title,
        })
      })
    },

    // 设置页面分享
    async setPageShare({ title = '', desc = '', shareUrl = '', picUrl = '' }) {
      const str = JSON.stringify({
        encryptAppId: this.miniAppid, // 'e9b8bc5c9640f228'
        toLink: encodeURIComponent(`${location.origin}${shareUrl}`),
      })
      const encodeBase64Url = btoa(str)
      const baseUrl = 'https://base.95516.com/s/wl/WebAPP/helpAgree/page/help/shareRutineHelp.html?params=' + encodeBase64Url
      // eslint-disable-next-line no-undef
      upsdk.pluginReady(() => {
        // eslint-disable-next-line no-undef
        upsdk.setAppletShareInfo({
          title,
          desc,
          shareUrl: baseUrl,
          picUrl,
        })
      })
    },

    // 动态设置页面分享&缓存到云闪付页面栈中
    dynamicSetPageShare(val) {
      const { title, path, imageUrl } = val
      this.setPageShare({
        title: title,
        shareUrl: path,
        picUrl: imageUrl,
      })
      const unionpayPageStack = JSON.parse(Storage.getCookie('unionpayPageStack') || '{}')
      if (unionpayPageStack[this.$Route.path]) {
        unionpayPageStack[this.$Route.path].shareTitle = title
        unionpayPageStack[this.$Route.path].sharePath = path
        unionpayPageStack[this.$Route.path].shareImageUrl = imageUrl
      }
      Storage.setCookie('unionpayPageStack', JSON.stringify(unionpayPageStack))
    },
  },
}

export default myMixin
