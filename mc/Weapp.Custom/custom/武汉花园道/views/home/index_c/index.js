// views/home/index_c/index.js
const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const getOpenId = require("../../../utils/auth/getOpenId");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    isFirstIn: true, //是否首次进入
    pageJson: [],
    isOpenCheckIn: false, //会员消息相关
    syncErrCode: 0, //开卡失败状态
    isNotFillFieldForReCreateMallCard: false, //重新开卡时，是否不需要填写会员开卡字段
    ref: true, //是否可以刷新会员卡信息
    codeJson: {
      cardNo: '', //卡号
    },
    userdata: '',
    cardNo: '',
    setTimeInterval: "",
    //测试绑定手机号码
    isShowPhone: false,
    isAddminiShow: false,
    pageTitle: "",
    loadPageData: {},

    viewHidden:false,
    homebgurl: "",  //首页背景图
    grassimg: "",   //小草gif图
    centerUrl:''  //跳转个人中心
  },

  gethomedata() {
    //根据时间切换背景图
    //早上00:00:00-06:59:59、日间07:00:00-17:59:59、夜间18:00:00-23:59:59；
    var date = new Date().getHours()
    var homebgurl = this.data.homebgurl
    var grassimg = this.data.grassimg

    if (date >= 0 && date < 7) {
      homebgurl = "https://i1.mallcoo.cn/sp_mall/64s9w9ab-d71b-416b-bc42-abcc4d7424db.png"
      grassimg = "https://i1.mallcoo.cn/sp_mall/61t58415-71c1-4229-bdb4-2dba2f6b832d.gif"
    } else if (date >= 7 && date < 18) {
      homebgurl = "https://i1.mallcoo.cn/sp_mall/6bs7w2b1-aa24-4cb2-9738-4e0f0b258a43.png"
      grassimg = "https://i1.mallcoo.cn/sp_mall/69ta8112-ac22-4308-b445-629e14202644.gif"
    } else {
      homebgurl = "https://i1.mallcoo.cn/sp_mall/6fs2w735-d31e-4528-9815-0d1c52229a8e.png"
      grassimg = "https://i1.mallcoo.cn/sp_mall/66t18578-7f06-4ba1-b47e-d1426cc40698.gif"
    }
    this.setData({
      homebgurl: homebgurl,
      grassimg: grassimg,
      viewHidden:true
    })
  },

  onReady: function () {

  },
  onShow: function () {
    var obj = wx.getLaunchOptionsSync()
    var self = this
    self.setData({
      isLogin: common.isLogin(),
    })
    self.gethomedata()
    if (self.data.isLogin) {
      self.getUserdata()
    }
    self.setData({
      scene: obj.scene,
      centerUrl:self.domain + "a/user/" + getApp().globalData.mallId + '/center'  //跳转个人中心
    })
    if (self.data.isFirstIn) {
      return
    }
    
    initPageData.setPage(self);
    self.setData({
      isLogin: common.isLogin(),
    })
    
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
    clearInterval(this.data.setListInterval);
  },
  onHide: function () {
    clearInterval(this.data.setListInterval);
    this.setData({
      viewHidden:false
    })
  },
  onLoad: function (options) {
    let id = options.id;
    initPageData.setPage(this);
    
    this.pageUrl = getApp().globalData.homePageUrl
    let mallid = common.getCookie('selectMallId')
    this.initUrl();
    this.directMallGet()
    let loadPageData = {
      PageType: 1,
      Platform: 11,
      AppId: getApp().globalData.appId
    }
    this.setData({
      loadPageData: loadPageData
    })
    this.loadPageData()
  },
  onShareAppMessage: function () {
    return {
      path: common.getShareUrl(this.domain + 'a/home/' + getApp().globalData.mallId),
    }
  },

  //获取个人中心信息
  getUserdata: function () {
    let self = this
    var url = getApp().globalData.domain + 'api/custom/Common/GetUserAndMallCard'
    var data = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(url, data, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var userdata = res.d
          self.setData({
            userdata: userdata,
          })
        }
      },
    })
  },

  // 去登陆
  gotoLogin: function () {
    let url = getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId
    common.goAuthPage(url)
  },

  onReachBottom() {
    this.reachBottom();
  },
}))