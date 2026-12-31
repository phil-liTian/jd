const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const app = getApp()
Page(
  master.build({

    data: {
      show:false,
      isFirstIn: true, //是否首次进入
      pageJson: [],
      ua_page:'center',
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
      pageUrl: '',
      //微信模板消息数据配置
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
      IsGrayTheme: '',
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'user',
      countObj: {
        COUPON: 0,
        APPOINTMENT: false,
        GROUP: false,
        REGISTRATION: '!',
        SUGGESTION: '!',
        RAFFLE:'!',
      },
      bonusUrl:`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/point/list`,
    },

    onReady: function () {

    },
    onShow: function () {
      //获取日期
      // const currentDate = this.getCurrentDate()
      // const cacheDate = wx.getStorageSync('cacheDate')
      // let show = false
      // if (currentDate !== cacheDate) {
      //   wx.setStorageSync('cacheDate',currentDate)
      //   wx.setStorageSync('countObj',this.data.countObj)
      //   show = true
      // }
      // const countObj = wx.getStorageSync('countObj') || this.data.countObj
      // this.setData({countObj,show})
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
      })
      this.getCardCount()
      this.getResCount()
      this.getGroupOrderCount()

      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this)
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
      }

    },
    /**
    * 生命周期函数--监听页面卸载
    */
    onUnload: function () {
      this.setData({
        isFirstIn: true,
      })
    },


    onHide: function () { },
    onLoad: function (options) {
      let id = options.id
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      let loadPageData = {
        // MallID: getApp().globalData.mallId,
        PageType: 2,
        Platform: 11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      this.loadPageData()
    },

    getCommParams () {
      return {
        MallID: getApp().globalData.mallId,
        PageIndex: 1,
        PageSize: 100,
      }
    },
    getCurrentDate () {
      const now = new Date()
      const year = now.getFullYear()
      const month = String(now.getMonth() + 1).padStart(2, '0')  // 月份从 0 开始
      const day = String(now.getDate()).padStart(2, '0')
      const formattedDate = `${year}-${month}-${day}`  // 格式：YYYY-MM-DD
      // this.setData({
      //   currentDate: formattedDate,
      // })
      return formattedDate
    },
    async getCardCount () {
      const { countObj } = this.data

      const postData = {
        ...this.getCommParams(),
        PageType: 2,
      }
      const that = this
      try{
        const res = await common.invokeAPI(`${app.globalData.domain}a/coupon/API/mycoupon/GetAboutCoupon`, postData)
        countObj.COUPON = res?.d?.length || 0
        that.setData({ countObj })
      }catch(err){
        wx.showToast({
          icon:'none',
          title:err?.e || '网络异常,请稍后再试',
        })
      }
    },


    async getResCount () {
      const { countObj } = this.data
      const that = this
      // if (res != null) {
      //   var result = res.d.SignList
      //   countObj.APPOINTMENT = result?.length || 0
      //   that.setData({
      //     countObj,
      //   })
      // }
      try{
        const res = await common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetRemind`, { MallID: getApp().globalData.mallId })
        countObj.APPOINTMENT = res?.d || false
        that.setData({
          countObj,
        })
      }catch(err){
        wx.showToast({
          icon:'none',
          title:err?.e || '网络异常,请稍后再试',
        })
      }

      // const { countObj } = this.data
      // const that = this
      // const postData = {
      //   ...this.getCommParams(),
      //   SearchType: 2,
      //   Version: 1,
      // }
      // common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetSignListV2`, postData, {
      //   successCallback: function (res) {
      //     if (res != null) {
      //       var result = res.d.SignList
      //       countObj.APPOINTMENT = result?.length || 0
      //       that.setData({
      //         countObj,
      //       })
      //     }
      //   },
      // })
    },

    async getGroupOrderCount () {
      const { countObj } = this.data
      const that = this

      try{
        const res = await common.invokeAPI(`${api.ApiRootUrl_Tuan}Tuan/GetRemind`, { MallID: getApp().globalData.mallId })
        countObj.GROUP = res?.d || false
        that.setData({
          countObj,
        })
      }catch(err){
        wx.showToast({
          icon:'none',
          title:err?.e || '网络异常,请稍后再试',
        })
      }
      // const postData = {
      //   ...this.getCommParams(),
      //   Count: 5,
      //   CutId: '',
      //   DataSource: 10,
      //   OrderStatus: '',
      // }
      // common.invokeAPI(`${api.ApiRootUrl_Tuan}Order/ListById2`, postData, {
      //   successCallback: (res) => {
      //     countObj.GROUP = res?.d?.Orders?.length || 0
      //     this.setData({countObj})
      //   },
      // })
    },

    handleRowCCodeClick (e) {
      const { countObj } = this.data
      const { title } = e.currentTarget.dataset
      if ( countObj[title] === '!' ) {
        countObj[title] = ''
        this.setData({ countObj })
        wx.setStorageSync('countObj',countObj)

      }
    },

    toEdit () {
      wx.navigateTo({
        url: '/views/user/info/index',
      })
    },

    onReachBottom () {
      this.reachBottom()
    },
    toBouns (){
      
    },
  })
)
