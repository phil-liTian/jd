const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
import {setImages} from '../../../extra/extraUtils/setImageTemplate'
Page(
  master.build({
    data: {
      navSwiperCurrent: 0,
      customConfig: {},
      isFirstIn: true, // 是否首次进入
      ua_page:'home',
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
        codeHide: true, // 是否隐藏,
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
      // 测试绑定手机号码
      isShowPhone: false,
      nearby: {}, // 距离最近的一个商场对象
      isShowModal: false, // 距离弹窗
      popShow: false, // 弹窗广告的切换
      longImgPageIndex: 1, // 长图的pageIndex
      isAddminiShow: false,
      pageTitle: '',
      loadPageData:{},
      setListInterval:'',
      qrCodeShowLoading: false,
      isShowDistributionInfo:false,
      IsGrayTheme: '',
      safeAreaBottom:0,
      // 微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        },{
          msgkey: 204,
          template: null,
        },{
          msgkey: 503,
          template: null,
        },
      ],
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'home',
    },
    navSwiperChange ({detail: {current}}) {
      this.setData({
        navSwiperCurrent: current,
      })
    },
    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      this.computedBottom()
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()

      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
      }
      wx.onAppShow((result) => {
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
    onLoad: function () {
      // 重写gotoPage
      const tempGotoPage = this.gotoPage
      this.gotoPage = function (e) {
        const url = e.currentTarget.dataset.url
        if(url.includes('#openChannelsLive')) {
          wx.openChannelsLive({
            finderUserName: 'sphwQ39Q32RjmF7',
          })
        }else {
          tempGotoPage.call(this, e)
        }
      }


      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      let loadPageData = {
        PageType: 1,
        Platform:11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      this.loadPageData()
      this.getCustomConfig()
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`),
      }
    },
    onReachBottom () {
      this.reachBottom()
      this.selectComponent('#customHomeContentFlow')?.getMore()
      this.selectComponent('#customHomeGoods')?.getMore()
    },
    getCustomConfig () {
      getDataByTemplate('jtHomeConfig', 'memberCenterCCode', ['valueColor', 'iconColor', 'shadow','backgroundValue']).then(res => {
        this.setData({
          'customConfig.memberCenterCCode': res.list[0],
        })
      })
      getDataByTemplate('jtHomeConfig', 'customHomeWeather', ['bg', 'iconColor', 'shadow']).then(res => {
        this.setData({
          'customConfig.customHomeWeather': setImages(res.list?.[0],['bg']),
        })
      })
      getDataByTemplate('jtHomeConfig', 'navConfig', ['shadow', 'scrollColor']).then(res => {
        this.setData({
          'customConfig.navConfig': res.list[0],
        })
      })
      getDataByTemplate('jtHomeConfig', 'roadInfo', ['bg', 'shadow']).then(res => {
        this.setData({
          'customConfig.roadInfo': setImages(res.list?.[0],['bg']),
        })
      })
      getDataByTemplate('jtHomeConfig', 'jtZone', ['title', 'bg','bg2', 'shadow', 'scoreColor', 'arrowColor','contentId','nameColor']).then(res => {
        this.setData({
          'customConfig.jtZone': setImages(res.list?.[0],['title','bg','bg2' ]),
        })
      })
      getDataByTemplate('jtHomeConfig', 'contentFlow', ['subTitle', 'upIcon', 'lightHeightBg', 'id', 'isVideo']).then(res => {
        this.setData({
          'customConfig.contentFlow': res.list.map(n => setImages(n, ['lightHeightBg','upIcon' ])),
        })
      })
      getDataByTemplate('jtHomeConfig', 'feedTokens', []).then(res => {
        const feedTokens = res.list.map(n => n.name)
        console.log('[home][contentFlow] feedTokens (可用对比):', JSON.stringify(feedTokens))
        this.setData({
          'customConfig.feedTokens': feedTokens,
        })
      })
      getDataByTemplate('jtHomeConfig', ['bottomMenuFontColor']).then(res => {
        // this.setData({
        //   'customConfig.bottomMenuCCode': res.list[0],
        // })
      })
      getDataByTemplate('jtHomeConfig', 'JTZoneRight', ['imageUrl','url','className']).then(res => {
        this.setData({
          'customConfig.JTZoneRight': res.list,
        })
      })
      // 头部导航
      getDataByTemplate('jtHomeConfig', 'homeNav', ['brandName', 'posIcon', 'logoIcon', 'searchIcon', 'scanIcon']).then(res => {
        this.setData({
          'customConfig.homeNav': setImages(res.list?.[0] || {}, ['posIcon', 'logoIcon', 'searchIcon', 'scanIcon']),
        })
      })
      // 天气背景图 + 金刚区底图
      getDataByTemplate('jtHomeConfig', 'homeWeatherBg', ['bg', 'panelBg']).then(res => {
        this.setData({
          'customConfig.homeWeatherBg': setImages(res.list?.[0] || {}, ['bg', 'panelBg']),
        })
      })
      // banner 广告位
      getDataByTemplate('jtHomeConfig', 'homeBanner', ['image']).then(res => {
        this.setData({
          'customConfig.homeBanner': setImages(res.list?.[0] || {}, ['image']),
        })
      })
      // 金刚入口（4 个）
      getDataByTemplate('jtHomeConfig', 'homeEntry', ['icon']).then(res => {
        this.setData({
          'customConfig.homeEntry': res.list.map(n => setImages(n, ['icon'])),
        })
      })
      // 高速出行（新配置 homePageConfigV5，独立于 jtHomeConfig，不影响旧数据）
      getDataByTemplate('homePageConfigV5', 'customHomeTravel', ['bg', 'contentId', 'refreshIcon']).then(res => {
        const conf = setImages(res.list?.[0] || {}, ['bg', 'refreshIcon'])
        this.setData({
          'customConfig.homeTravel': conf,
        })
      }).catch(err => {
        console.log('[home] homePageConfigV5/customHomeTravel 异常:', JSON.stringify(err))
      })
      // 视频号（homePageConfigV5，name=feedToken，picture=封面图）
      getDataByTemplate('homePageConfigV5', 'homeVideo', ['picture']).then(res => {
        console.log('[home][videoZone] getDataByTemplate 返回:', JSON.stringify(res))
        this.setData({
          'customConfig.homeVideo': (res.list || []).map(n => setImages(n, ['picture'])),
        })
      }).catch(err => {
        console.log('[home][videoZone] getDataByTemplate 异常:', JSON.stringify(err))
      })
      // 交投文旅（左卡）
      getDataByTemplate('jtHomeConfig', 'homeCulture', ['bg', 'mainImage', 'textBg', 'title', 'subTitle']).then(res => {
        this.setData({
          'customConfig.homeCulture': setImages(res.list?.[0] || {}, ['bg', 'mainImage', 'textBg']),
        })
      })
      // 景区购票（右卡列表）
      getDataByTemplate('jtHomeConfig', 'homeTicket', ['image', 'price', 'bg']).then(res => {
        this.setData({
          'customConfig.homeTicket': res.list.map(n => setImages(n, ['image', 'bg'])),
        })
      })
      // 商城好物（homePageConfigV5，customHomeGoods 模块，仅文章分类ID）
      getDataByTemplate('homePageConfigV5', 'customHomeGoods', ['customHomeGoodsele0']).then(res => {
        console.log('[home][customHomeGoods] getDataByTemplate 返回:', JSON.stringify(res))
        this.setData({
          'customConfig.homeGoodsTab': res.list,
        })
      }).catch(err => {
        console.log('[home][customHomeGoods] getDataByTemplate 异常:', JSON.stringify(err))
      })
    },
    cityInfo ({detail}) {
      this.setData({
        cityInfo: detail,
      })
    },
    computedBottom () {
      const systemInfo = wx.getSystemInfoSync()
      const safeArea = systemInfo.safeArea
      const screenHeight = systemInfo.screenHeight
      const bottomSafeArea = screenHeight - safeArea.bottom + 10
      this.setData({
        safeAreaBottom: bottomSafeArea,
      })
    },
  })
)
