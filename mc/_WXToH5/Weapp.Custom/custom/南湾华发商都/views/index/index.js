const common = require('../../utils/common.js')
const initPageData = require('../../utils/page/initPageData.js')
const master = require('../../utils/app/master.js')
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
    autologinCallback () {
      this.setData({
        isLogin: common.isLogin(),
      })
      if (this.data.needRenderLoginTemps && common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
      }
    },
    onReady () {},
    onShow () {
      var obj = wx.getLaunchOptionsSync()
      this.setData({ scene: obj.scene })
      if (this.data.isFirstIn) return
      initPageData.setPage(this)
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
      }
    },
    onUnload () {
      this.setData({ isFirstIn: true })
    },
    onHide () {},
    onLoad (options) {
      let id = options.id
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      let loadPageData = { PageID: id }
      this.setData({ loadPageData, pageKey: id })
      this.loadPageData()
    },
    onShareAppMessage () {
      return {
        path: common.getShareUrl(`${this.domain}a/view/${getApp().globalData.mallId}/page/index?id=${this.data.loadPageData.PageID}`),
      }
    },
    onReachBottom () {
      this.reachBottom()
      this.selectComponent('#customActivity')?.onReachBottom()
    },
  })
)
