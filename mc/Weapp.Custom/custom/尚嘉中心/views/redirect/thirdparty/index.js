const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')

const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      userToken: '',
      title: '',
      showConfirm: false,
      redirectUrl: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      var self = this
      if (options && options.appId) {
        let appid = options.appId
        let path = options.path
        if (appid) {
          //跳转小程序
          this.setData({
            appid: appid,
            path: decodeURIComponent(path),
            title: '使用优惠券',
            showConfirm: true,
          })
        }
      }

      if (options && options.pageUrl) {
        var pUrl = decodeURIComponent(options.pageUrl)
        if (!common.isNullOrEmpty(pUrl)) {
          this.setData({
            redirectUrl: pUrl,
          })
        }
      }

      if (options && options.url) {
        var decodeUrl = decodeURIComponent(options.url)
        if (!common.isNullOrEmpty(decodeUrl)) {
          this.setData({
            thirdpartyUrl: decodeUrl,
          })
        }

        this.GetMallCard().then(res => {
          if (res) {
            let pageurl = self.data.thirdpartyUrl + '?' + (self.data.CardNo?("cardNo=" + self.data.CardNo + '&'):"")+'miniopenid=' + common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) //跳转h5的地址
            if (decodeUrl.indexOf('?') >= 0) {
              pageurl = self.data.thirdpartyUrl + (self.data.CardNo ?('&cardNo=' + self.data.CardNo):"") + '&miniopenid=' + common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) //跳转h5的地址
            }
            console.log(pageurl,"pageurl")
            // 最后一个参数是校验是否需要在跳转h5时将params.toString() decode 跟 config/bin.js 中task1对应
            common.goRoutePage(pageurl, 'redirectTo', true)
          }
        })
      }
    },
    queryCMemberInfo: function() {
      return new Promise((resolve, reject) => {
        let data = {
          mallID: getApp().globalData.mallId,
          wxOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName), //小程序openid
          wxUnionId: common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName),
          wxServiceId: common.getWxOpenId(),
        }
        common.invokeAPI(getApp().globalData.domain + 'api/custom/XCWY/queryCMemberInfo', data, {
          successCallback: res => {
            if (res && res.d) {
              let resultData = res.d
              this.setData({
                userToken: resultData.userToken,
              })
              resolve(true)
            }
          },
          errorCallback: res => {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            reject(false)
          },
        })
      })
    },
    GetMallCard: function() {
      return new Promise((resolve, reject) => {
        var self = this

        let data = {
          mallID: getApp().globalData.mallId,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/custom/common/GetMallCard', data, {
          successCallback: res => {
            if (res && res.d) {
              // if (!res.d.CardNo || common.isNullOrEmpty(res.d.CardNo)) {
              //   var obcUrl =
              //     getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(self.data.redirectUrl)
              //   common.goRoutePage(obcUrl, 'reLaunch')
              //   return
              // }
              self.setData({
                CardNo: res.d.CardNo,
              })
            }
            resolve(true)
          },
          errorCallback: res => {
            // if (res.m == 403) {
            //   var obcUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(self.data.redirectUrl)
            //   common.goRoutePage(obcUrl, 'reLaunch')
            //   return
            // } else {
            //   wx.showToast({
            //     icon: 'none',
            //     duration: 2000,
            //     title: res.e ? res.e : '',
            //   })
            // }
            //reject(false)
            resolve(true)
          },
          tokenInvalid:res=>{
            resolve(true)
          }
        })
      })
    },
    goBack: function() {
      wx.navigateBack({
        delta: 1,
      })
    },
    getNow: function() {
      let appid = this.data.appid
      let path = this.data.path
      wx.navigateToMiniProgram({
        appId: appid,
        path: path,
        success(res) {},
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)
