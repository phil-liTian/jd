const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({

    data: {
      isFirstIn: true, // 是否首次进入
      pageJson: [],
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
      countdown: '刷新', // 刷新倒计时
      intervalStarted: false, // 倒计时是否开始
      ref: true, // 是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: '',
      // 测试绑定手机号码
      isShowPhone: false,
      isAddminiShow: false,
      pageTitle: '',
      loadPageData: {},

      userdata: {}, // 会员信息
      ruleList:{}, // 升级条件
      isshowcode: false, // 默认不展示二维码弹框
      isShowPhoneModal:false,
      isShowComfirm: false,
      myInfoUrl:'',// 个人信息页跳转地址
    },

    onReady: function () {

    },
    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
        myInfoUrl:`${this.domain}a/user/${getApp().globalData.mallId}/cardinfo`,
      })
      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this)
      if (common.isLogin()) {
        this.getUserAndMallCard()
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
      this.pageUrl = getApp().globalData.homePageUrl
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
      
      this.getUserMallCard()
      this.getGradeChangeRuleList() // 升降级
      this.loadPageData()
    },

    // 获取会员信息
    getUserMallCard: function (isRefresh) {
      var self = this
      if (!common.isLogin()) {
        return
      }
      let postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${self.domain}api/user/user/GetUserAndMallCard`, postData, {
        successCallback: function (res) {
          if (res.d) {
            var result = res.d
            let imgUserCard = result.CardPhoto
            var strMobile = result.Mobile
            let customdata = '退出后需要使用当前手机号验证登录'
            if (common.isNullOrEmpty(strMobile)) {
              customdata += '\n当账号未绑定手机号，退出后将导致当前账号无法再次登录'
            }
            if (!common.isNullOrEmpty(imgUserCard)) {
              imgUserCard = common.formatImgUrl(imgUserCard, 550, 344, 0, 100, '_raw')
            } else {
              imgUserCard = common.formatImgUrl('sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg', 550, 344, 0, 100, '_raw')
            }
            result.imgUserCard = imgUserCard
            result.TotalConsume = common.numSeparateFormat(common.numFormat(result.TotalConsume, 2))  
            self.getcodeimg()// 获取二维码    
            self.getservicetel() // 获取客服电话 
            self.setData({
              userdata: result,
              customdata: customdata,
            })
          }
        },
      })
    },
    // 二维码弹框
    codeclick () {
      this.setData({
        isshowcode: true,
      })
    },
    hidecode () {
      this.setData({
        isshowcode: false,
      })
    },
    // 展示二维码
    getcodeimg: function (e) {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${self.domain}api/user/MallCard/Get`, postData, {
        successCallback: function (res) {
          let data = res.d
          if (data != null) {
            if (!common.isNullOrEmpty(data.QrCode)) {
              self.data.userdata.qrCodeUrl = `${self.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${data.qrCode}&w=440&h=440`
            }
            self.setData({
              userdata: self.data.userdata,
            })
          }
        },
      })
    },

    // 刷新会员卡信息
    refreshMember: function () {
      var that =this
      let ref = that.data.ref
      if (ref) {
        that.setData({
          ref: false,
        })
        var postData = {
          MallId: getApp().globalData.mallId,
          ISRealBonus: true,
        }
        common.invokeAPI(`${that.domain}api/user/user/GetMallCard`, postData, {
          successCallback: function (res) {
            let title = res.d.CardTitle
            let bonus = res.d.Bonus
            let pageJson = that.data.pageJson
            that.getUserAndMallCard(true)
          },
          errorCallback: function (res) {
            console.log(`errorCallback = ${JSON.stringify(res)}`)
          },
        })

      } else {
        wx.showModal({
          content: '请稍后再试',
        })
      }
      setTimeout(function () {
        that.setData({
          ref: true,
        })
      }, 10000)
    },

    // 升级条件
    getGradeChangeRuleList: function () {
      if(!common.isLogin()) {
        return
      }
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI( `${self.domain}api/custom/common/GetMallCardUpCondition`, postData , {
        successCallback: function (res) {
          let ruleList = res.d.GradeConditionList
          if (res.m==1 && ruleList!==null){
              ruleList.map((item)=>{
                item.ConditionValue=common.numSeparateFormat(item.ConditionValue)
              })
          }
          
          self.setData({
            ruleList: ruleList,
          })
        },
      })
    },

    // 获取客服电话
    getservicetel (){
      let self = this
      common.invokeAPI( `${self.domain}api/home/Mall/Get`, { ID: getApp().globalData.mallId }, {
          successCallback: function (res) {
            let result = res.d
            self.data.userdata.servicetel=result.Telphone
            self.setData({
              userdata: self.data.userdata,
            })
          },
        }
      )
    },

    // 打开电话弹窗
    openPhoneModal: function () {
      let self=this
      self.setData({
        isShowPhoneModal: true,
      })
    },
    // 关闭电话弹窗
    closePhoneModal: function () {
      this.setData({
        isShowPhoneModal: false,
      })
    },

    // 获取用户数据
    loginOut: function () {
      this.setData({
        isShowComfirm: true,
      })
    },
    confirm: function () {
      let self = this
      var requestData = {
        UserID: common.getUid(),
        OpenID: getApp().globalData.appId,
        MiniOpenID: common.getWxOpenId(),
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${api.ApiRootUrl_LiteApp}User/WxMinLoginOut`, requestData, {
        successCallback: function (res) {
          if (res.m == 1) {
            common.removeCookie(siteCommon.Cookie_TokenName)
            common.removeCookie(siteCommon.Cookie_UidName)
            common.removeCookie(siteCommon.Cookie_WxOpenIDName)// 清除所有的wxopenid
            common.removeCookie(siteCommon.Cookie_Mobile)
            common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
            common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
            common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/center`, 'reLaunch')
          }
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
          common.showToast(res.e)
        },
      })
    },

    // 切换账号
    changeAccount: function () {
      let self = this
      var requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetUserAndMallcardSetting`, requestData, {
        successCallback: function (res) {
          if (res.m == 1) {
            if (res.d.IsChangeAccount) {
              var lurl=`${self.domain}a/user/${getApp().globalData.mallId}/changeaccount?redirectUrl=${encodeURIComponent(self.pageUrl)}`
              common.goRoutePage(lurl)
            }
          }
        },
      })
      
    },
    onReachBottom () {
      this.reachBottom()
    },
  })
)
