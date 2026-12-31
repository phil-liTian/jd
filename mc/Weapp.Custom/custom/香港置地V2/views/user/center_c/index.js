const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')

/* 香港置地V2 个人中心壳
 *
 * 结构与首页 views/home/index_c 同构，差别只在 PageType：
 *   PageType 1 = 首页，2 = 个人中心（对应 mp-mcp 注册的 usedForType）
 * data 字段照平台 views/user/center 保留 —— master.build / initPageData
 * 会读其中的 codeJson、urlJson、subscribeMessageConfig 等，删了会白屏。
 *
 * 各组件的配置自己走 extra/apis/centerConfig.js 读取，这里不透传 data。 */
Page(
  master.build({
    data: {
      isFirstIn: true, // 是否首次进入
      pageJson: [],
      ua_page: 'center',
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
      pageUrl: '',
      // 微信模板消息数据配置
      subscribeMessageConfig: [
        { msgkey: 203, template: null },
        { msgkey: 204, template: null },
        { msgkey: 503, template: null },
      ],
      IsGrayTheme: '',
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'user',
    },

    onLoad: function () {
      initPageData.setPage(this)
      this.switchMallIfNeeded()
      this.initUrl()
      this.setData({
        loadPageData: {
          PageType: 2,
          Platform: 11,
          AppId: getApp().globalData.appId,
        },
      })
      this.loadPageData()
    },

    onShow: function () {
      this.setData({ scene: wx.getLaunchOptionsSync().scene })
      if (this.data.isFirstIn) return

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

    onUnload: function () {
      this.setData({ isFirstIn: true })
    },

    onReachBottom () {
      this.reachBottom()
    },

    /* 集团版：定位商场与当前商场不一致时切换 */
    switchMallIfNeeded () {
      const mallId = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallId) && getApp().globalData.isGroup) {
        getApp().setMallId(mallId)
        common.switchMall()
      }
    },
  })
)
