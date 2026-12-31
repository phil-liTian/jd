const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const getOpenId = require('../../../utils/auth/getOpenId')
const { getHomeConfig } = require('../../../extra/apis/commonConfig')
Page(
  master.build({
    data: {
      isFirstIn: true, //是否首次进入
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, //会员消息相关
      syncErrCode: 0, //开卡失败状态
      isNotFillFieldForReCreateMallCard: false, //重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', //会员卡条形码
        qrCodeUrl: '', //会员卡二维码
        cardNo: '', //卡号
        cardTitle: '', //卡标题
        codeHide: true, //是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, //跳转地址集合
      giftHide: false, //礼包是否关闭
      giftMemerberHide: false, //完善个人资料是否关闭
      countdown: '刷新', //刷新倒计时
      intervalStarted: false, //倒计时是否开始
      ref: true, //是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: '',
      //测试绑定手机号码
      isShowPhone: false,
      nearby: {}, //距离最近的一个商场对象
      isShowModal: false, //距离弹窗
      popShow: false, //弹窗广告的切换
      longImgPageIndex: 1, //长图的pageIndex
      isAddminiShow: false,
      pageTitle: '',
      loadPageData: {},
      setListInterval: '',
      qrCodeShowLoading: false,
      isShowDistributionInfo: false,
    },

    onReady: function () {},
    onShow: function () {
  
      var obj = wx.getLaunchOptionsSync()
      console.log('getApp().globalData.statusBarHeight:', getApp().globalData.statusBarHeight)
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this)
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.data.pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            this.getMyCouponCount()
          } else if (item && item.PageAsse == 2) {
            this.getMyCouponCount()
          } else if (item && item.PageAsse == 101) {
            this.getNoticeFavoriteAndCheckinCount()
          } else if (item && item.PageAsse == 102) {
            this.getUserGiftPackage()
            this.getUserGiftPackageForMemerInfo()
          } else if (item && item.PageAsse == 103) {
            this.getMemberPlus()
          } else if (item && item.PageAsse == 108) {
            this.getDistribtutionSummary()
          }
        })
      }
      wx.onAppShow(result => {
        console.log('wx.onAppShow——Ticket：')
        console.log(result)
      })
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        isFirstIn: true,
      })
      clearInterval(this.data.setListInterval)
    },
    onHide: function () {
      clearInterval(this.data.setListInterval)
    },
    onLoad: function (options) {
      let id = options.id
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      this.directMallGet()
      let loadPageData = {
        PageType: 1,
        Platform: 11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      this.loadPageData()
      this._getShareConfig()
    },
    _getShareConfig: function () {
      getHomeConfig().then(cfg => {
        if (cfg.sharetitle) this._shareTitle = cfg.sharetitle
        if (cfg.shareimg) this._shareImg = common.formatImgUrl(cfg.shareimg)
      })
    },
    onShareAppMessage: function () {
      const shareData = {
        path: common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`),
      }
      if (this._shareTitle) shareData.title = this._shareTitle
      if (this._shareImg) shareData.imageUrl = this._shareImg
      return shareData
    },
    onReachBottom () {
      this.reachBottom()
    },
    onMallTabChange (e) {
      console.log('mall tab changed:', e.detail)
    },
  })
)
