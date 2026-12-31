const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const initPageData = require('../../../extra/page/initPageData')
const siteCommon = require('../../../utils/config/site.js')
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
import {setImages} from '../../../extra/extraUtils/setImageTemplate'

// 标准版首页需要的data数据
let pagedata = {
  ua_page: 'home',
  isFirstIn: true, // 是否首次进入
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
  loadPageData: {},
  setListInterval: '',
  qrCodeShowLoading: false,
  isShowDistributionInfo: false,
  noticeCount: 0,
  subscribeMessageConfig: [
    {
      msgkey: 203, // key值根据msg.js中的来
      template: null,
    },
  ],
}
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      indicatorDots: false,
      autoplay: true,
      interval: 5000,
      duration: 1000,
      // imgUrls: [{ Photo: 'https://i1.mallcoo.cn/sp_mall/6eu9d588-6708-482f-9722-c23a17f61402.png', Link: "" }, { Photo: 'https://i1.mallcoo.cn/sp_mall/6eu9d588-6708-482f-9722-c23a17f61402.png', Link: '' }, { Photo: 'https://i1.mallcoo.cn/sp_mall/6eu9d588-6708-482f-9722-c23a17f61402.png', Link: '' }],
      curMcwxSwiperIdx: 0, // 当前选中swiper
      // backgroundValue: 'rgba(255, 255, 255, 0)',

      tabIndicatorDots: false,
      tabAutoplay: false,
      tabInterval: 5000,
      tabDuration: 1000,
      // tabImgUrls: [{ Photo: 'https://i1.mallcoo.cn/sp_mall/6eu9d588-6708-482f-9722-c23a17f61402.png', Link: "" }, { Photo: 'https://i1.mallcoo.cn/sp_mall/6eu9d588-6708-482f-9722-c23a17f61402.png', Link: '' }, { Photo: 'https://i1.mallcoo.cn/sp_mall/6eu9d588-6708-482f-9722-c23a17f61402.png', Link: '' }],
      tabCurMcwxSwiperIdx: 0, // 当前选中swiper

      // popImgAutoplay: false,
      // popImgUrls: [{ Photo: 'https://i1.mallcoo.cn/sp_mall/6eu9d588-6708-482f-9722-c23a17f61402.png', Link: "" }, { Photo: 'https://i1.mallcoo.cn/sp_mall/6eu9d588-6708-482f-9722-c23a17f61402.png', Link: '' }, { Photo: 'https://i1.mallcoo.cn/sp_mall/6eu9d588-6708-482f-9722-c23a17f61402.png', Link: '' }, { Photo: 'https://i1.mallcoo.cn/sp_mall/6eu9d588-6708-482f-9722-c23a17f61402.png', Link: "" }],

      popImgLineMove: '',
      popCurMcwxSwiperIdx: 1, // exploreList当前选中swiper

      taskPopCurMcwxSwiperIdx: 1, // tasklist swiper
      taskPopImgLineMove: '', // tasklist 滑动条位置

      // TabList: [{ name: "美食天地", content: [] }, { name: "live Well", content: [] }, { name: "热门活动", content: [] }],

      tabIndex: 1,

      isShowEntranceList: false,
      isShowSearchPop: false,
      isShowTaskPop: false,
      mallId: `${getApp().globalData.mallId}`,
      jifen: `${getApp().globalData.jifen}`,

      backgroundValue: 'rgba(255,255,255,0)',
      isLogin: false,
      userInfo: {},
      TabList: [],
      ExploreList: [],
      TaskList: [],
      isShowLoading: false,
      showScreen: false,
      isBindFace: '',
      mobile: '',
      ...pagedata,
    },
    autologinCallback () {
      this.setData({
        isLogin: common.isLogin(),
      })
    },
    setExpiredBounsTips (e) {
      this.setData({
        expiredBounsTips: e.detail,
      })
    },
    onShow: function () {
      // 判断是否绑定智能跑道
      if (common.isLogin()) {
        // this._isbindRunway()
        this._getUserInfo()
        this.getUnReadMessageCount()
      }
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
            this.getNoticeFavoriteAndCheckinCount()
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
      // let qttglMenu = this.data.pageJson.find((item)=>{
      //   debugger
      //   if(item.template=='qttglMenuCCode'){
      //     return item
      //   }
      // })
      // this.setData({
      //   qttglMenu
      // })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    getPictureConfig () {
      const images =  ['allIcon', 'taskIcon', 'memberRightIcon']
      getDataByTemplate('homeConfig', 'pictureConfig',images).then(res => {
        this.setData({
          imagesConfig: setImages(res?.list?.[0], images),
        })
      })
    },
    onLoad: function (options) {
      this.getPictureConfig()
      initPageData.setPage(this)
      this.pageUrl = getApp().globalData.homePageUrl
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

      this.getComponentsConfig()
      this.getSearchConfig()
      this.getTaskConfig()
    },
    _getUserInfo () {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      const api = `${getApp().globalData.domain}api/user/user/GetUserAndMallCard`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          console.log('success---个人信息', res)
          res.d.Avatar = common.getAvatar(res.d.Avatar, 320, 320)
          const mobile = common.getCookie(siteCommon.Cookie_Mobile)
          this.setData({
            userInfo: res.d,
            mobile,
          })
        },
      })
    },
    gotoPage (e) {
      const url = e.currentTarget.dataset.url
      common.goRoutePage(url)

      // const isBindFace = this.data.isBindFace
      // const url = e.currentTarget.dataset.url
      // const isRunWay = url.indexOf('face/bind')
      // const runHome = url.indexOf('runway/runHome')
      // if ((isRunWay != -1 || runHome != -1) && !common.isLogin()) {
      //   const url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Login`
      //   common.goRoutePage(url)
      //   return
      // }
      // if ((isRunWay != -1 || runHome != -1) && !isBindFace) {
      //   this.setData({
      //     isShowEntranceList: false,
      //     showScreen: true,
      //   })
      // } else {
      //   common.goRoutePage(url)
      // }
    },
    _isbindRunway () {
      let data = {
        mallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/TGL/IsBetaUserBind`, data, {
        successCallback: res => {
          console.log('是否绑定', res)
          this.setData({
            isBindFace: res.d,
          })
        },
      })
    },
    hideScreen () {
      this.setData({
        showScreen: false,
      })
    },
    goResult () {
      let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/scan/regiResult?code=` + 'CC2021072210296100027'
      common.goRoutePage(url)
    },
    gotoNoticeInfo: function () {
      let url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Notice/List`
      common.goRoutePage(url)
    },
    gologin: function () {
      let url = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`
      common.goAuthPage(url)
    },
    mcwxSwiperChage: function (e) {
      this.setData({
        curMcwxSwiperIdx: e.detail.current,
      })
    },
    tabMcwxSwiperChage: function (e) {
      let tabindex = e.currentTarget.dataset.tabindex
      this.setData({
        [`TabList[${tabindex}].tabCurMcwxSwiperIdx`]: e.detail.current,
      })
    },
    handleScrollExploreList: function (e) {
      let l = this.data.ExploreList.length
      let c = e.detail.current
      let p = `${(240 / l) * c}rpx`
      this.setData({
        popCurMcwxSwiperIdx: c + 1,
        popImgLineMove: p,
      })
    },
    handleScrollTaskList: function (e) {
      let l = this.data.TaskList.length
      let c = e.detail.current
      let p = `${(240 / l) * c}rpx`
      this.setData({
        taskPopCurMcwxSwiperIdx: c + 1,
        taskPopImgLineMove: p,
      })
    },
    getTabSelect: function (e) {
      let index = e.currentTarget.dataset.index
      this.setData({
        tabIndex: index,
      })
    },
    showMoreModule: function () {
      this.setData({
        isShowEntranceList: true,
      })
    },
    showSearchPop: function () {
      const {ExploreList:TaskList, ua_page } = this.data
      if(TaskList.length === 1) {
        const item = TaskList[0]
        this.tapProxy({
          currentTarget: {
            dataset: {
              url: item.JumpUrl,
              iconname: item.Title,
              eventarg: `${ua_page}_118_3_${1}`,
              'ua_type': '2',
              tap: 'gotoPage',
            },
          },
        })
      }else {
        this.setData({
          isShowSearchPop: true,
        })
      }
    },
    showTaskPop: function () {
      const {TaskList, ua_page } = this.data
      if(TaskList.length === 1) {
        const item = TaskList[0]
        this.tapProxy({
          currentTarget: {
            dataset: {
              url: item.JumpUrl,
              iconname: item.Title,
              eventarg: `${ua_page}_119_4_${1}`,
              'ua_type': '2',
              tap: 'gotoPage',
            },
          },
        })
      }else {
        this.setData({
          isShowTaskPop: true,
        })
      }
    },

    getComponentsConfig: function () {
      let data = { MallID: getApp().globalData.mallId, Type: 1 }
      common.invokeAPI(`${this.domain}api/custom/TGL/GetComponentsConfig`, data, {
        successCallback: res => {
          if (res && res.m == 1) {
            let { TabList } = res.d
            TabList?.forEach((item, index, arr) => {
              item.tabCurMcwxSwiperIdx = 0
              item.ContentList.forEach((item2, index2) => {
                item2.ImageUrl = common.formatImgUrl(item2.ImageUrl, 500, 500, 1, 80, '_raw')
              })
            })
            this.setData({
              TabList,
            })
          }
        },
        errorCallback: function (res) {
          // wx.showToast({
          //   icon: 'none',
          //   duration: 2000,
          //   title: res.e ? res.e : "获取tab列表失败"
          // });
        },
      })
    },
    getSearchConfig: function () {
      let data = { MallID: getApp().globalData.mallId, Type: 2 }
      common.invokeAPI(`${this.domain}api/custom/TGL/GetComponentsConfig`, data, {
        successCallback: res => {
          if (res && res.m == 1) {
            let { ExploreList } = res.d
            ExploreList.forEach((item, index, arr) => {
              // item.tabCurMcwxSwiperIdx = 0;

              item.ImageUrl = common.formatImgUrl(item.ImageUrl, 240, 320, 1, 80, '_raw')
            })
            this.setData({
              ExploreList,
            })
          }
        },
        errorCallback: function (res) {
          // wx.showToast({
          //   icon: 'none',
          //   duration: 2000,
          //   title: res.e ? res.e : "获取探索列表失败"
          // });
        },
      })
    },
    getTaskConfig: function () {
      let data = { MallID: getApp().globalData.mallId, Type: 3 }
      common.invokeAPI(`${this.domain}api/custom/TGL/GetComponentsConfig`, data, {
        successCallback: res => {
          if (res && res.m == 1) {
            let { TaskList } = res.d
            TaskList.forEach((item, index, arr) => {
              // item.tabCurMcwxSwiperIdx = 0;
              item.ImageUrl = common.formatImgUrl(item.ImageUrl, 240, 320, 1, 80, '_raw')
            })
            this.setData({
              TaskList,
            })
          }
        },
        errorCallback: function (res) {
          // wx.showToast({
          //   icon: 'none',
          //   duration: 2000,
          //   title: res.e ? res.e : "获取任务列表失败"
          // });
        },
      })
    },
    getPageSource: function () {
      var data = {
        MallID: getApp().globalData.mallId,
        Platform: 11,
        pageType: 1,
        AppId: getApp().globalData.appId,
      }
      var self = this
      common.invokeAPI(`${api.ApiRootUrl_LiteApp}lapp/gethomepage`, data, {
        successCallback: function (res) {
          let page = JSON.parse(res.d)
          let blocks = page.ExItemList[0].Blocks[0]
          var imgurl = blocks.Contents[0].photoSrc

          self.setData({
            imgUrl: imgurl,
          })
        },
        errorCallback: function () {},
        retryCount: 2,
      })
    },
    onHide: function () {
      this.setData({
        isShowEntranceList: false,
        isShowSearchPop: false,
        isShowTaskPop: false,
      })
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`),
      }
    },
    onShareTimeline: function () {},
  })
)
