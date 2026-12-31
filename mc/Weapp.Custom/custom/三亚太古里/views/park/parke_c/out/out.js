const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const util = require('../../utils/util.js')
const { getMiniOpenIdSync } = require('../../../../utils/app/basicData')

// 对应 H5 的 decodeURIComponent(util.getQueryString(...))，已解码过的值原样返回
const decodeParam = (value = '') => {
  try {
    return decodeURIComponent(value)
  } catch (e) {
    return value
  }
}

// 无牌车出场，逻辑对应 H5 页 Out.cshtml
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
      common.goRoutePage(this.data.payUrl, 'reLaunch')
    },
    getParkID() {
      const postData = {
        MallID: getApp().globalData.mallId,
        ParkCode: this.data.queryData.parkCode,
      }
      common.invokeAPI(util.apiPrefix('/Park/GetParkID'), postData, {
        successCallback: res => {
          if (res.d) {
            this.getParkInfo(res.d)
          }
        },
        errorCallback: () => {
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
          if (res.d) {
            this.setData({
              headTitle: `${res.d.MallName}停车场`,
              mallName: `${res.d.MallName}停车场`,
              parkName: res.d.ParkName,
              feeDetailsUrl: `${getApp().globalData.domain}a/parking/${getApp().globalData.mallId}/home/FeeDetails?pid=${pid}`,
            })
          }
        },
        errorCallback: () => {
          this.showConfirmModal({
            content: '网络异常请重试',
          })
        },
      })
    },
    getExit() {
      const { parkCode, deviceId, sp } = this.data.queryData
      const { domain, mallId } = getApp().globalData
      const postData = {
        OpenID: this.data.miniOpenId,
        ParkCode: parkCode,
        DeviceId: deviceId,
        MallID: mallId,
        Type: 2,
        Supplier: sp,
      }
      common.invokeAPI(`${domain}api/custom/XCWY/UnlicensedCarOut`, postData, {
        successCallback: res => {
          const carInfo = res.d || {}
          if (carInfo.IsFree) {
            // 免费放行：跳转 H5 的出场结果页
            common.goRoutePage(`${domain}a/custom/${mallId}/parke/ExitResult?pid=${parkCode}`, 'reLaunch')
          } else if (carInfo.Plate) {
            const feeDetailsUrl = `${domain}a/parking/${mallId}/ParkFee/FeeDetails?pid=${carInfo.ParkID}`
            let url = `${feeDetailsUrl}&plate=&barcode=${carInfo.Plate}`
            // LicenseType 为 1 是有牌车，按车牌查询
            if (Number(carInfo.LicenseType) === 1) {
              url = `${feeDetailsUrl}&plate=${encodeURIComponent(carInfo.Plate)}&barcode=`
            }
            this.data.payUrl = url
            this.gotoParkPage(url, carInfo.NeedLogin)
          } else {
            this.showConfirmModal({
              content: '未查询到待通行的车辆信息',
            })
          }
        },
        errorCallback: res => {
          this.showConfirmModal({
            content: res.e || '网络异常请重试',
          })
        },
      })
    },
    // 不需要登录或已登录时直接去缴费，否则展示“登录 / 不登录离场”两个按钮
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
          parkCode: decodeParam(options.pid),
          deviceId: decodeParam(options.did),
          sp: decodeParam(options.sp) || 'kt3',
        },
      })
      // 与原 H5 一致：先查停车场信息（标题），再校验 openid、提交出场
      this.getParkID()

      try {
        this.data.miniOpenId = await getMiniOpenIdSync()
      } catch (e) {
        this.showConfirmModal({
          content: '微信授权配置有误!',
        })
        return
      }

      this.getExit()
    },
  })
)
