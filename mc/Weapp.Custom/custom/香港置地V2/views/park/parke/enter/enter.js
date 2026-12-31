const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const util = require('../../utils/util.js')
const { getMiniOpenIdSync } = require('../../../../utils/app/basicData')

Page(
  master.build({
    data: {
      headTitle: '',
      queryData: {},
      mallName: '',
      parkName: '',
      showLoginBtn: false,
      feeDetailsUrl: '',
      showPage: false,
      miniOpenId: '',
      isShow: false,
      title: '',
      content: '',
    },
    gotoFeeDetails() {
      if (!this.data.feeDetailsUrl) return
      common.goRoutePage(this.data.feeDetailsUrl)
    },
    handleLogin() {
      common.goAuthPage(`${this.pageUrl}`)
    },
    // 无牌车是否需要登录
    getMallExtentionConfig() {
      const postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'NoPlateNeedLogin',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
        successCallback: res => {
          if (res.m === 1 && res.d) {
            if (res.d.ConfigValue == '1') {
              this.setData({
                showLoginBtn: true,
              })
            }
          }
        },
        errorCallback: res => {
          if (['hlc'].includes(this.data.queryData.sh)) {
            this.setData({
              showLoginBtn: true,
            })
          }
        },
      })
    },
    getParkID() {
      const postData = {
        MallID: getApp().globalData.mallId,
        parkCode: this.data.queryData.parkCode,
      }
      common.invokeAPI(util.apiPrefix('/Park/GetParkID'), postData, {
        successCallback: res => {
          if (res.m === 1 && res.d) {
            this.getParkInfo(res.d)
          }
        },
        errorCallback: res => {
          this.showConfirmModal({
            content: '网络异常请重试',
          })
        },
      })
    },
    getParkInfo(pid) {
      const postData = {
        ParkID: pid,
      }
      common.invokeAPI(util.apiPrefix('/Park/ParkBaseInfoWithoutDesc'), postData, {
        successCallback: res => {
          if (res.m === 1 && res.d) {
            this.setData({
              headTitle: `${res.d.MallName}停车场`,
              mallName: `${res.d.MallName}停车场`,
              parkName: `${res.d.ParkName}`,
              feeDetailsUrl: `${getApp().globalData.domain}a/parking/${getApp().globalData.mallId}/home/FeeDetails?pid=${pid}`,
            })
          }
        },
        errorCallback: res => {
          this.showConfirmModal({
            content: '网络异常请重试',
          })
        },
      })
    },
    getEnter() {
      const { parkCode, deviceId, sp, sh } = this.data.queryData
      const postData = {
        Type: 1,
        MallID: getApp().globalData.mallId,
        OpenID: this.data.miniOpenId,
        ParkCode: parkCode,
        DeviceId: deviceId,
        Supplier: sp,
        Building: sh,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/XCWY/NoCarNotify`, postData, {
        successCallback: res => {
          this.setData({
            showPage: true,
          })
        },
        errorCallback: res => {
          if (res.m === 1001) {
            this.setData({
              showPage: true,
            })
          } else {
            if (res?.e) {
              this.showConfirmModal({
                content: res.e,
              })
            }
          }
        },
      })
    },
    handleConfirm() {
      this.setData({
        isShow: false,
      })
    },
    showConfirmModal({ title = '提示', content }) {
      this.setData({
        isShow: true,
        title,
        content,
      })
    },
    async onLoad(options) {
      this.setData({
        queryData: {
          parkCode: options.pid,
          deviceId: options.did,
          sp: options.sp || 'pk',
          sh: options.sh || '',
        },
      })

      try {
        this.data.miniOpenId = await getMiniOpenIdSync()
      } catch (e) {
        this.showConfirmModal({
          content: '微信授权配置有误!',
        })
        return
      }

      if (!common.isLogin()) {
        this.getMallExtentionConfig()
      }
      this.getParkID()
      this.getEnter()
    },
  })
)
