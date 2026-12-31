const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const siteCommon = require('../../../utils/config/site.js')
const app = getApp()

Page(
  master.build({
    data: {
      configKey: '',
      shenmuToken: '',
      dialogShow: false,
      dialogStr: "",
      shoppingIndex:"",
      userPage: "",
      loginPage: "",
      page:""
    },
    //
    onLoad: function (options) {
      common.removeCookie("shenmu_mobile_num")
      this.setData({
        shenmuToken: options.token || "",
        page:`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shenmu/index?token=${options.token || ""}`,
        shoppingIndex: getApp().globalData.domain + 'a/shopping/' + getApp().globalData.mallId,
        userPage: getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId+"/center",
        loginPage: getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/Login',
      })
      var _this = this
      Promise.all([_this.getShenMuUser(), _this.getUserAndMallCard()])
        .then(res => {
          var shenMuUser = res[0]
          var mallCooUser = res[1]
          if (mallCooUser && shenMuUser) {
            if (mallCooUser.Mobile == shenMuUser.mobile_num) {
              //电商首页
              common.goRoutePage(_this.data.shoppingIndex, "redirectTo");
            } else {
              //提示弹框
              _this.setData({
                dialogShow: true,
                dialogStr: `请使用手机号${ common.mobileDimmed(shenMuUser.mobile_num)}进行登录`
              })
            }
          } else if (!mallCooUser && shenMuUser) {
            common.setCookie("shenmu_mobile_num", shenMuUser.mobile_num || '')
            var pageUrl=`${_this.data.loginPage}?&redirectUrl=${encodeURIComponent( _this.data.page)}`;
            console.log(pageUrl)
            common.goRoutePage(pageUrl, "redirectTo")
          } else {
            //电商首页
            common.goRoutePage(_this.data.shoppingIndex, "redirectTo");
          }
        })
        .catch(error => {
          //电商首页
          common.goRoutePage(_this.data.shoppingIndex, "redirectTo");
        })
    },
    //显示
    onShow: function () {},
    getShenMuUser: function () {
      var _this = this
      let res = new Promise(function (resolve, reject) {
        if (!_this.data.shenmuToken) {
          resolve(null)
        }
        var postData = {
          MallID: getApp().globalData.mallId,
          ShenMuToken: _this.data.shenmuToken,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/ShenMu/GetShenMuUserByUserToken', postData, {
          successCallback: function (res) {
            if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
              resolve(res.d.data)
            } else {
              resolve(null)
            }
          },
          errorCallback: function (res) {
            resolve(null)
          },
        })
      })
      return res
    },
    //获取用户信息
    getUserAndMallCard: function () {
      let _this = this
      let res = new Promise(function (resolve, reject) {
        if (common.isLogin()) {
          var postData = {
            MallId: getApp().globalData.mallId,
          }
          common.invokeAPI(getApp().globalData.domain + 'api/custom/Common/GetUserAndMallCard', postData, {
            successCallback: function (res) {
              if (res.d && res.m == 1) {
                resolve(res.d)
              } else {
                resolve(null)
              }
            },
            errorCallback: function (res) {
              resolve(null)
            },
            tokenInvalid: function (res) {
              resolve(null)
            },
          })
        } else {
          resolve(null)
        }
      })
      return res
    },
    goUserPage: function () {
      common.goRoutePage(this.data.userPage, "redirectTo");
    },
    goShoppingPage: function () {
      common.goRoutePage(this.data.shoppingIndex, "redirectTo");
    }
  }),
)