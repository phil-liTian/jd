// const { lastRun } = require('gulp');
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')
const _domain = `${getApp().globalData.domain}`

Component({
  data: {
    iconList: [],
    isShowComfirm: false,
    userData: [],
    isLogin: '',
    modifyPassUrl: `https://m.mallcoo.cn/a/user/${getApp().globalData.mallId}/password?showcode=true`,
    customdata:'退出后需要使用当前手机号验证登录',
    bonus:'',
  },
  lifetimes: {
    ready () {
      this.setData({
        isLogin: common.isLogin(),
      })
      if(common.isLogin()){

     
        this.getuserInfo()
        this.getIcon()
        // this.getPrevBonus()
      }
    },
  },
  methods: {
    getuserInfo: function () {
      let self = this
      var requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetUserAndMallcardSetting`, requestData, {
        successCallback: function (res) {
          if (res.m == 1) {
            var data = res.d
            var strMobile = res.d.Mobile
            let customdata = '退出后需要使用当前手机号验证登录'
            if (common.isNullOrEmpty(data.Avatar)) {
              data.Avatar = 'https://i1.mallcoo.cn/sp_mall/64gdy208-0058-4630-a986-8cc32ebb1a12.png'
            } else {
              data.Avatar = common.getAvatar(data.Avatar, 320, 320)
            }
        
            
      
            if (common.isNullOrEmpty(strMobile)) {
              isShowMobileChangePassword = false
              showbindmobile = true
              customdata += '\n当账号未绑定手机号，退出后将导致当前账号无法再次登录'
            }
  
           
            self.setData({
        
              userData: data,
              customdata: customdata,
            })
  
          }
        },
      })
  
    },
    gotoGrade () {
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/df/upGrade`
      common.goRoutePage(url)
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
        OpenID: common.getWxOpenId() || '',
        MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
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
            // common.removeCookie(siteCommon.Cookie_MiniProgramOpenIDName);
            common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
            common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`, 'reLaunch')
          }
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
          common.showToast(res.e)
        },
      })
    },
    getIcon:function (){
      var that = this
      let postData = {
        mallid: getApp().globalData.mallId,
        Code: 'DFXTD_MyOrderList',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Common/GetIconList`, postData, {
        successCallback: function (res) {
  
          if (res.d) {
            var list = res.d || []
            list.forEach(item => {
              if (item.Icon) {
                item.Icon = common.formatImgUrl(item.Icon, 44 * 2, 44 * 2, 0, 100)
              }
            })
            that.setData({
              iconList: list,
            })
          }
        },
        errorCallback: function (res) { },
      }, 1)
    },
    // getPrevBonus:function(){
    //   var that = this
    //   let postData = {
    //     mallid: getApp().globalData.mallId,
    //
    //   };
    //   common.invokeAPI(getApp().globalData.domain + 'api/custom/DFXTD/GetPrevBonus', postData, {
    //     successCallback: function (res) {
    //
    //       if (res.d) {
    //         let list = res.d || [];
    //         that.setData({
    //           bonus:JSON.parse(list)
    //         })
    //       }
    //       console.log(that.data.bonus);
    //     },
    //     errorCallback: function (res) { }
    //   }, 1);
    // },
    gotoLogin: function () {
      let url = this.pageUrl
      console.log(url)
      common.goAuthPage(url)
    },
    gotoPage (e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
    gotoOrderList (){
      let url = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/order/list`
      common.goRoutePage(url)
    },
    gotoUserInfo: function () {
      let isLogin = this.data.isLogin
      let userinfoUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info` // 跳转链接
      if (isLogin) {
        common.goRoutePage(userinfoUrl)
      } else {
        common.goAuthPage(userinfoUrl)
      }
    },
  },
})
