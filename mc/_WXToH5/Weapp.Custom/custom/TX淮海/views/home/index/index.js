import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const {isSixteenByNine} = require('./screenAspectRatio.js')
const $SiteDomain = 'a/hui/'
let mid = ''
let DomainMapWebSite = ''
Page(
  master.build({
    data: {
      isWid:false,
      isFirstIn: true, //是否首次进入
      ua_page: 'home',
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
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) /
          2}px`,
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
      IsGrayTheme: '',
      //微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        },
        {
          msgkey: 204,
          template: null,
        },
        {
          msgkey: 503,
          template: null,
        },
      ],
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'home',
      currentDate: [],
      floorList: [], //楼层
      shopList: [], // 楼层对应内容
      currentFloor: {}, //当前选中楼层
      pages: {
        pageIndex: 1,
        pageSize: 20,
      },
      activeImages: [],
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      isHasData: true,
      openScroll: false,
    },

    onReady: function () {},
    onShow: function () {
      this.getImages()
      var obj = wx.getLaunchOptionsSync()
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
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()

      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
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
      let isWid = isSixteenByNine()
      // let isWid = false
      // if(screenWidth >= 414){
      //   isWid = true
      // }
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
        Platform: 11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
        isWid,
      })
      this.loadPageData()
      // this.getCurrentData()
      mid = getApp().globalData.mallId
      DomainMapWebSite = `${getApp().globalData.domain}a/home/` //map_website;
      ;(async () => {
        await this.getFloor()
        this.getShop()
      })()
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(
          `${this.domain}a/home/${getApp().globalData.mallId}`
        ),
      }
    },
    onReachBottom () {
      this.reachBottom()
    },
    // 获取活动
    async getActivity (id) {
      try{
        const params = {
          MallID: mid,
          PromotionID: id,
          UserToken: common.getAuthToken(),
          Version: 2,
        }
        const {m,d} = await common.invokeAPI(
          `${getApp().globalData.ApiRootUrl_Hui}Activity/GetActivityInfoV2`,
          params
        )
        if(m === 1){
          return d
        }
        return false
      }catch(e){
        return false
      }

    },
    //获取动态活动图片
    async getImages () {
      try {
        const { list: ls } = await getDataByTemplate('TX', 'module1', [])
        const arr = []
        for(let i = 0;i < ls.length;i++){
          const r = await this.getActivity(ls[i].name)
          r && (arr.push(r))
        }
        const list = []
        arr.forEach((d) => {
          const { domain } = this
          d.hrefUrl = `${domain + $SiteDomain + mid}/activity/detailV2?id=${
            d.ID
          }`
          d.Photo = common.formatImgUrl(d.Photo,750,1624,1,80,'_raw')
          d.startTimeFormat = common.dateFormat(
            new Date(d.StartTime),
            'MM.dd'
          )
          d.endTimeFormat = common.dateFormat(new Date(d.EndTime), 'MM.dd')
          list.push(d)
        })
        console.log('动态活动图片：', list, ls)
        this.setData({ activeImages: list })
      } catch (e) {
        console.log(e)
      } finally {
        this.setData({ openScroll: true })
      }
    },
    //点击楼层
    clickFloor (e) {
      const { item: currentFloor } = e.currentTarget.dataset
      this.setData({
        currentFloor,
        shopList: [],
        isHasData: true,
        'pages.pageIndex': 1,
      })
      this.getShop()
    },
    //获取楼层
    async getFloor () {
      const {
        m,
        d: { FloorList: floorList = [] },
      } = await common.invokeAPI(
        `${api.ApiRootUrl_Home}shop/GetBlockAndFloor`,
        { MallID: mid }
      )
      if (m === 1) {
        this.setData({
          floorList:floorList.sort((a,b)=>{return a.ID - b.ID}),
          currentFloor: floorList[0] || {},
        })
      }
    },
    // 获取楼层对应的商户
    async getShop () {
      const params = {
        ...this.data.pages,
        MallID: mid,
        FloorID: this.data.currentFloor.ID,
      }
      const {
        d: { ShopList: shopList = [], HasMap: hasMap },
        m,
      } = await common.invokeAPI(`${api.ApiRootUrl_Home}shop/GetList`, params)
      if (m === 1) {
        if (shopList.length == 0) {
          this.setData({ isHasData: false })
        }
        for (var i = 0; i < shopList.length; i++) {
          shopList.forEach(item => {
            if (hasMap) {
              item.iconAddress = 'Siconv2-address'
              var floorID = item.FloorID == null ? 0 : item.FloorID
              item.mapURL = `${DomainMapWebSite +
                mid}/shop/p0#p=p1&mode=shop&fid=${floorID}&searchType=3&searchVal=${
                item.ID
              }`
            }
            if (item.ShopMode == 2) {
              item.iconAddress = ''
            }
            item.dataHref = `${DomainMapWebSite + mid}/shop/detail?id=${
              item.ID
            }`
            if (item.PromotionInfo && item.PromotionInfo.length > 0) {
              item.pInfo = item.PromotionInfo.split('<br />')
            }
            if (item.Logo) {
              item.logoURL = common.formatImgUrl(item.Logo, 160, 160)
            } else {
              item.logoURL =
                'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
            }
            if (item.ResvDes && item.ResvDes.length > 0) {
              item.ResvDesInfo = item.ResvDes.split('<br />')
            }
          })
        }
        const oldShops = this.data.shopList
        this.setData({ shopList: [...oldShops, ...shopList] })
      }
    },
    getCurrentData () {
      const currentDate = common.dateFormat(new Date(), 'MM.dd').split(' ')
      this.setData({ currentDate })
    },
    scrolltolower () {
      const pageIndex = this.data.pages.pageIndex + 1
      this.setData({ 'pages.pageIndex': pageIndex })
      if (this.data.isHasData) {
        this.getShop()
      }
    },
  })
)
