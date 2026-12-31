const common = require('../../../utils/common.js')
import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    imlUrl: '',
    giftUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/forme/index?fromlink=1`,
  },

  attached() {
    if (common.isLogin()) {
      this._getInfo()
    }
  },

  /**
   * 组件的方法列表
   */
  methods: {
  
    _getInfo() {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/TaiKooli/GetPolyImageURL`, params, {
        successCallback: res => {
          console.log('虚拟想想', res)
          const imlUrl = res.d
          this.setData({
            imlUrl,
          })
        },
      })
    },
  },
})
