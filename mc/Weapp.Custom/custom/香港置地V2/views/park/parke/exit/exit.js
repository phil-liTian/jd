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
      feeDetailsUrl: '',
      showPage: false,
      payUrl: '',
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
      common.goAuthPage(this.data.payUrl)
    },
    handleNoLogin() {
      common.goRoutePage(this.data.payUrl)
    },
    getParkID(cb) {
      const postData = {
        MallID: getApp().globalData.mallId,
        parkCode: this.data.queryData.parkCode,
      }
      common.invokeAPI(util.apiPrefix('/Park/GetParkID'), postData, {
        successCallback: res => {
          if (res.m === 1 && res.d) {
            this.getParkInfo(res.d, cb)
          }
        },
        errorCallback: res => {
          this.showConfirmModal({
            content: '网络异常请重试',
          })
        },
      })
    },
    getParkInfo(pid, cb) {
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
            cb && cb()
          }
        },
        errorCallback: res => {
          this.showConfirmModal({
            content: '网络异常请重试',
          })
        },
      })
    },
    getExitCustom() {
      const { parkCode, deviceId, sp, sh } = this.data.queryData
      let openid = this.data.miniOpenId
      if (sp == 'kt2' && openid?.length > 18) {
        openid = openid.substring(openid.length - 18)
      }
      const postData = {
        Type: 2,
        MallID: getApp().globalData.mallId,
        OpenID: openid,
        ParkCode: parkCode,
        DeviceId: deviceId,
        Supplier: sp,
        Building: sh,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/XCWY/NoCarNotify`, postData, {
        successCallback: res => {
          if (res.d?.IsFree) {
            common.goRoutePage(`${this.pageUrl}&pageType=exitResult`, 'redirectTo')
          } else if (res.d?.Plate) {
            this.data.payUrl = `${getApp().globalData.domain}a/parking/${getApp().globalData.mallId}/ParkFee/FeeDetails?pid=${
              res.d.ParkID
            }&plate=&barcode=${encodeURIComponent(res.d.Plate)}`
            this.gotoParkPage(this.data.payUrl, res.d.NeedLogin)
          } else {
            this.showConfirmModal({
              content: '未查询到待通行的车辆信息',
            })
          }
        },
        errorCallback: res => {
          this.showConfirmModal({
            content: res.e,
          })
        },
      })
    },
    getExit() {
      const { parkCode, deviceId, sp, sh } = this.data.queryData
      const postData = {
        Type: 2,
        MallID: getApp().globalData.mallId,
        OpenID: this.data.miniOpenId,
        ParkCode: parkCode,
        DeviceId: deviceId,
        Supplier: sp,
        Building: sh,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/XCWY/NoCarNotify`, postData, {
        successCallback: res => {
          if (res.d?.IsFree) {
            common.goRoutePage(`${this.pageUrl}&pageType=exitResult`, 'redirectTo')
          } else if (res.d?.Plate) {
            let url = `${getApp().globalData.domain}a/parking/${getApp().globalData.mallId}/ParkFee/FeeDetails?pid=${res.d.ParkID}`
            if (res.d.UseBarCode) {
              url += `&plate=&barcode=${encodeURIComponent(res.d.Plate)}`
            } else {
              url += `&plate=${encodeURIComponent(res.d.Plate)}&barcode=`
            }
            this.data.payUrl = url
            this.gotoParkPage(this.data.payUrl, res.d.NeedLogin)
          } else {
            this.showConfirmModal({
              content: '未查询到待通行的车辆信息',
            })
          }
        },
        errorCallback: res => {
          if (res.e) {
            this.showConfirmModal({
              content: res.e,
            })
          }
        },
      })
    },
    gotoParkPage(url, needLogin) {
      if (!needLogin || common.isLogin()) {
        common.goRoutePage(url, 'reLaunch')
      } else {
        this.setData({
          showPage: true,
        })
      }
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
          pageType: options.pageType || '',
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

      if (options.pageType === 'exitResult') {
        this.getParkID(() => {
          this.setData({
            showPage: true,
          })
        })
      } else {
        this.getParkID()
        if (['kt2', 'fs'].includes(this.data.queryData.sp)) {
          this.getExitCustom()
        } else {
          this.getExit()
        }
      }
    },
  })
)
