const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const { ICP_TEXT } = require('../../../extra/config/homeConstants.js')
const { refreshHomeConfig } = require('../../../extra/apis/homeConfig.js')
const { emitHomeRefresh } = require('../../../extra/extraUtils/homeRefreshBus.js')
const { notifyScroll } = require('../../../extra/extraUtils/imageIdleQueue.js')

Page(
  master.build({
    data: {
      isFirstIn: true, // 是否首次进入
      ua_page: 'home',
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, // 会员消息相关
      syncErrCode: 0, // 开卡失败状态
      isNotFillFieldForReCreateMallCard: false, // 重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', // 会员卡条形码
        qrCodeUrl: '', // 会员卡二维码
        cardNo: '', // 卡号
        cardTitle: '', // 卡标题
        codeHide: true, // 是否隐藏
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, // 跳转地址集合
      giftHide: false, // 礼包是否关闭
      giftMemerberHide: false, // 完善个人资料是否关闭
      countdown: '刷新', // 刷新倒计时
      intervalStarted: false, // 倒计时是否开始
      ref: true, // 是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: '',
      isShowPhone: false,
      nearby: {}, // 距离最近的一个商场对象
      isShowModal: false, // 距离弹窗
      popShow: false, // 弹窗广告的切换
      longImgPageIndex: 1, // 长图的 pageIndex
      isAddminiShow: false,
      pageTitle: '',
      loadPageData: {},
      setListInterval: '',
      qrCodeShowLoading: false,
      isShowDistributionInfo: false,
      IsGrayTheme: '',
      // 微信模板消息数据配置
      subscribeMessageConfig: [
        { msgkey: 203, template: null },
        { msgkey: 204, template: null },
        { msgkey: 503, template: null },
      ],
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'home',
      headerHeight: 0,
      icp: ICP_TEXT,
    },

    onLoad: function () {
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this)
      /* 平台注入的 onPullDownRefresh 只刷 pageJson 模板数据（loadPageData），
       * homeV2 楼层组件（wbc-home-*）实例不重建、attached 不会重跑。
       * 包装一层：同步清 homeConfig 缓存（后台刚改的配置立刻生效）
       * 并广播各楼层组件重拉数据（homeRefreshBehavior → this.load()）。 */
      const platformPullDownRefresh = this.onPullDownRefresh
      this.onPullDownRefresh = check => {
        platformPullDownRefresh.call(this, check)
        refreshHomeConfig()
        emitHomeRefresh()
      }
      this.switchMallIfNeeded()
      this.initUrl()
      this.setData({
        loadPageData: {
          PageType: 1,
          Platform: 11,
          AppId: getApp().globalData.appId,
        },
      })
      this.loadPageData()
    },

    onShow: function () {
      this.setData({ scene: wx.getLaunchOptionsSync().scene })
      if (this.data.isFirstIn) return

      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this)
      this.switchMallIfNeeded()
      this.initUrl()

      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
      } else {
        this.renderLogoutTemps(this.data.renderData)
      }
    },

    /* 页面滚动：通知图片空闲预加载队列重置计时 */
    onPageScroll: function () {
      notifyScroll()
    },

    onHide: function () {
      clearInterval(this.data.setListInterval)
    },

    onUnload: function () {
      this.setData({ isFirstIn: true })
      clearInterval(this.data.setListInterval)
    },

    onReachBottom () {
      this.reachBottom()
    },

    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`),
      }
    },

    /* 集团版：定位商场与当前商场不一致时切换 */
    switchMallIfNeeded () {
      const mallId = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallId) && getApp().globalData.isGroup) {
        getApp().setMallId(mallId)
        common.switchMall()
      }
    },

    /* 首页用户信息区会员码：弹出定制会员码弹窗（与个人中心 wbc-center-member-info 同款） */
    onUserInfoQrcode () {
      const qrcode = this.selectComponent('#memberQrcode')
      if (qrcode) qrcode.open()
    },
  })
)
