/*
 * @Descripttion:
 * @Author: yangbinbin
 * @Date: 2023-04-07 15:43:54
 * @LastEditors: yangbinbin
 * @LastEditTime: 2023-04-20 16:06:26
 */
// views/shopping/components/mc-showImage.js
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    qwId: String,
  },

  /**
   * 组件的初始数据
   */
  data: {
    showPopData: {},
    imgStyle: '',
  },

  /**
   * 组件的方法列表
   */
  methods: {
    closeQrSharePop: function() {
      this.setData({
        ['showPopData.isShowWxQR']: false,
      })
    },
    showModal: function(params) {
      this.setData(
        {
          ['showPopData.isShowWxQR']: params.isShowWxQR,
        },
        () => {
          this.selectComponent('#mcQyCode').init({
            businessConfigId: this.data.qwId, // 配置id
            extend: {
              codeType: 4,
              width: 360,
              height: 360,
            },
          })
        },
      )
      if (params?.isShowWxQR) {
        this.getCodeImg(params)
      } else {
        this.setData({
          ['showPopData.isShowWxQR']: false,
        })
      }
    },
    getCodeImg(val) {
      wx.showLoading({ title: '加载中...', mask: true })
      let url = `${api.ApiRootUrl_Shopping}BatchCustom/Config/Get`
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          wx.hideLoading()
          let rateW = parseFloat(getApp().globalData.windowWidth / 375)
          this.setData({
            imgStyle: `bottom:${210 / rateW}rpx;width:${350 / rateW}rpx;left:${150 / rateW}rpx`,
          })
          if (res?.m === 1 && res?.d) {
            val.img = common.formatImgUrl(res.d.WeCom, 720, 720)
            this.setData({
              showPopData: val,
            })
          }
        },
        errorCallback: () => {
          wx.hideLoading()
        },
      })
    },
  },
})
