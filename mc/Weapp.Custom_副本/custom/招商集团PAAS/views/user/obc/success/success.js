// views/user/obc/success/success.js
const master = require('../../../../utils/app/master.js')
const api = require('../../../../utils/config/api.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const app = getApp()
var t_SuccessPage
var t_UserGiftPackage
let timesInterval2
let timesInterval

// 看样式用：停下来时跳过本页「5s 自动跳走」和「新人礼包弹窗」，方便停在结果页看问卷入口卡片。
// 默认关闭（= 线上行为：5s 自动跳回首页）；要停在结果页时不用改代码，在控制台跑一次：
//   wx.setStorageSync('MC_STAY_ON_RESULT_PAGE', 1)   // 关掉：wx.removeStorageSync('MC_STAY_ON_RESULT_PAGE')
const MC_STAY_DEBUG_DEFAULT = false
const MC_STAY_KEY = 'MC_STAY_ON_RESULT_PAGE'
const shouldStayOnPage = () => {
  if (MC_STAY_DEBUG_DEFAULT) return true
  try {
    return !!wx.getStorageSync(MC_STAY_KEY)
  } catch (e) {
    return false
  }
}

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      coutdown: '完成 (5)',
      showPopGift: false,
      isCustomCloseFun: true,
      popGiftTitle: '恭喜您获得一个新人大礼包！',
      backUrl: '',
      giftUrl: '',
      tip: '',
      // 微信会员卡1
      wxCard: 0,
      cardstate: 1, //0不弹 1开卡中 2成功 3失败
      waitTimeLoading: 5,
      waitTimeSuccess: 3,
      disableAuto: false,
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      // 微信会员卡
      if (options.wxCard === '1') {
        this.setData({ wxCard: 1 })
      }
      this.getForOpenCard()
      this.getMarketingData()
    },
    //获取推广 广告数据
    async getMarketingData (){
      const {d:{bizCode,data}} = await common.invokeAPI(`${getApp().globalData.domain}api/paas-custom/MarketingAdConfig/GetMarketingAdConfigByMallAndPageKey`,
        {MallID: getApp().globalData.mallId, pageKey: 'register_success'})
      if(bizCode == 1){
        data.forEach(i=>{
          i.imageUrl = common.formatImgUrl(i.imageUrl, 590, 261, 4, 100, '_raw')
        })
        this.setData({swiperList:data})
      }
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
                clearInterval(t_SuccessPage) //页面5s倒计时
                clearInterval(t_UserGiftPackage) //新人礼包2s钟调用一次
                clearInterval(timesInterval2)
                let { domain, mallId } = getApp().globalData
                var url = `${domain}a/hui/${mallId}/promotion/detail?id=${res.d[i].GiftPackageRefID}&giftPackageID=${res.d[i].GiftPackageRefID}`
                self.setData({
                  showPopGift: true,
                  giftUrl: url,
                })
              }
            }
          } else {
            clearInterval(t_UserGiftPackage) //新人礼包2s钟调用一次
          }
        },
        showLoadingFun: function () {},
      })
    },
    //页面5s倒计时
    timedCount: function () {
      var self = this
      let n_SuccessPage = 5
      self.setData({
        coutdown: `完成 (${n_SuccessPage})`,
      })

      if (shouldStayOnPage()) {
        console.log('[success] MC_STAY_ON_RESULT_PAGE 已开启，跳过 5s 自动跳转')
        return
      }

      t_SuccessPage = setInterval(function () {
        if (n_SuccessPage <= 0) {
          clearInterval(t_SuccessPage)
          common.goRoutePage(self.data.backUrl, 'reLaunch')
          return false
        }
        self.setData({
          coutdown: `完成 (${--n_SuccessPage})`,
        })
      }, 1000)
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      var backUrl = common.getCookie(siteCommon.Cookie_User_Login_BackUrl)
      backUrl = decodeURIComponent(backUrl)
      if (!backUrl || backUrl == 'undefined' || backUrl == 'null') {
        backUrl = getApp().globalData.homePageUrl
      }
      this.setData({
        backUrl: backUrl,
      })

      //新人礼包2s钟调用一次（调试看样式时跳过，否则弹窗会挡住结果页）
      if (!shouldStayOnPage()) {
        t_UserGiftPackage = setInterval(() => {
          this.getUserGiftPackage()
        }, 2000)
      }

      if (this.data.wxCard === 0) {
        this.timedCount()
      } else {
        // 倒计时5s
        this.aliStatusCountTime()
        this.getIsMember()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      clearInterval(t_SuccessPage)
      clearInterval(t_UserGiftPackage)
      clearInterval(timesInterval)
      clearInterval(timesInterval2)
    },
    onUnload: function () {
      clearInterval(t_SuccessPage)
      clearInterval(t_UserGiftPackage)
      clearInterval(timesInterval)
      clearInterval(timesInterval2)
    },
    getGift: function () {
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
      common.goRoutePage(this.data.backUrl, 'reLaunch')
    },
    btnCustomClose: function () {
      var self = this
      self.setData({
        showPopGift: false,
      })
      if (this.data.wxCard === 0) {
        this.timedCount()
      } else {
        this.sucCountTime()
      }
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

    async getIsMember () {
      const res = await this.getOpenCardStatus()
      if (res.d.IsMember) {
        // 成功生成猫酷会员卡(true隐含有异步结果)
        this.setData({ cardstate: 2 })
        this.sucCountTime()
      } else {
        // 未生成猫酷卡,轮询5s验证异步状态 0不存在 1处理中 2成功 3失败
        if (res.d.SyncState === 0 || res.d.SyncState === 1) {
          // 超时失败
          if (this.data.waitTimeLoading <= 0) {
            this.setData({ cardstate: 3 })
            return
          }
          // 处理中,继续请求
          setTimeout(() => {
            this.getIsMember()
          }, 1000)
        } else {
          // 获取到失败状态
          this.setData({ cardstate: 3 })
        }
      }
    },

    // 查询开卡状态
    getOpenCardStatus: function () {
      return new Promise(async resolve => {
        var url = `${getApp().globalData.domain}api/user/WeixinMember/GetOpenCardStatus`
        const postData = {
          MallId: getApp().globalData.mallId,
          OpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
          UID: common.getUid(),
          Mobile: common.getCookie(siteCommon.Cookie_Mobile),
        }
        common.invokeAPI(url, postData, {
          successCallback: function (res) {
            resolve(res)
          },
          errorCallback: function (res) {
            resolve(res)
          },
        })
      })
    },
    // 开卡状态倒计时
    aliStatusCountTime () {
      timesInterval = setInterval(() => {
        let times = this.data.waitTimeLoading
        if (times <= 0) {
          clearInterval(timesInterval)
          return false
        } else {
          times--
        }
        this.setData({ waitTimeLoading: times })
      }, 1000)
    },
    // 开卡成功倒计时
    sucCountTime () {
      this.setData({ waitTimeSuccess: 3 })
      timesInterval2 = setInterval(() => {
        let times = this.data.waitTimeSuccess
        if (times <= 0) {
          clearInterval(timesInterval2)
          if (!this.data.disableAuto) {
            this.onCompleted()
          }
          return false
        } else {
          --times
        }
        this.setData({ waitTimeSuccess: times })
      }, 1000)
    },
    // 猫酷开卡完成去个人中心
    onCompleted () {
      this.setData({ disableAuto: true })
      common.goRoutePage(this.data.backUrl, 'reLaunch')
    },
    gotoUser () {
      this.setData({ disableAuto: true })
      common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`, 'reLaunch')
    },
  })
)
