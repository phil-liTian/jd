const master = require('../../../utils/app/master')
const common = require('../../../utils/common')

import {getBaseUserInfo} from '../../../extra/apis/user/index'
import {getModulesByName} from '../../../extra/apis/common'
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    backgroundValue: 'rgba(255, 219, 0, 1)',
    text:'',
    resData:'',
    // 当前用户车牌号
    CarNO: null,
    getUserInfoPromise: null,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad (options) {
    const isLogin = common.isLogin()
    this.CSHJParkFusionPage()
    if (isLogin) {
      this.getMallCarInfo()
    }

    /* 判断是否有openId */
    const mid = getApp().globalData.mallId
    let wxOpenID = common.getWxOpenId(mid) || ''
    if (!wxOpenID) {
      if (options && options._wxOpenIDX) {
        wxOpenID = options._wxOpenID
        common.setWxOpenId(wxOpenID)
      }else if(!options.fromRedirect) {
        common.goRoutePage(this.getOpenUrl(), 'redirectTo', true)
        return
      }
    }
    console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', wxOpenID,options)

    this.data.wxOpenID = wxOpenID
  },
  getUserInfo () {
    return getBaseUserInfo({
      openID: this.data.wxOpenID,
    })
  },
  getQrUrl () {
    return getModulesByName({
      templateName: '荟聚集团车场聚合页',
    })
  },
  getOpenUrl () {
    const {domain, mallId} = getApp().globalData

    const callbackUrl = '/views/park/parkpay_c/index?fromRedirect=1'
    return `${domain}a/user/${mallId}/MP/AcceptWeiXinOpenID?callbackUrl=${encodeURIComponent(callbackUrl)}`
  },
  CSHJParkFusionPage:function (){
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${this.domain}api/custom/CustomPage/CSHJParkFusionPage`, postData, {
      successCallback:(res)=> {
        if (res.d) {
          let resData = res.d
          resData.bg_image = common.formatImgUrl(resData.bg_image, 750, 0, 3, 100, '_raw')
          resData.button_center.bg_image = common.formatImgUrl(resData.button_center.bg_image, 684, 85, 0, 100, '_raw')
          resData.info = decodeURIComponent(resData.info)
          for (let i in resData.button_group) {
            resData.button_group[i].bg_image = common.formatImgUrl(resData.button_group[i].bg_image, 343, 220, 0, 100, '_raw')
          }
          this.setData({
            resData,
          })
          console.log(res.d)
        }
      },
      errorCallback:(res)=> {       
        wx.showToast({
        title: typeof res.e === 'undefined' ? '访问异常,请重试' : res.e,
        icon: 'none',
        duration: 2000,
      })},
    })
  },

  // 获取用户车辆信息
  getMallCarInfo () {
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${this.domain}api/park/BindCar/GetBindCarInfo_min`, postData, {
      successCallback:(res)=> {
        if (res.d) {
          let resData = res.d
          this.setData({
            CarNO: resData.BindCarInfo?.[0]?.PlateNo || null,
          })
          console.log(res.d)
        }
      },
      errorCallback:(res)=> {       
        wx.showToast({
        title: typeof res.e === 'undefined' ? '访问异常,请重试' : res.e,
        icon: 'none',
        duration: 2000,
      })},
    })
  },

  gotoPageLink:function (e){
    let type = e.currentTarget.dataset.type || ''
    let title = e.currentTarget.dataset.title || ''
    let appid = e.currentTarget.dataset.appid
    let path = e.currentTarget.dataset.path || ''
    let url = e.currentTarget.dataset.url || ''
    let index = e.currentTarget.dataset.index
    if(+type === 2){
      if (title === '寻车导航' && this.data.CarNO) {
        path += `&plate=${this.data.CarNO}`
      }
      wx.navigateToMiniProgram({
        appId: appid,
        path: path,
        success () {
          console.log('成功跳转第三方小程序')
        },
        fail: function () {
          wx.showModal({
            title: '提示',
            content: '跳转小程序失败',
            showCancel: false,
            confirmText: '确认',
          })
        },
      })
    }else{
      if(index !== 0 && index !== 2) {
        common.goRoutePage(url)
        return
      }
      Promise.all([this.getUserInfo(), this.getQrUrl()]).then(([res,configRes]) => {
        if(res?.data?.Subscribe) {
          common.goRoutePage(url)
        }else {
          if(index === 0) {
            const link =  configRes?.data?.[0]?.elementList?.[0]?.linkConfig?.url || url
            common.goRoutePage(link)
          }
          if(index === 2) {
            const link =  configRes?.data?.[0]?.elementList?.[1]?.linkConfig?.url || url
            common.goRoutePage(link)
          }
        }
      }).catch(() => {
        common.goRoutePage(url)
      })
    }
    
  },
}))
