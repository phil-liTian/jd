/**
 * @describe: 北京国贸自定义页面
 * @user: Holmes
 * @date: 2026/11/23 16:35:19
 */
import common from '../../utils/common.js'
import initPageData from '../../utils/page/initPageData.js'
import master from '../../utils/app/master.js'

Page(
  master.build({
    data: {
      isFirstIn: true,
      pageJson: [],
      ua_page: 'index',
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false,
      syncErrCode: 0,
      isNotFillFieldForReCreateMallCard: false,
      codeJson: {
        barCodeUrl: '',
        qrCodeUrl: '',
        cardNo: '',
        cardTitle: '',
        codeHide: true,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {},
      giftHide: false,
      giftMemerberHide: false,
      countdown: '刷新',
      intervalStarted: false,
      ref: true,
      cardNo: '',
      setTimeInterval: '',
      isShowPhone: false,
      nearby: {},
      isShowModal: false,
      popShow: false,
      longImgPageIndex: 1,
      isAddminiShow: false,
      pageTitle: '',
      transparentHeader: false,
      loadPageData: {},
      isShowDistributionInfo: false,
      IsGrayTheme: '',
      subscribeMessageConfig: [
        { msgkey: 203, template: null },
        { msgkey: 204, template: null },
        { msgkey: 503, template: null },
      ],
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: '',
    },

    onReady () {},

    onShow () {
      const { scene } = wx.getLaunchOptionsSync()
      const { isFirstIn, renderData } = this.data
      this.setData({ scene })
      if (isFirstIn) return

      initPageData.setPage(this)
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(renderData)
      } else {
        this.renderLogoutTemps(renderData)
      }
    },

    onUnload () {
      this.setData({ isFirstIn: true })
    },

    onHide () {},

    onLoad (options) {
      const { id, transparentHeader } = options
      initPageData.setPage(this)
      const app = getApp()
      const mallId = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallId) && app.globalData.isGroup) {
        app.setMallId(mallId)
        common.switchMall()
      }
      this.initUrl()
      this.setData({
        loadPageData: { PageID: id },
        pageKey: id,
        transparentHeader: transparentHeader === '1' || transparentHeader === 'true',
      })
      this.loadPageData()
    },

    onShareAppMessage () {
      const { mallId } = getApp().globalData
      const { loadPageData, transparentHeader } = this.data
      const headerParam = transparentHeader ? '&transparentHeader=1' : ''
      return {
        path: common.getShareUrl(`${this.domain}a/view/${mallId}/page/index?id=${loadPageData.PageID}${headerParam}`),
      }
    },

    onReachBottom () {
      this.reachBottom()
    },
  })
)
