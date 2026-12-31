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

// 无牌车入场，逻辑对应 H5 页 In.cshtml
Page(
  master.build({
    data: {
      headTitle: '',
      queryData: {},
      mallName: '',
      parkName: '',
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
    getEnter() {
      const { parkCode, deviceId, sp } = this.data.queryData
      const postData = {
        OpenID: this.data.miniOpenId,
        ParkCode: parkCode,
        DeviceId: deviceId,
        MallID: getApp().globalData.mallId,
        Type: 1,
        Supplier: sp,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/XCWY/UnlicensedCarIn`, postData, {
        successCallback: () => {
          this.setData({
            showPage: true,
          })
        },
        errorCallback: res => {
          // 1001：重复提交，同样展示入场成功页
          if (res.m === 1001) {
            this.setData({
              showPage: true,
            })
          } else {
            this.showConfirmModal({
              content: res.e || '网络异常请重试',
            })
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
          parkCode: decodeParam(options.pid),
          deviceId: decodeParam(options.did),
          sp: decodeParam(options.sp) || 'kt3',
        },
      })
      // 与原 H5 一致：先查停车场信息（标题），再校验 openid、提交入场
      this.getParkID()

      try {
        this.data.miniOpenId = await getMiniOpenIdSync()
      } catch (e) {
        this.showConfirmModal({
          content: '微信授权配置有误!',
        })
        return
      }

      this.getEnter()
    },
  })
)
