// views/shopping/address/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
var siteCommon = require('../../../utils/config/site.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      tips: '',
      gohomeURL: '',
      code: '',
      detailData: {},
      toastObj: { isShow: false, tit: '' },
      getcouponSuccess: false,
      toastData: {},
      toasType: 1, //接口请求失败弹框确认需要返回上一页面，其他不需要
      btmHeight: '220rpx',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        gohomeURL: `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/custommade/index`,
        code: options?.code || '',
      })
      this.getdata()
      this.getbtmHeight()
    },
    getbtmHeight() {
      wx.createSelectorQuery()
        .in(this)
        .select('.fixb_btn')
        .boundingClientRect(rect => {
          this.setData({
            btmHeight: rect?.height + 5 || '220rpx',
          })
        })
        .exec()
    },
    getdata() {
      let url = `${api.ApiRootUrl_Shopping}QRCodeActivity/GetQRActivityInfo`
      let postData = {
        MallID: getApp().globalData.mallId,
        code: this.data.code,
        OpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res?.m == 1 && res?.d) {
            this.setData({
              detailData: res.d,
              toasType: 2,
            })
          } else {
            this.setData({
              toasType: 1,
              toastObj: { isShow: true, tit: res?.e || '请求失败请重试' },
            })
          }
        },
        errorCallback: err => {
          this.setData({
            toasType: 1,
            toastObj: { isShow: true, tit: err?.e || '请求失败请重试' },
          })
        },
      })
    },
    //券详情页面
    coupondetail() {
      this.setData({
        toastData: {
          id: this.data.detailData.CouponID,
          quanExtData: {
            id: this.data.detailData.CouponCode,
            isShowGetCouponBtn: false,
          },
          toastType: 1,
        },
      })
    },
    hideRefuseConModal() {
      this.setData({
        ['toastObj.isShow']: false,
      })
      if (this.data.toasType == 1) {
        wx: wx.navigateBack({
          delta: 1,
        })
      }
    },
    //券领取
    getCoupon() {
      if (this.data.getcouponSuccess) return
      let url = `${api.ApiRootUrl_Shopping}QRCodeActivity/UserReceive`
      let postData = {
        MallID: getApp().globalData.mallId,
        code: this.data.code,
        OpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res?.m == 1) {
            common.showToast('领取成功')
            this.setData({
              getcouponSuccess: true,
            })
          }
        },
        errorCallback: err => {
          common.showToast(err?.e || '请求失败请重试')
        },
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() {},
  }),
)
