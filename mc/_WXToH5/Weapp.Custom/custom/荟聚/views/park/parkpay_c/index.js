const master = require('../../../utils/app/master')
const common = require('../../../utils/common')
import getDoubleMemberUrl from '../../../extra/extraUtils/getDoubleMemberUrl'
import checkSubscribeOrDoubleMember from '../../../extra/behaviors/checkSubscribeOrDoubleMember'
Page(master.build({
  behaviors: [checkSubscribeOrDoubleMember],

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

    this.getOpenId()
  },
  CSHJParkFusionPage:function (){
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${this.domain}api/custom/CustomPage/CSHJParkFusionPage`, postData, {
      successCallback:(res)=> {
        if (res.d) {
          let resData = res.d
          resData.bg_image = resData.bg_image ? common.formatImgUrl(resData.bg_image, 750, 0, 3, 100, '_raw') : ''
          resData.button_center.bg_image = resData.button_center.bg_image ? common.formatImgUrl(resData.button_center.bg_image, 684, 85, 0, 100, '_raw') : ''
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

  cancelHandler () {
    this.setData({
      showDoubleMember: false,
    })
    this.gotoPageLink({
      currentTarget: {
        dataset: {
          ...this.data.currentItem,
        },
      },
    }, true)

  },
  confirmHandler () {
    this.setData({
      showDoubleMember: false,
    })
    const {url } = this.data.currentItem || {}
    const doubleMemberUrl = getDoubleMemberUrl({
      callbackUrl: url,
      appName: this.data.currentItem.title,
    })
    common.goRoutePage(`${doubleMemberUrl}${doubleMemberUrl.includes('?') ? '&' : '?'}_wxOpenIDX=${this.data.wxOpenID}`)
  },
}))
