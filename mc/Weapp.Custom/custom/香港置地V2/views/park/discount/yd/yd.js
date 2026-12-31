// views/park/discount/yd/yd.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const util = require('../../utils/util.js')
const basicData = require('../../../../utils/app/basicData.js')
const auth = require('../../../../utils/auth/auth.js')
const getLightUser = require('../../../../utils/userInfo/lightUser.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      isShow: false,
      isShowRecord: false,
      isUserLogin: false,
      hasDiscount: false,
      isShowPhoneModal: false,
      resultData: {
        Bonus: '',
        AmountDesc: '',
      },
      configData: {},
      useList: [],
      timer: null,
      status: -1,
      totalCount: 0,
      ydEnvSetting: {
        appId: '',
        domain: '',
      },
      reqUnix: '',
      fromOtherPage: false,
      listenerFuc: null,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    async onLoad() {
      this.getYDEnv()

      this.getConfigInfo()

      // 进页面做一次自动登录
      try {
        await basicData.getMiniOpenIdSync()
        try {
          await auth.AcceptMNPTokenSync(this)
        } catch (ex) {}
        await getLightUser.getLigthUIDSync()
      } catch (ex) {}

      this.setData({
        isUserLogin: common.isLogin(),
      })

      // 监听兑换回调
      this.data.listenerFuc = options => {
        const { scene, referrerInfo } = options
        if (scene == 1038 && referrerInfo?.appId === this.data.ydEnvSetting.appId && referrerInfo?.extraData?.response) {
          try {
            const { resultCode, msg } = JSON.parse(referrerInfo.extraData.response)
            if (resultCode == '0000') {
              this.data.reqUnix = msg
              this.handleWatchResult()
            }
          } catch (e) {}
        }
      }

      wx.onAppShow(this.data.listenerFuc)
    },

    onUnload() {
      this.handTimeOut()
      if (this.data.listenerFuc) {
        wx.offAppShow(this.data.listenerFuc)
      }
    },

    onShow() {
      if (this.data.fromOtherPage) {
        this.data.fromOtherPage = false
        this.getUseList()
      }
    },

    getYDEnv() {
      const isTestEnv = getApp().globalData.domain.includes('-t')
      this.data.ydEnvSetting.appId = isTestEnv ? 'wx056cd791c3374985' : 'wx6f4c2b55473ec30a'
      this.data.ydEnvSetting.domain = isTestEnv ? 'https://test-m-stg3.ppppoints.com' : 'https://m.changyoyo.com'
    },

    handleCloseDialog() {
      this.setData({
        isShow: false,
        status: -1,
      })
    },

    handleCloseRecordDialog() {
      this.setData({
        isShowRecord: false,
      })
    },

    handleOpenRecordDialog() {
      this.setData({
        isShowRecord: true,
      })
      this.getUseList()
    },

    handleCall() {
      this.setData({
        isShowPhoneModal: true,
      })
    },

    handleClosePhoneModal() {
      this.setData({
        isShowPhoneModal: false,
      })
    },

    handTimeOut() {
      clearInterval(this.data.timer)
      this.data.timer = null
      this.data.totalCount = 0
    },

    handleWatchResult() {
      if (this.data.totalCount > 10) {
        this.handTimeOut()
        // 失败
        this.setData({
          status: 0,
        })
        return
      }
      // 查询中
      this.setData({
        isShow: true,
        status: -1,
      })
      this.data.totalCount++
      this.getResult(() => {
        this.data.timer = setTimeout(() => {
          this.handleWatchResult()
        }, 500)
      })
    },

    handleGet() {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
      } else {
        if (!this.data.configData.PartnerId || !this.data.configData.ChannelSource) {
          common.showToast('商户号或渠道编号未配置')
          return
        }
        const reqUnixT = new Date().getTime()
        const mobile = util.base64_encode(common.getCookie(siteCommon.Cookie_Mobile))
        const callbackUrl = encodeURIComponent(
          `${this.data.ydEnvSetting.domain}/apps/auth/jumpWxApp.html?response=${encodeURIComponent(`{"resultCode":"0000","msg":"${reqUnixT}"}`)}`
        )
        const filedMsg = encodeURIComponent(`${getApp().globalData.mallId}|${common.getUid()}|${reqUnixT}`)
        const cyNavPage = `${this.data.ydEnvSetting.domain}/apps/cmcc/index.html?partnerId=${this.data.configData.PartnerId}&channelSource=${this.data.configData.ChannelSource}&mobile=${mobile}&filedMsg=${filedMsg}&callbackUrl=${callbackUrl}`
        wx.navigateToMiniProgram({
          appId: this.data.ydEnvSetting.appId,
          path: '/pages/jump/jIn',
          extraData: {
            params: {
              cyNavPage: encodeURIComponent(cyNavPage),
            },
          },
          success: () => {},
        })
      }
    },

    handleGotoPark() {
      this.data.fromOtherPage = true
      common.goRoutePage(`${getApp().globalData.domain}a/parking/${getApp().globalData.mallId}`)
    },

    stopTouchMove() {},

    getResult(cb) {
      const postData = {
        MallID: getApp().globalData.mallId,
        ReqUnix: this.data.reqUnix,
      }
      util
        .invokeAPI_Util(util.apiPrefix('/YDBonus/GetResult'), postData)
        .then(res => {
          if (res?.m == 1) {
            const result = res.d
            if (result) {
              if (result.Status == 1) {
                // 成功
                this.setData({
                  resultData: {
                    Bonus: result.Bonus,
                    AmountDesc: common.priceToYuan(result.Amount),
                  },
                  status: 1,
                })
              } else {
                // 失败
                this.setData({
                  status: 0,
                })
              }
              // 重置定时器
              this.handTimeOut()
            } else {
              // 查询中
              cb && cb()
            }
          }
        })
        .catch(res => {
          // 查询中
          cb && cb()
        })
    },

    getConfigInfo() {
      const postData = {
        MallID: getApp().globalData.mallId,
      }
      util
        .invokeAPI_Util(util.apiPrefix('/YDBonus/GetConfigInfo'), postData)
        .then(res => {
          if (res?.m == 1) {
            const result = res.d || {}
            result.MallLogo = !common.isNullOrEmpty(result.Logo)
              ? common.formatImgUrl(result.Logo)
              : 'https://i1.mallcoo.cn/sp_mall/71wc12a7-85ff-438d-b5ff-4d9fc6b813d5.png'
            this.setData({
              configData: result,
            })
          }
        })
        .catch(res => {})
    },

    getUseList() {
      const postData = {
        MallID: getApp().globalData.mallId,
      }
      util
        .invokeAPI_Util(util.apiPrefix('/YDBonus/GetUseList'), postData)
        .then(res => {
          if (res?.m == 1) {
            const result = res.d || []
            result.forEach(item => {
              item.AmountDesc = common.priceToYuan(item.Amount)
            })
            this.setData({
              useList: result,
              hasDiscount: result.some(item => item.Status == 1),
            })
          }
        })
        .catch(res => {})
    },
  })
)
