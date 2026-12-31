// views/user/obc/success/success.js
import getDoubleMemberUrl from '../../../../extra/extraUtils/getDoubleMemberUrl'
const master = require('../../../../utils/app/master.js')
const api = require('../../../../utils/config/api.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
import getDataByTemplate from '../../../../extra/extraUtils/getDataByTemplate2'
const app = getApp()
var t_SuccessPage
var t_UserGiftPackage

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      coutdown: '返回 (5)',
      showPopGift: false,
      isCustomCloseFun: true,
      popGiftTitle: '恭喜您获得一个新人大礼包！',
      backUrl: '',
      gotoUrl: '',
      giftUrl: '',
      n_SuccessPage: 5,
      tip: '',
      showPopup: false,
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      this.getForOpenCard()
      // this.timedCount()
    },
    async openMember () {
      try{
        const configRes = await getDataByTemplate('obcSuccess', 'config', ['notOpenDoubleMember'], true)
        if(configRes.show && configRes.list?.[0]?.notOpenDoubleMember === '1') {
          return
        }
      }catch (e){
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', e)
      }
      if(!/a\/custom\/\d+\/member/.test(decodeURIComponent(this.data.backUrl))) {
        this.setData({
          showPopup: true,
        })
        return
      }

      const postData = {
        Mallid: getApp().globalData.mallId,
        AppID: getApp().globalData.mallId,
        AppName: decodeURIComponent(this.options.appName || ''),
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/yjhj/BingYJMemberCard`, postData, {
        successCallback: res => {
          console.log(res)
        },
        errorCallback: err => {
          console.warn(err)
        },
      })

    },
    closePopup () {
      this.setData({
        showPopup: false,
      })
      this.timedCount()
    },
    goPage () {
      const url = getDoubleMemberUrl({
        callbackUrl: decodeURIComponent(this.data.backUrl),
        appName: '注册开卡',
      })
      common.goRoutePage(url)
    },
    getUserGiftPackage: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        GiftPackageType: 1,
      }
      common.invokeAPI(api.UserGetUserGiftPackage, postData, {
        successCallback: function (res) {
          if (res.d.length > 0) {
            for (var i = 0; i < res.d.length; i++) {
              if (!res.d[i].IsGet) {
                clearInterval(t_SuccessPage) // 页面5s倒计时
                clearInterval(t_UserGiftPackage) // 新人礼包2s钟调用一次
                let { domain, mallId } = getApp().globalData
                var url = `${domain}a/hui/${mallId}/promotion/detail?id=${res.d[i].GiftPackageRefID}&giftPackageID=${res.d[i].GiftPackageRefID}`
                self.setData({
                  showPopGift: true,
                  giftUrl: url,
                })
              }
            }
          } else {
            clearInterval(t_UserGiftPackage) // 新人礼包2s钟调用一次
          }
        },
        showLoadingFun: function () {},
      })
    },
    // 页面5s倒计时
    timedCount: function () {
      var self = this
      var gotoUrl = self.data.gotoUrl

      t_SuccessPage = setInterval(function () {
        var n_SuccessPage = self.data.n_SuccessPage
        if (n_SuccessPage == 0) {
          clearInterval(t_SuccessPage)
          self.goBack1()
          // common.goRoutePage(gotoUrl, 'reLaunch')
          return false
        }
        self.setData({
          coutdown: `返回 (${n_SuccessPage--})`,
          n_SuccessPage: n_SuccessPage,
        })
      }, 1000)
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      var self = this
      var backUrl = common.getCookie(siteCommon.Cookie_User_Login_BackUrl)
      backUrl = decodeURIComponent(backUrl)
      var gotoUrl = backUrl
      if (!backUrl || backUrl == 'undefined' || backUrl == 'null') {
        backUrl = getApp().globalData.homePageUrl
        gotoUrl = getApp().globalData.homePageUrl
      }

      this.setData({
        backUrl: backUrl,
        gotoUrl: gotoUrl,
      })
      setTimeout(() => {
        this.openMember()
      },1000)


      // 新人礼包2s钟调用一次
      t_UserGiftPackage = setInterval(function () {
        self.getUserGiftPackage()
      }, 2000)

      // self.timedCount()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      clearInterval(t_SuccessPage)
      clearInterval(t_UserGiftPackage)
    },
    onUnload: function () {
      clearInterval(t_SuccessPage)
      clearInterval(t_UserGiftPackage)
    },
    getGift: function () {
      console.log('我是领取礼品回调')
      this.setData({
        showPopGift: false,
      })
      var url = this.data.giftUrl
      common.goRoutePage(url, 'reLaunch')
    },
    goBack: function () {
      common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`, 'reLaunch')
    },
    goBack1: function () {
      var self = this
      var backUrl = self.data.backUrl
      if (!backUrl || backUrl.toLowerCase() == 'undefined') {
        backUrl = getApp().globalData.homePageUrl
      }
      common.goRoutePage(backUrl, 'reLaunch')
    },
    btnCustomClose: function () {
      var self = this
      self.setData({
        showPopGift: false,
      })
      // 页面5s倒计时
      var gotoUrl = self.data.gotoUrl

      t_SuccessPage = setInterval(function () {
        var n_SuccessPage = self.data.n_SuccessPage
        if (n_SuccessPage == 0) {
          if (!gotoUrl || gotoUrl.toLowerCase() == 'undefined') {
            gotoUrl = getApp().globalData.homePageUrl
          }
          common.goRoutePage(gotoUrl, 'reLaunch')
          return false
        }
        self.setData({
          coutdown: `返回 (${n_SuccessPage--})`,
          n_SuccessPage: n_SuccessPage,
        })
      }, 1000)
    },
    getForOpenCard: function () {
      let defaultTip = '会员卡预计15分钟内开通完成'
      common.invokeAPI(
        `${getApp().globalData.domain}api/user/mallcardsetting/GetForOpenCard`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            if (!common.isNullOrEmpty(res.d)) {
              if (res.d.IsRegisterOpenCard) {
                this.setData({
                  tip: res.d.OpenSuccsessTip || defaultTip,
                })
              } else {
                this.setData({
                  tip: res.d.RegisterSuccessTip || defaultTip,
                })
              }
            }
          },
          errorCallback: () => {
            this.setData({
              tip: defaultTip,
            })
          },
        }
      )
    },
  })
)
