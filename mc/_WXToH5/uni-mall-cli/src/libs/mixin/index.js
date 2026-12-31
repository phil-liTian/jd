import common from '@/libs/utils/common'
import { trackView } from '@/libs/sa/index'
import { mapGetters } from 'vuex'

const myMixin = {
  data() {
    const { wrapStyle, windowHeight, windowWidth, windowScrollHeight, statusBarHeight, navigationBarHeight, isIos, isIphoneX } = common.getPageSetting()
    return {
      wrapStyle,
      windowHeight,
      windowWidth,
      windowScrollHeight,
      statusBarHeight,
      navigationBarHeight,
      isIos,
      isIphoneX,
      pageUrl: '',
      Sa: {},
      // 页面分享事件对象
      shareData: {},
    }
  },
  computed: {
    ...mapGetters(['mid', 'uid', 'token', 'skin']),
  },
  async onLoad() {
    this.shareData.path = common.getShareUrl()
    this.pageUrl = encodeURIComponent(this.$Route.fullPath)
    this.Sa = {
      mrk: this.$Route?.meta?.mrk,
      hasRef: this.$Route?.meta?.hasRef,
      bussinessSrc: this.$Route?.meta?.bussinessSrc,
    }
    // #ifdef MP-WEIXIN
    if (this.subscribeMessageConfig) {
      this.subscribeMessageConfig = await common.getMessageTemplate({ subscribeMessageConfig: this.subscribeMessageConfig })
    }
    // #endif
  },
  onShow() {
    // 排除在App.vue混入中执行
    if (this.$parent) {
      // #ifdef H5
      this.$globalMoveBtn({ showMoveBtn: !this.$Route.meta.hideMoveBtn }) // 返回首页按钮
      // #endif
    }
  },
  methods: {
    // 全局禁止拖动空函数
    preventTouchMove() {},
    // 显示弹窗，默认mcModal
    $showModal({ name = 'mcModal', ...options }) {
      this.$refs[name]?.showModal({
        ...options,
      })
    },
    // 关闭弹窗，默认mcModal
    $hideModal({ name = 'mcModal' }) {
      this.$refs[name]?.hideModal()
    },
  },
  watch: {
    Sa: {
      handler: function (val) {
        const mrk = val?.mrk
        const bussinessSrc = val?.bussinessSrc
        if (mrk) {
          if (!val.hasRef) {
            trackView({ mrk, sceneSource: val.sceneSource, appName: val.appName })
          } else {
            if (val.id && val.tit) {
              trackView({ mrk, st_rid: val.id, st_title: val.tit, sid: val.sid })
            }
          }
        }
        // 当前有值时,更新store
        if (bussinessSrc) {
          if (!val.hasRef) {
            this.$store.commit('base/setBussinessSrc', { BusinessSourceID: bussinessSrc })
          } else {
            if (val.id && val.tit) {
              this.$store.commit('base/setBussinessSrc', { BusinessSourceID: bussinessSrc, BusinessSourceData: val.id })
            }
          }
        }
      },
      deep: true,
      immediate: true,
    },
  },
}

export default myMixin
